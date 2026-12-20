using System;
using System.IO;
using System.Text;

namespace PeripheralBattery
{
    /// <summary>
    /// 统一崩溃诊断：所有角色（守护 / 采集 / UI）共享同一套带毫秒时间戳、角色和 PID 的日志格式，
    /// 并把每次致命异常单独落盘到 data\crashes，便于事后直接定位原因。
    /// </summary>
    internal static class CrashDiagnostics
    {
        private static readonly object WriteLock = new object();
        private static string currentRole = "app";

        public static void InstallProcessHandlers(string role)
        {
            currentRole = role ?? "app";
            StateStore.ProcessRole = currentRole;
            try { AppDomain.CurrentDomain.UnhandledException += OnUnhandledException; } catch { }
        }

        private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e != null ? e.ExceptionObject as Exception : null;
            string context = e != null && e.IsTerminating ? "unhandled (terminating)" : "unhandled";
            try
            {
                if (ex != null) Record(currentRole, context, ex);
                else RecordMessage(currentRole, context, e != null && e.ExceptionObject != null ? Convert.ToString(e.ExceptionObject) : "unknown");
            }
            catch { }
        }

        public static void Record(string role, string context, Exception ex)
        {
            if (ex == null)
            {
                RecordMessage(role, context, "unknown exception");
                return;
            }
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz"));
            sb.AppendLine("role: " + role);
            sb.AppendLine("pid: " + System.Diagnostics.Process.GetCurrentProcess().Id);
            sb.AppendLine("version: " + GetVersion());
            sb.AppendLine("os: " + Environment.OSVersion.VersionString + " / " + Environment.Is64BitProcess);
            sb.AppendLine("context: " + (context ?? ""));
            sb.AppendLine("exception:");
            sb.AppendLine(ex.ToString());
            string reportPath = WriteReport(role, sb.ToString());
            StateStore.Log("CRASH[" + role + "] " + (context ?? "") + ": " + ex + (reportPath.Length > 0 ? " (report: " + Path.GetFileName(reportPath) + ")" : ""));
        }

        public static void RecordMessage(string role, string context, string detail)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff zzz"));
            sb.AppendLine("role: " + role);
            sb.AppendLine("pid: " + System.Diagnostics.Process.GetCurrentProcess().Id);
            sb.AppendLine("version: " + GetVersion());
            sb.AppendLine("os: " + Environment.OSVersion.VersionString + " / " + Environment.Is64BitProcess);
            sb.AppendLine("context: " + (context ?? ""));
            sb.AppendLine("detail: " + (detail ?? ""));
            string reportPath = WriteReport(role, sb.ToString());
            StateStore.Log("CRASH[" + role + "] " + (context ?? "") + ": " + (detail ?? "") +
                (reportPath.Length > 0 ? " (report: " + Path.GetFileName(reportPath) + ")" : ""));
        }

        private static string GetVersion()
        {
            try { return typeof(CrashDiagnostics).Assembly.GetName().Version.ToString() + " / " + AppVersion.Number; }
            catch { try { return AppVersion.Number; } catch { return "unknown"; } }
        }

        private static string WriteReport(string role, string body)
        {
            try
            {
                lock (WriteLock)
                {
                    string folder = Path.Combine(StateStore.Folder, "crashes");
                    Directory.CreateDirectory(folder);
                    string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss-fff");
                    string safeRole = string.IsNullOrEmpty(role) ? "app" : role;
                    string path = Path.Combine(folder, "crash-" + stamp + "-" + safeRole + ".txt");
                    StringBuilder full = new StringBuilder();
                    full.AppendLine("DeviceBatteryTray crash report");
                    full.AppendLine(body ?? "");
                    full.AppendLine("---- recent app.log ----");
                    try
                    {
                        if (File.Exists(StateStore.LogPath))
                        {
                            string[] lines = File.ReadAllLines(StateStore.LogPath, Encoding.UTF8);
                            int start = Math.Max(0, lines.Length - 60);
                            for (int i = start; i < lines.Length; i++) full.AppendLine(lines[i]);
                        }
                    }
                    catch { }
                    string content = LimitSize(full.ToString(), 512 * 1024);
                    File.WriteAllText(path, content, new UTF8Encoding(false));
                    PruneOldReports(folder);
                    return path;
                }
            }
            catch
            {
                return "";
            }
        }

        private static string LimitSize(string text, int maxBytes)
        {
            if (string.IsNullOrEmpty(text)) return "";
            UTF8Encoding encoding = new UTF8Encoding(false);
            if (encoding.GetByteCount(text) <= maxBytes) return text;
            const string marker = "\r\n...[truncated]...\r\n";
            int headChars = Math.Min(text.Length, 8192);
            string head = text.Substring(0, headChars);
            int tailChars = Math.Min(text.Length, maxBytes / 2);
            string tail = text.Substring(text.Length - tailChars);
            string combined = head + marker + tail;
            while (encoding.GetByteCount(combined) > maxBytes && tail.Length > 0)
            {
                tailChars = Math.Max(0, tailChars / 2);
                tail = tailChars > 0 ? text.Substring(text.Length - tailChars) : "";
                combined = head + marker + tail;
            }
            return combined;
        }

        private static void PruneOldReports(string folder)
        {
            try
            {
                string[] files = Directory.GetFiles(folder, "crash-*.txt");
                if (files.Length <= 20) return;
                Array.Sort(files, StringComparer.Ordinal);
                for (int i = 0; i < files.Length - 20; i++)
                {
                    try { File.Delete(files[i]); } catch { }
                }
            }
            catch { }
        }
    }
}