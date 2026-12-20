using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace PeripheralBattery
{
    public class BatterySample
    {
        public string T { get; set; }
        public int L { get; set; }
        public bool C { get; set; }

        public BatterySample()
        {
            T = "";
            L = 0;
            C = false;
        }
    }

    public class DeviceHistory
    {
        public List<BatterySample> Samples { get; set; }

        public DeviceHistory()
        {
            Samples = new List<BatterySample>();
        }
    }

    internal static class HistoryStore
    {
        private const int MaxSamplesPerDevice = 3000;
        private const double StableChargingMinutes = 30.0;
        private const double StableNormalMinutes = 5.0;

        private static Dictionary<string, DeviceHistory> data = new Dictionary<string, DeviceHistory>(StringComparer.OrdinalIgnoreCase);
        private static bool loaded;
        private static bool dirty;
        private static readonly JavaScriptSerializer Serializer = CreateSerializer();

        private static string HistoryPath
        {
            get { return Path.Combine(StateStore.Folder, "history.json"); }
        }

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = 32 * 1024 * 1024;
            return s;
        }

        internal static void ResetForTests()
        {
            data = new Dictionary<string, DeviceHistory>(StringComparer.OrdinalIgnoreCase);
            loaded = false;
            dirty = false;
        }

        private static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                string path = HistoryPath;
                if (!File.Exists(path)) return;
                string original = File.ReadAllText(path, Encoding.UTF8);
                Dictionary<string, DeviceHistory> loadedData = Serializer.Deserialize<Dictionary<string, DeviceHistory>>(original);
                if (loadedData == null) return;
                DateTime now = DateTime.Now;
                bool changed = false;
                foreach (KeyValuePair<string, DeviceHistory> kv in loadedData)
                {
                    if (string.IsNullOrEmpty(kv.Key) || kv.Value == null) continue;
                    if (kv.Value.Samples == null) kv.Value.Samples = new List<BatterySample>();
                    if (MigrateDeviceHistory(kv.Value, now)) changed = true;
                    data[kv.Key] = kv.Value;
                }
                if (changed)
                {
                    string backup = Path.Combine(StateStore.Folder,
                        "history.json.pre-fix-" + now.ToString("yyyyMMdd-HHmmss") + ".bak");
                    try
                    {
                        if (!File.Exists(backup)) File.Copy(path, backup, true);
                        PruneMigrationBackups();
                    }
                    catch (Exception ex) { StateStore.Log("history migration backup failed: " + ex.Message); }
                    try
                    {
                        AtomicFile.WriteAllText(path, Serializer.Serialize(data));
                        StateStore.Log("history migration: compacted legacy samples into history.json");
                    }
                    catch (Exception ex) { StateStore.Log("history migration save failed: " + ex.Message); }
                }
            }
            catch (Exception ex)
            {
                StateStore.Log("load history failed: " + ex.Message);
                data = new Dictionary<string, DeviceHistory>(StringComparer.OrdinalIgnoreCase);
            }
        }

        private static void PruneMigrationBackups()
        {
            try
            {
                string[] files = Directory.GetFiles(StateStore.Folder, "history.json.pre-fix-*.bak");
                if (files.Length <= 3) return;
                Array.Sort(files, StringComparer.Ordinal);
                for (int i = 0; i < files.Length - 3; i++)
                {
                    try { File.Delete(files[i]); } catch { }
                }
            }
            catch { }
        }

        private static bool MigrateDeviceHistory(DeviceHistory h, DateTime now)
        {
            if (h == null) return false;
            if (h.Samples == null) { h.Samples = new List<BatterySample>(); return true; }
            int before = h.Samples.Count;
            DateTime cutoff = now.AddDays(-7);
            List<BatterySample> filtered = new List<BatterySample>();
            foreach (BatterySample s in h.Samples)
            {
                if (s == null) continue;
                DateTime t;
                if (!DateTime.TryParse(s.T, out t)) continue;
                if (t < cutoff) continue;
                filtered.Add(s);
            }
            List<BatterySample> compacted = CompactConsecutiveRuns(filtered);
            h.Samples = compacted;
            EnforceRetention(h, now);
            return h.Samples.Count != before;
        }

        private static List<BatterySample> CompactConsecutiveRuns(List<BatterySample> samples)
        {
            List<BatterySample> result = new List<BatterySample>();
            if (samples == null) return result;
            int i = 0;
            while (i < samples.Count)
            {
                BatterySample first = samples[i];
                int j = i + 1;
                while (j < samples.Count && samples[j].L == first.L && samples[j].C == first.C) j++;
                result.Add(first);
                if (j - i > 1) result.Add(samples[j - 1]);
                i = j;
            }
            return result;
        }

        public static void Record(DeviceRecord d, DateTime now)
        {
            if (d == null || string.IsNullOrEmpty(d.Id)) return;
            if (!d.Online || !d.Level.HasValue) return;
            EnsureLoaded();
            int level = d.Level.Value;
            if (level < 0) return;
            if (level > 100) level = 100;
            bool chargingNow = d.Charging || d.FullOnCharger;
            DeviceHistory h;
            if (!data.TryGetValue(d.Id, out h) || h == null)
            {
                h = new DeviceHistory();
                data[d.Id] = h;
            }
            if (h.Samples == null) h.Samples = new List<BatterySample>();

            BatterySample last = h.Samples.Count > 0 ? h.Samples[h.Samples.Count - 1] : null;
            if (last != null && last.L == level && last.C == chargingNow)
            {
                DateTime lastTime;
                if (DateTime.TryParse(last.T, out lastTime))
                {
                    double interval = chargingNow ? StableChargingMinutes : StableNormalMinutes;
                    if ((now - lastTime).TotalMinutes < interval) return;
                }
            }
            BatterySample sample = new BatterySample();
            sample.T = now.ToString("yyyy-MM-ddTHH:mm:ss");
            sample.L = level;
            sample.C = chargingNow;
            h.Samples.Add(sample);
            EnforceRetention(h, now);
            dirty = true;
        }

        private static bool EnforceRetention(DeviceHistory h, DateTime now)
        {
            if (h == null || h.Samples == null) return false;
            bool changed = false;
            DateTime cutoff = now.AddDays(-7);
            int removed = 0;
            while (removed < h.Samples.Count)
            {
                DateTime t;
                if (!DateTime.TryParse(h.Samples[removed].T, out t)) { removed++; continue; }
                if (t >= cutoff) break;
                removed++;
            }
            if (removed > 0)
            {
                h.Samples.RemoveRange(0, removed);
                changed = true;
            }
            if (CompactRange(h.Samples, now.AddHours(-48), 30))
                changed = true;
            int pass = 0;
            int[] windows = new int[] { 60, 120, 240, 480 };
            double[] hours = new double[] { 24, 12, 6, 2 };
            while (h.Samples.Count > MaxSamplesPerDevice && pass < windows.Length)
            {
                if (CompactRange(h.Samples, now.AddHours(-hours[pass]), windows[pass]))
                    changed = true;
                pass++;
            }
            return changed;
        }

        private static bool CompactRange(List<BatterySample> samples, DateTime cutoff, int windowMinutes)
        {
            if (samples == null || samples.Count < 3 || windowMinutes <= 0) return false;
            List<BatterySample> old = new List<BatterySample>();
            List<BatterySample> recent = new List<BatterySample>();
            foreach (BatterySample s in samples)
            {
                DateTime t;
                if (s != null && DateTime.TryParse(s.T, out t) && t < cutoff) old.Add(s);
                else if (s != null) recent.Add(s);
            }
            if (old.Count < 2) return false;
            List<BatterySample> compacted = new List<BatterySample>();
            DateTime epoch = new DateTime(2000, 1, 1);
            int i = 0;
            while (i < old.Count)
            {
                BatterySample first = old[i];
                DateTime firstTime;
                if (!DateTime.TryParse(first.T, out firstTime)) { compacted.Add(first); i++; continue; }
                long bucket = (long)Math.Floor((firstTime - epoch).TotalMinutes / windowMinutes);
                int j = i + 1;
                while (j < old.Count)
                {
                    BatterySample next = old[j];
                    DateTime nextTime;
                    if (!DateTime.TryParse(next.T, out nextTime)) break;
                    long nextBucket = (long)Math.Floor((nextTime - epoch).TotalMinutes / windowMinutes);
                    if (nextBucket != bucket || next.L != first.L || next.C != first.C) break;
                    j++;
                }
                compacted.Add(first);
                if (j - i > 1) compacted.Add(old[j - 1]);
                i = j;
            }
            int before = samples.Count;
            samples.Clear();
            samples.AddRange(compacted);
            samples.AddRange(recent);
            return samples.Count != before;
        }

        public static List<BatterySample> GetSamples(string id)
        {
            EnsureLoaded();
            List<BatterySample> copy = new List<BatterySample>();
            if (string.IsNullOrEmpty(id)) return copy;
            DeviceHistory h;
            if (!data.TryGetValue(id, out h) || h == null || h.Samples == null) return copy;
            foreach (BatterySample s in h.Samples)
            {
                if (s == null) continue;
                BatterySample c = new BatterySample();
                c.T = s.T;
                c.L = s.L;
                c.C = s.C;
                copy.Add(c);
            }
            return copy;
        }

        public static void Save()
        {
            if (!dirty) return;
            try
            {
                Directory.CreateDirectory(StateStore.Folder);
                string text = Serializer.Serialize(data);
                AtomicFile.WriteAllText(HistoryPath, text);
                dirty = false;
            }
            catch (Exception ex)
            {
                StateStore.Log("save history failed: " + ex.Message);
            }
        }
    }
}