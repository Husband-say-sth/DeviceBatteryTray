using System;
using System.Collections.Generic;

namespace PeripheralBattery
{
    internal static class StateMigrations
    {
        public const int Current = 1;

        public static void Migrate(AppState state, out List<string> notes)
        {
            notes = new List<string>();
            if (state == null) return;
            int oldSchema = state.SchemaVersion;
            bool upgradedFeatures = false;

            if (state.FeaturesVersion < 1)
            {
                state.FullAlertEnabled = true;
                state.DisconnectAlertEnabled = false;
                state.QuietHoursEnabled = false;
                state.QuietStartHour = 23;
                state.QuietEndHour = 7;
                state.FloatBarVisible = false;
                state.FloatBarTopMost = true;
                state.FloatBarOpacity = 1.0;
                state.FloatBarLeft = -1;
                state.FloatBarTop = -1;
                state.FeaturesVersion = 1;
                upgradedFeatures = true;
            }
            if (state.FeaturesVersion < 2)
            {
                state.ConnectAlertEnabled = true;
                state.FeaturesVersion = 2;
                upgradedFeatures = true;
            }
            if (state.FeaturesVersion < 3)
            {
                state.FloatBarMini = false;
                if (state.FloatBarDeviceIds == null) state.FloatBarDeviceIds = new List<string>();
                state.FeaturesVersion = 3;
                upgradedFeatures = true;
            }

            Normalize(state);
            if (oldSchema < Current) state.SchemaVersion = Current;
            if (oldSchema < Current)
                notes.Add("schema " + oldSchema + " -> " + state.SchemaVersion + ", " + state.Devices.Count + " devices");
            if (upgradedFeatures) notes.Add("features -> 3");
        }

        public static void NormalizeLegacyControllerRecords(AppState state)
        {
            if (state == null || state.Devices == null) return;
            for (int i = state.Devices.Count - 1; i >= 0; i--)
            {
                DeviceRecord d = state.Devices[i];
                if (d == null) continue;
                string id = d.Id ?? "";
                if (id.StartsWith("hid:413D:2104:", StringComparison.OrdinalIgnoreCase))
                {
                    state.Devices.RemoveAt(i);
                    continue;
                }
                if (id.IndexOf("VID_413D&PID_2104", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    d.Name = "Xbox 360 Wireless Controller (2.4G)";
                    d.ChineseName = "Xbox 360 无线手柄（2.4G）";
                    d.Kind = "Gamepad";
                    d.Via = "2.4 GHz";
                }
                else if (id.IndexOf("VID_045E&PID_028E", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    d.Name = "Xbox 360 Controller for Windows";
                    d.ChineseName = "Xbox 360 有线手柄";
                    d.Kind = "Gamepad";
                }
            }
        }

        public static void Normalize(AppState state)
        {
            if (state == null) return;
            if (state.Devices == null) state.Devices = new List<DeviceRecord>();
            List<DeviceRecord> validDevices = new List<DeviceRecord>();
            foreach (DeviceRecord d in state.Devices)
            {
                if (d == null) continue;
                d.Id = (d.Id ?? "").Trim();
                if (d.Id.Length == 0) continue;
                if (d.Name == null) d.Name = "";
                if (d.ChineseName == null) d.ChineseName = "";
                if (d.CustomName == null) d.CustomName = "";
                if (string.IsNullOrEmpty(d.Kind)) d.Kind = "Other";
                if (d.Via == null) d.Via = "";
                if (d.Detail == null) d.Detail = "";
                if (d.LastSeen == null) d.LastSeen = "";
                if (d.LastConnected == null) d.LastConnected = "";
                d.Online = false;
                d.Charging = false;
                d.FullOnCharger = false;
                if (d.LowBatteryThreshold.HasValue &&
                    (d.LowBatteryThreshold.Value < AlertSettings.MinThreshold || d.LowBatteryThreshold.Value > AlertSettings.MaxThreshold))
                    d.LowBatteryThreshold = null;
                validDevices.Add(d);
            }
            state.Devices = validDevices;

            if (state.PollSeconds < 1 || state.PollSeconds > 86400) state.PollSeconds = 60;
            if (state.BackgroundPollSeconds < 1 || state.BackgroundPollSeconds > 86400)
                state.BackgroundPollSeconds = 600;
            if (!string.Equals(state.Theme, "light", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(state.Theme, "system", StringComparison.OrdinalIgnoreCase))
                state.Theme = "dark";
            else
                state.Theme = state.Theme.ToLowerInvariant();
            if (!string.Equals(state.NameLanguage, "en", StringComparison.OrdinalIgnoreCase)) state.NameLanguage = "zh";
            if (state.LowBatteryThreshold < AlertSettings.MinThreshold || state.LowBatteryThreshold > AlertSettings.MaxThreshold)
                state.LowBatteryThreshold = AlertSettings.Default;
            if (state.QuietStartHour < 0 || state.QuietStartHour > 23) state.QuietStartHour = 23;
            if (state.QuietEndHour < 0 || state.QuietEndHour > 23) state.QuietEndHour = 7;
            if (state.FloatBarOpacity < 0.5 || state.FloatBarOpacity > 1.0) state.FloatBarOpacity = 1.0;
            if (state.FloatBarDeviceIds == null) state.FloatBarDeviceIds = new List<string>();
            if (state.FeaturesVersion < 3) state.FeaturesVersion = 3;
            if (!string.Equals(state.LogLevel, "Debug", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(state.LogLevel, "Error", StringComparison.OrdinalIgnoreCase))
                state.LogLevel = "Info";
            else
                state.LogLevel = state.LogLevel.Substring(0, 1).ToUpperInvariant() + state.LogLevel.Substring(1).ToLowerInvariant();
            if (state.SchemaVersion <= 0) state.SchemaVersion = Current;
        }
    }
}