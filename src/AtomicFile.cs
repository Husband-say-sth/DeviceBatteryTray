using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace PeripheralBattery
{
    internal static class AtomicFile
    {
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool MoveFileEx(string existingFileName, string newFileName, uint flags);

        private const uint MoveFileReplaceExisting = 0x1;
        private const uint MoveFileWriteThrough = 0x8;

        public static void WriteAllText(string path, string text)
        {
            if (string.IsNullOrEmpty(path)) throw new ArgumentNullException("path");
            string directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
            byte[] bytes = new UTF8Encoding(false).GetBytes(text ?? "");
            Exception lastError = null;
            for (int attempt = 0; attempt < 3; attempt++)
            {
                string temp = path + ".tmp-" + System.Diagnostics.Process.GetCurrentProcess().Id + "-" + Guid.NewGuid().ToString("N");
                try
                {
                    using (FileStream fs = new FileStream(temp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    {
                        fs.Write(bytes, 0, bytes.Length);
                        fs.Flush(true);
                    }
                    if (File.Exists(path))
                    {
                        string backup = path + ".bak";
                        try
                        {
                            File.Replace(temp, path, backup);
                        }
                        catch
                        {
                            if (!MoveFileEx(temp, path, MoveFileReplaceExisting | MoveFileWriteThrough))
                                throw new IOException("atomic replace failed: " + Marshal.GetLastWin32Error());
                        }
                    }
                    else
                    {
                        File.Move(temp, path);
                    }
                    try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                    return;
                }
                catch (Exception ex)
                {
                    lastError = ex;
                    try { if (File.Exists(temp)) File.Delete(temp); } catch { }
                    if (attempt < 2) Thread.Sleep(80);
                }
            }
            if (lastError != null) throw lastError;
        }
    }
}