using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace PeripheralBattery
{
    internal static class CollectorConstants
    {
        public const string MutexName = "Local\\DeviceBatteryTrayCollector";
        public const string WakeEventName = "Local\\DeviceBatteryTrayCollectorWake";
        public const string ExitEventName = "Local\\DeviceBatteryTrayCollectorExit";
        public const string SnapshotFileName = "collector-latest.json";
        public const string RequestFileName = "collector-request.json";
        public const int ThrottleMultiplier = 3;
        public const int MaxIntervalSeconds = 86400;
    }

    public class CollectorRequest
    {
        public int Seq { get; set; }
        public bool PanelVisible { get; set; }
        public int PollSeconds { get; set; }
        public int BackgroundPollSeconds { get; set; }
        public bool RefreshNow { get; set; }
        public bool RefreshBatteryHealth { get; set; }
    }

    public class CollectorReading
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Kind { get; set; }
        public string Via { get; set; }
        public bool Online { get; set; }
        public int? Level { get; set; }
        public bool Estimate { get; set; }
        public bool Charging { get; set; }
        public bool FullOnCharger { get; set; }
        public string Detail { get; set; }
    }

    public class CollectorLaptop
    {
        public bool Present { get; set; }
        public int Percent { get; set; }
        public bool Charging { get; set; }
        public bool OnAc { get; set; }
        public string Model { get; set; }
        public bool HealthAvailable { get; set; }
        public int DesignedCapacity { get; set; }
        public int FullChargeCapacity { get; set; }
        public int HealthPercent { get; set; }
        public int CycleCount { get; set; }
        public string BatteryId { get; set; }
    }

    public class CollectorSnapshot
    {
        public int Sequence { get; set; }
        public long TimestampUtcTicks { get; set; }
        public string Error { get; set; }
        public bool AdminNeeded { get; set; }
        public List<CollectorReading> Devices { get; set; }
        public CollectorLaptop Laptop { get; set; }
        public bool Throttled { get; set; }
        public string ThrottleReason { get; set; }
        public int EffectiveSeconds { get; set; }
        public string Mode { get; set; }
    }

    /// <summary>
    /// UI 与独立采集进程之间的轻量桥接：请求/快照都用原子落盘的 JSON 文件，
    /// 命名事件只负责唤醒和退出。这样采集进程崩溃或被重启时 UI 不会跟着受到影响。
    /// </summary>
    internal static class CollectorBridge
    {
        private static readonly JavaScriptSerializer Serializer = CreateSerializer();
        private static readonly object WriteLock = new object();
        private static int requestSeq;

        public static string SnapshotPath
        {
            get { return Path.Combine(StateStore.Folder, CollectorConstants.SnapshotFileName); }
        }

        public static string RequestPath
        {
            get { return Path.Combine(StateStore.Folder, CollectorConstants.RequestFileName); }
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = 16 * 1024 * 1024;
            return s;
        }

        public static void WriteRequest(bool panelVisible, int pollSeconds, int backgroundSeconds, bool refreshNow)
        {
            WriteRequest(panelVisible, pollSeconds, backgroundSeconds, refreshNow, false);
        }

        public static void WriteRequest(bool panelVisible, int pollSeconds, int backgroundSeconds, bool refreshNow, bool refreshBatteryHealth)
        {
            try
            {
                lock (WriteLock)
                {
                    requestSeq++;
                    CollectorRequest req = new CollectorRequest();
                    req.Seq = requestSeq;
                    req.PanelVisible = panelVisible;
                    req.PollSeconds = pollSeconds;
                    req.BackgroundPollSeconds = backgroundSeconds;
                    req.RefreshNow = refreshNow;
                    req.RefreshBatteryHealth = refreshBatteryHealth;
                    Directory.CreateDirectory(StateStore.Folder);
                    WriteAtomic(RequestPath, Serializer.Serialize(req));
                }
                SignalWake();
            }
            catch (Exception ex)
            {
                StateStore.Log("collector request failed: " + ex.Message);
            }
        }

        public static CollectorRequest TryReadRequest()
        {
            try
            {
                if (!File.Exists(RequestPath)) return null;
                string text = File.ReadAllText(RequestPath, Encoding.UTF8);
                if (string.IsNullOrEmpty(text)) return null;
                return Serializer.Deserialize<CollectorRequest>(text);
            }
            catch
            {
                return null;
            }
        }

        public static void WriteSnapshot(CollectorSnapshot snapshot)
        {
            try
            {
                Directory.CreateDirectory(StateStore.Folder);
                WriteAtomic(SnapshotPath, Serializer.Serialize(snapshot));
            }
            catch (Exception ex)
            {
                StateStore.Log("collector snapshot failed: " + ex.Message);
            }
        }

        public static CollectorSnapshot TryReadSnapshot()
        {
            try
            {
                if (!File.Exists(SnapshotPath)) return null;
                string text = File.ReadAllText(SnapshotPath, Encoding.UTF8);
                if (string.IsNullOrEmpty(text)) return null;
                return Serializer.Deserialize<CollectorSnapshot>(text);
            }
            catch
            {
                return null;
            }
        }

        public static void SignalWake()
        {
            try
            {
                using (EventWaitHandle existing = EventWaitHandle.OpenExisting(CollectorConstants.WakeEventName))
                {
                    existing.Set();
                }
            }
            catch { }
        }

        public static void SignalExit()
        {
            try
            {
                using (EventWaitHandle existing = EventWaitHandle.OpenExisting(CollectorConstants.ExitEventName))
                {
                    existing.Set();
                }
            }
            catch { }
        }

        private static void WriteAtomic(string path, string text)
        {
            AtomicFile.WriteAllText(path, text);
        }

        public static PollResult ToPollResult(CollectorSnapshot snapshot)
        {
            PollResult result = new PollResult();
            if (snapshot == null) return result;
            result.Error = snapshot.Error ?? "";
            result.AdminNeeded = snapshot.AdminNeeded;
            if (snapshot.Devices != null)
            {
                foreach (CollectorReading r in snapshot.Devices)
                {
                    if (r == null) continue;
                    DeviceReading d = new DeviceReading();
                    d.Id = r.Id ?? "";
                    d.Name = r.Name ?? "";
                    d.Kind = r.Kind ?? "Other";
                    d.Via = r.Via ?? "";
                    d.Online = r.Online;
                    d.Level = r.Level;
                    d.Estimate = r.Estimate;
                    d.Charging = r.Charging;
                    d.FullOnCharger = r.FullOnCharger;
                    d.Detail = r.Detail ?? "";
                    result.Readings.Add(d);
                }
            }
            return result;
        }

        public static LaptopInfo ToLaptopInfo(CollectorSnapshot snapshot)
        {
            LaptopInfo info = new LaptopInfo();
            if (snapshot == null || snapshot.Laptop == null) return info;
            CollectorLaptop l = snapshot.Laptop;
            info.Present = l.Present;
            info.Percent = l.Percent;
            info.Charging = l.Charging;
            info.OnAc = l.OnAc;
            info.Model = l.Model ?? "";
            info.HealthAvailable = l.HealthAvailable;
            info.DesignedCapacity = l.DesignedCapacity;
            info.FullChargeCapacity = l.FullChargeCapacity;
            info.HealthPercent = l.HealthPercent;
            info.CycleCount = l.CycleCount;
            info.BatteryId = l.BatteryId ?? "";
            return info;
        }
    }

    /// <summary>
    /// 根据全屏独占状态与 GPU 负载决定是否临时降频，避免游戏/全屏视频期间与外设读取抢资源。
    /// </summary>
    internal static class CollectorPacing
    {
        private const int GpuThresholdPercent = 70;
        private static readonly object GpuLock = new object();
        private static DateTime lastGpuSampleUtc = DateTime.MinValue;
        private static int cachedGpuPercent;

        [DllImport("shell32.dll")]
        private static extern int SHQueryUserNotificationState(out int state);

        public static bool Evaluate(out string reason)
        {
            reason = "";
            try
            {
                if (IsFullScreenActive())
                {
                    reason = "fullscreen";
                    return true;
                }
            }
            catch { }
            try
            {
                if (GetGpuPercent() >= GpuThresholdPercent)
                {
                    reason = "gpu";
                    return true;
                }
            }
            catch { }
            return false;
        }

        public static int ComputeEffectiveSeconds(int baseSeconds, bool throttled)
        {
            if (baseSeconds < 1) baseSeconds = 1;
            if (!throttled) return baseSeconds;
            long scaled = (long)baseSeconds * CollectorConstants.ThrottleMultiplier;
            if (scaled > CollectorConstants.MaxIntervalSeconds) scaled = CollectorConstants.MaxIntervalSeconds;
            return (int)scaled;
        }

        private static bool IsFullScreenActive()
        {
            int state;
            if (SHQueryUserNotificationState(out state) == 0)
            {
                // 2 = 全屏应用（无边框全屏游戏 / 全屏视频），3 = D3D 全屏独占，4 = 演示模式
                if (state == 2 || state == 3 || state == 4) return true;
            }
            return false;
        }

        private static int GetGpuPercent()
        {
            lock (GpuLock)
            {
                DateTime now = DateTime.UtcNow;
                if (lastGpuSampleUtc != DateTime.MinValue && (now - lastGpuSampleUtc).TotalSeconds < 10)
                    return cachedGpuPercent;
                int value = 0;
                try
                {
                    if (PerformanceCounterCategory.Exists("GPU Engine"))
                    {
                        PerformanceCounterCategory category = new PerformanceCounterCategory("GPU Engine");
                        string[] instances = category.GetInstanceNames();
                        if (instances != null && instances.Length > 0)
                        {
                            double sum = 0;
                            foreach (string instance in instances)
                            {
                                if (string.IsNullOrEmpty(instance)) continue;
                                if (instance.IndexOf("_engtype_3D", StringComparison.OrdinalIgnoreCase) < 0 &&
                                    instance.IndexOf("_engtype_Compute", StringComparison.OrdinalIgnoreCase) < 0) continue;
                                PerformanceCounter counter = null;
                                try
                                {
                                    counter = new PerformanceCounter("GPU Engine", "Utilization Percentage", instance, true);
                                    float v = counter.NextValue();
                                    if (v > 0) sum += v;
                                }
                                catch { }
                                finally
                                {
                                    if (counter != null)
                                    {
                                        try { counter.Dispose(); } catch { }
                                    }
                                }
                            }
                            if (sum < 0) sum = 0;
                            if (sum > 100) sum = 100;
                            value = (int)Math.Round(sum);
                        }
                    }
                }
                catch
                {
                    value = 0;
                }
                cachedGpuPercent = value;
                lastGpuSampleUtc = now;
                return cachedGpuPercent;
            }
        }
    }

    internal static class CollectorProcess
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        private static readonly object PollLogLock = new object();

        public static int Run()
        {
            SetProcessDPIAware();
            StateStore.InitializeStorage();
            StateStore.ProcessRole = "collector";
            CrashDiagnostics.InstallProcessHandlers("collector");
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
            try { Backend.CleanupStaleTemp(); } catch { }

            bool createdNew;
            int exitCode = 0;
            using (Mutex mutex = new Mutex(true, CollectorConstants.MutexName, out createdNew))
            {
                if (!createdNew) return 0;
                using (EventWaitHandle wakeEvent = new EventWaitHandle(false, EventResetMode.AutoReset, CollectorConstants.WakeEventName))
                using (EventWaitHandle exitEvent = new EventWaitHandle(false, EventResetMode.ManualReset, CollectorConstants.ExitEventName))
                {
                    try { exitEvent.Reset(); } catch { }
                    StateStore.Log("collector: started");
                    try
                    {
                        RunLoop(wakeEvent, exitEvent);
                    }
                    catch (Exception ex)
                    {
                        CrashDiagnostics.Record("collector", "main loop", ex);
                        exitCode = 2;
                    }
                    StateStore.Log("collector: stopped");
                }
            }
            return exitCode;
        }

        private static void RunLoop(EventWaitHandle wakeEvent, EventWaitHandle exitEvent)
        {
            string backendPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BatteryTray.exe");
            bool panelVisible = false;
            int pollSeconds = 60;
            int backgroundSeconds = 600;
            int lastRequestSeq = -1;
            int snapshotSeq = 0;
            string laptopModel = "";
            DateTime lastPollUtc = DateTime.MinValue;
            bool lastThrottled = false;
            string lastReason = "";
            bool pendingHealthRefresh = false;

            while (true)
            {
                if (exitEvent.WaitOne(0)) return;

                CollectorRequest req = CollectorBridge.TryReadRequest();
                if (req != null && req.Seq != lastRequestSeq)
                {
                    lastRequestSeq = req.Seq;
                    panelVisible = req.PanelVisible;
                    if (req.PollSeconds >= 1 && req.PollSeconds <= CollectorConstants.MaxIntervalSeconds)
                        pollSeconds = req.PollSeconds;
                    if (req.BackgroundPollSeconds >= 1 && req.BackgroundPollSeconds <= CollectorConstants.MaxIntervalSeconds)
                        backgroundSeconds = req.BackgroundPollSeconds;
                    if (req.RefreshNow) lastPollUtc = DateTime.MinValue;
                    if (req.RefreshBatteryHealth)
                    {
                        pendingHealthRefresh = true;
                        lastPollUtc = DateTime.MinValue;
                    }
                    StateStore.Log("collector: config visible=" + panelVisible + " active=" + pollSeconds + "s background=" + backgroundSeconds + "s refresh=" + req.RefreshNow);
                }

                int baseSeconds = panelVisible ? pollSeconds : backgroundSeconds;
                string reason;
                bool throttled = CollectorPacing.Evaluate(out reason);
                int effectiveSeconds = CollectorPacing.ComputeEffectiveSeconds(baseSeconds, throttled);
                if (throttled != lastThrottled || !string.Equals(reason, lastReason, StringComparison.Ordinal))
                {
                    lastThrottled = throttled;
                    lastReason = reason;
                    StateStore.Log("collector: pacing " + (throttled ? "throttled(" + reason + ")" : "normal") +
                        " base=" + baseSeconds + "s effective=" + effectiveSeconds + "s visible=" + panelVisible);
                }

                DateTime now = DateTime.UtcNow;
                bool due = lastPollUtc == DateTime.MinValue || (now - lastPollUtc).TotalSeconds >= effectiveSeconds;
                if (due)
                {
                    lastPollUtc = DateTime.UtcNow;
                    snapshotSeq++;
                    if (pendingHealthRefresh)
                    {
                        pendingHealthRefresh = false;
                        try { Backend.RefreshBatteryHealth(); }
                        catch (Exception ex) { StateStore.LogDebug("refresh battery health failed: " + ex.Message); }
                    }
                    PollOnce(backendPath, snapshotSeq, panelVisible, throttled, reason, effectiveSeconds, ref laptopModel);
                    continue;
                }

                try
                {
                    wakeEvent.WaitOne(500);
                }
                catch
                {
                    Thread.Sleep(500);
                }
            }
        }

        private static void PollOnce(string backendPath, int sequence, bool panelVisible, bool throttled,
            string reason, int effectiveSeconds, ref string laptopModel)
        {
            PollResult result = null;
            LaptopInfo power = null;
            try
            {
                result = Backend.Poll(backendPath);
                if (string.IsNullOrEmpty(result.Error))
                {
                    List<string> knownNames = LoadKnownNames();
                    result.Readings.AddRange(Backend.PollControllers());
                    Backend.EnrichDualSenseBattery(result.Readings);
                    Backend.EnrichFlydigiChargingBattery(result.Readings);
                    result.Readings.AddRange(Backend.PollGenericHid(result.Readings, knownNames));
                }
                power = Backend.ReadLaptop(laptopModel);
                if (string.IsNullOrEmpty(laptopModel))
                {
                    laptopModel = Backend.GetLaptopModel();
                    power.Model = laptopModel;
                }
            }
            catch (Exception ex)
            {
                StateStore.Log("collector: poll exception: " + ex);
                result = new PollResult();
                result.Error = "读取外设失败：" + ex.Message;
                power = new LaptopInfo();
                power.Model = laptopModel ?? "";
            }
            if (result == null) result = new PollResult();
            if (power == null) power = new LaptopInfo();

            CollectorSnapshot snapshot = new CollectorSnapshot();
            snapshot.Sequence = sequence;
            snapshot.TimestampUtcTicks = DateTime.UtcNow.Ticks;
            snapshot.Error = result.Error ?? "";
            snapshot.AdminNeeded = result.AdminNeeded;
            snapshot.Throttled = throttled;
            snapshot.ThrottleReason = reason ?? "";
            snapshot.EffectiveSeconds = effectiveSeconds;
            snapshot.Mode = panelVisible ? "foreground" : "background";
            snapshot.Devices = new List<CollectorReading>();
            foreach (DeviceReading r in result.Readings)
            {
                if (r == null) continue;
                CollectorReading cr = new CollectorReading();
                cr.Id = r.Id ?? "";
                cr.Name = r.Name ?? "";
                cr.Kind = r.Kind ?? "Other";
                cr.Via = r.Via ?? "";
                cr.Online = r.Online;
                cr.Level = r.Level;
                cr.Estimate = r.Estimate;
                cr.Charging = r.Charging;
                cr.FullOnCharger = r.FullOnCharger;
                cr.Detail = r.Detail ?? "";
                snapshot.Devices.Add(cr);
            }
            snapshot.Laptop = new CollectorLaptop();
            snapshot.Laptop.Present = power.Present;
            snapshot.Laptop.Percent = power.Percent;
            snapshot.Laptop.Charging = power.Charging;
            snapshot.Laptop.OnAc = power.OnAc;
            snapshot.Laptop.Model = power.Model ?? "";
            snapshot.Laptop.HealthAvailable = power.HealthAvailable;
            snapshot.Laptop.DesignedCapacity = power.DesignedCapacity;
            snapshot.Laptop.FullChargeCapacity = power.FullChargeCapacity;
            snapshot.Laptop.HealthPercent = power.HealthPercent;
            snapshot.Laptop.CycleCount = power.CycleCount;
            snapshot.Laptop.BatteryId = power.BatteryId ?? "";
            CollectorBridge.WriteSnapshot(snapshot);
        }

        private static List<string> LoadKnownNames()
        {
            List<string> names = new List<string>();
            try
            {
                AppState state = StateStore.Load();
                if (state != null && state.Devices != null)
                {
                    foreach (DeviceRecord d in state.Devices)
                    {
                        if (d != null && !string.IsNullOrEmpty(d.Name)) names.Add(d.Name);
                    }
                }
            }
            catch { }
            return names;
        }
    }
}