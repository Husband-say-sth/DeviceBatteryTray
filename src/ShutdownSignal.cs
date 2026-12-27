using System;
using System.Threading;

namespace PeripheralBattery
{
    internal static class ShutdownSignal
    {
        public const string EventName = "Local\\DeviceBatteryTrayShutdown";

        public static EventWaitHandle Create()
        {
            return new EventWaitHandle(false, EventResetMode.ManualReset, EventName);
        }

        public static void Notify()
        {
            try
            {
                using (EventWaitHandle existing = EventWaitHandle.OpenExisting(EventName))
                {
                    existing.Set();
                }
            }
            catch { }
        }

        public static void Reset()
        {
            try
            {
                using (EventWaitHandle existing = EventWaitHandle.OpenExisting(EventName))
                {
                    existing.Reset();
                }
            }
            catch { }
        }

        public static bool IsRequested()
        {
            try
            {
                using (EventWaitHandle existing = EventWaitHandle.OpenExisting(EventName))
                {
                    return existing.WaitOne(0);
                }
            }
            catch { return false; }
        }
    }
}