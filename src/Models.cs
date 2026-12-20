using System;
using System.Collections.Generic;

namespace PeripheralBattery
{
    public class DeviceRecord
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ChineseName { get; set; }
        public string CustomName { get; set; }
        public string Kind { get; set; }
        public string Via { get; set; }
        public bool Online { get; set; }
        public int? Level { get; set; }
        public bool Estimate { get; set; }
        public bool Charging { get; set; }
        public bool FullOnCharger { get; set; }
        public string Detail { get; set; }
        public bool Hidden { get; set; }
        public int? LowBatteryThreshold { get; set; }
        public bool Pinned { get; set; }
        public int SortOrder { get; set; }
        public string LastSeen { get; set; }
        public string LastConnected { get; set; }

        public DeviceRecord()
        {
            Id = "";
            Name = "";
            ChineseName = "";
            CustomName = "";
            Kind = "Other";
            Via = "";
            Level = null;
            Detail = "";
            LastSeen = "";
            LastConnected = "";
        }
    }

    public class AppState
    {
        public int SchemaVersion { get; set; }
        public List<DeviceRecord> Devices { get; set; }
        public string LogLevel { get; set; }
        public int PollSeconds { get; set; }
        public int BackgroundPollSeconds { get; set; }
        public string Theme { get; set; }
        public string NameLanguage { get; set; }
        public int NameResolverVersion { get; set; }
        public int LowBatteryThreshold { get; set; }
        public bool FullAlertEnabled { get; set; }
        public bool ConnectAlertEnabled { get; set; }
        public bool DisconnectAlertEnabled { get; set; }
        public bool QuietHoursEnabled { get; set; }
        public int QuietStartHour { get; set; }
        public int QuietEndHour { get; set; }
        public bool FloatBarVisible { get; set; }
        public bool FloatBarTopMost { get; set; }
        public double FloatBarOpacity { get; set; }
        public int FloatBarLeft { get; set; }
        public int FloatBarTop { get; set; }
        public bool FloatBarMini { get; set; }
        public List<string> FloatBarDeviceIds { get; set; }
        public int FeaturesVersion { get; set; }
        public AppState()
        {
            SchemaVersion = 0;
            Devices = new List<DeviceRecord>();
            LogLevel = "Info";
            PollSeconds = 60;
            BackgroundPollSeconds = 600;
            Theme = "dark";
            NameLanguage = "zh";
            NameResolverVersion = 0;
            LowBatteryThreshold = AlertSettings.Default;
            FullAlertEnabled = true;
            ConnectAlertEnabled = true;
            DisconnectAlertEnabled = false;
            QuietHoursEnabled = false;
            QuietStartHour = 23;
            QuietEndHour = 7;
            FloatBarVisible = false;
            FloatBarTopMost = true;
            FloatBarOpacity = 1.0;
            FloatBarLeft = -1;
            FloatBarTop = -1;
            FloatBarMini = false;
            FloatBarDeviceIds = new List<string>();
            FeaturesVersion = 0;
        }
    }

    public static class AlertSettings
    {
        public const int MinThreshold = 1;
        public const int MaxThreshold = 100;
        public const int Default = 20;
        public static int GlobalThreshold = Default;

        public static int Clamp(int value)
        {
            if (value < MinThreshold) return MinThreshold;
            if (value > MaxThreshold) return MaxThreshold;
            return value;
        }
    }

    public class DeviceReading
    {
        public string Id;
        public string Name;
        public string Kind;
        public string Via;
        public bool Online;
        public int? Level;
        public bool Estimate;
        public bool Charging;
        public bool FullOnCharger;
        public string Detail;
    }

    public class PollResult
    {
        public List<DeviceReading> Readings;
        public string Error;
        public bool AdminNeeded;
        public PollResult()
        {
            Readings = new List<DeviceReading>();
            Error = "";
            AdminNeeded = false;
        }
    }

    public class LaptopInfo
    {
        public bool Present;
        public int Percent;
        public bool Charging;
        public bool OnAc;
        public string Model;
        public bool HealthAvailable;
        public int DesignedCapacity;
        public int FullChargeCapacity;
        public int HealthPercent;
        public int CycleCount;
        public string BatteryId;

        public LaptopInfo()
        {
            Present = false;
            Percent = -1;
            Model = "";
            HealthAvailable = false;
            DesignedCapacity = 0;
            FullChargeCapacity = 0;
            HealthPercent = -1;
            CycleCount = -1;
            BatteryId = "";
        }
    }
}
