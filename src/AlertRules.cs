using System;
using System.Drawing;

namespace PeripheralBattery
{
    internal static class AlertRules
    {
        public const int MaxQueueCount = 20;
        public const int DuplicateCooldownSeconds = 120;
        public const int QueueExpirySeconds = 300;

        // 外设连接/断开提醒：主界面打开时设备列表已实时更新，不再弹出浮层打断。
        public static bool IsConnectionAlert(string kind)
        {
            return string.Equals(kind, "Connect", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(kind, "Disconnect", StringComparison.OrdinalIgnoreCase);
        }

        // 计算通知浮层位置：主界面可见时优先放在主界面侧边/上方/下方，避免遮挡主界面。
        public static Point ComputeToastLocation(Rectangle workArea, int toastWidth, int toastHeight,
            Rectangle? visiblePanel, int margin, int gap)
        {
            int w = Math.Max(1, Math.Min(toastWidth, Math.Max(1, workArea.Width - margin * 2)));
            int h = Math.Max(1, Math.Min(toastHeight, Math.Max(1, workArea.Height - margin * 2)));
            int defaultX = workArea.Right - w - margin;
            int defaultY = workArea.Bottom - h - margin;
            if (!visiblePanel.HasValue) return new Point(defaultX, defaultY);

            Rectangle panel = visiblePanel.Value;
            Point[] candidates = new Point[]
            {
                new Point(panel.Left - w - gap, workArea.Bottom - h - margin),
                new Point(panel.Right + gap, workArea.Bottom - h - margin),
                new Point(Math.Max(workArea.Left + margin, Math.Min(panel.Right - w, workArea.Right - w - margin)), panel.Top - h - gap),
                new Point(Math.Max(workArea.Left + margin, Math.Min(panel.Right - w, workArea.Right - w - margin)), panel.Bottom + gap),
                new Point(defaultX, workArea.Top + margin),
                new Point(workArea.Left + margin, workArea.Top + margin),
                new Point(workArea.Left + margin, workArea.Bottom - h - margin)
            };
            foreach (Point p in candidates)
            {
                Rectangle r = new Rectangle(p.X, p.Y, w, h);
                bool inside = r.Left >= workArea.Left && r.Top >= workArea.Top &&
                              r.Right <= workArea.Right && r.Bottom <= workArea.Bottom;
                if (inside && !r.IntersectsWith(panel)) return p;
            }
            return new Point(defaultX, defaultY);
        }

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