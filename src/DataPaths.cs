using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace PeripheralBattery
{
    internal static class DataPaths
    {
        private static readonly JavaScriptSerializer Serializer = CreateSerializer();

        public static string DefaultDataRoot
        {
            get
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DeviceBatteryTray");
            }
        }

        public static string DefaultDataFolder
        {
            get { return Path.Combine(DefaultDataRoot, "data"); }
        }

        public static string LegacyDataFolder
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data"); }
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = 32 * 1024 * 1024;
            return s;
        }

        public static bool TryMigrateLegacy(string oldFolder, string newFolder, out string error)
        {
            error = "";
            if (string.IsNullOrEmpty(oldFolder) || string.IsNullOrEmpty(newFolder)) return false;
            string oldDevices = Path.Combine(oldFolder, "devices.json");
            if (!File.Exists(oldDevices)) return false;
            string newDevices = Path.Combine(newFolder, "devices.json");
            if (File.Exists(newDevices)) return true;

            List<string> created = new List<string>();
            try
            {
                Directory.CreateDirectory(newFolder);
                string devicesText = File.ReadAllText(oldDevices, Encoding.UTF8);
                Dictionary<string, object> devicesRoot = Serializer.Deserialize<Dictionary<string, object>>(devicesText);
                if (devicesRoot == null) throw new InvalidDataException("devices.json 内容为空");
                AtomicFile.WriteAllText(newDevices, devicesText);
                created.Add(newDevices);

                List<string> copiedEntries = new List<string>();
                copiedEntries.Add(MakeEntry("devices.json", newDevices));

                string oldHistory = Path.Combine(oldFolder, "history.json");
                if (File.Exists(oldHistory))
                {
                    string historyText = File.ReadAllText(oldHistory, Encoding.UTF8);
                    Dictionary<string, DeviceHistory> historyRoot = Serializer.Deserialize<Dictionary<string, DeviceHistory>>(historyText);
                    if (historyRoot == null) throw new InvalidDataException("history.json 内容无效");
                    string newHistory = Path.Combine(newFolder, "history.json");
                    AtomicFile.WriteAllText(newHistory, historyText);
                    created.Add(newHistory);
                    copiedEntries.Add(MakeEntry("history.json", newHistory));
                }

                string oldCrashes = Path.Combine(oldFolder, "crashes");
                if (Directory.Exists(oldCrashes))
                {
                    string newCrashes = Path.Combine(newFolder, "crashes");
                    Directory.CreateDirectory(newCrashes);
                    foreach (string source in Directory.GetFiles(oldCrashes))
                    {
                        string target = Path.Combine(newCrashes, Path.GetFileName(source));
                        File.Copy(source, target, true);
                        created.Add(target);
                    }
                    copiedEntries.Add("crashes/");
                }

                Dictionary<string, object> record = new Dictionary<string, object>();
                record["source"] = oldFolder;
                record["target"] = newFolder;
                record["time"] = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss");
                record["files"] = copiedEntries;
                string recordPath = Path.Combine(newFolder, "migration.json");
                AtomicFile.WriteAllText(recordPath, Serializer.Serialize(record));
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                foreach (string file in created)
                {
                    try { if (File.Exists(file)) File.Delete(file); } catch { }
                }
                return false;
            }
        }

        private static string MakeEntry(string name, string path)
        {
            long size = 0;
            try { size = new FileInfo(path).Length; } catch { }
            return name + " (" + size + " bytes)";
        }

        public static void CleanupStaleDumpFiles(string tempFolder)
        {
            try
            {
                if (string.IsNullOrEmpty(tempFolder) || !Directory.Exists(tempFolder)) return;
                DateTime cutoff = DateTime.Now.AddHours(-24);
                foreach (string file in Directory.GetFiles(tempFolder, "dump_*.txt"))
                {
                    try
                    {
                        if (File.GetLastWriteTime(file) < cutoff) File.Delete(file);
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}