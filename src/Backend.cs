using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using System.Xml;
using Voltide.Interop;

namespace PeripheralBattery
{
    internal static class Backend
    {
        private static readonly Regex ReadingRegex = new Regex(
            @"^\[(?<provider>[^\]]+)\]\s+DeviceReading \{ Id = (?<id>.*?), Name = (?<name>.*?), Kind = (?<kind>[A-Za-z]+), Via = (?<via>.*?), Online = (?<online>True|False), Level = (?<level>-?\d*), Estimate = (?<estimate>True|False), Charging = (?<charging>True|False), FullOnCharger = (?<full>True|False), Detail = (?<detail>.*?), Time = (?<time>.*?) \}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static PollResult Poll(string backendPath)
        {
            PollResult result = new PollResult();
            if (string.IsNullOrEmpty(backendPath) || !File.Exists(backendPath))
            {
                result.Error = "缺少 BatteryTray.exe 后端组件";
                return result;
            }

            string dataRoot = StateStore.Folder;
            string tempDir = Path.Combine(dataRoot, "temp");
            string localAppData = Path.Combine(dataRoot, "localappdata");
            Directory.CreateDirectory(tempDir);
            Directory.CreateDirectory(Path.Combine(localAppData, "BatteryTray"));
            string dumpFile = Path.Combine(tempDir, "dump_" + Guid.NewGuid().ToString("N") + ".txt");
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo();
                psi.FileName = backendPath;
                psi.Arguments = "--dump \"" + dumpFile + "\"";
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                psi.WorkingDirectory = Path.GetDirectoryName(backendPath);
                psi.EnvironmentVariables["LOCALAPPDATA"] = localAppData;
                psi.EnvironmentVariables["TEMP"] = tempDir;
                psi.EnvironmentVariables["TMP"] = tempDir;

                using (Process p = new Process())
                {
                    p.StartInfo = psi;
                    p.Start();
                    if (!p.WaitForExit(45000))
                    {
                        try { p.Kill(); } catch { }
                        result.Error = "外设读取超时";
                        return result;
                    }
                    if (!File.Exists(dumpFile))
                    {
                        result.Error = "外设后端没有生成数据（退出码 " + p.ExitCode + "）";
                        return result;
                    }
                }

                string text = File.ReadAllText(dumpFile, Encoding.UTF8);
                result.AdminNeeded = text.IndexOf("admin rights would let", StringComparison.OrdinalIgnoreCase) >= 0;
                ParseDump(text, result.Readings);
                return result;
            }
            catch (Exception ex)
            {
                result.Error = "外设读取失败：" + ex.Message;
                return result;
            }
            finally
            {
                try { if (File.Exists(dumpFile)) File.Delete(dumpFile); } catch { }
                RotateBackendLog(Path.Combine(localAppData, "BatteryTray", "log.txt"));
            }
        }

        private static void RotateBackendLog(string logPath)
        {
            try
            {
                if (string.IsNullOrEmpty(logPath) || !File.Exists(logPath)) return;
                FileInfo info = new FileInfo(logPath);
                if (info.Length < 1024 * 1024) return;
                string old = Path.Combine(info.DirectoryName, "log.old.txt");
                if (File.Exists(old)) File.Delete(old);
                File.Move(logPath, old);
            }
            catch { }
        }

        public static void CleanupStaleTemp()
        {
            DataPaths.CleanupStaleDumpFiles(Path.Combine(StateStore.Folder, "temp"));
        }

        private static readonly HashSet<string> SupportedControllerIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "2DC8:310B", "2DC8:6013", "37D7:2401", "37D7:2501", "37D7:2502", "37D7:6001",
            "3537:1098", "3537:100F", "3537:103E", "20BC:515C", "0955:7214", "054C:0CE6", "054C:0DF2"
        };

        private static readonly Regex VidsRegex = new Regex(
            @"VID_([0-9A-Fa-f]{4})&PID_([0-9A-Fa-f]{4})", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public static void EnrichDualSenseBattery(List<DeviceReading> readings)
        {
            if (readings == null) return;
            foreach (DeviceReading r in readings)
            {
                if (r == null || !r.Online || r.Level.HasValue) continue;
                if (r.Name == null || r.Name.IndexOf("DualSense", StringComparison.OrdinalIgnoreCase) < 0) continue;
                if ((r.Via ?? "").IndexOf("Bluetooth", StringComparison.OrdinalIgnoreCase) < 0) continue;
                int level;
                bool charging;
                bool full;
                if (ReadDualSenseBluetoothBattery(out level, out charging, out full))
                {
                    r.Level = level;
                    r.Charging = charging;
                    r.FullOnCharger = full;
                    r.Detail = "DualSense Bluetooth full report";
                }
            }
        }

        private static bool ReadDualSenseBluetoothBattery(out int level, out bool charging, out bool full)
        {
            level = -1;
            charging = false;
            full = false;
            try
            {
                List<HidDeviceInfo> devices = HidNative.Enumerate();
                foreach (HidDeviceInfo d in devices)
                {
                    if (d.VendorId != 0x054C) continue;
                    if (d.ProductId != 0x0CE6 && d.ProductId != 0x0DF2) continue;
                    if (d.UsagePage != 0x0001 || d.Usage != 0x0005) continue;
                    if (d.Path == null || d.Path.IndexOf("{00001124-", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    using (HidSession session = new HidSession(d.Path, d.InputReportLength, d.OutputReportLength))
                    {
                        session.Flush(100);
                        byte[] feature = new byte[41];
                        feature[0] = 0x05;
                        HidNative.HidD_GetFeature(session.Handle, feature, feature.Length);
                        Thread.Sleep(600);
                        for (int attempt = 0; attempt < 30; attempt++)
                        {
                            byte[] report = session.Read(1000);
                            if (report == null) break;
                            if (report.Length <= 54 || report[0] != 0x31) continue;
                            int status = report[54];
                            int raw = status & 0x0F;
                            int state = status >> 4;
                            int lv = Math.Min(100, raw * 10 + 5);
                            if (state == 0)
                            {
                                level = lv;
                                return true;
                            }
                            if (state == 1)
                            {
                                level = lv;
                                charging = true;
                                return true;
                            }
                            if (state == 2)
                            {
                                level = 100;
                                full = true;
                                return true;
                            }
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        public static List<DeviceReading> PollControllers()
        {
            List<DeviceReading> result = new List<DeviceReading>();
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher(
                    "SELECT DeviceID, Present FROM Win32_PnPEntity WHERE PNPClass = 'XnaComposite'"))
                using (ManagementObjectCollection rows = searcher.Get())
                {
                    foreach (ManagementObject row in rows)
                    {
                        object presentValue = row["Present"];
                        if (presentValue != null && !Convert.ToBoolean(presentValue)) continue;
                        string deviceId = Convert.ToString(row["DeviceID"]);
                        if (string.IsNullOrEmpty(deviceId)) continue;
                        Match m = VidsRegex.Match(deviceId);
                        if (!m.Success) continue;
                        ushort vid = Convert.ToUInt16(m.Groups[1].Value, 16);
                        ushort pid = Convert.ToUInt16(m.Groups[2].Value, 16);
                        string key = vid.ToString("X4") + ":" + pid.ToString("X4");
                        if (SupportedControllerIds.Contains(key)) continue;

                        DeviceReading r = new DeviceReading();
                        r.Id = "pnp:" + deviceId.Replace('\\', '/');
                        r.Name = ControllerName(vid, pid);
                        r.Kind = "Gamepad";
                        bool isDongle = (vid == 0x20BC && (pid == 0x514A || pid == 0x5174)) ||
                                        (vid == 0x3537 && pid == 0x10B9) ||
                                        (vid == 0x37D7 && pid == 0x2814) ||
                                        (vid == 0x413D && pid == 0x2104) ||
                                        (vid == 0x045E && pid == 0x028E);
                        r.Via = isDongle ? "2.4 GHz" : "USB";
                        r.Online = true;
                        r.Level = null;
                        r.Estimate = false;
                        r.Charging = false;
                        r.FullOnCharger = false;
                        r.Detail = "BatteryTray 暂不支持该手柄型号，电量不可用";
                        if (vid == 0x20BC && (pid == 0x514A || pid == 0x5174))
                        {
                            int beitongLevel;
                            bool beitongCharging;
                            if (ReadBeitongBattery(vid, pid, out beitongLevel, out beitongCharging))
                            {
                                r.Level = beitongLevel;
                                r.Charging = beitongCharging;
                                r.Detail = "BEITONG vendor HID";
                            }
                            else
                            {
                                r.Detail = "BEITONG 电量读取失败或手柄休眠";
                            }
                        }
                        if (vid == 0x37D7 && pid == 0x2814)
                        {
                            int flydigiLevel;
                            bool flydigiCharging;
                            bool flydigiEstimate;
                            bool flydigiFull;
                            if (ReadFlydigiBattery(vid, pid, out flydigiLevel, out flydigiCharging, out flydigiEstimate, out flydigiFull))
                            {
                                r.Level = flydigiLevel >= 0 ? (int?)flydigiLevel : null;
                                r.Charging = flydigiCharging;
                                r.Estimate = flydigiEstimate;
                                r.FullOnCharger = flydigiFull;
                                r.Detail = "Flydigi vendor HID";
                            }
                            else
                            {
                                r.Detail = "Flydigi Vader 5S Pro 电量读取失败或手柄休眠";
                            }
                        }
                        if (vid == 0x3537 && pid == 0x10B9)
                        {
                            int gamesirLevel;
                            bool gamesirCharging;
                            if (ReadGameSirG7Battery(out gamesirLevel, out gamesirCharging))
                            {
                                r.Level = gamesirLevel;
                                r.Charging = gamesirCharging;
                                r.Detail = "GameSir G7 Pro vendor HID";
                            }
                            else
                            {
                                r.Detail = "GameSir G7 Pro 电量读取失败或手柄休眠";
                            }
                        }
                        result.Add(r);
                    }
                }
            }
            catch { }
            return result;
        }

        private static bool ReadGameSirG7Battery(out int level, out bool charging)
        {
            level = -1;
            charging = false;
            try
            {
                List<HidDeviceInfo> devices = HidNative.Enumerate();
                foreach (HidDeviceInfo d in devices)
                {
                    if (d.VendorId != 0x3537 || d.ProductId != 0x10B9) continue;
                    if (d.UsagePage != 0xFFF0 || d.Usage != 0x0040) continue;
                    using (HidSession session = new HidSession(d.Path, d.InputReportLength, d.OutputReportLength))
                    {
                        session.Flush(50);
                        byte[] request = new byte[Math.Max(3, d.OutputReportLength)];
                        request[0] = 0x0F;
                        request[1] = 0xF2;
                        request[2] = 0x00;
                        if (!session.Write(request, 900)) continue;
                        for (int attempt = 0; attempt < 8; attempt++)
                        {
                            byte[] report = session.Read(1200);
                            if (report == null || report.Length < 37) continue;
                            if (report[0] != 0x12) continue;
                            int battery = report[36];
                            if (battery < 0 || battery > 100) continue;
                            level = battery;
                            charging = report[35] == 0x01;
                            return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        private static bool ReadFlydigiBattery(ushort vid, ushort pid, out int level, out bool charging, out bool estimate, out bool full)
        {
            level = -1;
            charging = false;
            estimate = false;
            full = false;
            try
            {
                List<HidDeviceInfo> devices = HidNative.Enumerate();
                foreach (HidDeviceInfo d in devices)
                {
                    if (d.VendorId != vid || d.ProductId != pid) continue;
                    if (d.UsagePage != 0xFFA0 || d.Usage != 0x0001) continue;
                    using (HidSession session = new HidSession(d.Path, d.InputReportLength, d.OutputReportLength))
                    {
                        session.Flush(30);
                        byte[] request = new byte[Math.Max(2, d.OutputReportLength)];
                        request[0] = 0x00;
                        request[1] = 0x5A;
                        request[2] = 0xA5;
                        request[3] = 0x01;
                        request[4] = 0x02;
                        request[5] = 0x00;
                        if (!session.Write(request, 900)) continue;
                        byte[] reply = session.Read(1500);
                        if (TryParseFlydigiBattery(reply, pid, out level, out charging, out estimate, out full)) return true;
                    }
                }
            }
            catch { }
            return false;
        }

        // Flydigi's charging state carries a level step, not a percentage. SDL shows
        // that step while charging; Flydigi's own software hides the number. Use the
        // step as an explicitly marked estimate instead of losing the reading.
        internal static bool TryParseFlydigiBattery(byte[] reply, ushort pid, out int level, out bool charging, out bool estimate, out bool full)
        {
            level = -1;
            charging = false;
            estimate = false;
            full = false;
            if (reply == null || reply.Length < 12) return false;
            int offset = (reply[0] == 0x00 || reply[0] == 0x04) ? 1 : 0;
            if (reply.Length < offset + 12) return false;
            byte[] body = new byte[reply.Length - offset];
            Array.Copy(reply, offset, body, 0, body.Length);
            if (body[0] != 0x5A || body[1] != 0xA5 || body[2] != 0x01) return false;
            if (body[6] > 2) return false;
            int steps;
            if (pid == 0x2502)
            {
                // Apex 6: models 149/150/152, ten battery steps.
                if (body[5] != 149 && body[5] != 150 && body[5] != 152) return false;
                steps = 10;
            }
            else if (pid == 0x2814)
            {
                // Vader 5S Pro: five battery steps.
                if (body[5] != 0xA5) return false;
                steps = 5;
            }
            else
            {
                return false;
            }
            int state = body[11] >> 4;
            int step = body[11] & 0x0F;
            if (step < 0 || step > steps) return false;
            if (state == 0)
            {
                level = (int)Math.Round(step * 100.0 / steps);
                estimate = true;
                return true;
            }
            if (state == 1)
            {
                // Step is the battery level while charging (SDL displays it).
                level = (int)Math.Round(step * 100.0 / steps);
                charging = true;
                estimate = true;
                return true;
            }
            if (state == 2)
            {
                level = 100;
                full = true;
                return true;
            }
            return false;
        }

        public static void EnrichFlydigiChargingBattery(List<DeviceReading> readings)
        {
            if (readings == null) return;
            foreach (DeviceReading r in readings)
            {
                if (r == null || !r.Online || r.Level.HasValue) continue;
                bool apex6 = string.Equals(r.Id, "dev:flydigi-apex-6", StringComparison.OrdinalIgnoreCase) ||
                             (r.Name != null && r.Name.IndexOf("Flydigi Apex 6", StringComparison.OrdinalIgnoreCase) >= 0);
                if (!apex6) continue;
                int level;
                bool charging;
                bool estimate;
                bool full;
                if (ReadFlydigiBattery(0x37D7, 0x2502, out level, out charging, out estimate, out full))
                {
                    if (level >= 0) r.Level = level;
                    r.Charging = charging;
                    r.Estimate = estimate;
                    r.FullOnCharger = full;
                    r.Detail = r.Level.HasValue ? "Flydigi vendor HID (charging step estimate)" : "Flydigi Apex 6 充电中";
                }
            }
        }

        private static bool ReadBeitongBattery(ushort vid, ushort pid, out int level, out bool charging)
        {
            level = -1;
            charging = false;
            try
            {
                List<HidDeviceInfo> devices = HidNative.Enumerate();
                foreach (HidDeviceInfo d in devices)
                {
                    if (d.VendorId != vid || d.ProductId != pid) continue;
                    if (d.UsagePage != 0x00FF || d.Usage != 0x0003) continue;
                    using (HidSession session = new HidSession(d.Path, d.InputReportLength, d.OutputReportLength))
                    {
                        session.Flush(30);
                        byte[] request = new byte[Math.Max(2, d.OutputReportLength)];
                        request[0] = 0x02;
                        request[1] = 0x15;
                        if (!session.Write(request, 800)) continue;
                        for (int attempt = 0; attempt < 3; attempt++)
                        {
                            byte[] reply = session.Read(1000);
                            if (reply == null || reply.Length < 5) continue;
                            if (reply[0] != 0x02 || reply[1] != 0x15) continue;
                            if (reply[4] != 0x50 && reply[4] != 0x51) continue;
                            int parsed = reply[2];
                            if (parsed < 1 || parsed > 100) continue;
                            level = parsed;
                            charging = reply[4] == 0x51;
                            return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        public static List<DeviceReading> PollGenericHid(List<DeviceReading> existing, List<string> historicalNames)
        {
            List<DeviceReading> result = new List<DeviceReading>();
            HashSet<string> existingNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (existing != null)
            {
                foreach (DeviceReading r in existing)
                {
                    if (r == null) continue;
                    string n = CanonicalHidName(r.Name);
                    if (n.Length > 0) existingNames.Add(n);
                }
            }
            if (historicalNames != null)
            {
                foreach (string historical in historicalNames)
                {
                    string n = CanonicalHidName(historical);
                    if (n.Length > 0) existingNames.Add(n);
                }
            }

            Dictionary<string, HidDeviceInfo> groups = new Dictionary<string, HidDeviceInfo>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> kinds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, int> priorities = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            try
            {
                foreach (HidDeviceInfo d in HidNative.Enumerate())
                {
                    if (d.VendorId == 0x413D && (d.ProductId == 0x2104 || d.ProductId == 0x2106)) continue;
                    if (d.VendorId == 0x045E && d.ProductId == 0x028E) continue;
                    string name = (d.ProductName ?? "").Trim();
                    if (name.Length == 0 || IsGenericHidName(name)) continue;
                    string path = (d.Path ?? "").ToLowerInvariant();
                    if (path.Contains("hidi2c") || path.Contains("acpi") || path.Contains("virtual")) continue;
                    string kind = HidKind(d, name);
                    if (kind == null) continue;
                    string key = d.VendorId.ToString("X4") + ":" + d.ProductId.ToString("X4") + ":" + CanonicalHidName(name);
                    int priority = kind == "Headset" ? 3 : (kind == "Mouse" ? 2 : 1);
                    if (!groups.ContainsKey(key) || priority > priorities[key])
                    {
                        groups[key] = d;
                        kinds[key] = kind;
                        priorities[key] = priority;
                    }
                }

                foreach (KeyValuePair<string, HidDeviceInfo> kv in groups)
                {
                    HidDeviceInfo d = kv.Value;
                    string name = (d.ProductName ?? "").Trim();
                    string canonical = CanonicalHidName(name);
                    bool duplicate = false;
                    foreach (string oldName in existingNames)
                    {
                        if (oldName.Length == 0) continue;
                        if (oldName == canonical || oldName.Contains(canonical) || canonical.Contains(oldName))
                        {
                            duplicate = true;
                            break;
                        }
                    }
                    if (duplicate) continue;
                    DeviceReading r = new DeviceReading();
                    r.Id = "hid:" + d.VendorId.ToString("X4") + ":" + d.ProductId.ToString("X4") + ":" + canonical;
                    r.Name = name;
                    r.Kind = kinds[kv.Key];
                    r.Via = (d.Path ?? "").IndexOf("{00001124-", StringComparison.OrdinalIgnoreCase) >= 0 ? "Bluetooth" : "USB";
                    r.Online = true;
                    r.Level = null;
                    r.Estimate = false;
                    r.Charging = false;
                    r.FullOnCharger = false;
                    r.Detail = "已尝试标准电量通道，未读到";
                    result.Add(r);
                }
            }
            catch { }
            return result;
        }

        private static string HidKind(HidDeviceInfo d, string name)
        {
            if (d.UsagePage == 0x0001 && d.Usage == 0x0002) return "Mouse";
            if (d.UsagePage == 0x0001 && d.Usage == 0x0005) return null;
            if (d.UsagePage == 0x0001 && d.Usage == 0x0006) return "Keyboard";
            string n = name.ToLowerInvariant();
            if (n.Contains("headset") || n.Contains("headphone") || n.Contains("earbud") || n.Contains("airpods") ||
                n.Contains("freebuds") || n.Contains("freeclip") || n.Contains("耳机") || n.Contains("buds")) return "Headset";
            return null;
        }

        private static bool IsGenericHidName(string name)
        {
            string n = name.ToLowerInvariant();
            if (n.IndexOf("hid-compliant", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("hid keyboard device", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("usb input device", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("usb composite device", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("consumer control device", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("xbox 360 controller", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("xbox 360 for windows", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("controller (", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("game controller", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("gamepad", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("xinput", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("wireless controller", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("usb receiver", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("hidi2c", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("umdf", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("virtual", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("vhidev", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("product string", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("touchpad", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("synaptics", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("elan", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("acpi", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("hid button", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("over interrupt", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("vendor-defined", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            if (n.IndexOf("system control", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        private static string CanonicalHidName(string name)
        {
            string n = (name ?? "").ToLowerInvariant();
            n = Regex.Replace(n, @"[^\p{L}\p{N}]", "");
            n = n.Replace("logitech", "logi");
            n = n.Replace("xinputdongle", "");
            n = n.Replace("wirelesscontroller", "");
            n = n.Replace("controller", "");
            n = n.Replace("wireless", "");
            n = n.Replace("dongle", "");
            n = n.Replace("xbox360", "");
            n = n.Replace("xbox", "");
            return n;
        }

        private static string ControllerName(ushort vid, ushort pid)
        {
            if (vid == 0x37D7 && pid == 0x2814) return "Flydigi Vader 5S Pro";
            if (vid == 0x3537 && pid == 0x10B9) return "GameSir G7 Pro";
            if (vid == 0x413D && pid == 0x2104) return "ZD Classic Legend Wireless Controller";
            if (vid == 0x045E && pid == 0x028E) return "ZD Classic Legend Wireless Controller";
            if (vid == 0x20BC && pid == 0x514A) return "BEITONG 鲲鹏50 (514A)";
            if (vid == 0x20BC && pid == 0x5174) return "BEITONG 鲲鹏70 (5174)";
            if (vid == 0x20BC && (pid == 0x514A || pid == 0x5174))
                return "BEITONG 鲲鹏 " + pid.ToString("X4");
            if (vid == 0x3537) return "GameSir 手柄 " + pid.ToString("X4");
            if (vid == 0x20BC) return "BEITONG 手柄 " + pid.ToString("X4");
            if (vid == 0x37D7) return "Flydigi 手柄 " + pid.ToString("X4");
            return "手柄 " + vid.ToString("X4") + ":" + pid.ToString("X4");
        }

        private static void ParseDump(string text, List<DeviceReading> readings)
        {
            string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
            foreach (string rawLine in lines)
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.IndexOf("DeviceReading {", StringComparison.Ordinal) < 0) continue;
                Match m = ReadingRegex.Match(line);
                if (!m.Success) continue;

                DeviceReading r = new DeviceReading();
                r.Id = m.Groups["id"].Value.Trim();
                r.Name = m.Groups["name"].Value.Trim();
                r.Kind = m.Groups["kind"].Value.Trim();
                r.Via = m.Groups["via"].Value.Trim();
                r.Online = string.Equals(m.Groups["online"].Value, "True", StringComparison.OrdinalIgnoreCase);
                string levelText = m.Groups["level"].Value.Trim();
                int parsedLevel;
                if (int.TryParse(levelText, out parsedLevel)) r.Level = parsedLevel;
                else r.Level = null;
                r.Estimate = string.Equals(m.Groups["estimate"].Value, "True", StringComparison.OrdinalIgnoreCase);
                r.Charging = string.Equals(m.Groups["charging"].Value, "True", StringComparison.OrdinalIgnoreCase);
                r.FullOnCharger = string.Equals(m.Groups["full"].Value, "True", StringComparison.OrdinalIgnoreCase);
                r.Detail = m.Groups["detail"].Value.Trim();
                if (string.Equals(r.Kind, "Other", StringComparison.OrdinalIgnoreCase)) r.Kind = InferKind(r.Name);
                if (r.Id.Length > 0) readings.Add(r);
            }
        }

        private static string InferKind(string name)
        {
            string n = (name ?? "").ToLowerInvariant();
            if (n.Contains("8bitdo") || n.Contains("gamepad") || n.Contains("controller") || n.Contains("手柄")) return "Gamepad";
            if (n.Contains("headset") || n.Contains("headphone") || n.Contains("earbud") || n.Contains("buds") ||
                n.Contains("freeclip") || n.Contains("airpods") || n.Contains("耳机")) return "Headset";
            if (n.Contains("keyboard") || n.Contains("键盘")) return "Keyboard";
            if (n.Contains("mouse") || n.Contains("鼠标")) return "Mouse";
            return "Other";
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SYSTEM_POWER_STATUS
        {
            public byte ACLineStatus;
            public byte BatteryFlag;
            public byte BatteryLifePercent;
            public byte Reserved1;
            public int BatteryLifeTime;
            public int BatteryFullLifeTime;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemPowerStatus(out SYSTEM_POWER_STATUS status);

        private static readonly object BatteryHealthLock = new object();
        private static bool batteryHealthLoaded;
        private static DateTime batteryHealthLoadedLocal = DateTime.MinValue;
        private static bool? batteryHealthLastOnAc;
        private static int batteryDesignedCapacity;
        private static int batteryFullCapacity;
        private static int batteryCycleCount = -1;
        private static string batteryHealthId = "";

        private static string XmlChildText(XmlNode node, string childName)
        {
            if (node == null) return "";
            foreach (XmlNode child in node.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element &&
                    string.Equals(child.LocalName, childName, StringComparison.OrdinalIgnoreCase))
                {
                    return (child.InnerText ?? "").Trim();
                }
            }
            return "";
        }

        private static void EnsureBatteryHealthLoaded(bool force, bool onAc)
        {
            lock (BatteryHealthLock)
            {
                if (batteryHealthLoaded && !force)
                {
                    bool dayChanged = batteryHealthLoadedLocal.Date != DateTime.Now.Date;
                    bool acChanged = batteryHealthLastOnAc.HasValue && batteryHealthLastOnAc.Value != onAc;
                    if (!dayChanged && !acChanged) return;
                }
                batteryHealthLoaded = true;
                batteryHealthLoadedLocal = DateTime.Now;
                batteryHealthLastOnAc = onAc;
                string tempPath = Path.Combine(Path.GetTempPath(), "DeviceBatteryTray_battery_" + Process.GetCurrentProcess().Id + ".xml");
                try
                {
                    if (File.Exists(tempPath)) File.Delete(tempPath);
                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = "powercfg.exe";
                    psi.Arguments = "/batteryreport /xml /output \"" + tempPath + "\"";
                    psi.UseShellExecute = false;
                    psi.CreateNoWindow = true;
                    psi.RedirectStandardOutput = true;
                    psi.RedirectStandardError = true;
                    using (Process p = Process.Start(psi))
                    {
                        if (p != null)
                        {
                            try { p.StandardOutput.ReadToEnd(); } catch { }
                            try { p.StandardError.ReadToEnd(); } catch { }
                            if (!p.WaitForExit(10000))
                            {
                                try { p.Kill(); } catch { }
                            }
                        }
                    }
                    if (!File.Exists(tempPath)) return;
                    XmlDocument doc = new XmlDocument();
                    doc.Load(tempPath);
                    long designedSum = 0;
                    long fullSum = 0;
                    int cycles = -1;
                    string firstId = "";
                    XmlNodeList nodes = doc.SelectNodes("//*[local-name()='Batteries']/*[local-name()='Battery']");
                    if (nodes != null)
                    {
                        foreach (XmlNode node in nodes)
                        {
                            int designed, full, cyc;
                            if (int.TryParse(XmlChildText(node, "DesignCapacity"), out designed) && designed > 0) designedSum += designed;
                            if (int.TryParse(XmlChildText(node, "FullChargeCapacity"), out full) && full > 0) fullSum += full;
                            if (int.TryParse(XmlChildText(node, "CycleCount"), out cyc) && cyc > 0 && cyc > cycles) cycles = cyc;
                            if (firstId.Length == 0) firstId = XmlChildText(node, "Id");
                        }
                    }
                    if (designedSum > 0 && designedSum <= int.MaxValue) batteryDesignedCapacity = (int)designedSum;
                    if (fullSum > 0 && fullSum <= int.MaxValue) batteryFullCapacity = (int)fullSum;
                    batteryCycleCount = cycles;
                    batteryHealthId = firstId;
                }
                catch (Exception ex)
                {
                    StateStore.Log("battery health: " + ex.Message);
                }
                finally
                {
                    try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
                }
            }
        }

        public static void RefreshBatteryHealth()
        {
            SYSTEM_POWER_STATUS s;
            bool onAc = GetSystemPowerStatus(out s) && s.ACLineStatus == 1;
            EnsureBatteryHealthLoaded(true, onAc);
        }

        public static LaptopInfo ReadLaptop(string model)
        {
            LaptopInfo info = new LaptopInfo();
            info.Model = model ?? "";
            SYSTEM_POWER_STATUS s;
            bool hasStatus = GetSystemPowerStatus(out s);
            bool onAc = hasStatus && s.ACLineStatus == 1;
            EnsureBatteryHealthLoaded(false, onAc);
            info.DesignedCapacity = batteryDesignedCapacity;
            info.FullChargeCapacity = batteryFullCapacity;
            info.CycleCount = batteryCycleCount > 0 ? batteryCycleCount : -1;
            info.BatteryId = batteryHealthId ?? "";
            if (info.DesignedCapacity > 0 && info.FullChargeCapacity > 0)
            {
                info.HealthAvailable = true;
                info.HealthPercent = (int)Math.Round(info.FullChargeCapacity * 100.0 / info.DesignedCapacity);
                if (info.HealthPercent < 0) info.HealthPercent = 0;
                if (info.HealthPercent > 100) info.HealthPercent = 100;
            }
            if (!hasStatus)
            {
                return info;
            }
            info.OnAc = s.ACLineStatus == 1;
            info.Charging = (s.BatteryFlag & 8) != 0;
            bool noBattery = (s.BatteryFlag & 128) != 0;
            info.Present = !noBattery;
            if (s.BatteryLifePercent == 255) info.Percent = -1;
            else info.Percent = s.BatteryLifePercent;
            return info;
        }

        public static string GetLaptopModel()
        {
            try
            {
                using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_Battery"))
                using (ManagementObjectCollection results = searcher.Get())
                {
                    foreach (ManagementObject obj in results)
                    {
                        object value = obj["Name"];
                        if (value != null)
                        {
                            string name = Convert.ToString(value).Trim();
                            if (name.Length > 0) return name;
                        }
                    }
                }
            }
            catch { }
            return "";
        }
    }

    internal static class StateStore
    {
        private static string folder = DataPaths.DefaultDataFolder;
        private static bool customFolder;
        private static string logLevel = "Info";
        private static string pendingNotice = "";

        public static string Folder
        {
            get { return folder; }
        }

        public static string StatePath
        {
            get { return Path.Combine(folder, "devices.json"); }
        }

        public static string LogPath
        {
            get { return Path.Combine(folder, "app.log"); }
        }

        public static string ProcessRole = "app";
        private static readonly object LogLock = new object();

        private static readonly JavaScriptSerializer Serializer = CreateSerializer();
        private static string lastSavedText;

        public static void ConfigureDataRoot(string dataFolder)
        {
            if (string.IsNullOrEmpty(dataFolder)) return;
            folder = dataFolder;
            customFolder = true;
            lastSavedText = null;
            try { Directory.CreateDirectory(folder); } catch { }
        }

        public static void InitializeStorage()
        {
            if (customFolder)
            {
                try { Directory.CreateDirectory(folder); } catch { }
                return;
            }
            try
            {
                string newFolder = DataPaths.DefaultDataFolder;
                string oldFolder = DataPaths.LegacyDataFolder;
                bool oldDevicesExists = File.Exists(Path.Combine(oldFolder, "devices.json"));
                bool newDevicesExists = File.Exists(Path.Combine(newFolder, "devices.json"));
                if (!newDevicesExists && oldDevicesExists)
                {
                    string error;
                    if (DataPaths.TryMigrateLegacy(oldFolder, newFolder, out error))
                    {
                        folder = newFolder;
                    }
                    else
                    {
                        folder = oldFolder;
                        LogError("data migration failed, fallback to legacy folder: " + error);
                    }
                }
                else
                {
                    folder = newFolder;
                }
                Directory.CreateDirectory(folder);
                RefreshLogLevelFromDisk();
            }
            catch (Exception ex)
            {
                try { folder = DataPaths.LegacyDataFolder; } catch { }
                LogError("storage init failed: " + ex.Message);
            }
        }

        public static void RefreshLogLevelFromDisk()
        {
            try
            {
                if (!File.Exists(StatePath)) return;
                Dictionary<string, object> root = Serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(StatePath, Encoding.UTF8));
                if (root == null || !root.ContainsKey("LogLevel") || root["LogLevel"] == null) return;
                SetLogLevel(Convert.ToString(root["LogLevel"]));
            }
            catch { }
        }

        public static void SetLogLevel(string level)
        {
            string value = (level ?? "").Trim();
            if (string.Equals(value, "Debug", StringComparison.OrdinalIgnoreCase)) logLevel = "Debug";
            else if (string.Equals(value, "Error", StringComparison.OrdinalIgnoreCase)) logLevel = "Error";
            else logLevel = "Info";
        }

        public static string GetLogLevel()
        {
            return logLevel;
        }

        public static string ConsumeNotice()
        {
            string notice = pendingNotice;
            pendingNotice = "";
            return notice;
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = 16 * 1024 * 1024;
            return s;
        }

        public static AppState Load()
        {
            try
            {
                string path = StatePath;
                if (!File.Exists(path))
                {
                    AppState fresh = new AppState();
                    List<string> freshNotes;
                    StateMigrations.Migrate(fresh, out freshNotes);
                    SetLogLevel(fresh.LogLevel);
                    return fresh;
                }
                AppState state = null;
                bool parsed = false;
                bool shouldPersist = false;
                try
                {
                    string text = File.ReadAllText(path, Encoding.UTF8);
                    state = Serializer.Deserialize<AppState>(text);
                    if (state != null) parsed = true;
                }
                catch (Exception ex)
                {
                    LogError("load state failed: " + ex.Message);
                }
                if (!parsed)
                {
                    string corrupt = Path.Combine(Folder, "devices.corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
                    try
                    {
                        if (File.Exists(path)) File.Move(path, corrupt);
                    }
                    catch
                    {
                        try { if (File.Exists(path)) File.Copy(path, corrupt, true); } catch { }
                    }
                    string backupPath = path + ".bak";
                    if (File.Exists(backupPath))
                    {
                        try
                        {
                            AppState recovered = Serializer.Deserialize<AppState>(File.ReadAllText(backupPath, Encoding.UTF8));
                            if (recovered != null)
                            {
                                state = recovered;
                                parsed = true;
                                pendingNotice = "配置文件已损坏，已从上次备份恢复。";
                                shouldPersist = true;
                                LogError("state recovered from backup, corrupt file saved as " + Path.GetFileName(corrupt));
                            }
                        }
                        catch (Exception ex)
                        {
                            LogError("state backup recovery failed: " + ex.Message);
                        }
                    }
                    if (!parsed)
                    {
                        state = new AppState();
                        pendingNotice = "配置文件已损坏且没有可用备份，已重置为默认设置。";
                        shouldPersist = true;
                        LogError("state reset after corrupt file, original saved as " + Path.GetFileName(corrupt));
                    }
                }
                int oldSchema = state.SchemaVersion;
                bool needsFeatureMigration = state.FeaturesVersion < 3;
                List<string> notes;
                StateMigrations.Migrate(state, out notes);
                if (notes.Count > 0) Log("migration: " + string.Join("; ", notes.ToArray()));
                SetLogLevel(state.LogLevel);
                if (File.Exists(path) && (shouldPersist || oldSchema < StateMigrations.Current || needsFeatureMigration))
                    Save(state, true);
                return state;
            }
            catch (Exception ex)
            {
                LogError("load state failed: " + ex.Message);
                AppState fallback = new AppState();
                List<string> notes;
                StateMigrations.Migrate(fallback, out notes);
                return fallback;
            }
        }

        public static string SerializeState(AppState state)
        {
            return Serializer.Serialize(state ?? new AppState());
        }

        public static void Save(AppState state)
        {
            Save(state, false);
        }

        public static void Save(AppState state, bool force)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string text = Serializer.Serialize(state);
                if (!force && string.Equals(text, lastSavedText, StringComparison.Ordinal) && File.Exists(StatePath))
                    return;
                AtomicFile.WriteAllText(StatePath, text);
                lastSavedText = text;
            }
            catch (Exception ex)
            {
                LogError("save state failed: " + ex.Message);
            }
        }

        public static bool WriteBackupFile(string path, AppState state, out string error)
        {
            error = "";
            try
            {
                if (string.IsNullOrEmpty(path))
                {
                    error = "未选择保存位置";
                    return false;
                }
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                AtomicFile.WriteAllText(path, SerializeState(state));
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                Log("write backup failed: " + ex.Message);
                return false;
            }
        }

        public static bool TryReadBackup(string path, out AppState backup, out string error)
        {
            backup = null;
            error = "";
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                {
                    error = "找不到备份文件";
                    return false;
                }
                string text = File.ReadAllText(path, Encoding.UTF8);
                Dictionary<string, object> root = Serializer.Deserialize<Dictionary<string, object>>(text);
                if (root == null || !root.ContainsKey("Devices"))
                {
                    error = "这不是外设电量的配置文件";
                    return false;
                }
                if (!root.ContainsKey("LowBatteryThreshold") && !root.ContainsKey("Theme") && !root.ContainsKey("PollSeconds"))
                {
                    error = "配置文件中缺少设置项";
                    return false;
                }
                int schemaVersion = 0;
                if (root.ContainsKey("SchemaVersion") && root["SchemaVersion"] != null)
                {
                    int parsedSchema;
                    if (int.TryParse(Convert.ToString(root["SchemaVersion"]), out parsedSchema)) schemaVersion = parsedSchema;
                }
                if (schemaVersion > StateMigrations.Current)
                {
                    error = "备份来自更新版本，当前程序无法导入";
                    return false;
                }
                object devicesObj = root["Devices"];
                if (!(devicesObj is System.Collections.IList))
                {
                    error = "配置文件的设备列表格式不正确";
                    return false;
                }
                AppState loaded = Serializer.Deserialize<AppState>(text);
                if (loaded == null)
                {
                    error = "配置文件内容为空";
                    return false;
                }
                List<string> notes;
                StateMigrations.Migrate(loaded, out notes);
                backup = loaded;
                return true;
            }
            catch (Exception ex)
            {
                error = "无法读取配置文件：" + ex.Message;
                Log("read backup failed: " + ex.Message);
                return false;
            }
        }

        public static void Log(string message)
        {
            WriteLog("Info", message);
        }

        public static void LogError(string message)
        {
            WriteLog("Error", message);
        }

        public static void LogDebug(string message)
        {
            WriteLog("Debug", message);
        }

        private static void WriteLog(string level, string message)
        {
            try
            {
                if (string.Equals(level, "Debug", StringComparison.OrdinalIgnoreCase) && !string.Equals(logLevel, "Debug", StringComparison.OrdinalIgnoreCase)) return;
                if (string.Equals(level, "Info", StringComparison.OrdinalIgnoreCase) && string.Equals(logLevel, "Error", StringComparison.OrdinalIgnoreCase)) return;
                Directory.CreateDirectory(Folder);
                string role = string.IsNullOrEmpty(ProcessRole) ? "app" : ProcessRole;
                string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") +
                    " [" + role + ":" + Process.GetCurrentProcess().Id + "][" + level + "]  " + message + Environment.NewLine;
                lock (LogLock)
                {
                    RotateLogIfNeeded();
                    File.AppendAllText(LogPath, line, Encoding.UTF8);
                }
            }
            catch { }
        }

        private static void RotateLogIfNeeded()
        {
            try
            {
                if (!File.Exists(LogPath)) return;
                FileInfo info = new FileInfo(LogPath);
                if (info.Length < 1024 * 1024) return;
                string third = LogPath + ".3";
                string second = LogPath + ".2";
                string first = LogPath + ".1";
                if (File.Exists(third)) File.Delete(third);
                if (File.Exists(second)) File.Move(second, third);
                if (File.Exists(first)) File.Move(first, second);
                File.Move(LogPath, first);
            }
            catch { }
        }
    }
}
