using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PeripheralBattery
{
    internal static class Program
    {
        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private const string WorkerMutexName = "Local\\DeviceBatteryTray";
        private const string GuardMutexName = "Local\\DeviceBatteryTrayGuard";
        private const string ShowEventName = "Local\\DeviceBatteryShow";

        [STAThread]
        private static int Main(string[] args)
        {
            StateStore.InitializeStorage();
            if (HasArg(args, "--worker")) return RunWorker(args);
            if (HasArg(args, "--collector")) return CollectorProcess.Run();
            return RunSupervisor(args);
        }

        private static bool HasArg(string[] args, string name)
        {
            if (args == null) return false;
            foreach (string arg in args)
            {
                if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase)) return true;
            }
            return false;
        }

        private static string BuildWorkerArguments(string[] args, bool forceBackground)
        {
            List<string> parts = new List<string>();
            parts.Add("--worker");
            if (forceBackground)
            {
                parts.Add("--background");
                return string.Join(" ", parts.ToArray());
            }
            if (args != null)
            {
                foreach (string arg in args)
                {
                    if (string.IsNullOrEmpty(arg)) continue;
                    if (string.Equals(arg, "--worker", StringComparison.OrdinalIgnoreCase)) continue;
                    if (arg.IndexOf(' ') >= 0) parts.Add("\"" + arg.Replace("\"", "\\\"") + "\"");
                    else parts.Add(arg);
                }
            }
            return string.Join(" ", parts.ToArray());
        }

        private static void SignalShow()
        {
            for (int i = 0; i < 20; i++)
            {
                try
                {
                    using (EventWaitHandle existing = EventWaitHandle.OpenExisting(ShowEventName))
                    {
                        existing.Set();
                        return;
                    }
                }
                catch
                {
                    Thread.Sleep(100);
                }
            }
        }

        private static bool IsWorkerRunning()
        {
            try
            {
                using (Mutex existing = Mutex.OpenExisting(WorkerMutexName))
                {
                    return existing != null;
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool IsCollectorRunning()
        {
            try
            {
                using (Mutex existing = Mutex.OpenExisting(CollectorConstants.MutexName))
                {
                    return existing != null;
                }
            }
            catch
            {
                return false;
            }
        }

        private static void ResetCollectorExitEvent()
        {
            try
            {
                using (EventWaitHandle exitEvent = new EventWaitHandle(false, EventResetMode.ManualReset, CollectorConstants.ExitEventName))
                {
                    exitEvent.Reset();
                }
            }
            catch { }
        }

        private static Process StartChild(string exePath, string workingDir, string arguments, string role)
        {
            try
            {
                ProcessStartInfo info = new ProcessStartInfo();
                info.FileName = exePath;
                info.Arguments = arguments;
                info.UseShellExecute = false;
                info.WorkingDirectory = workingDir;
                Process child = Process.Start(info);
                if (child == null) StateStore.Log("guard: failed to start " + role + ": no process");
                return child;
            }
            catch (Exception ex)
            {
                StateStore.Log("guard: failed to start " + role + ": " + ex.Message);
                CrashDiagnostics.Record("guard", "start " + role, ex);
                return null;
            }
        }

        private static bool HasProcessExited(Process process, out int exitCode)
        {
            if (process == null)
            {
                exitCode = -1;
                return true;
            }
            exitCode = 0;
            try
            {
                if (!process.HasExited) return false;
                exitCode = process.ExitCode;
                return true;
            }
            catch
            {
                return true;
            }
        }

        private static void StopCollector(Process collector)
        {
            try { CollectorBridge.SignalExit(); } catch { }
            if (collector != null)
            {
                try
                {
                    if (!collector.WaitForExit(1500))
                    {
                        try { collector.Kill(); } catch { }
                        try { collector.WaitForExit(800); } catch { }
                    }
                }
                catch { }
                try { collector.Dispose(); } catch { }
            }
        }

        private static int RunSupervisor(string[] args)
        {
            StateStore.ProcessRole = "guard";
            CrashDiagnostics.InstallProcessHandlers("guard");
            bool createdNew;
            using (Mutex guard = new Mutex(true, GuardMutexName, out createdNew))
            {
                if (!createdNew)
                {
                    SignalShow();
                    return 0;
                }
                if (IsWorkerRunning())
                {
                    SignalShow();
                    return 0;
                }
                try
                {
                    string markerPath = Path.Combine(StateStore.Folder, "guard-state.txt");
                    if (File.Exists(markerPath))
                    {
                        string previous = "";
                        try { previous = File.ReadAllText(markerPath).Trim(); } catch { }
                        CrashDiagnostics.RecordMessage("guard", "previous run ended without clean shutdown",
                            string.IsNullOrEmpty(previous) ? "guard-state.txt existed without content" : previous);
                    }
                }
                catch { }
                try
                {
                    return RunGuardLoop(args);
                }
                catch (Exception ex)
                {
                    CrashDiagnostics.Record("guard", "guard loop", ex);
                    return 1;
                }
            }
        }

        private static int RunGuardLoop(string[] args)
        {
            string markerPath = "";
            try { markerPath = Path.Combine(StateStore.Folder, "guard-state.txt"); } catch { }
            using (EventWaitHandle shutdownEvent = ShutdownSignal.Create())
            {
                shutdownEvent.Reset();
                return RunGuardLoopCore(args, markerPath, shutdownEvent);
            }
        }

        private static int RunGuardLoopCore(string[] args, string markerPath, EventWaitHandle shutdownEvent)
        {
            string exePath = Application.ExecutablePath;
            if (string.IsNullOrEmpty(exePath) || !File.Exists(exePath))
            {
                try { exePath = Process.GetCurrentProcess().MainModule.FileName; } catch { }
            }
            string workingDir = "";
            try { workingDir = Path.GetDirectoryName(exePath); } catch { }
            DateTime nextBeat = DateTime.MinValue;
            TouchGuardMarker(markerPath);

            Process collector = null;
            DateTime collectorStarted = DateTime.MinValue;
            int collectorCrashCount = 0;
            bool collectorDisabled = false;
            if (!IsCollectorRunning())
            {
                ResetCollectorExitEvent();
                collector = StartChild(exePath, workingDir, "--collector", "collector");
                collectorStarted = DateTime.Now;
            }

            string workerArgs = BuildWorkerArguments(args, false);
            Process worker = StartChild(exePath, workingDir, workerArgs, "worker");
            DateTime workerStarted = DateTime.Now;
            int workerCrashCount = 0;

            while (true)
            {
                Thread.Sleep(250);
                DateTime now = DateTime.Now;
                if (shutdownEvent != null && shutdownEvent.WaitOne(0))
                {
                    StateStore.Log("guard: system shutdown requested, stopping cleanly");
                    StopCollector(collector);
                    try
                    {
                        if (worker != null && !worker.HasExited) worker.WaitForExit(1200);
                    }
                    catch { }
                    try { if (File.Exists(markerPath)) File.Delete(markerPath); } catch { }
                    return 0;
                }
                if (now >= nextBeat)
                {
                    TouchGuardMarker(markerPath);
                    nextBeat = now.AddSeconds(5);
                }

                // 1) 采集进程与 UI 进程完全独立：任一崩溃都不影响另一个继续运行。
                int collectorCode;
                if (collector != null && HasProcessExited(collector, out collectorCode))
                {
                    double runSeconds = (now - collectorStarted).TotalSeconds;
                    try { collector.Dispose(); } catch { }
                    collector = null;
                    if (collectorCode == 0)
                    {
                        collectorDisabled = true;
                        StateStore.Log("guard: collector exited normally");
                    }
                    else
                    {
                        if (runSeconds > 60) collectorCrashCount = 0;
                        collectorCrashCount++;
                        int delay = collectorCrashCount <= 1 ? 400 : (collectorCrashCount == 2 ? 1000 : 3000);
                        StateStore.Log("guard: collector exited unexpectedly code=0x" + collectorCode.ToString("X8") +
                            " after " + ((int)runSeconds) + "s, restarting in " + delay + "ms");
                        CrashDiagnostics.RecordMessage("guard", "collector exited unexpectedly",
                            "code=0x" + collectorCode.ToString("X8") + " after " + ((int)runSeconds) + "s");
                        Thread.Sleep(delay);
                    }
                }
                if (collector == null && !collectorDisabled && !IsCollectorRunning())
                {
                    ResetCollectorExitEvent();
                    collector = StartChild(exePath, workingDir, "--collector", "collector");
                    if (collector != null) collectorStarted = DateTime.Now;
                }

                // 2) 看护 UI 主进程；其崩溃重启时采集进程继续工作，不受牵连。
                int workerCode;
                if (HasProcessExited(worker, out workerCode))
                {
                    double runSeconds = (now - workerStarted).TotalSeconds;
                    if (worker != null)
                    {
                        try { worker.Dispose(); } catch { }
                        worker = null;
                    }
                    if (workerCode == 0)
                    {
                        StateStore.Log("guard: worker exited normally");
                        StopCollector(collector);
                        try { if (File.Exists(markerPath)) File.Delete(markerPath); } catch { }
                        return 0;
                    }
                    if (runSeconds > 60) workerCrashCount = 0;
                    workerCrashCount++;
                    int delay = workerCrashCount <= 1 ? 700 : (workerCrashCount == 2 ? 1800 : (workerCrashCount == 3 ? 4500 : 12000));
                    StateStore.Log("guard: worker exited unexpectedly code=0x" + workerCode.ToString("X8") +
                        " after " + ((int)runSeconds) + "s, restarting in " + delay + "ms (collector stays alive)");
                    CrashDiagnostics.RecordMessage("guard", "worker exited unexpectedly",
                        "code=0x" + workerCode.ToString("X8") + " after " + ((int)runSeconds) + "s; collector continues");
                    Thread.Sleep(delay);
                    // 崩溃重启时静默驻留托盘，不再重复弹出引导或面板
                    workerArgs = BuildWorkerArguments(args, true);
                    worker = StartChild(exePath, workingDir, workerArgs, "worker");
                    workerStarted = DateTime.Now;
                }
            }
        }

        private static void TouchGuardMarker(string markerPath)
        {
            if (string.IsNullOrEmpty(markerPath)) return;
            try
            {
                File.WriteAllText(markerPath, "started=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") +
                    " pid=" + Process.GetCurrentProcess().Id + " beat=" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    new System.Text.UTF8Encoding(false));
            }
            catch { }
        }

        private static int RunWorker(string[] args)
        {
            StateStore.ProcessRole = "worker";
            CrashDiagnostics.InstallProcessHandlers("worker");
            SetProcessDPIAware();
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += OnUiThreadException;
            try
            {
                using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
                {
                    UiTheme.Scale = g.DpiX / 96f;
                }
            }
            catch { UiTheme.Scale = 1f; }

            bool createdNew;
            using (Mutex mutex = new Mutex(true, WorkerMutexName, out createdNew))
            {
                if (!createdNew)
                {
                    try
                    {
                        using (EventWaitHandle existing = EventWaitHandle.OpenExisting(ShowEventName))
                        {
                            existing.Set();
                        }
                    }
                    catch { }
                    return 0;
                }
                using (EventWaitHandle showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName))
                using (EventWaitHandle shutdownEvent = ShutdownSignal.Create())
                {
                    Microsoft.Win32.SessionEndingEventHandler sessionEnding = delegate
                    {
                        try
                        {
                            shutdownEvent.Set();
                            CollectorBridge.SignalExit();
                        }
                        catch { }
                        try { Environment.Exit(0); } catch { }
                    };
                    try { SystemEvents.SessionEnding += sessionEnding; } catch { }
                    bool background = false;
                    bool guide = false;
                    if (args != null)
                    {
                        foreach (string arg in args)
                        {
                            if (string.Equals(arg, "--background", StringComparison.OrdinalIgnoreCase)) background = true;
                            if (string.Equals(arg, "--guide", StringComparison.OrdinalIgnoreCase)) guide = true;
                        }
                    }
                    try
                    {
                        Application.Run(new TrayContext(showEvent, background || guide, guide));
                    }
                    finally
                    {
                        try { SystemEvents.SessionEnding -= sessionEnding; } catch { }
                    }
                }
            }
            return 0;
        }

        private static void OnUiThreadException(object sender, ThreadExceptionEventArgs e)
        {
            try
            {
                CrashDiagnostics.Record("worker", "UI thread exception", e != null ? e.Exception : null);
            }
            catch { }
            // 交给守护进程重新拉起干净的 UI 进程；独立采集进程保持运行
            Environment.Exit(unchecked((int)0xE0434352));
        }
    }

    internal sealed class TrayContext : ApplicationContext
    {
        private sealed class AlertItem
        {
            public string Title;
            public string Body;
            public string DeviceId;
            public string Kind;
            public DateTime CreatedUtc;
        }

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr hIcon);

        private readonly PanelForm panel;
        private readonly NotifyIcon tray;
        private readonly ModernTrayMenu trayMenu;
        private readonly ModernMenuItem autoStartItem;
        private readonly ModernMenuItem intervalItem;
        private readonly ModernMenuItem lowThresholdItem;
        private readonly ModernMenuItem nameLanguageItem;
        private readonly ModernMenuItem restoreHiddenItem;
        private readonly ModernMenuItem alertSettingsItem;
        private readonly ModernMenuItem floatBarItem;
        private readonly ModernMenuItem themeDarkItem;
        private readonly ModernMenuItem themeLightItem;
        private readonly ModernMenuItem themeSystemItem;
        private readonly ModernMenuItem themeEntryItem;
        private readonly ModernMenuItem batteryEntryItem;
        private readonly ModernMenuItem settingsEntryItem;
        private readonly ModernMenuItem deviceBatteryEntry;
        private readonly ModernMenuItem backupExportItem;
        private readonly ModernMenuItem backupImportItem;
        private readonly ModernMenuItem batteryHealthItem;
        private bool systemEventsHooked;
        private readonly System.Windows.Forms.Timer timer;
        private readonly System.Windows.Forms.Timer alertTimer;
        private readonly Queue<AlertItem> alertQueue;
        private readonly Dictionary<string, DateTime> alertLastEnqueueUtc;
        private readonly HashSet<string> lowNotified;
        private readonly HashSet<string> fullNotified;
        private readonly Dictionary<string, bool> alertLastOnline;
        private readonly HashSet<string> namesFetching;
        private readonly EventWaitHandle showEvent;
        private readonly Thread listenerThread;
        private UsageGuideForm guideForm;
        private LowBatteryToast activeToast;
        private string activeToastKind;
        private FloatingBatteryForm floatBar;
        private Icon trayDynamicIcon;
        private string trayIconKey;
        private AppState state;
        private LaptopInfo laptop;
        private string laptopModel;
        private string lastError;
        private bool adminNeeded;
        private DateTime lastUpdate;
        private DateTime lastSnapshotWriteUtc = DateTime.MinValue;
        private long lastSnapshotTimestampTicks;
        private bool alertsInitialized;
        private bool intervalDialogOpen;
        private bool globalThresholdDialogOpen;
        private int lastPanelLightDismissTick;
        private volatile bool disposed;
        private Icon appIcon;

        public TrayContext(EventWaitHandle showEvent, bool background, bool showGuide)
        {
            this.showEvent = showEvent;

            state = StateStore.Load();
            StateStore.SetLogLevel(state.LogLevel);
            UiTheme.ShowChinese = !string.Equals(state.NameLanguage, "en", StringComparison.OrdinalIgnoreCase);
            if (state.NameResolverVersion < NameResolver.Version)
            {
                if (state.NameResolverVersion < 5) StateMigrations.NormalizeLegacyControllerRecords(state);
                foreach (DeviceRecord upgradeDevice in state.Devices)
                {
                    if (upgradeDevice == null || string.IsNullOrEmpty(upgradeDevice.Name)) continue;
                    string offline = NameResolver.ResolveOffline(upgradeDevice.Name);
                    if (!string.IsNullOrEmpty(offline) &&
                        !string.Equals(offline, upgradeDevice.Name, StringComparison.OrdinalIgnoreCase))
                    {
                        upgradeDevice.ChineseName = offline;
                    }
                    else if (upgradeDevice.ChineseName == null)
                    {
                        upgradeDevice.ChineseName = "";
                    }
                }
                state.NameResolverVersion = NameResolver.Version;
                StateStore.Save(state);
            }
            AlertSettings.GlobalThreshold = state.LowBatteryThreshold;
            UiTheme.Apply(ResolveEffectiveDark());

            laptopModel = "";
            laptop = new LaptopInfo();

            panel = new PanelForm();
            panel.RefreshRequested += StartRefresh;
            panel.DeviceDeleteRequested += HideDevice;
            panel.DeviceRestoreRequested += RestoreDevice;
            panel.DeviceRenameRequested += RenameDevice;
            panel.RestoreHiddenRequested += RestoreHidden;
            panel.CloseRequested += delegate { panel.Hide(); };
            panel.LightDismissed += delegate { lastPanelLightDismissTick = Environment.TickCount; };
            panel.PollingSettingsRequested += ShowIntervalDialog;
            panel.GlobalThresholdDialogRequested += ShowGlobalThresholdDialog;
            panel.LowThresholdRequested += SetGlobalThreshold;
            panel.DeviceThresholdRequested += SetDeviceThreshold;
            panel.DeviceHistoryRequested += ShowHistoryDialog;
            panel.DevicePinRequested += SetDevicePinned;
            panel.DeviceReorderRequested += ReorderDevices;
            panel.BatteryHealthRequested += ShowBatteryHealthDialog;
            panel.ThemeToggleRequested += ToggleTheme;
            panel.NameLanguageRequested += SetNameLanguage;
            panel.SetThemeDisplay(state.Theme, UiTheme.IsDark);
            panel.SetNameLanguageDisplay(state.NameLanguage);
            panel.SetPollSecondsDisplay(GetPollSeconds(), GetBackgroundPollSeconds());
            panel.SetLowThresholdDisplay(state.LowBatteryThreshold);
            IntPtr handle = panel.Handle;
            panel.SetData(laptop, state.Devices, "", false, DateTime.MinValue, HiddenCount());

            tray = new NotifyIcon();
            try { appIcon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { appIcon = null; }
            if (appIcon == null) appIcon = (Icon)SystemIcons.Application.Clone();
            tray.Icon = appIcon;
            tray.Text = "外设电量";
            tray.Visible = true;
            UpdateTrayIcon();
            TryPromoteTrayIcon();
            if (!background)
            {
                tray.ShowBalloonTip(6000, "外设电量", "程序已启动。若任务栏看不到图标，请点击右下角的 ^，把外设电量图标拖到任务栏。", ToolTipIcon.Info);
            }

            ModernMenuItem openItem = new ModernMenuItem("打开面板", ModernIcon.Panel, ModernAccent.Blue);
            openItem.Bold = true;
            openItem.Click = delegate { ShowPanel(); };
            ModernMenuItem refreshItem = new ModernMenuItem("立即刷新", ModernIcon.Refresh, ModernAccent.Teal);
            refreshItem.Click = delegate { StartRefresh(); };

            intervalItem = new ModernMenuItem("刷新间隔", ModernIcon.Clock, ModernAccent.Blue);
            intervalItem.Click = delegate { ShowIntervalDialog(false); };
            lowThresholdItem = new ModernMenuItem("低电量提醒阈值", ModernIcon.Battery, ModernAccent.Orange);
            lowThresholdItem.Click = delegate { ShowGlobalThresholdDialog(); };
            alertSettingsItem = new ModernMenuItem("提醒设置", ModernIcon.Sliders, ModernAccent.Blue);
            alertSettingsItem.Click = delegate { ShowAlertSettingsDialog(); };
            batteryHealthItem = new ModernMenuItem("笔记本电池健康报告", ModernIcon.Battery, ModernAccent.Green);
            batteryHealthItem.Click = delegate { ShowBatteryHealthDialog(); };
            nameLanguageItem = new ModernMenuItem("切换为英文名称", ModernIcon.Globe, ModernAccent.Teal);
            nameLanguageItem.Click = delegate
            {
                SetNameLanguage(string.Equals(state.NameLanguage, "en", StringComparison.OrdinalIgnoreCase) ? "zh" : "en");
            };
            ModernMenuItem refreshNamesItem = new ModernMenuItem("重新联网获取中文名称", ModernIcon.Refresh, ModernAccent.Teal);
            refreshNamesItem.Click = delegate { EnsureChineseNames(true); };
            autoStartItem = new ModernMenuItem("开机自启", ModernIcon.Power, ModernAccent.Green);
            autoStartItem.Click = delegate { SetAutoStart(!IsAutoStart()); };
            restoreHiddenItem = new ModernMenuItem("恢复已隐藏设备", ModernIcon.Eye, ModernAccent.Slate);
            restoreHiddenItem.Click = delegate { RestoreHidden(); };
            ModernMenuItem guideItem = new ModernMenuItem("使用说明", ModernIcon.Info, ModernAccent.Slate);
            guideItem.Click = delegate { ShowUsageGuide(); };
            backupExportItem = new ModernMenuItem("导出配置备份…", ModernIcon.Export, ModernAccent.Teal);
            backupExportItem.Hint = "devices.json";
            backupExportItem.Click = delegate { ExportConfigBackup(); };
            backupImportItem = new ModernMenuItem("导入配置备份…", ModernIcon.Import, ModernAccent.Blue);
            backupImportItem.Click = delegate { ImportConfigBackup(); };
            floatBarItem = new ModernMenuItem("桌面悬浮条", ModernIcon.FloatBar, ModernAccent.Purple);
            floatBarItem.Click = delegate { SetFloatBarVisible(!state.FloatBarVisible, true); };

            themeDarkItem = new ModernMenuItem("深色", ModernIcon.Moon, ModernAccent.Slate);
            themeLightItem = new ModernMenuItem("浅色", ModernIcon.Sun, ModernAccent.Orange);
            themeSystemItem = new ModernMenuItem("跟随系统", ModernIcon.System, ModernAccent.Blue);
            themeDarkItem.Click = delegate { SetThemeMode("dark"); };
            themeLightItem.Click = delegate { SetThemeMode("light"); };
            themeSystemItem.Click = delegate { SetThemeMode("system"); };
            themeEntryItem = new ModernMenuItem("主题", ModernIcon.Theme, ModernAccent.Purple);
            themeEntryItem.Children = new List<ModernMenuItem>();
            themeEntryItem.Children.Add(themeDarkItem);
            themeEntryItem.Children.Add(themeLightItem);
            themeEntryItem.Children.Add(themeSystemItem);

            batteryEntryItem = new ModernMenuItem("电量与提醒", ModernIcon.Battery, ModernAccent.Orange);
            batteryEntryItem.Children = new List<ModernMenuItem>();
            batteryEntryItem.Children.Add(lowThresholdItem);
            batteryEntryItem.Children.Add(alertSettingsItem);
            batteryEntryItem.Children.Add(batteryHealthItem);

            settingsEntryItem = new ModernMenuItem("程序设置", ModernIcon.Sliders, ModernAccent.Blue);
            settingsEntryItem.Children = new List<ModernMenuItem>();
            settingsEntryItem.Children.Add(intervalItem);
            settingsEntryItem.Children.Add(themeEntryItem);
            settingsEntryItem.Children.Add(autoStartItem);
            settingsEntryItem.Children.Add(ModernMenuItem.Separator());
            settingsEntryItem.Children.Add(nameLanguageItem);
            settingsEntryItem.Children.Add(refreshNamesItem);
            settingsEntryItem.Children.Add(ModernMenuItem.Separator());
            settingsEntryItem.Children.Add(restoreHiddenItem);
            settingsEntryItem.Children.Add(ModernMenuItem.Separator());
            settingsEntryItem.Children.Add(backupExportItem);
            settingsEntryItem.Children.Add(backupImportItem);
            settingsEntryItem.Children.Add(ModernMenuItem.Separator());
            settingsEntryItem.Children.Add(guideItem);

            deviceBatteryEntry = new ModernMenuItem("已连接设备", ModernIcon.Battery, ModernAccent.Green);
            deviceBatteryEntry.Children = new List<ModernMenuItem>();

            ModernMenuItem exitItem = new ModernMenuItem("退出", ModernIcon.Exit, ModernAccent.Red);
            exitItem.Click = delegate { ExitApp(); };

            List<ModernMenuItem> rootItems = new List<ModernMenuItem>();
            rootItems.Add(openItem);
            rootItems.Add(refreshItem);
            rootItems.Add(ModernMenuItem.Separator());
            rootItems.Add(deviceBatteryEntry);
            rootItems.Add(batteryEntryItem);
            rootItems.Add(floatBarItem);
            rootItems.Add(settingsEntryItem);
            rootItems.Add(ModernMenuItem.Separator());
            rootItems.Add(exitItem);
            trayMenu = new ModernTrayMenu(rootItems, null);
            UpdateTrayMenuState();
            try
            {
                SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
                systemEventsHooked = true;
            }
            catch { }
            tray.MouseClick += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) TogglePanel();
                else if (e.Button == MouseButtons.Right) ShowTrayMenu();
            };

            timer = new System.Windows.Forms.Timer();
            timer.Interval = 500;
            timer.Tick += delegate { PollCollectorSnapshot(); };
            panel.VisibleChanged += delegate { OnPanelVisibilityChanged(); };
            timer.Start();
            alertTimer = new System.Windows.Forms.Timer();
            alertTimer.Interval = 9000;
            alertTimer.Tick += delegate { ShowNextLowBatteryAlert(); };
            alertQueue = new Queue<AlertItem>();
            alertLastEnqueueUtc = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
            lowNotified = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            fullNotified = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            alertLastOnline = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
            namesFetching = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            ApplyPollInterval();
            if (state.FloatBarVisible) SetFloatBarVisible(true, false);

            listenerThread = new Thread(ListenForShow);
            listenerThread.IsBackground = true;
            listenerThread.Start();

            UpdateTrayText();
            string startupNotice = StateStore.ConsumeNotice();
            if (!string.IsNullOrEmpty(startupNotice)) ShowNoticeToast("配置提示", startupNotice, true);
            StartRefresh();
            EnsureChineseNames(false);
            if (showGuide) ShowUsageGuide();
            else if (!background) ShowPanel();
        }

        private void ShowUsageGuide()
        {
            if (disposed) return;
            if (guideForm != null && !guideForm.IsDisposed)
            {
                guideForm.Show();
                guideForm.Activate();
                guideForm.BringToFront();
                return;
            }
            guideForm = new UsageGuideForm();
            guideForm.OpenPanelRequested += delegate { ShowPanel(); };
            guideForm.FormClosed += delegate { guideForm = null; };
            guideForm.Show();
            guideForm.Activate();
        }

        private void ListenForShow()
        {
            while (!disposed)
            {
                try
                {
                    if (showEvent.WaitOne(5000))
                    {
                        if (!disposed) panel.BeginInvoke(new Action(ShowPanel));
                    }
                }
                catch { break; }
            }
        }

        private void SuspendPanelDismiss()
        {
            try { if (panel != null) panel.SuspendLightDismiss(); } catch { }
        }

        private void ResumePanelDismiss()
        {
            try { if (panel != null) panel.ResumeLightDismiss(); } catch { }
        }

        private void ShowPanel()
        {
            if (disposed) return;
            if (activeToast != null && AlertRules.IsConnectionAlert(activeToastKind)) CloseActiveToast();
            panel.SetPollSecondsDisplay(GetPollSeconds(), GetBackgroundPollSeconds());
            panel.ShowNearTray();
            if (lastUpdate == DateTime.MinValue || (DateTime.Now - lastUpdate).TotalSeconds > 10) StartRefresh();
        }

        private void TogglePanel()
        {
            if (panel.Visible)
            {
                panel.Hide();
                return;
            }
            // 点击托盘图标时，面板会先因失焦自动隐藏；同一次点击不应立刻把面板重新弹出来。
            int since = unchecked(Environment.TickCount - lastPanelLightDismissTick);
            if (lastPanelLightDismissTick != 0 && since >= 0 && since < 450)
            {
                lastPanelLightDismissTick = 0;
                return;
            }
            lastPanelLightDismissTick = 0;
            ShowPanel();
        }

        private void ShowTrayMenu()
        {
            if (disposed || trayMenu == null) return;
            try
            {
                if (trayMenu.ConsumeRecentAutoDismiss(450)) return;
                if (trayMenu.Visible)
                {
                    trayMenu.CloseAllInternal();
                    return;
                }
                UpdateTrayMenuState();
                trayMenu.ShowAt(Cursor.Position);
            }
            catch (Exception ex)
            {
                StateStore.Log("tray menu: " + ex.Message);
            }
        }

        private void UpdateTrayMenuState()
        {
            if (trayMenu == null) return;
            string nextDevices = RebuildDeviceBatteryMenu();
            autoStartItem.Checked = IsAutoStart();
            autoStartItem.Text = RunEntryPointsToCurrentExe() && IsAutoStartDisabledBySystem()
                ? "开机自启（已被系统禁用）"
                : "开机自启";
            intervalItem.Hint = "前台 " + FormatPollShort(GetPollSeconds()) + " · 后台 " + FormatPollShort(GetBackgroundPollSeconds());
            lowThresholdItem.Hint = state.LowBatteryThreshold + "%";

            int hidden = HiddenCount();
            restoreHiddenItem.Enabled = hidden > 0;
            restoreHiddenItem.Hint = hidden > 0 ? hidden + " 台" : "无";

            bool en = string.Equals(state.NameLanguage, "en", StringComparison.OrdinalIgnoreCase);
            nameLanguageItem.Text = en ? "切换为中文名称" : "切换为英文名称";
            nameLanguageItem.Hint = en ? "EN" : "中文";

            floatBarItem.Checked = state.FloatBarVisible;
            floatBarItem.Hint = state.FloatBarVisible ? "已显示" : "已隐藏";

            string extra = "";
            if (state.FullAlertEnabled) extra += "充满";
            if (state.ConnectAlertEnabled) extra += (extra.Length > 0 ? "/" : "") + "接入";
            if (state.DisconnectAlertEnabled) extra += (extra.Length > 0 ? "/" : "") + "断连";
            if (state.QuietHoursEnabled) extra += (extra.Length > 0 ? "/" : "") + "勿扰";
            alertSettingsItem.Hint = extra.Length > 0 ? extra : "全部关闭";

            if (laptop != null && laptop.Present && laptop.HealthAvailable && laptop.HealthPercent >= 0)
                batteryHealthItem.Hint = "健康度 " + laptop.HealthPercent + "%";
            else
                batteryHealthItem.Hint = "";

            string themeMode = NormalizeThemeMode(state.Theme);
            themeDarkItem.Checked = themeMode == "dark";
            themeLightItem.Checked = themeMode == "light";
            themeSystemItem.Checked = themeMode == "system";
            string themeLabel = themeMode == "dark" ? "深色" : (themeMode == "light" ? "浅色" : "跟随系统");
            if (themeEntryItem != null) themeEntryItem.Hint = themeLabel;
            if (deviceBatteryEntry != null) deviceBatteryEntry.Hint = nextDevices;
            if (batteryEntryItem != null) batteryEntryItem.Hint = "阈值 " + state.LowBatteryThreshold + "%";
            if (settingsEntryItem != null) settingsEntryItem.Hint = themeLabel;
        }

        private string RebuildDeviceBatteryMenu()
        {
            if (deviceBatteryEntry == null) return "";
            if (deviceBatteryEntry.Children == null) deviceBatteryEntry.Children = new List<ModernMenuItem>();
            deviceBatteryEntry.Children.Clear();
            List<DeviceRecord> connected = new List<DeviceRecord>();
            if (state != null && state.Devices != null)
            {
                foreach (DeviceRecord d in state.Devices)
                {
                    if (d != null && d.Online && !d.Hidden) connected.Add(d);
                }
            }
            connected.Sort(delegate(DeviceRecord a, DeviceRecord b) { return UiTheme.CompareDeviceOrder(a, b); });
            if (connected.Count == 0)
            {
                ModernMenuItem empty = new ModernMenuItem("暂无已连接设备", ModernIcon.None, ModernAccent.Slate);
                empty.Enabled = false;
                deviceBatteryEntry.Children.Add(empty);
                return "无";
            }
            int threshold = state != null ? state.LowBatteryThreshold : AlertSettings.GlobalThreshold;
            foreach (DeviceRecord d in connected)
            {
                ModernMenuItem item = CreateDeviceMenuItem(d, threshold);
                deviceBatteryEntry.Children.Add(item);
            }
            return connected.Count + " 台";
        }

        private ModernMenuItem CreateDeviceMenuItem(DeviceRecord device, int defaultThreshold)
        {
            int threshold = device.LowBatteryThreshold.HasValue ? device.LowBatteryThreshold.Value : defaultThreshold;
            bool low = device.Level.HasValue && !device.Charging && !device.FullOnCharger && device.Level.Value < threshold;
            string name = UiTheme.DisplayName(device);
            if (string.IsNullOrEmpty(name)) name = device.Name ?? "未命名设备";
            string level;
            if (device.Level.HasValue)
            {
                string pct = (device.Estimate ? "≈" : "") + device.Level.Value + "%";
                level = device.Charging ? pct + " · 充电中" : (device.FullOnCharger ? pct + " · 已充满" : pct);
            }
            else if (device.Charging)
            {
                level = "充电中";
            }
            else if (device.FullOnCharger)
            {
                level = "已充满";
            }
            else
            {
                level = "电量不可用";
            }
            ModernMenuItem item = new ModernMenuItem(name, ModernIcon.Battery,
                low ? ModernAccent.Red : (device.Charging ? ModernAccent.Blue : ModernAccent.Green));
            item.Hint = level;
            item.Alert = low;
            item.Bold = low;
            string deviceId = device.Id;
            item.Click = delegate { ShowPanelAndFocus(deviceId); };
            return item;
        }

        private void ShowPanelAndFocus(string deviceId)
        {
            if (disposed) return;
            if (!panel.Visible)
            {
                panel.SetPollSecondsDisplay(GetPollSeconds(), GetBackgroundPollSeconds());
                panel.ShowNearTray();
            }
            else
            {
                try { panel.Activate(); panel.BringToFront(); } catch { }
            }
            panel.FocusDevice(deviceId);
            if (lastUpdate == DateTime.MinValue || (DateTime.Now - lastUpdate).TotalSeconds > 10) StartRefresh();
        }

        private static string NormalizeThemeMode(string mode)
        {
            if (string.Equals(mode, "light", StringComparison.OrdinalIgnoreCase)) return "light";
            if (string.Equals(mode, "system", StringComparison.OrdinalIgnoreCase)) return "system";
            return "dark";
        }

        private static bool GetSystemUsesLightTheme()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
                {
                    object v = key != null ? key.GetValue("AppsUseLightTheme") : null;
                    if (v is int) return (int)v != 0;
                    return true;
                }
            }
            catch { return true; }
        }

        private bool ResolveEffectiveDark()
        {
            string mode = state != null ? NormalizeThemeMode(state.Theme) : "dark";
            if (mode == "system") return !GetSystemUsesLightTheme();
            return mode == "dark";
        }

        private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
        {
            if (disposed || state == null) return;
            if (NormalizeThemeMode(state.Theme) != "system") return;
            try
            {
                if (panel != null && panel.IsHandleCreated)
                {
                    panel.BeginInvoke(new Action(delegate
                    {
                        if (disposed || state == null || NormalizeThemeMode(state.Theme) != "system") return;
                        ApplyThemeFromState(false);
                    }));
                }
            }
            catch { }
        }

        private void SetThemeMode(string mode)
        {
            string normalized = NormalizeThemeMode(mode);
            if (string.Equals(NormalizeThemeMode(state.Theme), normalized, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(state.Theme, normalized, StringComparison.OrdinalIgnoreCase))
                return;
            state.Theme = normalized;
            StateStore.Save(state);
            ApplyThemeFromState(true);
        }

        private void ApplyThemeFromState(bool closeGuide)
        {
            bool dark = ResolveEffectiveDark();
            UiTheme.Apply(dark);
            if (panel != null && !panel.IsDisposed)
            {
                panel.SetThemeDisplay(NormalizeThemeMode(state.Theme), dark);
                panel.ApplyTheme();
            }
            if (trayMenu != null)
            {
                try { trayMenu.ApplyTheme(); } catch { }
            }
            if (floatBar != null && !floatBar.IsDisposed)
            {
                try { floatBar.ApplyTheme(); } catch { }
            }
            if (closeGuide && guideForm != null && !guideForm.IsDisposed)
            {
                try { guideForm.Close(); } catch { }
            }
        }

        private int GetPollSeconds()
        {
            int seconds = state.PollSeconds;
            if (seconds < 1) seconds = 60;
            if (seconds > 86400) seconds = 86400;
            return seconds;
        }

        private int GetBackgroundPollSeconds()
        {
            int seconds = state.BackgroundPollSeconds;
            if (seconds < 1 || seconds > 86400) seconds = 600;
            return seconds;
        }

        private static string FormatPollShort(int seconds)
        {
            if (seconds >= 60 && seconds % 60 == 0) return (seconds / 60) + "m";
            return seconds + "s";
        }

        private void ApplyPollInterval()
        {
            if (disposed) return;
            // 实际轮询节奏由独立采集进程负责；这里只把当前前台/后台间隔与面板可见状态同步过去。
            CollectorBridge.WriteRequest(panel.Visible, GetPollSeconds(), GetBackgroundPollSeconds(), false);
        }

        private void OnPanelVisibilityChanged()
        {
            ApplyPollInterval();
            if (panel.Visible)
            {
                int active = GetPollSeconds();
                if (lastUpdate == DateTime.MinValue || (DateTime.Now - lastUpdate).TotalSeconds >= active)
                {
                    StartRefresh();
                }
            }
        }

        private void SetDevicePinned(string id, bool pinned)
        {
            if (string.IsNullOrEmpty(id) || state == null || state.Devices == null) return;
            DeviceRecord target = null;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    target = d;
                    break;
                }
            }
            if (target == null) return;
            target.Pinned = pinned;
            if (pinned)
            {
                int minOrder = 0;
                bool hasPinned = false;
                foreach (DeviceRecord d in state.Devices)
                {
                    if (d == null || ReferenceEquals(d, target) || !d.Pinned) continue;
                    if (!hasPinned || d.SortOrder < minOrder)
                    {
                        minOrder = d.SortOrder;
                        hasPinned = true;
                    }
                }
                target.SortOrder = hasPinned ? minOrder - 10 : 0;
            }
            else
            {
                target.SortOrder = 0;
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
        }

        private void ReorderDevices(List<string> orderedIds)
        {
            if (orderedIds == null || orderedIds.Count < 2 || state == null || state.Devices == null) return;
            List<DeviceRecord> all = new List<DeviceRecord>();
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null) all.Add(d);
            }
            all.Sort(UiTheme.CompareDeviceOrder);
            for (int i = 0; i < all.Count; i++) all[i].SortOrder = (i + 1) * 10;

            List<DeviceRecord> targets = new List<DeviceRecord>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string id in orderedIds)
            {
                if (string.IsNullOrEmpty(id) || !seen.Add(id)) continue;
                foreach (DeviceRecord d in all)
                {
                    if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                    {
                        targets.Add(d);
                        break;
                    }
                }
            }
            if (targets.Count < 2) return;

            // 兜底约束：无论请求顺序如何，置顶设备必须全部排在非置顶设备之前
            List<DeviceRecord> ordered = new List<DeviceRecord>();
            foreach (DeviceRecord d in targets)
            {
                if (d.Pinned) ordered.Add(d);
            }
            foreach (DeviceRecord d in targets)
            {
                if (!d.Pinned) ordered.Add(d);
            }
            List<int> slots = new List<int>();
            foreach (DeviceRecord d in ordered) slots.Add(d.SortOrder);
            slots.Sort();
            for (int i = 0; i < ordered.Count; i++) ordered[i].SortOrder = slots[i];

            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
        }

        private void ShowHistoryDialog(string id)
        {
            if (state == null || state.Devices == null || string.IsNullOrEmpty(id)) return;
            DeviceRecord target = null;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    target = d;
                    break;
                }
            }
            if (target == null) return;
            using (HistoryDialog dialog = new HistoryDialog(target, HistoryStore.GetSamples(target.Id)))
            {
                SuspendPanelDismiss();
                try { dialog.ShowDialog(panel); }
                finally { ResumePanelDismiss(); }
            }
        }

        private void ShowBatteryHealthDialog()
        {
            using (BatteryHealthDialog dialog = new BatteryHealthDialog(laptop,
                delegate { CollectorBridge.WriteRequest(panel.Visible, GetPollSeconds(), GetBackgroundPollSeconds(), true, true); }))
            {
                SuspendPanelDismiss();
                try { dialog.ShowDialog(panel); }
                finally { ResumePanelDismiss(); }
            }
        }

        private void ShowAlertSettingsDialog()
        {
            using (AlertSettingsDialog dialog = new AlertSettingsDialog(
                state.FullAlertEnabled,
                state.ConnectAlertEnabled,
                state.DisconnectAlertEnabled,
                state.QuietHoursEnabled,
                state.QuietStartHour,
                state.QuietEndHour))
            {
                SuspendPanelDismiss();
                DialogResult settingsResult;
                try { settingsResult = dialog.ShowDialog(panel); }
                finally { ResumePanelDismiss(); }
                if (settingsResult == DialogResult.OK)
                {
                    state.FullAlertEnabled = dialog.FullEnabled;
                    state.ConnectAlertEnabled = dialog.ConnectEnabled;
                    state.DisconnectAlertEnabled = dialog.DisconnectEnabled;
                    state.QuietHoursEnabled = dialog.QuietEnabled;
                    state.QuietStartHour = dialog.QuietStart;
                    state.QuietEndHour = dialog.QuietEnd;
                    StateStore.Save(state);
                }
            }
        }

        private void ExportConfigBackup()
        {
            if (disposed) return;
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "导出配置备份";
                dialog.Filter = "外设电量配置备份 (*.json)|*.json|所有文件 (*.*)|*.*";
                dialog.DefaultExt = "json";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.RestoreDirectory = true;
                dialog.FileName = "DeviceBatteryTray-backup-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json";
                try { dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
                DialogResult result;
                SuspendPanelDismiss();
                try { result = panel.Visible ? dialog.ShowDialog(panel) : dialog.ShowDialog(); }
                finally { ResumePanelDismiss(); }
                if (result != DialogResult.OK) return;
                string error;
                if (!StateStore.WriteBackupFile(dialog.FileName, state, out error))
                {
                    ShowNoticeToast("导出失败", "无法写入备份文件：" + error, false);
                    return;
                }
                StateStore.Log("config backup exported: " + dialog.FileName);
                ShowNoticeToast("配置已导出", "已保存为 " + Path.GetFileName(dialog.FileName), true);
            }
        }

        private void ImportConfigBackup()
        {
            if (disposed) return;
            string path;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "导入配置备份";
                dialog.Filter = "外设电量配置备份 (*.json)|*.json|所有文件 (*.*)|*.*";
                dialog.CheckFileExists = true;
                dialog.Multiselect = false;
                dialog.RestoreDirectory = true;
                try { dialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
                DialogResult result;
                SuspendPanelDismiss();
                try { result = panel.Visible ? dialog.ShowDialog(panel) : dialog.ShowDialog(); }
                finally { ResumePanelDismiss(); }
                if (result != DialogResult.OK) return;
                path = dialog.FileName;
            }
            AppState imported;
            string error;
            if (!StateStore.TryReadBackup(path, out imported, out error))
            {
                ShowNoticeToast("无法导入配置", error, false);
                return;
            }
            using (BackupRestoreDialog confirm = new BackupRestoreDialog(imported, Path.GetFileName(path)))
            {
                DialogResult result;
                SuspendPanelDismiss();
                try { result = panel.Visible ? confirm.ShowDialog(panel) : confirm.ShowDialog(); }
                finally { ResumePanelDismiss(); }
                if (result != DialogResult.OK) return;
            }
            ApplyImportedConfig(imported);
        }

        private void ApplyImportedConfig(AppState imported)
        {
            if (imported == null) return;
            // 恢复设置时保留同名设备当前的电量读数，避免面板在重新扫描完成前短暂闪空
            if (state != null && state.Devices != null && imported.Devices != null)
            {
                Dictionary<string, DeviceRecord> currentById = new Dictionary<string, DeviceRecord>(StringComparer.OrdinalIgnoreCase);
                foreach (DeviceRecord current in state.Devices)
                {
                    if (current != null && !string.IsNullOrEmpty(current.Id)) currentById[current.Id] = current;
                }
                foreach (DeviceRecord restored in imported.Devices)
                {
                    if (restored == null || string.IsNullOrEmpty(restored.Id)) continue;
                    DeviceRecord current;
                    if (!currentById.TryGetValue(restored.Id, out current) || current == null) continue;
                    restored.Online = current.Online;
                    restored.Level = current.Level;
                    restored.Estimate = current.Estimate;
                    restored.Charging = current.Charging;
                    restored.FullOnCharger = current.FullOnCharger;
                    restored.Detail = current.Detail;
                    restored.LastSeen = current.LastSeen;
                    restored.LastConnected = current.LastConnected;
                }
            }
            string autoBackup = Path.Combine(StateStore.Folder,
                "backup-before-import-" + DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".json");
            string error;
            if (!StateStore.WriteBackupFile(autoBackup, state, out error))
            {
                ShowNoticeToast("恢复失败", "无法先备份当前配置：" + error, false);
                return;
            }
            state = imported;
            StateStore.Save(state, true);
            AlertSettings.GlobalThreshold = state.LowBatteryThreshold;
            UiTheme.ShowChinese = !string.Equals(state.NameLanguage, "en", StringComparison.OrdinalIgnoreCase);
            ApplyThemeFromState(false);
            panel.SetNameLanguageDisplay(state.NameLanguage);
            panel.SetPollSecondsDisplay(GetPollSeconds(), GetBackgroundPollSeconds());
            panel.SetLowThresholdDisplay(state.LowBatteryThreshold);

            alertsInitialized = false;
            alertTimer.Stop();
            alertQueue.Clear();
            alertLastEnqueueUtc.Clear();
            lowNotified.Clear();
            fullNotified.Clear();
            alertLastOnline.Clear();
            lastUpdate = DateTime.MinValue;

            SetFloatBarVisible(state.FloatBarVisible, false);
            ApplyPollInterval();
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateTrayMenuState();
            UpdateTrayText();
            UpdateTrayIcon();
            StartRefresh();
            EnsureChineseNames(false);
            StateStore.Log("config backup imported: " + state.Devices.Count + " devices");
            ShowNoticeToast("配置已恢复", "已恢复 " + state.Devices.Count + " 台设备及全部设置，正在重新扫描设备。", true);
        }

        private void SetFloatBarVisible(bool visible, bool save)
        {
            state.FloatBarVisible = visible;
            if (save) StateStore.Save(state);
            if (visible)
            {
                if (floatBar == null || floatBar.IsDisposed)
                {
                    floatBar = new FloatingBatteryForm(state.FloatBarTopMost, state.FloatBarOpacity, state.FloatBarMini);
                    floatBar.OpenRequested += delegate { TogglePanel(); };
                    floatBar.CloseRequested += delegate { SetFloatBarVisible(false, true); };
                    floatBar.TopMostChanged += delegate(bool topMost)
                    {
                        state.FloatBarTopMost = topMost;
                        StateStore.Save(state);
                    };
                    floatBar.OpacityChanged += delegate(double opacity)
                    {
                        state.FloatBarOpacity = opacity;
                        StateStore.Save(state);
                    };
                    floatBar.MiniChanged += delegate(bool mini)
                    {
                        state.FloatBarMini = mini;
                        StateStore.Save(state);
                        UpdateFloatBar();
                    };
                    floatBar.DeviceSelectionChanged += delegate(List<string> ids)
                    {
                        state.FloatBarDeviceIds = ids != null ? new List<string>(ids) : new List<string>();
                        StateStore.Save(state);
                        UpdateFloatBar();
                    };
                    floatBar.Moved += delegate(int x, int y)
                    {
                        state.FloatBarLeft = x;
                        state.FloatBarTop = y;
                        StateStore.Save(state);
                    };
                    FloatingBatteryForm formRef = floatBar;
                    floatBar.FormClosed += delegate
                    {
                        if (ReferenceEquals(floatBar, formRef)) floatBar = null;
                    };
                }
                floatBar.SetData(laptop, state.Devices, state.FloatBarDeviceIds, state.FloatBarMini);
                floatBar.TopMost = state.FloatBarTopMost;
                floatBar.Opacity = state.FloatBarOpacity;
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                int px = state.FloatBarLeft;
                int py = state.FloatBarTop;
                if (px == -1 || py == -1 || px < -20000 || py < -20000 || px > wa.Right - 60 || py > wa.Bottom - 40)
                {
                    px = wa.Right - floatBar.Width - UiTheme.S(22);
                    py = wa.Top + UiTheme.S(170);
                }
                floatBar.Location = new Point(px, py);
                floatBar.Show();
                floatBar.ApplyTheme();
            }
            else if (floatBar != null && !floatBar.IsDisposed)
            {
                try { floatBar.Close(); } catch { }
                floatBar = null;
            }
            ApplyPollInterval();
        }

        private void UpdateFloatBar()
        {
            if (floatBar != null && !floatBar.IsDisposed)
            {
                try { floatBar.SetData(laptop, state.Devices, state.FloatBarDeviceIds, state.FloatBarMini); } catch { }
            }
        }

        private bool IsQuietHoursNow()
        {
            if (state == null || !state.QuietHoursEnabled) return false;
            return AlertRules.IsInQuietHours(DateTime.Now, state.QuietStartHour, state.QuietEndHour);
        }

        private void EnqueueAlert(string title, string body, string deviceId, string kind)
        {
            DateTime now = DateTime.UtcNow;
            string key = (deviceId ?? "") + "|" + (kind ?? "");
            DateTime last;
            if (alertLastEnqueueUtc.TryGetValue(key, out last) &&
                (now - last).TotalSeconds < AlertRules.DuplicateCooldownSeconds)
                return;
            alertLastEnqueueUtc[key] = now;
            AlertItem item = new AlertItem();
            item.Title = title;
            item.Body = body;
            item.DeviceId = deviceId ?? "";
            item.Kind = kind ?? "";
            item.CreatedUtc = now;
            alertQueue.Enqueue(item);
            while (alertQueue.Count > AlertRules.MaxQueueCount) alertQueue.Dequeue();
        }

        private void ShowGlobalThresholdDialog()
        {
            if (globalThresholdDialogOpen) return;
            globalThresholdDialogOpen = true;
            if (panel.IsHandleCreated)
            {
                panel.BeginInvoke(new Action(delegate { RunGlobalThresholdDialog(); }));
            }
            else
            {
                RunGlobalThresholdDialog();
            }
        }

        private void RunGlobalThresholdDialog()
        {
            try
            {
                using (ThresholdDialog dialog = new ThresholdDialog(
                    "低电量提醒阈值",
                    "全局默认阈值（1–100%），单个外设可在右键菜单单独设置",
                    state.LowBatteryThreshold, false, state.LowBatteryThreshold))
                {
                    DialogResult result;
                    SuspendPanelDismiss();
                    try { result = dialog.ShowLight(panel.Visible ? panel : null); }
                    finally { ResumePanelDismiss(); }
                    if (result == DialogResult.OK)
                    {
                        SetGlobalThreshold(dialog.Threshold.HasValue ? dialog.Threshold.Value : AlertSettings.Default);
                    }
                }
            }
            finally
            {
                globalThresholdDialogOpen = false;
            }
        }

        private void SetGlobalThreshold(int value)
        {
            value = AlertSettings.Clamp(value);
            state.LowBatteryThreshold = value;
            AlertSettings.GlobalThreshold = value;
            StateStore.Save(state);
            panel.SetLowThresholdDisplay(value);
            CheckLowBatteryAlerts();
        }

        private void SetDeviceThreshold(string id, int? threshold)
        {
            if (string.IsNullOrEmpty(id)) return;
            if (threshold.HasValue) threshold = AlertSettings.Clamp(threshold.Value);
            foreach (DeviceRecord d in state.Devices)
            {
                if (d == null) continue;
                if (string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    d.LowBatteryThreshold = threshold;
                    break;
                }
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            CheckLowBatteryAlerts();
        }

        private void ShowIntervalDialog(bool focusBackground)
        {
            if (intervalDialogOpen) return;
            intervalDialogOpen = true;
            if (panel.IsHandleCreated)
            {
                panel.BeginInvoke(new Action(delegate { RunIntervalDialog(focusBackground); }));
            }
            else
            {
                RunIntervalDialog(focusBackground);
            }
        }

        private void RunIntervalDialog(bool focusBackground)
        {
            try
            {
                using (PollIntervalDialog dialog = new PollIntervalDialog(GetPollSeconds(), GetBackgroundPollSeconds(), focusBackground))
                {
                    DialogResult result;
                    SuspendPanelDismiss();
                    try { result = dialog.ShowLight(panel.Visible ? panel : null); }
                    finally { ResumePanelDismiss(); }
                    if (result == DialogResult.OK)
                    {
                        SetPollSeconds(dialog.Seconds, dialog.BackgroundSeconds);
                    }
                }
            }
            finally
            {
                intervalDialogOpen = false;
            }
        }

        private void SetNameLanguage(string lang)
        {
            string normalized = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "zh";
            if (string.Equals(state.NameLanguage ?? "", normalized, StringComparison.OrdinalIgnoreCase))
            {
                panel.SetNameLanguageDisplay(normalized);
                return;
            }
            state.NameLanguage = normalized;
            UiTheme.ShowChinese = normalized == "zh";
            StateStore.Save(state);
            panel.SetNameLanguageDisplay(normalized);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            if (UiTheme.ShowChinese) EnsureChineseNames(false);
        }

        private void EnsureChineseNames(bool force)
        {
            if (state == null || state.Devices == null) return;
            List<Tuple<string, string, string>> todo = new List<Tuple<string, string, string>>();
            lock (namesFetching)
            {
                foreach (DeviceRecord d in state.Devices)
                {
                    if (d == null || string.IsNullOrEmpty(d.Id) || string.IsNullOrEmpty(d.Name)) continue;
                    if (!force && !string.IsNullOrEmpty(d.ChineseName)) continue;
                    if (namesFetching.Contains(d.Id)) continue;
                    namesFetching.Add(d.Id);
                    todo.Add(Tuple.Create(d.Id, d.Name, d.Kind ?? ""));
                }
            }
            if (todo.Count == 0) return;
            try { if (!panel.IsHandleCreated) { IntPtr ensureHandle = panel.Handle; } } catch { }
            Task.Run(delegate
            {
                foreach (Tuple<string, string, string> item in todo)
                {
                    string zh = "";
                    try { zh = NameResolver.ResolveOnline(item.Item2, item.Item3); }
                    catch (Exception ex) { StateStore.LogDebug("resolve name: " + ex.Message); }
                    string id = item.Item1;
                    string resolved = zh ?? "";
                    try
                    {
                        if (!disposed && panel.IsHandleCreated)
                        {
                            panel.BeginInvoke(new Action(delegate { ApplyChineseName(id, resolved); }));
                        }
                        else
                        {
                            lock (namesFetching) namesFetching.Remove(id);
                        }
                    }
                    catch
                    {
                        lock (namesFetching) namesFetching.Remove(id);
                    }
                }
            });
        }

        private void ApplyChineseName(string id, string chineseName)
        {
            lock (namesFetching) namesFetching.Remove(id);
            if (string.IsNullOrEmpty(id)) return;
            string zh = (chineseName ?? "").Trim();
            if (zh.Length == 0) return;
            bool changed = false;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d == null || !string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase)) continue;
                if (!string.Equals(d.ChineseName ?? "", zh, StringComparison.Ordinal))
                {
                    d.ChineseName = zh;
                    changed = true;
                }
                break;
            }
            if (changed)
            {
                StateStore.Save(state);
                panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
                UpdateFloatBar();
            }
        }

        private void ToggleTheme()
        {
            string current = NormalizeThemeMode(state.Theme);
            string next = current == "dark" ? "light" : (current == "light" ? "system" : "dark");
            SetThemeMode(next);
        }

        private void SetPollSeconds(int seconds, int backgroundSeconds)
        {
            if (seconds < 1) seconds = 1;
            if (seconds > 86400) seconds = 86400;
            if (backgroundSeconds < 1) backgroundSeconds = 1;
            if (backgroundSeconds > 86400) backgroundSeconds = 86400;
            bool activeChanged = state.PollSeconds != seconds;
            state.PollSeconds = seconds;
            state.BackgroundPollSeconds = backgroundSeconds;
            StateStore.Save(state);
            panel.SetPollSecondsDisplay(seconds, backgroundSeconds);
            ApplyPollInterval();
            if (panel.Visible && activeChanged) StartRefresh();
        }

        private void StartRefresh()
        {
            if (disposed) return;
            // 只向独立采集进程发送“尽快刷新”请求；UI 进程本身不直接碰任何设备句柄。
            CollectorBridge.WriteRequest(panel.Visible, GetPollSeconds(), GetBackgroundPollSeconds(), true);
        }

        private void PollCollectorSnapshot()
        {
            if (disposed) return;
            DateTime writeUtc;
            try
            {
                if (!File.Exists(CollectorBridge.SnapshotPath)) return;
                writeUtc = File.GetLastWriteTimeUtc(CollectorBridge.SnapshotPath);
            }
            catch
            {
                return;
            }
            if (writeUtc == DateTime.MinValue || writeUtc == lastSnapshotWriteUtc) return;
            CollectorSnapshot snapshot = CollectorBridge.TryReadSnapshot();
            if (snapshot == null) return;
            if (snapshot.TimestampUtcTicks <= lastSnapshotTimestampTicks) return;
            lastSnapshotWriteUtc = writeUtc;
            lastSnapshotTimestampTicks = snapshot.TimestampUtcTicks;
            try
            {
                PollResult result = CollectorBridge.ToPollResult(snapshot);
                LaptopInfo info = CollectorBridge.ToLaptopInfo(snapshot);
                DateTime pollTime;
                try { pollTime = new DateTime(snapshot.TimestampUtcTicks, DateTimeKind.Utc).ToLocalTime(); }
                catch { pollTime = DateTime.Now; }
                OnPollDone(result, info, info.Model, pollTime);
            }
            catch (Exception ex)
            {
                StateStore.Log("snapshot apply failed: " + ex);
            }
        }

        private void OnPollDone(PollResult result, LaptopInfo power, string model, DateTime pollTime)
        {
            try
            {
                if (result == null) result = new PollResult();
                if (!string.IsNullOrEmpty(result.Error))
                {
                    lastError = result.Error;
                }
                else
                {
                    lastError = "";
                    ApplyReadings(result.Readings);
                    CheckLowBatteryAlerts();
                }
                adminNeeded = result.AdminNeeded;
                laptop = power ?? new LaptopInfo();
                if (!string.IsNullOrEmpty(model)) laptopModel = model;
                laptop.Model = laptopModel;
                lastUpdate = pollTime;
                panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
                UpdateFloatBar();
                UpdateTrayText();
                UpdateTrayIcon();
                TryPromoteTrayIcon();
                EnsureChineseNames(false);
            }
            catch (Exception ex)
            {
                // 展示层异常记录后继续下一轮刷新，避免把整个进程带崩或陷入重启循环。
                StateStore.Log("poll apply failed: " + ex);
            }
        }

        private void ApplyReadings(List<DeviceReading> readings)
        {
            Dictionary<string, DeviceRecord> map = new Dictionary<string, DeviceRecord>(StringComparer.OrdinalIgnoreCase);
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && !string.IsNullOrEmpty(d.Id)) map[d.Id] = d;
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            DateTime now = DateTime.Now;
            string stamp = now.ToString("yyyy-MM-ddTHH:mm:ss");
            if (readings != null)
            {
                foreach (DeviceReading r in readings)
                {
                    if (r == null || string.IsNullOrEmpty(r.Id)) continue;
                    DeviceRecord d;
                    if (!map.TryGetValue(r.Id, out d))
                    {
                        d = new DeviceRecord();
                        d.Id = r.Id;
                        d.Name = r.Name;
                        d.Kind = r.Kind;
                        d.Via = r.Via;
                        d.Hidden = false;
                        map[r.Id] = d;
                        state.Devices.Add(d);
                    }
                    string newName = r.Name ?? "";
                    bool wasOnline = d.Online;
                    int? oldLevel = d.Level;
                    bool oldCharging = d.Charging;
                    if (!string.Equals(d.Name ?? "", newName, StringComparison.Ordinal)) d.ChineseName = "";
                    d.Name = newName;
                    d.Kind = string.IsNullOrEmpty(r.Kind) ? "Other" : r.Kind;
                    d.Via = r.Via ?? "";
                    d.Online = r.Online;
                    d.Level = r.Level;
                    d.Estimate = r.Estimate;
                    d.Charging = r.Charging;
                    d.FullOnCharger = r.FullOnCharger;
                    d.Detail = r.Detail ?? "";
                    if (r.Online && (!wasOnline || oldLevel != r.Level || oldCharging != r.Charging)) d.LastSeen = stamp;
                    if (r.Online && !wasOnline) d.LastConnected = stamp;
                    seen.Add(r.Id);
                }
            }
            foreach (DeviceRecord d in state.Devices)
            {
                if (d == null) continue;
                if (!seen.Contains(d.Id)) d.Online = false;
            }
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null) HistoryStore.Record(d, now);
            }
            HistoryStore.Save();
            StateStore.Save(state);
        }

        private void HideDevice(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    d.Hidden = true;
                    break;
                }
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
        }

        private void RestoreDevice(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    d.Hidden = false;
                    break;
                }
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
        }

        private void RenameDevice(string id, string newName)
        {
            if (string.IsNullOrEmpty(id)) return;
            string trimmed = (newName ?? "").Trim();
            if (trimmed.Length > 24) trimmed = trimmed.Substring(0, 24);
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    if (trimmed.Length == 0 ||
                        string.Equals(trimmed, d.Name ?? "", StringComparison.Ordinal) ||
                        string.Equals(trimmed, d.ChineseName ?? "", StringComparison.Ordinal)) d.CustomName = "";
                    else d.CustomName = trimmed;
                    break;
                }
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
        }

        private void RestoreHidden()
        {
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null) d.Hidden = false;
            }
            StateStore.Save(state);
            panel.SetData(laptop, state.Devices, lastError, adminNeeded, lastUpdate, HiddenCount());
            UpdateFloatBar();
            StartRefresh();
        }

        private void CheckLowBatteryAlerts()
        {
            if (state == null || state.Devices == null) return;
            bool quiet = IsQuietHoursNow();
            bool firstRun = !alertsInitialized;
            bool panelVisible = panel != null && panel.Visible;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d == null || string.IsNullOrEmpty(d.Id)) continue;
                string name = UiTheme.DisplayName(d);
                bool low = false;
                if (!d.Hidden && d.Online && d.Level.HasValue && !d.Charging && !d.FullOnCharger)
                {
                    int threshold = d.LowBatteryThreshold.HasValue ? d.LowBatteryThreshold.Value : AlertSettings.GlobalThreshold;
                    low = d.Level.Value < threshold;
                }
                if (!low)
                {
                    lowNotified.Remove(d.Id);
                }
                else if (!lowNotified.Contains(d.Id))
                {
                    if (!quiet)
                    {
                        lowNotified.Add(d.Id);
                        string level = (d.Estimate ? "约 " : "") + d.Level.Value + "%";
                        EnqueueAlert("外设电量不足", name + " 电量仅剩 " + level + "，该充电了。", d.Id, "Low");
                    }
                }

                bool wasOnline;
                bool hadPrevious = alertLastOnline.TryGetValue(d.Id, out wasOnline);
                alertLastOnline[d.Id] = d.Online;
                if (!firstRun && !panelVisible && !d.Hidden && d.Online && (!hadPrevious || !wasOnline) && state.ConnectAlertEnabled && !quiet)
                {
                    string body = name + " 已连接";
                    if (d.Level.HasValue) body += "，当前电量 " + (d.Estimate ? "约 " : "") + d.Level.Value + "%";
                    EnqueueAlert("新外设已接入", body + "。", d.Id, "Connect");
                }
                if (!firstRun && !panelVisible && hadPrevious && wasOnline && !d.Online && !d.Hidden && state.DisconnectAlertEnabled && !quiet)
                {
                    EnqueueAlert("外设已断开", name + " 已断开连接。", d.Id, "Disconnect");
                }

                bool full = d.Online && !d.Hidden && (d.FullOnCharger || (d.Charging && d.Level.HasValue && d.Level.Value >= 100));
                if (full)
                {
                    if (!fullNotified.Contains(d.Id))
                    {
                        if (firstRun || !state.FullAlertEnabled)
                        {
                            fullNotified.Add(d.Id);
                        }
                        else if (!quiet)
                        {
                            fullNotified.Add(d.Id);
                            EnqueueAlert("外设已充满", name + " 已充满电。", d.Id, "Full");
                        }
                        // 勿扰期间不标记 fullNotified，留在待补发状态，勿扰结束后仍满电时再提醒
                    }
                }
                else if (!d.Online || !d.Level.HasValue || d.Level.Value < 95)
                {
                    fullNotified.Remove(d.Id);
                }
            }
            alertsInitialized = true;
            if (alertQueue.Count > 0 && !alertTimer.Enabled) ShowNextLowBatteryAlert();
        }

        private void ShowNextLowBatteryAlert()
        {
            alertTimer.Stop();
            if (disposed || alertQueue == null || alertQueue.Count == 0) return;
            AlertItem alert = null;
            DateTime now = DateTime.UtcNow;
            while (alertQueue.Count > 0)
            {
                AlertItem candidate = alertQueue.Dequeue();
                if (candidate == null) continue;
                if ((now - candidate.CreatedUtc).TotalSeconds > AlertRules.QueueExpirySeconds) continue;
                if (panel != null && panel.Visible && AlertRules.IsConnectionAlert(candidate.Kind)) continue;
                alert = candidate;
                break;
            }
            if (alert == null) return;
            CloseActiveToast();
            LowBatteryToast toast = new LowBatteryToast(alert.Title, alert.Body);
            activeToast = toast;
            activeToastKind = alert.Kind;
            try
            {
                Point loc = AlertRules.ComputeToastLocation(
                    Screen.PrimaryScreen.WorkingArea, toast.Width, toast.Height,
                    panel != null && panel.Visible ? (Rectangle?)panel.Bounds : null,
                    UiTheme.S(14), UiTheme.S(10));
                toast.Location = loc;
                if (panel != null && panel.Visible) toast.Owner = panel;
            }
            catch { }
            toast.OpenRequested += delegate
            {
                try { toast.Close(); } catch { }
                ShowPanel();
            };
            toast.FormClosed += delegate
            {
                if (ReferenceEquals(activeToast, toast))
                {
                    activeToast = null;
                    activeToastKind = null;
                }
            };
            toast.Show();
            toast.StartAutoClose();
            if (alertQueue.Count > 0) alertTimer.Start();
        }

        private void CloseActiveToast()
        {
            if (activeToast == null) return;
            try { activeToast.Close(); } catch { }
            activeToast = null;
            activeToastKind = null;
        }

        private void ShowNoticeToast(string title, string message, bool success)
        {
            if (disposed) return;
            CloseActiveToast();
            LowBatteryToast toast = new LowBatteryToast(title, message,
                success ? UiTheme.Good : UiTheme.Bad,
                success ? "\uE73E" : "\uE783", 4600);
            activeToast = toast;
            activeToastKind = "Notice";
            try
            {
                Point loc = AlertRules.ComputeToastLocation(
                    Screen.PrimaryScreen.WorkingArea, toast.Width, toast.Height,
                    panel != null && panel.Visible ? (Rectangle?)panel.Bounds : null,
                    UiTheme.S(14), UiTheme.S(10));
                toast.Location = loc;
                if (panel != null && panel.Visible) toast.Owner = panel;
            }
            catch { }
            toast.FormClosed += delegate
            {
                if (ReferenceEquals(activeToast, toast))
                {
                    activeToast = null;
                    activeToastKind = null;
                }
            };
            toast.Show();
            toast.StartAutoClose();
        }

        private int HiddenCount()
        {
            int count = 0;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && d.Hidden) count++;
            }
            return count;
        }

        private void UpdateTrayText()
        {
            string text = "外设电量";
            if (laptop != null && laptop.Present && laptop.Percent >= 0)
            {
                text = "笔记本 " + laptop.Percent + "%";
                if (laptop.Charging) text += " 充电中";
            }
            int online = 0;
            int? lowest = null;
            foreach (DeviceRecord d in state.Devices)
            {
                if (d != null && !d.Hidden && d.Online)
                {
                    online++;
                    if (d.Level.HasValue && (!lowest.HasValue || d.Level.Value < lowest.Value)) lowest = d.Level.Value;
                }
            }
            if (online > 0) text += " · 外设 " + online + " 已连接";
            if (lowest.HasValue) text += " · 最低 " + lowest.Value + "%";
            if (text.Length > 63) text = text.Substring(0, 63);
            tray.Text = text;
        }

        private static GraphicsPath RoundRectPath(Rectangle bounds, int radius)
        {
            int d = Math.Max(1, radius * 2);
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Icon CreateTrayBatteryIcon(int? percent, bool charging)
        {
            Bitmap bmp = new Bitmap(32, 32, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                Color outline = Color.FromArgb(255, 12, 20, 35);
                Color shell = Color.FromArgb(255, 248, 250, 252);
                Rectangle body = new Rectangle(2, 7, 23, 18);
                Rectangle terminal = new Rectangle(25, 12, 5, 8);
                using (GraphicsPath bp = RoundRectPath(body, 4))
                {
                    using (SolidBrush sb = new SolidBrush(shell)) g.FillPath(sb, bp);
                    using (Pen op = new Pen(outline, 2.4f)) g.DrawPath(op, bp);
                }
                using (GraphicsPath tp = RoundRectPath(terminal, 2))
                {
                    using (SolidBrush sb = new SolidBrush(shell)) g.FillPath(sb, tp);
                    using (Pen op = new Pen(outline, 2.2f)) g.DrawPath(op, tp);
                }
                Rectangle inner = new Rectangle(6, 11, 16, 10);
                if (percent.HasValue)
                {
                    int level = percent.Value;
                    if (level < 0) level = 0;
                    if (level > 100) level = 100;
                    Color fill;
                    if (charging) fill = Color.FromArgb(255, 37, 99, 235);
                    else if (level <= 20) fill = Color.FromArgb(255, 239, 68, 68);
                    else if (level <= 50) fill = Color.FromArgb(255, 245, 158, 11);
                    else fill = Color.FromArgb(255, 34, 197, 94);
                    int fillW = level <= 0 ? 0 : Math.Max(2, (int)Math.Round(inner.Width * level / 100.0));
                    if (fillW > 0)
                    {
                        Rectangle fillRect = new Rectangle(inner.X, inner.Y, fillW, inner.Height);
                        using (SolidBrush fb = new SolidBrush(fill)) g.FillRectangle(fb, fillRect);
                    }
                }
                else
                {
                    using (SolidBrush fb = new SolidBrush(Color.FromArgb(255, 100, 116, 139)))
                    {
                        g.FillRectangle(fb, inner.X + 2, inner.Y + 3, 3, 4);
                        g.FillRectangle(fb, inner.X + 7, inner.Y + 3, 3, 4);
                        g.FillRectangle(fb, inner.X + 12, inner.Y + 3, 3, 4);
                    }
                }
                if (charging)
                {
                    PointF[] bolt = new PointF[]
                    {
                        new PointF(17.5f, 2.5f), new PointF(9.5f, 15.5f), new PointF(14.5f, 15.5f),
                        new PointF(11.5f, 29.5f), new PointF(22.5f, 13.0f), new PointF(17.0f, 13.0f), new PointF(21.5f, 2.5f)
                    };
                    using (SolidBrush bb = new SolidBrush(Color.FromArgb(255, 253, 224, 71))) g.FillPolygon(bb, bolt);
                    using (Pen bp = new Pen(outline, 1.4f)) g.DrawPolygon(bp, bolt);
                }
            }
            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using (Icon temp = Icon.FromHandle(hIcon))
                {
                    return (Icon)temp.Clone();
                }
            }
            finally
            {
                try { DestroyIcon(hIcon); } catch { }
                bmp.Dispose();
            }
        }

        private void UpdateTrayIcon()
        {
            if (tray == null) return;
            int? lowest = null;
            bool lowCharging = false;
            if (laptop != null && laptop.Present && laptop.Percent >= 0)
            {
                lowest = laptop.Percent;
                lowCharging = laptop.Charging;
            }
            if (state != null && state.Devices != null)
            {
                foreach (DeviceRecord d in state.Devices)
                {
                    if (d == null || d.Hidden || !d.Online || !d.Level.HasValue) continue;
                    if (!lowest.HasValue || d.Level.Value < lowest.Value)
                    {
                        lowest = d.Level.Value;
                        lowCharging = d.Charging || d.FullOnCharger;
                    }
                }
            }
            string key = lowest.HasValue ? (lowest.Value + (lowCharging ? ":c" : ":d")) : "none";
            if (string.Equals(key, trayIconKey, StringComparison.Ordinal) && trayDynamicIcon != null) return;
            Icon newIcon = null;
            try { newIcon = CreateTrayBatteryIcon(lowest, lowCharging); }
            catch (Exception ex) { StateStore.Log("tray icon: " + ex.Message); }
            if (newIcon == null) return;
            Icon old = trayDynamicIcon;
            trayDynamicIcon = newIcon;
            trayIconKey = key;
            tray.Icon = newIcon;
            if (old != null) { try { old.Dispose(); } catch { } }
        }

        private const string RunKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string StartupApprovedKey = "Software\\Microsoft\\Windows\\CurrentVersion\\Explorer\\StartupApproved\\Run";
        private const string RunValue = "DeviceBatteryTray";

        private bool TryPromoteTrayIcon()
        {
            try
            {
                using (RegistryKey root = Registry.CurrentUser.OpenSubKey("Control Panel\\NotifyIconSettings", true))
                {
                    if (root == null) return false;
                    foreach (string name in root.GetSubKeyNames())
                    {
                        using (RegistryKey sub = root.OpenSubKey(name, true))
                        {
                            if (sub == null) continue;
                            object path = sub.GetValue("ExecutablePath");
                            if (path == null) continue;
                            if (!string.Equals(Convert.ToString(path), Application.ExecutablePath, StringComparison.OrdinalIgnoreCase)) continue;
                            object promoted = sub.GetValue("IsPromoted");
                            if (promoted == null || Convert.ToInt32(promoted) != 1)
                            {
                                sub.SetValue("IsPromoted", 1, RegistryValueKind.DWord);
                            }
                            return true;
                        }
                    }
                }
            }
            catch { }
            return false;
        }

        private bool RunEntryPointsToCurrentExe()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKey, false))
                {
                    if (key == null) return false;
                    object value = key.GetValue(RunValue);
                    if (value == null) return false;
                    return value.ToString().IndexOf(Application.ExecutablePath, StringComparison.OrdinalIgnoreCase) >= 0;
                }
            }
            catch { return false; }
        }

        private bool IsAutoStartDisabledBySystem()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(StartupApprovedKey, false))
                {
                    if (key == null) return false;
                    byte[] data = key.GetValue(RunValue) as byte[];
                    if (data == null || data.Length == 0) return false;
                    byte state = data[0];
                    return state == 0x03 || state == 0x07;
                }
            }
            catch { return false; }
        }

        private bool IsAutoStart()
        {
            return RunEntryPointsToCurrentExe() && !IsAutoStartDisabledBySystem();
        }

        private void SetAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(RunKey))
                {
                    if (enable) key.SetValue(RunValue, "\"" + Application.ExecutablePath + "\" --background");
                    else key.DeleteValue(RunValue, false);
                }
                using (RegistryKey approved = Registry.CurrentUser.OpenSubKey(StartupApprovedKey, true))
                {
                    if (approved != null) approved.DeleteValue(RunValue, false);
                }
            }
            catch (Exception ex)
            {
                StateStore.Log("autostart: " + ex.Message);
            }
            autoStartItem.Checked = IsAutoStart();
        }

        private void ExitApp()
        {
            if (disposed) return;
            disposed = true;
            CollectorBridge.SignalExit();
            UnhookSystemEvents();
            try { timer.Stop(); timer.Dispose(); } catch { }
            try { alertTimer.Stop(); alertTimer.Dispose(); } catch { }
            try { if (floatBar != null && !floatBar.IsDisposed) floatBar.Close(); } catch { }
            try { if (activeToast != null) activeToast.Close(); } catch { }
            try { tray.Visible = false; tray.Dispose(); } catch { }
            try { trayMenu.Dispose(); } catch { }
            try { showEvent.Close(); } catch { }
            try { panel.Dispose(); } catch { }
            if (trayDynamicIcon != null)
            {
                try { trayDynamicIcon.Dispose(); } catch { }
            }
            if (appIcon != null)
            {
                try { appIcon.Dispose(); } catch { }
            }
            ExitThread();
        }

        private void UnhookSystemEvents()
        {
            if (!systemEventsHooked) return;
            systemEventsHooked = false;
            try { SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged; } catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                disposed = true;
                CollectorBridge.SignalExit();
                UnhookSystemEvents();
                try { timer.Stop(); timer.Dispose(); } catch { }
                try { alertTimer.Stop(); alertTimer.Dispose(); } catch { }
                try { if (floatBar != null && !floatBar.IsDisposed) floatBar.Close(); } catch { }
                try { if (activeToast != null) activeToast.Close(); } catch { }
                try { tray.Dispose(); } catch { }
                try { trayMenu.Dispose(); } catch { }
                try { showEvent.Close(); } catch { }
                try { panel.Dispose(); } catch { }
                try { if (trayDynamicIcon != null) trayDynamicIcon.Dispose(); } catch { }
                try { if (appIcon != null) appIcon.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }
    }
}
