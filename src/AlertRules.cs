using System;

namespace PeripheralBattery
{
    internal static class AlertRules
    {
        public const int MaxQueueCount = 20;
        public const int DuplicateCooldownSeconds = 120;
        public const int QueueExpirySeconds = 300;

        // 勿扰时间：start=end 视为不启用；含起点不含终点，支持跨午夜。
        public static bool IsInQuietHours(DateTime now, int startHour, int endHour)
        {
            if (startHour < 0 || startHour > 23) startHour = 23;
            if (endHour < 0 || endHour > 23) endHour = 7;
            if (startHour == endHour) return false;
            int hour = now.Hour;
            if (startHour < endHour) return hour >= startHour && hour < endHour;
            return hour >= startHour || hour < endHour;
        }
    }
}