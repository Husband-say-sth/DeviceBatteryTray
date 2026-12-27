using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

namespace PeripheralBattery
{
    [AttributeUsage(AttributeTargets.Method)]
    internal sealed class TestAttribute : Attribute
    {
    }

    internal static class TestRunner
    {
        private static readonly JavaScriptSerializer Serializer = CreateSerializer();
        private static int failed;
        private static int passed;

        private static JavaScriptSerializer CreateSerializer()
        {
            JavaScriptSerializer s = new JavaScriptSerializer();
            s.MaxJsonLength = 32 * 1024 * 1024;
            return s;
        }

        private static void AssertTrue(bool condition, string message)
        {
            if (!condition) throw new Exception("AssertTrue failed: " + message);
        }

        private static void AssertEqual<T>(T expected, T actual, string message)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new Exception("AssertEqual failed: " + message + " expected=" + expected + " actual=" + actual);
        }

        private static string MakeTempDir()
        {
            string dir = Path.Combine(Path.GetTempPath(), "DeviceBatteryTrayTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
            return dir;
        }

        private static void UseTempData(string dir)
        {
            StateStore.ConfigureDataRoot(dir);
            HistoryStore.ResetForTests();
        }

        private static DeviceRecord MakeDevice(string id, int level, bool charging, bool full)
        {
            DeviceRecord d = new DeviceRecord();
            d.Id = id;
            d.Name = "Test Device";
            d.Online = true;
            d.Level = level;
            d.Charging = charging;
            d.FullOnCharger = full;
            return d;
        }

        [Test]
        private static void TestQuietHoursBoundaries()
        {
            AssertTrue(AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 23, 30, 0), 23, 7), "23:30 in quiet");
            AssertTrue(AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 6, 59, 0), 23, 7), "06:59 in quiet");
            AssertTrue(!AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 7, 0, 0), 23, 7), "07:00 end exclusive");
            AssertTrue(!AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 22, 59, 0), 23, 7), "22:59 not quiet");
            AssertTrue(!AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 12, 0, 0), 8, 8), "start=end disabled");
            AssertTrue(AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 9, 0, 0), 8, 12), "day range start inclusive");
            AssertTrue(!AlertRules.IsInQuietHours(new DateTime(2026, 12, 21, 12, 0, 0), 8, 12), "day range end exclusive");
        }

        [Test]
        private static void TestHistoryFullChargerFlood()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                DateTime t0 = new DateTime(2026, 12, 21, 10, 0, 0);
                DeviceRecord d = MakeDevice("dev:flydigi-apex-6", 100, false, true);
                for (int i = 0; i < 60; i++) HistoryStore.Record(d, t0.AddSeconds(i * 10));
                List<BatterySample> samples = HistoryStore.GetSamples(d.Id);
                AssertEqual(1, samples.Count, "60 full-charger polls should add one sample");
                AssertTrue(samples[0].C, "sample must record FullOnCharger as charging");
                HistoryStore.Record(d, t0.AddMinutes(30).AddSeconds(1));
                AssertEqual(2, HistoryStore.GetSamples(d.Id).Count, "30 minutes later one more sample");
                HistoryStore.Save();
                HistoryStore.ResetForTests();
                AssertEqual(2, HistoryStore.GetSamples(d.Id).Count, "samples persist");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestHistoryNormalFiveMinuteSampling()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                DateTime t0 = new DateTime(2026, 12, 21, 10, 0, 0);
                DeviceRecord d = MakeDevice("dev:mouse", 80, false, false);
                HistoryStore.Record(d, t0);
                HistoryStore.Record(d, t0.AddMinutes(4));
                AssertEqual(1, HistoryStore.GetSamples(d.Id).Count, "4 minutes same value should dedupe");
                HistoryStore.Record(d, t0.AddMinutes(5));
                AssertEqual(2, HistoryStore.GetSamples(d.Id).Count, "5 minutes same value should append");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestHistoryLegacyFlydigiMigration()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                DeviceHistory h = new DeviceHistory();
                DateTime end = DateTime.Now.AddMinutes(-2);
                DateTime start = end.AddHours(-24.3);
                for (int i = 0; i < 1500; i++)
                {
                    BatterySample s = new BatterySample();
                    double ratio = i / 1499.0;
                    s.T = start.AddSeconds((end - start).TotalSeconds * ratio).ToString("yyyy-MM-ddTHH:mm:ss");
                    s.L = 100;
                    s.C = true;
                    h.Samples.Add(s);
                }
                Dictionary<string, DeviceHistory> root = new Dictionary<string, DeviceHistory>();
                root["dev:flydigi-apex-6"] = h;
                AtomicFile.WriteAllText(Path.Combine(dir, "history.json"), Serializer.Serialize(root));
                HistoryStore.ResetForTests();
                List<BatterySample> samples = HistoryStore.GetSamples("dev:flydigi-apex-6");
                AssertTrue(samples.Count <= 100, "legacy flydigi samples should compact <= 100, got " + samples.Count);
                DateTime first, last;
                AssertTrue(DateTime.TryParse(samples[0].T, out first), "first sample parse");
                AssertTrue(DateTime.TryParse(samples[samples.Count - 1].T, out last), "last sample parse");
                AssertTrue((last - first).TotalHours > 24.0, "time span should remain about 24h");
                string[] backups = Directory.GetFiles(dir, "history.json.pre-fix-*.bak");
                AssertTrue(backups.Length >= 1, "migration backup should exist");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestHistorySevenDayRetention()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                DateTime end = DateTime.Now.AddMinutes(-1);
                DateTime start = end.AddDays(-7).AddMinutes(2);
                DeviceHistory h = new DeviceHistory();
                for (int i = 0; i < 2016; i++)
                {
                    BatterySample s = new BatterySample();
                    s.T = start.AddMinutes(i * 5).ToString("yyyy-MM-ddTHH:mm:ss");
                    s.L = (i % 100) + 1;
                    s.C = false;
                    h.Samples.Add(s);
                }
                Dictionary<string, DeviceHistory> root = new Dictionary<string, DeviceHistory>();
                root["dev1"] = h;
                AtomicFile.WriteAllText(Path.Combine(dir, "history.json"), Serializer.Serialize(root));
                HistoryStore.ResetForTests();
                List<BatterySample> samples = HistoryStore.GetSamples("dev1");
                AssertTrue(samples.Count <= 3000, "samples should not exceed cap");
                DateTime first;
                AssertTrue(DateTime.TryParse(samples[0].T, out first), "first parse");
                AssertTrue(first <= DateTime.Now.AddDays(-7).AddMinutes(1), "7-day earliest sample preserved");
                DeviceRecord d = MakeDevice("dev1", 50, false, false);
                HistoryStore.Record(d, end);
                HistoryStore.Save();
                HistoryStore.ResetForTests();
                List<BatterySample> reloaded = HistoryStore.GetSamples("dev1");
                AssertTrue(reloaded.Count <= 3000, "reloaded samples should not exceed cap");
                DateTime reloadedFirst;
                AssertTrue(DateTime.TryParse(reloaded[0].T, out reloadedFirst), "reloaded first parse");
                AssertTrue(reloadedFirst <= DateTime.Now.AddDays(-7).AddMinutes(1), "7-day earliest sample still preserved after save/load");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestStateMigrationAndFutureBackupRejection()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                string json = "{\"Devices\":[{\"Id\":\"dev:1\",\"Name\":\"Demo\",\"Kind\":\"Mouse\",\"Level\":50}],\"PollSeconds\":99999,\"BackgroundPollSeconds\":0,\"Theme\":\"weird\",\"NameLanguage\":\"xx\",\"LowBatteryThreshold\":150,\"QuietStartHour\":99,\"FeaturesVersion\":3}";
                File.WriteAllText(Path.Combine(dir, "devices.json"), json, new UTF8Encoding(false));
                AppState state = StateStore.Load();
                AssertEqual(1, state.SchemaVersion, "schema upgraded to 1");
                AssertEqual(60, state.PollSeconds, "poll seconds fixed");
                AssertEqual(600, state.BackgroundPollSeconds, "background seconds fixed");
                AssertEqual("dark", state.Theme, "invalid theme normalized");
                AssertEqual(1, state.Devices.Count, "devices preserved");
                AssertEqual("Demo", state.Devices[0].Name, "device name preserved");
                AssertTrue(File.Exists(Path.Combine(dir, "devices.json.bak")), "migration backup generated");

                string future = "{\"SchemaVersion\":999,\"Devices\":[],\"LowBatteryThreshold\":20,\"Theme\":\"dark\",\"PollSeconds\":60}";
                string futurePath = Path.Combine(dir, "future-backup.json");
                File.WriteAllText(futurePath, future, new UTF8Encoding(false));
                AppState backup;
                string error;
                AssertTrue(!StateStore.TryReadBackup(futurePath, out backup, out error), "future backup rejected");
                AssertTrue(error.IndexOf("更新版本", StringComparison.Ordinal) >= 0, "future backup error message");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestCorruptStateRecoveryFromBackup()
        {
            string dir = MakeTempDir();
            try
            {
                UseTempData(dir);
                string good = "{\"SchemaVersion\":1,\"Devices\":[{\"Id\":\"dev:good\",\"Name\":\"Good\",\"Kind\":\"Mouse\"}],\"LowBatteryThreshold\":20,\"Theme\":\"dark\",\"PollSeconds\":60}";
                File.WriteAllText(Path.Combine(dir, "devices.json.bak"), good, new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(dir, "devices.json"), "{ broken json", new UTF8Encoding(false));
                AppState state = StateStore.Load();
                AssertEqual(1, state.Devices.Count, "recovered device from backup");
                AssertEqual("dev:good", state.Devices[0].Id, "recovered id");
                AssertTrue(Directory.GetFiles(dir, "devices.corrupt-*.json").Length >= 1, "corrupt file preserved");
                AssertTrue(StateStore.ConsumeNotice().Length > 0, "recovery notice generated");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestLegacyDataMigration()
        {
            string temp = MakeTempDir();
            try
            {
                string oldFolder = Path.Combine(temp, "old");
                string newFolder = Path.Combine(temp, "new");
                Directory.CreateDirectory(Path.Combine(oldFolder, "crashes"));
                File.WriteAllText(Path.Combine(oldFolder, "devices.json"), "{\"Devices\":[]}", new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(oldFolder, "history.json"), "{}", new UTF8Encoding(false));
                File.WriteAllText(Path.Combine(oldFolder, "crashes", "a.txt"), "crash", new UTF8Encoding(false));
                string error;
                AssertTrue(DataPaths.TryMigrateLegacy(oldFolder, newFolder, out error), "legacy migration succeeds: " + error);
                AssertTrue(File.Exists(Path.Combine(newFolder, "devices.json")), "devices migrated");
                AssertTrue(File.Exists(Path.Combine(newFolder, "history.json")), "history migrated");
                AssertTrue(File.Exists(Path.Combine(newFolder, "crashes", "a.txt")), "crashes migrated");
                AssertTrue(File.Exists(Path.Combine(newFolder, "migration.json")), "migration record written");
                Dictionary<string, object> record = Serializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(Path.Combine(newFolder, "migration.json")));
                AssertEqual(oldFolder, Convert.ToString(record["source"]), "record contains source path");
                AssertTrue(File.Exists(Path.Combine(oldFolder, "devices.json")), "legacy source left intact");
            }
            finally { try { Directory.Delete(temp, true); } catch { } }
        }

        [Test]
        private static void TestAtomicFileBackup()
        {
            string dir = MakeTempDir();
            try
            {
                string path = Path.Combine(dir, "demo.json");
                AtomicFile.WriteAllText(path, "one");
                AtomicFile.WriteAllText(path, "two");
                AssertEqual("two", File.ReadAllText(path, Encoding.UTF8), "main content updated");
                AssertEqual("one", File.ReadAllText(path + ".bak", Encoding.UTF8), "backup keeps previous content");
                AssertEqual(0, Directory.GetFiles(dir, "*.tmp-*").Length, "no temp files left");
            }
            finally { try { Directory.Delete(dir, true); } catch { } }
        }

        [Test]
        private static void TestXboxReceiverNamesAndCleanup()
        {
            AssertEqual("致动经典传奇",
                NameResolver.ResolveOffline("ZD Classic Legend Wireless Controller"),
                "ZD Classic Legend Chinese name");
            AppState state = new AppState();
            DeviceRecord fakeKeyboard = new DeviceRecord();
            fakeKeyboard.Id = "hid:413D:2104:forwindows";
            fakeKeyboard.Name = "XBOX 360 For Windows";
            state.Devices.Add(fakeKeyboard);
            DeviceRecord gamepad = new DeviceRecord();
            gamepad.Id = "pnp:USB/VID_413D&PID_2104&MI_00/7&1D45DF49&0&0000";
            gamepad.Name = "手柄 413D:2104";
            state.Devices.Add(gamepad);
            DeviceRecord wired = new DeviceRecord();
            wired.Id = "pnp:USB/VID_045E&PID_028E/32869698";
            wired.Name = "手柄 045E:028E";
            state.Devices.Add(wired);
            StateMigrations.NormalizeLegacyControllerRecords(state);
            AssertEqual(2, state.Devices.Count, "fake HID keyboard removed");
            AssertEqual("ZD Classic Legend Wireless Controller", state.Devices[0].Name, "receiver English name");
            AssertEqual("致动经典传奇", state.Devices[0].ChineseName, "receiver Chinese name");
            AssertEqual("2.4 GHz", state.Devices[0].Via, "receiver transport");
            AssertEqual("ZD Classic Legend Wireless Controller", state.Devices[1].Name, "dock English name");
            AssertEqual("致动经典传奇", state.Devices[1].ChineseName, "dock Chinese name");
            AssertEqual("2.4 GHz", state.Devices[1].Via, "dock transport");
        }

        [Test]
        private static void TestFlydigiChargingStepEstimate()
        {
            byte[] reply = new byte[33];
            reply[0] = 0x00;
            reply[1] = 0x5A;
            reply[2] = 0xA5;
            reply[3] = 0x01;
            reply[4] = 0x01;
            reply[6] = 150;
            reply[7] = 1;
            reply[12] = 0x1A; // Apex 6, charging, step 10/10
            int level;
            bool charging;
            bool estimate;
            bool full;
            AssertTrue(Backend.TryParseFlydigiBattery(reply, 0x2502, out level, out charging, out estimate, out full), "Apex 6 charging reply parsed");
            AssertEqual(100, level, "Apex 6 charging step -> 100%");
            AssertTrue(charging, "Apex 6 charging state");
            AssertTrue(estimate, "Apex 6 charging value marked as estimate");
            AssertTrue(!full, "Apex 6 charging is not full state");

            reply[12] = 0x07; // Apex 6, on battery, step 7/10
            AssertTrue(Backend.TryParseFlydigiBattery(reply, 0x2502, out level, out charging, out estimate, out full), "Apex 6 battery reply parsed");
            AssertEqual(70, level, "Apex 6 7/10 step -> 70%");
            AssertTrue(!charging, "Apex 6 on battery");
            AssertTrue(estimate, "Apex 6 step estimate");

            reply[12] = 0x2A; // Apex 6, charged
            AssertTrue(Backend.TryParseFlydigiBattery(reply, 0x2502, out level, out charging, out estimate, out full), "Apex 6 full reply parsed");
            AssertEqual(100, level, "Apex 6 full -> 100%");
            AssertTrue(full, "Apex 6 full state");

            reply[6] = 0xA5;
            reply[12] = 0x13; // Vader 5S Pro, charging, step 3/5
            AssertTrue(Backend.TryParseFlydigiBattery(reply, 0x2814, out level, out charging, out estimate, out full), "Vader charging reply parsed");
            AssertEqual(60, level, "Vader charging step -> 60%");
            AssertTrue(charging, "Vader charging state");
            AssertTrue(estimate, "Vader charging value marked as estimate");
        }

        [Test]
        private static void TestToastAvoidsVisiblePanel()
        {
            AssertTrue(AlertRules.IsConnectionAlert("Connect"), "Connect is connection alert");
            AssertTrue(AlertRules.IsConnectionAlert("Disconnect"), "Disconnect is connection alert");
            AssertTrue(!AlertRules.IsConnectionAlert("Low"), "Low is not connection alert");
            Rectangle wa = new Rectangle(0, 0, 1920, 1080);
            Rectangle panel = new Rectangle(1472, 344, 440, 728);
            Point p = AlertRules.ComputeToastLocation(wa, 344, 88, panel, 14, 10);
            Rectangle toast = new Rectangle(p.X, p.Y, 344, 88);
            AssertTrue(!toast.IntersectsWith(panel), "toast must not overlap visible panel");
            AssertTrue(toast.Left >= wa.Left && toast.Right <= wa.Right && toast.Top >= wa.Top && toast.Bottom <= wa.Bottom,
                "toast stays within working area");
            Point hidden = AlertRules.ComputeToastLocation(wa, 344, 88, null, 14, 10);
            AssertEqual(new Point(1920 - 344 - 14, 1080 - 88 - 14), hidden, "hidden panel keeps bottom-right position");
        }

        private static int Main()
        {
            MethodInfo[] methods = typeof(TestRunner).GetMethods(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (MethodInfo method in methods)
            {
                object[] attrs = method.GetCustomAttributes(typeof(TestAttribute), false);
                if (attrs == null || attrs.Length == 0) continue;
                try
                {
                    method.Invoke(null, null);
                    passed++;
                    Console.WriteLine("PASS " + method.Name);
                }
                catch (Exception ex)
                {
                    failed++;
                    Exception inner = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
                    Console.WriteLine("FAIL " + method.Name + ": " + inner.Message);
                }
            }
            Console.WriteLine("Tests: " + passed + " passed, " + failed + " failed");
            return failed == 0 ? 0 : 1;
        }
    }
}