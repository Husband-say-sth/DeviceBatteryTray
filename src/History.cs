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

        private static void EnsureLoaded()
        {
            if (loaded) return;
            loaded = true;
            try
            {
                string path = HistoryPath;
                if (!File.Exists(path)) return;
                Dictionary<string, DeviceHistory> loadedData = Serializer.Deserialize<Dictionary<string, DeviceHistory>>(File.ReadAllText(path, Encoding.UTF8));
                if (loadedData != null)
                {
                    foreach (KeyValuePair<string, DeviceHistory> kv in loadedData)
                    {
                        if (string.IsNullOrEmpty(kv.Key) || kv.Value == null) continue;
                        if (kv.Value.Samples == null) kv.Value.Samples = new List<BatterySample>();
                        data[kv.Key] = kv.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                StateStore.Log("load history failed: " + ex.Message);
                data = new Dictionary<string, DeviceHistory>(StringComparer.OrdinalIgnoreCase);
            }
        }

        public static void Record(DeviceRecord d, DateTime now)
        {
            if (d == null || string.IsNullOrEmpty(d.Id)) return;
            if (!d.Online || !d.Level.HasValue) return;
            EnsureLoaded();
            int level = d.Level.Value;
            if (level < 0) return;
            if (level > 100) level = 100;
            DeviceHistory h;
            if (!data.TryGetValue(d.Id, out h) || h == null)
            {
                h = new DeviceHistory();
                data[d.Id] = h;
            }
            if (h.Samples == null) h.Samples = new List<BatterySample>();

            BatterySample last = h.Samples.Count > 0 ? h.Samples[h.Samples.Count - 1] : null;
            if (last != null && last.L == level && last.C == d.Charging)
            {
                DateTime lastTime;
                if (DateTime.TryParse(last.T, out lastTime) && (now - lastTime).TotalMinutes < 5.0) return;
            }
            BatterySample sample = new BatterySample();
            sample.T = now.ToString("yyyy-MM-ddTHH:mm:ss");
            sample.L = level;
            sample.C = d.Charging || d.FullOnCharger;
            h.Samples.Add(sample);
            if (h.Samples.Count > 1500) h.Samples.RemoveRange(0, h.Samples.Count - 1500);
            DateTime cutoff = now.AddDays(-7);
            while (h.Samples.Count > 0)
            {
                DateTime t;
                if (!DateTime.TryParse(h.Samples[0].T, out t)) break;
                if (t >= cutoff) break;
                h.Samples.RemoveAt(0);
            }
            dirty = true;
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
            dirty = false;
            try
            {
                Directory.CreateDirectory(StateStore.Folder);
                string text = Serializer.Serialize(data);
                string temp = HistoryPath + ".tmp";
                File.WriteAllText(temp, text, new UTF8Encoding(false));
                if (File.Exists(HistoryPath)) File.Delete(HistoryPath);
                File.Move(temp, HistoryPath);
            }
            catch (Exception ex)
            {
                StateStore.Log("save history failed: " + ex.Message);
            }
        }
    }
}