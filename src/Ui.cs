using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PeripheralBattery
{
    internal static class UiTheme
    {
        public static float Scale = 1f;

        // 两套配色：深色（中性纯黑灰底 + 高对比白字，无渐变阴影）与浅色（浅灰蓝底 + 纯白卡片）
        public static bool IsDark { get; private set; }
        public static bool ShowChinese = true;
        public static Color Bg, Card, CardHover, CardBorder, CardBorderHover;
        public static Color Field, Track, Control, ControlHover, ControlDown;
        public static Color Line, TabTrack, TabHover, TabText, IconOffline, DotOffline;
        public static Color Text, Muted, Dim;
        public static Color Good, Warn, Bad, Blue, Purple, Teal, Orange;
        public static Color Accent, AccentHover, AccentHoverFill, AccentDown;
        public static Color ControlBorderHover, FieldHoverBorder;
        public static Color ScrollThumb, ScrollThumbHover;
        public static Color IconHoverBg, CloseHoverBg, CloseHoverGlyph;
        public static Color TooltipBg, Divider, DialogBorder, BodyText, MenuSelect;
        public static Color MenuBg, MenuBorder, MenuHover, MenuHoverPressed, MenuText, MenuSubText, MenuSeparator;

        static UiTheme() { Apply(true); }

        public static void Apply(bool dark)
        {
            IsDark = dark;
            if (dark)
            {
                Bg = Color.FromArgb(13, 15, 20);
                Card = Color.FromArgb(24, 28, 36);
                CardHover = Color.FromArgb(31, 36, 47);
                CardBorder = Color.FromArgb(43, 50, 64);
                CardBorderHover = Color.FromArgb(74, 106, 162);
                Field = Color.FromArgb(15, 18, 24);
                Track = Color.FromArgb(38, 44, 57);
                Control = Color.FromArgb(30, 35, 46);
                ControlHover = Color.FromArgb(39, 45, 59);
                ControlDown = Color.FromArgb(24, 29, 39);
                Line = Color.FromArgb(58, 67, 84);
                TabTrack = Color.FromArgb(28, 33, 44);
                TabHover = Color.FromArgb(42, 49, 64);
                TabText = Color.FromArgb(184, 194, 212);
                IconOffline = Color.FromArgb(80, 90, 108);
                DotOffline = Color.FromArgb(112, 124, 144);
                Text = Color.FromArgb(245, 247, 250);
                Muted = Color.FromArgb(166, 176, 194);
                Dim = Color.FromArgb(116, 127, 147);
                Good = Color.FromArgb(74, 222, 128);
                Warn = Color.FromArgb(251, 191, 36);
                Bad = Color.FromArgb(248, 113, 113);
                Blue = Color.FromArgb(91, 156, 255);
                Purple = Color.FromArgb(167, 139, 250);
                Teal = Color.FromArgb(45, 212, 191);
                Orange = Color.FromArgb(251, 146, 60);
                Accent = Color.FromArgb(59, 130, 246);
                AccentHover = Color.FromArgb(126, 174, 255);
                AccentHoverFill = Color.FromArgb(77, 143, 255);
                AccentDown = Color.FromArgb(29, 78, 216);
                ControlBorderHover = Color.FromArgb(109, 123, 146);
                FieldHoverBorder = Color.FromArgb(116, 132, 158);
                ScrollThumb = Color.FromArgb(62, 71, 88);
                ScrollThumbHover = Color.FromArgb(116, 138, 174);
                IconHoverBg = Color.FromArgb(35, 40, 51);
                CloseHoverBg = Color.FromArgb(72, 40, 43);
                CloseHoverGlyph = Color.FromArgb(255, 179, 179);
                TooltipBg = Color.FromArgb(30, 35, 46);
                Divider = Color.FromArgb(40, 46, 60);
                DialogBorder = Color.FromArgb(76, 88, 110);
                BodyText = Color.FromArgb(196, 206, 224);
                MenuSelect = Color.FromArgb(36, 52, 80);
                MenuBg = Color.FromArgb(31, 35, 43);
                MenuBorder = Color.FromArgb(52, 58, 70);
                MenuHover = Color.FromArgb(39, 52, 71);
                MenuHoverPressed = Color.FromArgb(47, 62, 84);
                MenuText = Color.FromArgb(243, 245, 248);
                MenuSubText = Color.FromArgb(154, 166, 184);
                MenuSeparator = Color.FromArgb(49, 56, 68);
            }
            else
            {
                Bg = Color.FromArgb(244, 246, 250);
                Card = Color.White;
                CardHover = Color.FromArgb(247, 250, 255);
                CardBorder = Color.FromArgb(228, 233, 241);
                CardBorderHover = Color.FromArgb(176, 198, 236);
                Field = Color.White;
                Track = Color.FromArgb(232, 237, 245);
                Control = Color.FromArgb(241, 245, 249);
                ControlHover = Color.FromArgb(230, 235, 242);
                ControlDown = Color.FromArgb(226, 232, 240);
                Line = Color.FromArgb(203, 213, 225);
                TabTrack = Color.FromArgb(230, 235, 243);
                TabHover = Color.FromArgb(218, 226, 239);
                TabText = Color.FromArgb(71, 85, 105);
                IconOffline = Color.FromArgb(148, 163, 184);
                DotOffline = Color.FromArgb(148, 163, 184);
                Text = Color.FromArgb(15, 23, 42);
                Muted = Color.FromArgb(91, 102, 122);
                Dim = Color.FromArgb(126, 140, 162);
                Good = Color.FromArgb(22, 163, 74);
                Warn = Color.FromArgb(217, 119, 6);
                Bad = Color.FromArgb(220, 38, 38);
                Blue = Color.FromArgb(37, 99, 235);
                Purple = Color.FromArgb(124, 92, 224);
                Teal = Color.FromArgb(13, 148, 136);
                Orange = Color.FromArgb(217, 119, 6);
                Accent = Color.FromArgb(37, 99, 235);
                AccentHover = Color.FromArgb(29, 78, 216);
                AccentHoverFill = Color.FromArgb(29, 78, 216);
                AccentDown = Color.FromArgb(30, 64, 175);
                ControlBorderHover = Color.FromArgb(148, 163, 184);
                FieldHoverBorder = Color.FromArgb(148, 163, 184);
                ScrollThumb = Color.FromArgb(196, 204, 219);
                ScrollThumbHover = Color.FromArgb(120, 140, 175);
                IconHoverBg = Color.FromArgb(228, 234, 244);
                CloseHoverBg = Color.FromArgb(254, 226, 226);
                CloseHoverGlyph = Color.FromArgb(220, 38, 38);
                TooltipBg = Color.White;
                Divider = Color.FromArgb(229, 234, 242);
                DialogBorder = Color.FromArgb(203, 213, 225);
                BodyText = Color.FromArgb(71, 85, 105);
                MenuSelect = Color.FromArgb(238, 244, 255);
                MenuBg = Color.White;
                MenuBorder = Color.FromArgb(232, 236, 242);
                MenuHover = Color.FromArgb(238, 244, 255);
                MenuHoverPressed = Color.FromArgb(226, 237, 255);
                MenuText = Color.FromArgb(31, 41, 55);
                MenuSubText = Color.FromArgb(138, 148, 166);
                MenuSeparator = Color.FromArgb(238, 241, 245);
            }
        }

        public static int S(int value) { return (int)Math.Round(value * Scale); }
        public static float S(float value) { return value * Scale; }

        public static Color Blend(Color fg, Color bg, double alpha)
        {
            if (alpha < 0) alpha = 0;
            if (alpha > 1) alpha = 1;
            return Color.FromArgb(
                (int)Math.Round(fg.R * alpha + bg.R * (1 - alpha)),
                (int)Math.Round(fg.G * alpha + bg.G * (1 - alpha)),
                (int)Math.Round(fg.B * alpha + bg.B * (1 - alpha)));
        }

        public static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color MenuAccentColor(ModernAccent accent)
        {
            switch (accent)
            {
                case ModernAccent.Green: return Good;
                case ModernAccent.Orange: return Orange;
                case ModernAccent.Purple: return Purple;
                case ModernAccent.Teal: return Teal;
                case ModernAccent.Red: return Bad;
                case ModernAccent.Slate: return Muted;
                default: return Blue;
            }
        }

        public static int CompareDeviceOrder(DeviceRecord a, DeviceRecord b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;
            if (a.Online != b.Online) return a.Online ? -1 : 1;
            if (a.Pinned != b.Pinned) return a.Pinned ? -1 : 1;
            if (a.SortOrder != b.SortOrder) return a.SortOrder.CompareTo(b.SortOrder);
            int ka = KindOrder(a.Kind);
            int kb = KindOrder(b.Kind);
            if (ka != kb) return ka.CompareTo(kb);
            return string.Compare(DisplayName(a), DisplayName(b), StringComparison.CurrentCultureIgnoreCase);
        }

        public static int KindOrder(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            if (k == "headset") return 0;
            if (k == "mouse") return 1;
            if (k == "keyboard") return 2;
            if (k == "gamepad") return 3;
            if (k == "phone" || k == "tablet") return 4;
            return 5;
        }

        public static Color LevelColor(int level)
        {
            if (level < 0) return Muted;
            if (level >= 50) return Good;
            if (level >= 20) return Warn;
            return Bad;
        }

        public static string FormatDuration(int seconds)
        {
            if (seconds >= 3600 && seconds % 3600 == 0) return (seconds / 3600) + " 小时";
            if (seconds >= 60 && seconds % 60 == 0) return (seconds / 60) + " 分钟";
            return seconds + " 秒";
        }

        public static string DisplayName(DeviceRecord d)
        {
            if (d == null) return "";
            if (!string.IsNullOrEmpty(d.CustomName)) return d.CustomName;
            if (ShowChinese && !string.IsNullOrEmpty(d.ChineseName)) return d.ChineseName;
            if (!string.IsNullOrEmpty(d.Name)) return d.Name;
            return d.Id ?? "";
        }

        public static string KindLabel(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            if (k == "headset") return "耳机";
            if (k == "mouse") return "鼠标";
            if (k == "keyboard") return "键盘";
            if (k == "gamepad") return "手柄";
            if (k == "phone") return "手机";
            if (k == "tablet") return "平板";
            return "设备";
        }

        public static string KindGlyph(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            if (k == "headset") return "耳";
            if (k == "mouse") return "鼠";
            if (k == "keyboard") return "键";
            if (k == "gamepad") return "柄";
            if (k == "phone") return "机";
            if (k == "tablet") return "板";
            return "设";
        }

        public static Color KindColor(string kind)
        {
            string k = (kind ?? "").ToLowerInvariant();
            if (k == "headset") return Teal;
            if (k == "mouse") return Blue;
            if (k == "keyboard") return Orange;
            if (k == "gamepad") return Purple;
            if (k == "phone" || k == "tablet") return Good;
            return Color.FromArgb(100, 116, 139);
        }

        public static string TransportLabel(string via)
        {
            string v = via ?? "";
            if (v.IndexOf("2.4", StringComparison.OrdinalIgnoreCase) >= 0) return "2.4G 接收器";
            if (v.IndexOf("bluetooth", StringComparison.OrdinalIgnoreCase) >= 0 ||
                v.IndexOf("蓝牙", StringComparison.OrdinalIgnoreCase) >= 0) return "蓝牙";
            if (v.IndexOf("cable", StringComparison.OrdinalIgnoreCase) >= 0 ||
                v.IndexOf("有线", StringComparison.OrdinalIgnoreCase) >= 0) return "有线";
            if (v.IndexOf("usb", StringComparison.OrdinalIgnoreCase) >= 0) return "USB";
            if (v.Length == 0) return "未知连接";
            return v;
        }

        public static string FormatLastSeen(string stamp)
        {
            if (string.IsNullOrEmpty(stamp)) return "";
            DateTime t;
            if (!DateTime.TryParse(stamp, out t)) return "";
            if (t.Date == DateTime.Today) return "今天 " + t.ToString("HH:mm");
            return t.ToString("MM-dd HH:mm");
        }
    }

    internal sealed class CleanColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground { get { return UiTheme.Card; } }
        public override Color ImageMarginGradientBegin { get { return UiTheme.Card; } }
        public override Color ImageMarginGradientMiddle { get { return UiTheme.Card; } }
        public override Color ImageMarginGradientEnd { get { return UiTheme.Card; } }
        public override Color MenuBorder { get { return UiTheme.Line; } }
        public override Color MenuItemSelected { get { return UiTheme.MenuSelect; } }
        public override Color MenuItemSelectedGradientBegin { get { return UiTheme.MenuSelect; } }
        public override Color MenuItemSelectedGradientEnd { get { return UiTheme.MenuSelect; } }
        public override Color MenuItemBorder { get { return UiTheme.MenuSelect; } }
        public override Color SeparatorDark { get { return UiTheme.Line; } }
        public override Color SeparatorLight { get { return UiTheme.Card; } }
    }

    internal sealed class CleanMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly HashSet<ToolStrip> hooked = new HashSet<ToolStrip>();

        public CleanMenuRenderer() : base(new CleanColorTable())
        {
            RoundedEdges = false;
        }

        public void ApplyModernStyle(ToolStrip strip)
        {
            if (strip == null) return;
            EnsureHooked(strip);
        }

        private void EnsureHooked(ToolStrip strip)
        {
            if (strip == null || hooked.Contains(strip)) return;
            hooked.Add(strip);
            ToolStripDropDownMenu dropDownMenu = strip as ToolStripDropDownMenu;
            if (dropDownMenu != null)
            {
                dropDownMenu.ShowImageMargin = false;
                dropDownMenu.ShowCheckMargin = true;
            }
            strip.Padding = new Padding(UiTheme.S(6), UiTheme.S(5), UiTheme.S(6), UiTheme.S(5));
            foreach (ToolStripItem item in strip.Items)
            {
                ToolStripMenuItem mi = item as ToolStripMenuItem;
                if (mi != null)
                {
                    mi.Padding = new Padding(UiTheme.S(8), UiTheme.S(5), UiTheme.S(14), UiTheme.S(5));
                    if (mi.DropDown != null) EnsureHooked(mi.DropDown);
                }
            }
            strip.ItemAdded += delegate(object sender, ToolStripItemEventArgs e)
            {
                ToolStripMenuItem mi = e.Item as ToolStripMenuItem;
                if (mi != null)
                {
                    mi.Padding = new Padding(UiTheme.S(8), UiTheme.S(5), UiTheme.S(14), UiTheme.S(5));
                    if (mi.DropDown != null) EnsureHooked(mi.DropDown);
                }
            };
            if (dropDownMenu != null)
            {
                dropDownMenu.Opening += delegate { ApplyRoundedRegion(strip); };
            }
            strip.Resize += delegate { ApplyRoundedRegion(strip); };
            strip.Disposed += delegate { hooked.Remove(strip); };
            ApplyRoundedRegion(strip);
        }

        private static void ApplyRoundedRegion(ToolStrip strip)
        {
            if (strip == null || strip.Width <= 2 || strip.Height <= 2) return;
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, strip.Width, strip.Height), UiTheme.S(9)))
                {
                    Region old = strip.Region;
                    strip.Region = new Region(path);
                    if (old != null) old.Dispose();
                }
            }
            catch { }
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            EnsureHooked(e.ToolStrip);
            using (SolidBrush b = new SolidBrush(UiTheme.Card))
            {
                e.Graphics.FillRectangle(b, new Rectangle(Point.Empty, e.ToolStrip.Size));
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip == null || e.ToolStrip.Width <= 2 || e.ToolStrip.Height <= 2) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(9)))
            using (Pen p = new Pen(UiTheme.DialogBorder, 1f))
            {
                g.DrawPath(p, path);
            }
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            // 不绘制传统灰色图标栏，保持菜单背景干净统一
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected && !e.Item.Pressed) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(UiTheme.S(4), e.Item.Bounds.Top + UiTheme.S(2),
                Math.Max(1, e.Item.Width - UiTheme.S(8)), Math.Max(1, e.Item.Bounds.Height - UiTheme.S(4)));
            if (r.Width <= 0 || r.Height <= 0) return;
            Color fill = e.Item.Pressed ? UiTheme.ControlDown : UiTheme.MenuSelect;
            using (GraphicsPath path = UiTheme.RoundRect(r, UiTheme.S(6)))
            using (SolidBrush b = new SolidBrush(fill))
            {
                g.FillPath(b, path);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? UiTheme.Text : UiTheme.Dim;
            base.OnRenderItemText(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            if (e.Item == null || e.Item.Width <= 0) return;
            int y = e.Item.Bounds.Top + e.Item.Bounds.Height / 2;
            int x1 = UiTheme.S(12);
            int x2 = e.Item.Width - UiTheme.S(12);
            if (x2 <= x1) return;
            using (Pen p = new Pen(UiTheme.Line, 1f))
            {
                e.Graphics.DrawLine(p, x1, y, x2, y);
            }
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int size = UiTheme.S(16);
            Rectangle img = e.ImageRectangle;
            int x = img.Width > 0 ? img.X + (img.Width - size) / 2 : UiTheme.S(10);
            int y = e.Item.Bounds.Top + (e.Item.Bounds.Height - size) / 2;
            Rectangle box = new Rectangle(x, y, size, size);
            using (GraphicsPath path = UiTheme.RoundRect(box, UiTheme.S(4)))
            using (SolidBrush b = new SolidBrush(e.Item.Enabled ? UiTheme.Accent : UiTheme.Dim))
            {
                g.FillPath(b, path);
            }
            using (Pen p = new Pen(Color.White, Math.Max(1.5f, UiTheme.S(1.6f))))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                PointF a = new PointF(box.X + box.Width * 0.24f, box.Y + box.Height * 0.52f);
                PointF bpt = new PointF(box.X + box.Width * 0.43f, box.Y + box.Height * 0.70f);
                PointF c = new PointF(box.X + box.Width * 0.77f, box.Y + box.Height * 0.32f);
                g.DrawLines(p, new PointF[] { a, bpt, c });
            }
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Color color = e.Item != null && e.Item.Enabled ? UiTheme.Muted : UiTheme.Dim;
            Rectangle r = e.ArrowRectangle;
            float cx = r.X + r.Width / 2f;
            float cy = r.Y + r.Height / 2f;
            float w = UiTheme.S(4f);
            float h = UiTheme.S(4.5f);
            using (Pen p = new Pen(color, Math.Max(1.4f, UiTheme.S(1.5f))))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                if (e.Direction == ArrowDirection.Left)
                {
                    g.DrawLines(p, new PointF[] { new PointF(cx + w, cy - h), new PointF(cx - w, cy), new PointF(cx + w, cy + h) });
                }
                else
                {
                    g.DrawLines(p, new PointF[] { new PointF(cx - w, cy - h), new PointF(cx + w, cy), new PointF(cx - w, cy + h) });
                }
            }
        }
    }

    internal sealed class TitleBar : Control
    {
        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private static readonly Font TitleFont = new Font("Microsoft YaHei UI", 15f, FontStyle.Bold);
        private static readonly Font SubFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);

        public TitleBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Height = UiTheme.S(54);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle logo = new Rectangle(UiTheme.S(18), UiTheme.S(13), UiTheme.S(28), UiTheme.S(28));
            using (GraphicsPath lp = UiTheme.RoundRect(logo, UiTheme.S(8)))
            using (LinearGradientBrush lb = new LinearGradientBrush(logo, Color.FromArgb(52, 211, 153), Color.FromArgb(5, 150, 105), 45f))
            {
                g.FillPath(lb, lp);
            }
            Rectangle battery = new Rectangle(logo.X + UiTheme.S(4), logo.Y + UiTheme.S(8), UiTheme.S(17), UiTheme.S(12));
            using (GraphicsPath body = UiTheme.RoundRect(battery, UiTheme.S(3)))
            using (SolidBrush wb = new SolidBrush(Color.White))
            {
                g.FillPath(wb, body);
                Rectangle nub = new Rectangle(battery.Right + UiTheme.S(1), battery.Y + UiTheme.S(3), UiTheme.S(3), battery.Height - UiTheme.S(6));
                using (GraphicsPath np = UiTheme.RoundRect(nub, UiTheme.S(1)))
                {
                    g.FillPath(wb, np);
                }
            }
            float bs = battery.Height * 1.15f;
            float bcx = battery.X + battery.Width * 0.48f;
            float bcy = battery.Y + battery.Height * 0.5f;
            PointF[] bolt = new PointF[]
            {
                new PointF(bcx + 0.050f * bs, bcy - 0.265f * bs),
                new PointF(bcx - 0.150f * bs, bcy + 0.015f * bs),
                new PointF(bcx - 0.020f * bs, bcy + 0.015f * bs),
                new PointF(bcx - 0.055f * bs, bcy + 0.265f * bs),
                new PointF(bcx + 0.150f * bs, bcy - 0.020f * bs),
                new PointF(bcx + 0.020f * bs, bcy - 0.020f * bs)
            };
            using (SolidBrush bb = new SolidBrush(Color.FromArgb(6, 110, 80)))
            {
                g.FillPolygon(bb, bolt);
            }

            TextRenderer.DrawText(g, "外设电量", TitleFont,
                new Rectangle(UiTheme.S(54), UiTheme.S(4), Width - UiTheme.S(60), UiTheme.S(28)),
                UiTheme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "笔记本与外设电量监控", SubFont,
                new Rectangle(UiTheme.S(55), UiTheme.S(32), Width - UiTheme.S(60), UiTheme.S(15)),
                UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            Form form = FindForm();
            if (form == null) return;
            ReleaseCapture();
            SendMessage(form.Handle, 0xA1, 0x2, 0);
        }
    }

    internal sealed class IconButton : Control
    {
        private static readonly Font IconFont = new Font("Segoe MDL2 Assets", 10f, FontStyle.Regular);
        private bool hover;
        private bool down;

        public string Glyph { get; set; }
        public Color GlyphColor { get; set; }
        public Color HoverBack { get; set; }
        public Color HoverGlyph { get; set; }

        public IconButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            TabStop = false;
            Glyph = "";
            GlyphColor = UiTheme.Muted;
            HoverBack = UiTheme.ControlHover;
            HoverGlyph = UiTheme.Text;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (hover || down)
            {
                using (SolidBrush b = new SolidBrush(HoverBack))
                {
                    g.FillEllipse(b, rect);
                }
            }
            TextRenderer.DrawText(g, Glyph ?? "", IconFont, rect, (hover || down) ? HoverGlyph : GlyphColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (down) { down = false; Invalidate(); } }
    }

    internal sealed class PillButton : Control
    {
        private static readonly Font ButtonFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
        private readonly bool primary;
        private bool hover;
        private bool down;

        public PillButton(string text, bool primary) : this(text, primary, UiTheme.Bg) { }

        public PillButton(string text, bool primary, Color surface)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = surface;
            Text = text;
            this.primary = primary;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = UiTheme.S(30);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill;
            Color border;
            Color textColor;
            if (primary)
            {
                fill = down ? UiTheme.AccentDown : (hover ? UiTheme.AccentHoverFill : UiTheme.Accent);
                border = fill;
                textColor = Color.White;
            }
            else
            {
                fill = down ? UiTheme.ControlDown : (hover ? UiTheme.ControlHover : UiTheme.Control);
                border = hover ? UiTheme.ControlBorderHover : UiTheme.Line;
                textColor = UiTheme.Text;
            }
            using (GraphicsPath path = UiTheme.RoundRect(rect, rect.Height / 2))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            TextRenderer.DrawText(g, Text ?? "", ButtonFont, rect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (down) { down = false; Invalidate(); } }
    }

    internal sealed class FlatLabel : Label
    {
        public FlatLabel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            UseCompatibleTextRendering = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (SolidBrush bg = new SolidBrush(BackColor))
            {
                g.FillRectangle(bg, ClientRectangle);
            }
            TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
            switch (TextAlign)
            {
                case ContentAlignment.TopLeft: flags |= TextFormatFlags.Top | TextFormatFlags.Left; break;
                case ContentAlignment.TopCenter: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.Top | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.TopRight: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.Top | TextFormatFlags.Right; break;
                case ContentAlignment.MiddleLeft: flags |= TextFormatFlags.Left; break;
                case ContentAlignment.MiddleCenter: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.MiddleRight: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.Right; break;
                case ContentAlignment.BottomLeft: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.Bottom | TextFormatFlags.Left; break;
                case ContentAlignment.BottomCenter: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.Bottom | TextFormatFlags.HorizontalCenter; break;
                case ContentAlignment.BottomRight: flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.Bottom | TextFormatFlags.Right; break;
            }
            if (AutoEllipsis) flags |= TextFormatFlags.EndEllipsis;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(0, 0, Width, Height), ForeColor, flags);
        }
    }

    internal sealed class PollingSettingButton : Control
    {
        private static readonly Font TitleFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
        private static readonly Font LabelFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
        private static readonly Font ValueFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
        private static readonly Font ChevronFont = new Font("Segoe MDL2 Assets", 8.5f, FontStyle.Regular);
        private int activeSeconds = 60;
        private int backgroundSeconds = 600;
        private bool hover;
        private bool down;
        private Rectangle activeHitRect;
        private Rectangle backgroundHitRect;

        public bool LastClickBackground { get; private set; }

        public int HitTestPart(Point clientPoint)
        {
            if (!ClientRectangle.Contains(clientPoint)) return -1;
            Rectangle active = activeHitRect;
            active.Inflate(UiTheme.S(3), 0);
            if (active.Contains(clientPoint)) return 0;
            Rectangle background = backgroundHitRect;
            background.Inflate(UiTheme.S(3), 0);
            if (background.Contains(clientPoint)) return 1;
            return -1;
        }

        public PollingSettingButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = UiTheme.S(32);
            AccessibleName = "轮询间隔";
        }

        public void SetValues(int active, int background)
        {
            activeSeconds = Math.Max(1, Math.Min(86400, active));
            backgroundSeconds = Math.Max(1, Math.Min(86400, background));
            Invalidate();
        }

        public void ApplyTheme()
        {
            BackColor = UiTheme.Bg;
            Invalidate();
        }

        private static int Measure(string text, Font font)
        {
            return TextRenderer.MeasureText(text, font, new Size(2000, 100), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine).Width;
        }

        private static int DrawPart(Graphics g, string text, Font font, Color color, int x, int height)
        {
            Size size = TextRenderer.MeasureText(text, font, new Size(600, height), TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, text, font, new Rectangle(x, 0, size.Width + UiTheme.S(2), height), color,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            return x + size.Width;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool active = hover || down;

            // 悬停时整行轻微高亮，提示整行都可以点击设置
            if (active)
            {
                Rectangle rowRect = new Rectangle(0, 0, Width - 1, Height - 1);
                using (GraphicsPath rowPath = UiTheme.RoundRect(rowRect, UiTheme.S(10)))
                using (SolidBrush rowBrush = new SolidBrush(UiTheme.Blend(UiTheme.Accent, UiTheme.Bg, down ? 0.14 : 0.07)))
                {
                    g.FillPath(rowBrush, rowPath);
                }
            }

            TextRenderer.DrawText(g, "轮询间隔", TitleFont, new Rectangle(0, 0, Width, Height), UiTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            string frontLabel = "前台";
            string frontValue = UiTheme.FormatDuration(activeSeconds);
            string dot = "·";
            string bgLabel = "后台";
            string bgValue = UiTheme.FormatDuration(backgroundSeconds);
            int padLeft = UiTheme.S(10);
            int padRight = UiTheme.S(9);
            int gapSmall = UiTheme.S(4);
            int gapDot = UiTheme.S(7);
            int chevronGap = UiTheme.S(3);
            int chevronW = UiTheme.S(10);
            int textW = Measure(frontLabel, LabelFont) + gapSmall + Measure(frontValue, ValueFont) +
                        gapDot + Measure(dot, LabelFont) + gapDot +
                        Measure(bgLabel, LabelFont) + gapSmall + Measure(bgValue, ValueFont);
            int pillW = padLeft + textW + chevronGap + chevronW + padRight;
            Rectangle pill = new Rectangle(Math.Max(0, Width - pillW), 0, Math.Min(Width, pillW), Height - 1);

            Color fill = down ? UiTheme.ControlDown
                : (hover ? UiTheme.Blend(UiTheme.Accent, UiTheme.Field, 0.09) : UiTheme.Field);
            Color border = active ? UiTheme.Accent : UiTheme.Line;
            using (GraphicsPath path = UiTheme.RoundRect(pill, UiTheme.S(10)))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            int x = pill.X + padLeft;
            Color labelColor = active ? UiTheme.BodyText : UiTheme.Muted;
            Color valueColor = UiTheme.Blue;
            int frontStart = x;
            x = DrawPart(g, frontLabel, LabelFont, labelColor, x, Height);
            x += gapSmall;
            x = DrawPart(g, frontValue, ValueFont, valueColor, x, Height);
            int frontEnd = x;
            activeHitRect = new Rectangle(frontStart - UiTheme.S(2), 0, frontEnd - frontStart + UiTheme.S(4), Height);
            x += gapDot;
            x = DrawPart(g, dot, LabelFont, UiTheme.Dim, x, Height);
            x += gapDot;
            int bgStart = x;
            x = DrawPart(g, bgLabel, LabelFont, labelColor, x, Height);
            x += gapSmall;
            x = DrawPart(g, bgValue, ValueFont, valueColor, x, Height);
            int bgEnd = x;
            backgroundHitRect = new Rectangle(bgStart - UiTheme.S(2), 0, bgEnd - bgStart + UiTheme.S(4), Height);

            Rectangle chevron = new Rectangle(pill.Right - padRight - chevronW, 0, chevronW, Height);
            TextRenderer.DrawText(g, "\uE76C", ChevronFont, chevron, active ? UiTheme.Accent : UiTheme.Blue,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                down = true;
                LastClickBackground = ClientRectangle.Contains(e.Location) && backgroundHitRect.Contains(e.Location);
                Invalidate();
            }
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (down) { down = false; Invalidate(); }
        }
    }

    internal sealed class ThresholdStepper : Control
    {
        private static readonly Font ValueFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
        private static readonly Font GlyphFont = new Font("Segoe MDL2 Assets", 8.5f, FontStyle.Regular);
        private int current = AlertSettings.Default;
        private int hoverZone = -1;
        private int downZone = -1;

        public event Action<int> ValueChangeRequested;
        public event EventHandler EditRequested;

        public int Value { get { return current; } }

        public ThresholdStepper()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = UiTheme.S(32);
        }

        public void SetValue(int value)
        {
            current = AlertSettings.Clamp(value);
            Invalidate();
        }

        public void ApplyTheme()
        {
            BackColor = UiTheme.Bg;
            Invalidate();
        }

        private int ZoneAt(int x)
        {
            int side = UiTheme.S(36);
            if (x < side) return 0;
            if (x >= Width - side) return 2;
            return 1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            bool active = hoverZone >= 0 || downZone >= 0;
            Color fieldFill = active ? UiTheme.Blend(UiTheme.Accent, UiTheme.Field, 0.06) : UiTheme.Field;
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(10)))
            using (SolidBrush b = new SolidBrush(fieldFill))
            using (Pen p = new Pen(active ? UiTheme.Accent : UiTheme.Line, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            int side = UiTheme.S(36);
            int midW = Width - side * 2;
            int hotZone = downZone >= 0 ? downZone : hoverZone;
            if (hotZone >= 0)
            {
                Rectangle zone = hotZone == 0
                    ? new Rectangle(UiTheme.S(2), UiTheme.S(2), side - UiTheme.S(4), Height - UiTheme.S(4))
                    : (hotZone == 2
                        ? new Rectangle(Width - side + UiTheme.S(2), UiTheme.S(2), side - UiTheme.S(4), Height - UiTheme.S(4))
                        : new Rectangle(side + UiTheme.S(2), UiTheme.S(2), midW - UiTheme.S(4), Height - UiTheme.S(4)));
                using (GraphicsPath zp = UiTheme.RoundRect(zone, UiTheme.S(8)))
                using (SolidBrush zb = new SolidBrush(UiTheme.Blend(UiTheme.Accent, UiTheme.Field, downZone >= 0 ? 0.20 : 0.13)))
                {
                    g.FillPath(zb, zp);
                }
            }

            using (Pen divider = new Pen(UiTheme.Line, 1f))
            {
                g.DrawLine(divider, side, UiTheme.S(8), side, Height - UiTheme.S(8));
                g.DrawLine(divider, Width - side, UiTheme.S(8), Width - side, Height - UiTheme.S(8));
            }

            Color glyphColor = hotZone == 0 || hotZone == 2 ? UiTheme.Accent : UiTheme.Muted;
            Rectangle minusRect = new Rectangle(0, 0, side, Height);
            Rectangle plusRect = new Rectangle(Width - side, 0, side, Height);
            TextRenderer.DrawText(g, "\uE738", GlyphFont, minusRect, glyphColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            TextRenderer.DrawText(g, "\uE710", GlyphFont, plusRect, glyphColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            Rectangle valueRect = new Rectangle(side, 0, midW, Height);
            TextRenderer.DrawText(g, current + "%", ValueFont, valueRect, UiTheme.Blue,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int zone = ZoneAt(e.X);
            if (zone != hoverZone) { hoverZone = zone; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverZone != -1 || downZone != -1) { hoverZone = -1; downZone = -1; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            downZone = ZoneAt(e.X);
            hoverZone = downZone;
            Invalidate();
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            int wasDown = downZone;
            downZone = -1;
            hoverZone = ZoneAt(e.X);
            Invalidate();
            if (wasDown < 0 || wasDown != hoverZone) return;
            if (wasDown == 0)
            {
                Action<int> h = ValueChangeRequested;
                if (h != null) h(AlertSettings.Clamp(current - 5));
            }
            else if (wasDown == 2)
            {
                Action<int> h = ValueChangeRequested;
                if (h != null) h(AlertSettings.Clamp(current + 5));
            }
            else
            {
                EventHandler h = EditRequested;
                if (h != null) h(this, EventArgs.Empty);
            }
        }
    }

    internal sealed class ThemeToggleButton : Control
    {
        private static readonly Font ButtonFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
        private static readonly Font IconFont = new Font("Segoe MDL2 Assets", 9.5f, FontStyle.Regular);
        private bool hover;
        private bool down;
        private string modeValue = "dark";
        private bool effectiveDark = true;

        public ThemeToggleButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = UiTheme.S(24);
        }

        public void SetMode(string mode, bool dark)
        {
            modeValue = string.IsNullOrEmpty(mode) ? "dark" : mode;
            effectiveDark = dark;
            Invalidate();
        }

        public void SetDark(bool dark)
        {
            effectiveDark = dark;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill = down ? UiTheme.ControlDown : (hover ? UiTheme.ControlHover : UiTheme.Control);
            Color border = hover ? UiTheme.ControlBorderHover : UiTheme.Line;
            using (GraphicsPath path = UiTheme.RoundRect(rect, rect.Height / 2))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }
            string glyph;
            string text;
            if (string.Equals(modeValue, "system", StringComparison.OrdinalIgnoreCase))
            {
                glyph = "\uE774";
                text = "跟随系统";
            }
            else if (string.Equals(modeValue, "light", StringComparison.OrdinalIgnoreCase))
            {
                glyph = "\uE706";
                text = "浅色模式";
            }
            else
            {
                glyph = "\uE708";
                text = "深色模式";
            }
            Size ts = TextRenderer.MeasureText(text, ButtonFont, new Size(200, 40), TextFormatFlags.NoPadding);
            int gw = UiTheme.S(14);
            int gap = UiTheme.S(3);
            int total = gw + gap + ts.Width;
            int sx = Math.Max(UiTheme.S(4), (Width - total) / 2);
            Rectangle gr = new Rectangle(sx, 0, gw, Height);
            TextRenderer.DrawText(g, glyph, IconFont, gr, UiTheme.Text,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            Rectangle tr = new Rectangle(sx + gw + gap, 0, ts.Width + UiTheme.S(2), Height);
            TextRenderer.DrawText(g, text, ButtonFont, tr, UiTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; down = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e) { base.OnMouseDown(e); if (e.Button == MouseButtons.Left) { down = true; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { base.OnMouseUp(e); if (down) { down = false; Invalidate(); } }
    }

    internal sealed class LanguageToggleButton : Control
    {
        private static readonly Font ButtonFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
        private bool hover;
        private bool down;
        private string language = "zh";
        private string hoverSegment = "";

        public event Action<string> LanguageSelected;

        public LanguageToggleButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            TabStop = false;
            Height = UiTheme.S(24);
        }

        public string Language { get { return language; } }

        public void SetLanguage(string lang)
        {
            language = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "zh";
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color fill = UiTheme.Control;
            Color border = hover ? UiTheme.ControlBorderHover : UiTheme.Line;
            using (GraphicsPath path = UiTheme.RoundRect(rect, rect.Height / 2))
            using (SolidBrush b = new SolidBrush(fill))
            using (Pen p = new Pen(border, 1f))
            {
                g.FillPath(b, path);
                g.DrawPath(p, path);
            }

            int pad = UiTheme.S(2);
            int half = (Width - pad * 2) / 2;
            Rectangle leftRect = new Rectangle(pad, pad, half, Height - pad * 2 - 1);
            Rectangle rightRect = new Rectangle(pad + half, pad, half, Height - pad * 2 - 1);

            DrawSegment(g, leftRect, "中文", language == "zh", hoverSegment == "zh" && down);
            DrawSegment(g, rightRect, "EN", language == "en", hoverSegment == "en" && down);
        }

        private static void DrawSegment(Graphics g, Rectangle rect, string text, bool active, bool pressed)
        {
            Color textColor;
            if (active)
            {
                Color fill = pressed ? UiTheme.AccentDown : UiTheme.Accent;
                using (GraphicsPath path = UiTheme.RoundRect(rect, rect.Height / 2))
                using (SolidBrush b = new SolidBrush(fill))
                {
                    g.FillPath(b, path);
                }
                textColor = Color.White;
            }
            else
            {
                textColor = UiTheme.Muted;
            }
            TextRenderer.DrawText(g, text, ButtonFont, rect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
        }

        private string SegmentAt(int x)
        {
            int pad = UiTheme.S(2);
            int half = (Width - pad * 2) / 2;
            return x < pad + half ? "zh" : "en";
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            hover = true;
            hoverSegment = SegmentAt(e.X);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hover = false;
            hoverSegment = "";
            down = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                down = true;
                hoverSegment = SegmentAt(e.X);
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            bool wasDown = down;
            down = false;
            Invalidate();
            if (!wasDown) return;
            string target = SegmentAt(e.X);
            if (target == language) return;
            Action<string> handler = LanguageSelected;
            if (handler != null) handler(target);
        }
    }

    internal sealed class InputBox : Control
    {
        private readonly TextBox inner;
        private bool focused;
        private bool hover;

        public event EventHandler EnterPressed;
        public event EventHandler EscapePressed;

        public string Value
        {
            get { return inner.Text; }
            set { inner.Text = value ?? ""; }
        }

        public int TextMaxLength
        {
            set { inner.MaxLength = Math.Max(1, value); }
        }

        public InputBox() : this(UiTheme.Bg) { }

        public InputBox(Color surface)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = surface;
            inner = new TextBox();
            inner.BorderStyle = BorderStyle.None;
            inner.BackColor = UiTheme.Field;
            inner.ForeColor = UiTheme.Text;
            inner.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular);
            inner.TextAlign = HorizontalAlignment.Center;
            inner.GotFocus += delegate { focused = true; Invalidate(); };
            inner.LostFocus += delegate { focused = false; Invalidate(); };
            inner.Enter += delegate { inner.SelectAll(); };
            inner.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    EventHandler h = EnterPressed;
                    if (h != null) h(this, EventArgs.Empty);
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    e.SuppressKeyPress = true;
                    EventHandler h = EscapePressed;
                    if (h != null) h(this, EventArgs.Empty);
                }
            };
            Controls.Add(inner);
            UpdateInnerBounds();
        }

        public void ApplyTheme()
        {
            inner.BackColor = UiTheme.Field;
            inner.ForeColor = UiTheme.Text;
            Invalidate();
        }

        public void SelectAllText()
        {
            inner.Focus();
            inner.SelectAll();
        }

        private void UpdateInnerBounds()
        {
            int padX = UiTheme.S(8);
            int h = inner.PreferredHeight;
            inner.SetBounds(padX, Math.Max(0, (Height - h) / 2), Math.Max(10, Width - padX * 2), h);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateInnerBounds();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(9)))
            using (SolidBrush fill = new SolidBrush(UiTheme.Field))
            {
                g.FillPath(fill, path);
                Color borderColor = focused ? UiTheme.Accent : (hover ? UiTheme.FieldHoverBorder : UiTheme.Line);
                using (Pen pen = new Pen(borderColor, Math.Max(1f, UiTheme.S(focused ? 1.6f : 1f))))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; Invalidate(); }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left) SelectAllText();
        }
    }

    internal sealed class LaptopCard : Control
    {
        private static readonly Font TitleFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
        private static readonly Font ModelFont = new Font("Microsoft YaHei UI", 14f, FontStyle.Bold);
        private static readonly Font PercentFont = new Font("Microsoft YaHei UI", 24f, FontStyle.Bold);
        private static readonly Font StatusFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);

        private LaptopInfo info;

        public event EventHandler DetailsClicked;

        public LaptopCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Height = UiTheme.S(124);
            BackColor = UiTheme.Bg;
            Cursor = Cursors.Hand;
            info = new LaptopInfo();
            Click += delegate
            {
                EventHandler h = DetailsClicked;
                if (h != null) h(this, EventArgs.Empty);
            };
        }

        public void SetInfo(LaptopInfo value)
        {
            info = value ?? new LaptopInfo();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(14)))
            using (SolidBrush fill = new SolidBrush(UiTheme.Card))
            using (Pen border = new Pen(UiTheme.CardBorder, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            int pad = UiTheme.S(18);
            TextRenderer.DrawText(g, "笔记本电池", TitleFont,
                new Rectangle(pad, UiTheme.S(12), Width - pad - UiTheme.S(150), UiTheme.S(18)),
                UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            if (info.Present && info.HealthAvailable && info.HealthPercent >= 0)
            {
                Color healthColor = info.HealthPercent >= 80 ? UiTheme.Good : (info.HealthPercent >= 60 ? UiTheme.Warn : UiTheme.Bad);
                string healthText = "健康度 " + info.HealthPercent + "% · 查看详情 ›";
                TextRenderer.DrawText(g, healthText, TitleFont,
                    new Rectangle(pad + UiTheme.S(80), UiTheme.S(12), Width - pad - UiTheme.S(80) - UiTheme.S(140), UiTheme.S(18)),
                    healthColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }

            if (!info.Present)
            {
                TextRenderer.DrawText(g, "未检测到电池", ModelFont,
                    new Rectangle(pad, UiTheme.S(36), Width - pad * 2, UiTheme.S(32)),
                    UiTheme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, "台式机或当前设备没有电池", StatusFont,
                    new Rectangle(pad, UiTheme.S(74), Width - pad * 2, UiTheme.S(22)),
                    UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                return;
            }

            string model = string.IsNullOrEmpty(info.Model) ? "笔记本电池" : info.Model;
            TextRenderer.DrawText(g, model, ModelFont,
                new Rectangle(pad, UiTheme.S(31), Width - pad - UiTheme.S(150), UiTheme.S(30)),
                UiTheme.Text, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            string percent = info.Percent >= 0 ? info.Percent.ToString() + "%" : "—";
            TextRenderer.DrawText(g, percent, PercentFont,
                new Rectangle(Width - UiTheme.S(140), UiTheme.S(6), UiTheme.S(122), UiTheme.S(42)),
                UiTheme.LevelColor(info.Percent),
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            string status = info.Charging ? "充电中" : (info.OnAc ? "已接通电源" : "使用电池");
            Color statusColor = info.Charging ? UiTheme.Good : (info.OnAc ? UiTheme.Blue : UiTheme.Warn);
            Color statusTextColor = info.Charging ? UiTheme.Good : UiTheme.Muted;
            Size statusSize = TextRenderer.MeasureText(status, StatusFont, new Size(400, 60), TextFormatFlags.NoPadding);
            Rectangle statusRect = new Rectangle(Width - pad - statusSize.Width - UiTheme.S(2), UiTheme.S(48), statusSize.Width + UiTheme.S(2), UiTheme.S(20));
            TextRenderer.DrawText(g, status, StatusFont, statusRect, statusTextColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            int dotR = UiTheme.S(3);
            int dotX = statusRect.X - UiTheme.S(10);
            int dotY = statusRect.Y + (statusRect.Height - dotR * 2) / 2;
            using (SolidBrush dot = new SolidBrush(statusColor))
            {
                g.FillEllipse(dot, dotX, dotY, dotR * 2, dotR * 2);
            }

            int barH = UiTheme.S(16);
            int barY = UiTheme.S(88);
            int barW = Width - pad * 2 - UiTheme.S(12);
            Rectangle body = new Rectangle(pad, barY, barW, barH);
            Color outlineColor = UiTheme.Line;
            using (GraphicsPath bodyPath = UiTheme.RoundRect(body, UiTheme.S(5)))
            using (SolidBrush empty = new SolidBrush(UiTheme.Track))
            using (Pen outline = new Pen(outlineColor, Math.Max(1f, UiTheme.S(1.1f))))
            {
                g.FillPath(empty, bodyPath);
                g.DrawPath(outline, bodyPath);
            }
            Rectangle terminal = new Rectangle(body.Right + UiTheme.S(3), barY + UiTheme.S(4), UiTheme.S(5), barH - UiTheme.S(8));
            using (SolidBrush t = new SolidBrush(outlineColor))
            {
                g.FillRectangle(t, terminal);
            }
            if (info.Percent >= 0)
            {
                int inset = UiTheme.S(3);
                int fillWidth = (int)Math.Round((barW - inset * 2) * Math.Max(0, Math.Min(100, info.Percent)) / 100f);
                if (fillWidth > UiTheme.S(3))
                {
                    Rectangle inner = new Rectangle(body.X + inset, body.Y + inset, fillWidth, body.Height - inset * 2);
                    using (GraphicsPath innerPath = UiTheme.RoundRect(inner, UiTheme.S(3)))
                    using (SolidBrush fill = new SolidBrush(UiTheme.LevelColor(info.Percent)))
                    {
                        g.FillPath(fill, innerPath);
                    }
                }
            }
        }
    }

    internal sealed class TabBar : Control
    {
        private static readonly Font TabFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
        private static readonly Font TabFontActive = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
        private static readonly string[] Labels = { "已连接", "未连接", "已隐藏" };

        public event Action<int> TabChanged;

        private const int HighlightAnimInterval = 16;
        private const float HighlightAnimDuration = 120f;

        private readonly int[] counts = new int[3];
        private readonly float[] highlights = new float[3];
        private readonly float[] highlightFrom = new float[3];
        private readonly Timer highlightTimer;
        private int selected;
        private int hoverIndex = -1;
        private int highlightStartTick;

        public int SelectedIndex
        {
            get { return selected; }
            set
            {
                int v = Math.Max(0, Math.Min(2, value));
                if (v == selected) return;
                selected = v;
                StartHighlightAnimation();
            }
        }

        public TabBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Height = UiTheme.S(34);
            TabStop = false;
            highlights[0] = 1f;
            highlightTimer = new Timer();
            highlightTimer.Interval = HighlightAnimInterval;
            highlightTimer.Tick += delegate { StepHighlightAnimation(); };
        }

        private void StartHighlightAnimation()
        {
            for (int i = 0; i < 3; i++) highlightFrom[i] = highlights[i];
            highlightStartTick = Environment.TickCount;
            highlightTimer.Interval = HighlightAnimInterval;
            if (!highlightTimer.Enabled) highlightTimer.Start();
            Invalidate();
        }

        private void StepHighlightAnimation()
        {
            int elapsed = unchecked(Environment.TickCount - highlightStartTick);
            float t = elapsed / HighlightAnimDuration;
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            float inv = 1f - t;
            float eased = 1f - inv * inv * inv;
            for (int i = 0; i < 3; i++)
            {
                float target = i == selected ? 1f : 0f;
                if (t >= 1f) highlights[i] = target;
                else highlights[i] = highlightFrom[i] + (target - highlightFrom[i]) * eased;
            }
            if (t >= 1f) highlightTimer.Stop();
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { highlightTimer.Stop(); highlightTimer.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }

        public void SetCounts(int connected, int disconnected, int hidden)
        {
            counts[0] = connected;
            counts[1] = disconnected;
            counts[2] = hidden;
            Invalidate();
        }

        private Rectangle SegmentRect(int index)
        {
            int pad = UiTheme.S(3);
            int gap = UiTheme.S(3);
            int segW = (Width - pad * 2 - gap * 2) / 3;
            int segH = Height - pad * 2;
            return new Rectangle(pad + index * (segW + gap), pad, segW, segH);
        }

        private int HitTest(Point p)
        {
            for (int i = 0; i < 3; i++)
            {
                if (SegmentRect(i).Contains(p)) return i;
            }
            return -1;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle bgRect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath bgPath = UiTheme.RoundRect(bgRect, UiTheme.S(11)))
            using (SolidBrush bg = new SolidBrush(UiTheme.TabTrack))
            {
                g.FillPath(bg, bgPath);
            }
            for (int i = 0; i < 3; i++)
            {
                if (i == selected) continue;
                if (i == hoverIndex)
                {
                    Rectangle r = SegmentRect(i);
                    using (GraphicsPath p = UiTheme.RoundRect(r, UiTheme.S(8)))
                    using (SolidBrush b = new SolidBrush(UiTheme.TabHover))
                    {
                        g.FillPath(b, p);
                    }
                }
            }
            for (int i = 0; i < 3; i++)
            {
                float level = highlights[i];
                if (level <= 0.001f) continue;
                if (level > 1f) level = 1f;
                Rectangle baseRect = SegmentRect(i);
                float scale = 0.97f + 0.03f * level;
                int w = Math.Max(1, (int)Math.Round(baseRect.Width * scale));
                int h = Math.Max(1, (int)Math.Round(baseRect.Height * scale));
                Rectangle pill = new Rectangle(baseRect.X + (baseRect.Width - w) / 2, baseRect.Y + (baseRect.Height - h) / 2, w, h);
                int alpha = (int)Math.Round(255f * level);
                if (alpha < 3) continue;
                using (GraphicsPath p = UiTheme.RoundRect(pill, UiTheme.S(8)))
                using (SolidBrush b = new SolidBrush(Color.FromArgb(alpha, UiTheme.Accent)))
                {
                    g.FillPath(b, p);
                }
            }
            for (int i = 0; i < 3; i++)
            {
                Rectangle r = SegmentRect(i);
                bool active = i == selected;
                string text = Labels[i] + " " + counts[i];
                TextRenderer.DrawText(g, text, active ? TabFontActive : TabFont, r, active ? Color.White : UiTheme.TabText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = HitTest(e.Location);
            if (hit != hoverIndex)
            {
                hoverIndex = hit;
                Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverIndex != -1)
            {
                hoverIndex = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int hit = HitTest(e.Location);
            if (hit < 0 || hit == selected) return;
            selected = hit;
            StartHighlightAnimation();
            Action<int> handler = TabChanged;
            if (handler != null) handler(selected);
        }
    }

    internal sealed class HiddenBanner : Control
    {
        private static readonly Font TextFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
        private static readonly Font LinkFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Bold);

        public event Action RestoreAllClicked;
        private bool hoverLink;
        private Rectangle linkRect;

        public HiddenBanner()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            Height = UiTheme.S(24);
            TabStop = false;
            linkRect = Rectangle.Empty;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            string link = "全部恢复";
            Size ls = TextRenderer.MeasureText(link, LinkFont, new Size(400, 60), TextFormatFlags.NoPadding);
            linkRect = new Rectangle(Width - ls.Width - UiTheme.S(10), 0, ls.Width + UiTheme.S(10), Height);
            Color linkColor = hoverLink ? UiTheme.AccentHover : UiTheme.Accent;
            TextRenderer.DrawText(g, link, LinkFont, new Rectangle(linkRect.X, 0, linkRect.Width - UiTheme.S(4), Height), linkColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            string text = "已隐藏的设备重新连接后仍留在本列";
            int avail = linkRect.X - UiTheme.S(4);
            if (avail > UiTheme.S(20))
            {
                TextRenderer.DrawText(g, text, TextFont, new Rectangle(0, 0, avail, Height), UiTheme.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hit = linkRect.Contains(e.Location);
            if (hit != hoverLink)
            {
                hoverLink = hit;
                Cursor = hit ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (hoverLink)
            {
                hoverLink = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && linkRect.Contains(e.Location))
            {
                Action handler = RestoreAllClicked;
                if (handler != null) handler();
            }
        }
    }

    internal sealed class DeviceRow : Control
    {
        private static readonly Font NameFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
        private static readonly Font SubFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
        private static readonly Font StatusFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
        private static readonly Font SmallFont = new Font("Microsoft YaHei UI", 7.5f, FontStyle.Regular);
        private static readonly Font GlyphFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
        private static readonly Font IconFont = new Font("Segoe MDL2 Assets", 8.5f, FontStyle.Regular);

        public event EventHandler DeleteClicked;
        public event EventHandler RestoreClicked;
        public event EventHandler RenameClicked;
        public event EventHandler ThresholdClicked;
        public event EventHandler HistoryClicked;
        public event EventHandler ResetNameClicked;
        public event Action<bool> PinToggleRequested;
        public event Action<DeviceRow> DragStarted;
        public event Action<DeviceRow, Point> DragMoved;
        public event Action<DeviceRow, bool> DragEnded;
        public event Action<int> WheelScrolled;

        private DeviceRecord record;
        private bool hiddenView;
        private bool hoverRow;
        private bool hoverDelete;
        private bool hoverEdit;
        private bool dragCandidate;
        private bool draggingSelf;
        private float pulseLevel;
        private int pulseStartTick;
        private Timer pulseTimer;
        private Point dragStartPoint;
        private Rectangle deleteRect;
        private Rectangle editRect;
        private ContextMenuStrip menu;
        private bool menuVisible;
        private ToolStripMenuItem menuReset;
        private ToolStripMenuItem menuAction;
        private ToolStripMenuItem thresholdItem;
        private ToolStripMenuItem pinItem;
        private string lastTip;

        public string DeviceId { get { return record == null ? "" : record.Id; } }
        public DeviceRecord Record { get { return record; } }
        public bool IsMenuOpen { get { return menuVisible || (menu != null && menu.Visible); } }

        public DeviceRow(DeviceRecord value)
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw |
                     ControlStyles.StandardClick | ControlStyles.StandardDoubleClick, true);
            Height = UiTheme.S(56);
            BackColor = UiTheme.Bg;
            TabStop = false;
            record = value;
            UpdateRects();
        }

        private void UpdateRects()
        {
            deleteRect = new Rectangle(Width - UiTheme.S(30), UiTheme.S(18), UiTheme.S(20), UiTheme.S(20));
            editRect = new Rectangle(Width - UiTheme.S(54), UiTheme.S(18), UiTheme.S(20), UiTheme.S(20));
        }

        public void UpdateRecord(DeviceRecord value)
        {
            record = value;
            Invalidate();
        }

        public void SetHiddenView(bool value)
        {
            if (hiddenView == value) return;
            hiddenView = value;
            Invalidate();
        }

        public void ApplyTheme()
        {
            BackColor = UiTheme.Bg;
            if (menu != null)
            {
                menu.BackColor = UiTheme.Card;
                menu.ForeColor = UiTheme.Text;
                menu.Invalidate();
            }
            Invalidate();
        }

        public void ApplyToolTip(ToolTip tip, string text)
        {
            if (tip == null) return;
            if (text == lastTip) return;
            lastTip = text;
            tip.SetToolTip(this, text);
        }

        public void SetDragging(bool value)
        {
            if (draggingSelf == value && value) { Invalidate(); return; }
            if (value)
            {
                draggingSelf = true;
                dragCandidate = false;
                hoverRow = false;
                hoverDelete = false;
                hoverEdit = false;
                Cursor = Cursors.SizeAll;
            }
            else
            {
                draggingSelf = false;
                dragCandidate = false;
                hoverRow = false;
                Cursor = Cursors.SizeAll;
            }
            Invalidate();
        }

        public void PulseHighlight()
        {
            if (pulseTimer == null)
            {
                pulseTimer = new Timer();
                pulseTimer.Interval = 16;
                pulseTimer.Tick += delegate
                {
                    int elapsed = unchecked(Environment.TickCount - pulseStartTick);
                    const int duration = 1100;
                    if (elapsed >= duration)
                    {
                        pulseLevel = 0f;
                        pulseTimer.Stop();
                    }
                    else
                    {
                        float t = elapsed / (float)duration;
                        float inv = 1f - t;
                        pulseLevel = inv * inv;
                    }
                    Invalidate();
                };
            }
            pulseStartTick = Environment.TickCount;
            pulseLevel = 1f;
            if (!pulseTimer.Enabled) pulseTimer.Start();
            Invalidate();
        }

        public void AbortDrag()
        {
            dragCandidate = false;
            draggingSelf = false;
            try { Capture = false; } catch { }
            hoverRow = false;
            Cursor = Cursors.SizeAll;
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRects();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (record == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (draggingSelf)
            {
                Rectangle shadow = new Rectangle(rect.X + UiTheme.S(1), rect.Y + UiTheme.S(4), rect.Width - UiTheme.S(2), rect.Height - UiTheme.S(2));
                using (GraphicsPath shPath = UiTheme.RoundRect(shadow, UiTheme.S(12)))
                using (SolidBrush shBrush = new SolidBrush(Color.FromArgb(UiTheme.IsDark ? 95 : 38, 0, 0, 0)))
                {
                    g.FillPath(shBrush, shPath);
                }
            }
            Color baseCard = record.Pinned
                ? UiTheme.Blend(UiTheme.Accent, UiTheme.Card, UiTheme.IsDark ? 0.10 : 0.055)
                : UiTheme.Card;
            Color hoverCard = record.Pinned
                ? UiTheme.Blend(UiTheme.Accent, UiTheme.CardHover, UiTheme.IsDark ? 0.12 : 0.07)
                : UiTheme.CardHover;
            Color cardFill = (draggingSelf || hoverRow) ? hoverCard : baseCard;
            if (pulseLevel > 0.001f && !draggingSelf)
                cardFill = UiTheme.Blend(UiTheme.Accent, cardFill, (UiTheme.IsDark ? 0.20 : 0.12) * pulseLevel);
            Color baseBorder = record.Pinned
                ? UiTheme.Blend(UiTheme.Accent, UiTheme.CardBorder, UiTheme.IsDark ? 0.30 : 0.32)
                : UiTheme.CardBorder;
            Color hoverBorder = record.Pinned
                ? UiTheme.Blend(UiTheme.Accent, UiTheme.CardBorderHover, 0.45)
                : UiTheme.CardBorderHover;
            Color borderColor = draggingSelf || pulseLevel > 0.35f ? UiTheme.Accent : (hoverRow ? hoverBorder : baseBorder);
            if (pulseLevel > 0.001f && !draggingSelf)
                borderColor = UiTheme.Blend(UiTheme.Accent, borderColor, 0.35f + 0.65f * pulseLevel);
            float borderWidth = draggingSelf ? Math.Max(1.4f, UiTheme.S(1.6f)) : (pulseLevel > 0.05f ? Math.Max(1.3f, UiTheme.S(1.5f)) : 1f);
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(12)))
            using (SolidBrush fill = new SolidBrush(cardFill))
            using (Pen border = new Pen(borderColor, borderWidth))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            if (record.Pinned)
            {
                // 置顶行标识：左侧细短强调竖条，不改动图标与文字布局
                int railW = Math.Max(2, UiTheme.S(3));
                int railH = UiTheme.S(22);
                Rectangle rail = new Rectangle(UiTheme.S(6), (Height - railH) / 2, railW, railH);
                using (GraphicsPath railPath = UiTheme.RoundRect(rail, Math.Max(1, railW / 2)))
                using (SolidBrush railBrush = new SolidBrush(UiTheme.Accent))
                {
                    g.FillPath(railBrush, railPath);
                }
            }

            Rectangle icon = new Rectangle(UiTheme.S(14), UiTheme.S(13), UiTheme.S(30), UiTheme.S(30));
            using (SolidBrush iconFill = new SolidBrush(record.Online ? UiTheme.KindColor(record.Kind) : UiTheme.IconOffline))
            {
                g.FillEllipse(iconFill, icon);
            }
            TextRenderer.DrawText(g, UiTheme.KindGlyph(record.Kind), GlyphFont, icon, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            int dotCx = icon.Right - UiTheme.S(1);
            int dotCy = icon.Bottom - UiTheme.S(1);
            int ringR = UiTheme.S(5);
            int coreR = UiTheme.S(3);
            using (SolidBrush ring = new SolidBrush(cardFill))
            {
                g.FillEllipse(ring, dotCx - ringR, dotCy - ringR, ringR * 2, ringR * 2);
            }
            using (SolidBrush core = new SolidBrush(record.Online ? UiTheme.Good : UiTheme.DotOffline))
            {
                g.FillEllipse(core, dotCx - coreR, dotCy - coreR, coreR * 2, coreR * 2);
            }

            int colRight = Width - UiTheme.S(66);
            int colW = UiTheme.S(74);
            Rectangle statusRect = new Rectangle(colRight - colW, UiTheme.S(5), colW, UiTheme.S(21));
            int nameX = UiTheme.S(52);
            int nameW = statusRect.X - nameX - UiTheme.S(6);
            if (nameW < UiTheme.S(40)) nameW = UiTheme.S(40);
            Rectangle nameRect = new Rectangle(nameX, UiTheme.S(4), nameW, UiTheme.S(21));
            Rectangle subRect = new Rectangle(nameX, UiTheme.S(24), nameW, UiTheme.S(16));

            string displayName = UiTheme.DisplayName(record);
            TextRenderer.DrawText(g, displayName, NameFont, nameRect, UiTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            string sub = UiTheme.TransportLabel(record.Via) + " · " + UiTheme.KindLabel(record.Kind);
            if (!string.IsNullOrEmpty(record.CustomName) && !string.IsNullOrEmpty(record.Name))
            {
                sub += " · 原名 " + record.Name;
            }
            TextRenderer.DrawText(g, sub, SubFont, subRect, UiTheme.Muted,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            if (!record.Online)
            {
                TextRenderer.DrawText(g, "未连接", StatusFont, statusRect, UiTheme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            else if (record.Level.HasValue)
            {
                int pct = record.Level.Value;
                string pctText = (record.Estimate ? "≈" : "") + pct.ToString() + "%";
                TextRenderer.DrawText(g, pctText, StatusFont, statusRect, UiTheme.LevelColor(pct),
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

                string subStatus = record.Charging ? "充电中" : (record.FullOnCharger ? "已充满" : "");
                if (subStatus.Length > 0)
                {
                    TextRenderer.DrawText(g, subStatus, SmallFont,
                        new Rectangle(statusRect.X, UiTheme.S(23), statusRect.Width, UiTheme.S(15)),
                        record.Charging ? UiTheme.Good : UiTheme.Muted,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                }

                Rectangle bar = new Rectangle(statusRect.Right - UiTheme.S(64), UiTheme.S(44), UiTheme.S(64), UiTheme.S(4));
                using (GraphicsPath trackPath = UiTheme.RoundRect(bar, UiTheme.S(3)))
                using (SolidBrush bg = new SolidBrush(UiTheme.Track))
                {
                    g.FillPath(bg, trackPath);
                }
                int barWidth = (int)Math.Round(bar.Width * Math.Max(0, Math.Min(100, pct)) / 100f);
                if (barWidth > 0)
                {
                    Rectangle fgRect = new Rectangle(bar.X, bar.Y, Math.Max(barWidth, UiTheme.S(4)), bar.Height);
                    using (GraphicsPath fgPath = UiTheme.RoundRect(fgRect, UiTheme.S(3)))
                    using (SolidBrush fg = new SolidBrush(UiTheme.LevelColor(pct)))
                    {
                        g.FillPath(fg, fgPath);
                    }
                }
            }
            else if (record.Charging)
            {
                TextRenderer.DrawText(g, "充电中", SmallFont, statusRect, UiTheme.Good,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            else if (record.FullOnCharger)
            {
                TextRenderer.DrawText(g, "已充满", SmallFont, statusRect, UiTheme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            else
            {
                TextRenderer.DrawText(g, "电量不可用", SmallFont, statusRect, UiTheme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }

            if (hoverEdit)
            {
                using (SolidBrush bg = new SolidBrush(UiTheme.Blend(UiTheme.Accent, UiTheme.CardHover, 0.28)))
                {
                    g.FillEllipse(bg, editRect);
                }
            }
            TextRenderer.DrawText(g, "\uE70F", IconFont, editRect, hoverEdit ? UiTheme.Blue : UiTheme.Dim,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            if (hiddenView)
            {
                Color restoreBg = hoverDelete ? UiTheme.Blend(UiTheme.Good, UiTheme.CardHover, 0.30) : UiTheme.Blend(UiTheme.Good, UiTheme.Card, 0.18);
                using (SolidBrush bg = new SolidBrush(restoreBg))
                {
                    g.FillEllipse(bg, deleteRect);
                }
                TextRenderer.DrawText(g, "\uE777", IconFont, deleteRect, UiTheme.Good,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
            else
            {
                if (hoverDelete)
                {
                    using (SolidBrush bg = new SolidBrush(UiTheme.Blend(UiTheme.Bad, UiTheme.CardHover, 0.26)))
                    {
                        g.FillEllipse(bg, deleteRect);
                    }
                }
                TextRenderer.DrawText(g, "\uE711", IconFont, deleteRect, hoverDelete ? UiTheme.Bad : UiTheme.Dim,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (draggingSelf)
            {
                Action<DeviceRow, Point> moved = DragMoved;
                if (moved != null) moved(this, PointToScreen(e.Location));
                return;
            }
            if (dragCandidate)
            {
                int dx = Math.Abs(e.X - dragStartPoint.X);
                int dy = Math.Abs(e.Y - dragStartPoint.Y);
                if (dx >= Math.Max(5, SystemInformation.DragSize.Width) || dy >= Math.Max(5, SystemInformation.DragSize.Height))
                {
                    draggingSelf = true;
                    dragCandidate = false;
                    hoverRow = false;
                    hoverDelete = false;
                    hoverEdit = false;
                    Cursor = Cursors.SizeAll;
                    Invalidate();
                    Action<DeviceRow> started = DragStarted;
                    if (started != null) started(this);
                    Action<DeviceRow, Point> moved = DragMoved;
                    if (moved != null) moved(this, PointToScreen(e.Location));
                    return;
                }
            }
            bool row = new Rectangle(0, 0, Width, Height).Contains(e.Location);
            bool del = deleteRect.Contains(e.Location);
            bool edit = editRect.Contains(e.Location);
            if (row != hoverRow || del != hoverDelete || edit != hoverEdit)
            {
                hoverRow = row;
                hoverDelete = del;
                hoverEdit = edit;
                Cursor = (del || edit) ? Cursors.Hand : (row ? Cursors.SizeAll : Cursors.Default);
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (draggingSelf) return;
            if (hoverRow || hoverDelete || hoverEdit)
            {
                hoverRow = false;
                hoverDelete = false;
                hoverEdit = false;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                if (deleteRect.Contains(e.Location))
                {
                    if (hiddenView)
                    {
                        EventHandler restore = RestoreClicked;
                        if (restore != null) restore(this, EventArgs.Empty);
                    }
                    else
                    {
                        EventHandler handler = DeleteClicked;
                        if (handler != null) handler(this, EventArgs.Empty);
                    }
                    return;
                }
                if (editRect.Contains(e.Location))
                {
                    EventHandler handler = RenameClicked;
                    if (handler != null) handler(this, EventArgs.Empty);
                    return;
                }
                dragCandidate = true;
                dragStartPoint = e.Location;
                try { Capture = true; } catch { }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (draggingSelf)
                {
                    AbortDrag();
                    Action<DeviceRow, bool> ended = DragEnded;
                    if (ended != null) ended(this, true);
                    return;
                }
                dragCandidate = false;
                ShowMenu(new Point(e.X, e.Y));
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            if (draggingSelf)
            {
                draggingSelf = false;
                dragCandidate = false;
                try { Capture = false; } catch { }
                Action<DeviceRow, bool> ended = DragEnded;
                if (ended != null) ended(this, false);
                return;
            }
            dragCandidate = false;
            try { if (Capture) Capture = false; } catch { }
        }

        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);
            if (draggingSelf && !Capture)
            {
                AbortDrag();
                Action<DeviceRow, bool> ended = DragEnded;
                if (ended != null) ended(this, true);
            }
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button != MouseButtons.Left) return;
            if (deleteRect.Contains(e.Location) || editRect.Contains(e.Location)) return;
            dragCandidate = false;
            try { Capture = false; } catch { }
            EventHandler handler = RenameClicked;
            if (handler != null) handler(this, EventArgs.Empty);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Action<int> handler = WheelScrolled;
            if (handler != null) handler(e.Delta);
        }

        private void ShowMenu(Point location)
        {
            if (menu == null)
            {
                menu = new ContextMenuStrip();
                menu.Renderer = new CleanMenuRenderer();
                menu.ShowImageMargin = false;
                menu.ShowCheckMargin = false;
                menu.BackColor = UiTheme.Card;
                menu.ForeColor = UiTheme.Text;
                menu.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
                menu.Padding = new Padding(0, UiTheme.S(4), 0, UiTheme.S(4));

                ToolStripMenuItem rename = new ToolStripMenuItem("重命名…");
                rename.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                rename.Click += delegate
                {
                    BeginInvoke(new Action(delegate
                    {
                        EventHandler h = RenameClicked;
                        if (h != null) h(this, EventArgs.Empty);
                    }));
                };
                menuReset = new ToolStripMenuItem("恢复默认名称");
                menuReset.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                menuReset.Click += delegate
                {
                    EventHandler h = ResetNameClicked;
                    if (h != null) h(this, EventArgs.Empty);
                };
                pinItem = new ToolStripMenuItem("置顶此设备");
                pinItem.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                pinItem.Click += delegate
                {
                    BeginInvoke(new Action(delegate
                    {
                        Action<bool> h = PinToggleRequested;
                        if (h != null) h(!(record != null && record.Pinned));
                    }));
                };
                thresholdItem = new ToolStripMenuItem("低电量提醒阈值…");
                thresholdItem.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                thresholdItem.Click += delegate
                {
                    BeginInvoke(new Action(delegate
                    {
                        EventHandler h = ThresholdClicked;
                        if (h != null) h(this, EventArgs.Empty);
                    }));
                };
                ToolStripMenuItem historyItem = new ToolStripMenuItem("电量历史与续航…");
                historyItem.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                historyItem.Click += delegate
                {
                    BeginInvoke(new Action(delegate
                    {
                        EventHandler h = HistoryClicked;
                        if (h != null) h(this, EventArgs.Empty);
                    }));
                };
                menuAction = new ToolStripMenuItem("隐藏此设备");
                menuAction.Padding = new Padding(UiTheme.S(6), UiTheme.S(4), UiTheme.S(20), UiTheme.S(4));
                menuAction.Click += delegate
                {
                    if (hiddenView)
                    {
                        EventHandler r = RestoreClicked;
                        if (r != null) r(this, EventArgs.Empty);
                    }
                    else
                    {
                        EventHandler d = DeleteClicked;
                        if (d != null) d(this, EventArgs.Empty);
                    }
                };
                menu.Items.Add(rename);
                menu.Items.Add(menuReset);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(pinItem);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(historyItem);
                menu.Items.Add(thresholdItem);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(menuAction);
                menu.Opening += delegate
                {
                    menuVisible = true;
                    if (menuReset != null) menuReset.Enabled = record != null && !string.IsNullOrEmpty(record.CustomName);
                    if (menuAction != null) menuAction.Text = hiddenView ? "恢复显示" : "隐藏此设备";
                    if (pinItem != null) pinItem.Text = record != null && record.Pinned ? "取消置顶" : "置顶此设备";
                    if (thresholdItem != null)
                    {
                        int effective = record != null && record.LowBatteryThreshold.HasValue
                            ? record.LowBatteryThreshold.Value
                            : AlertSettings.GlobalThreshold;
                        thresholdItem.Text = "低电量提醒阈值（当前 " + effective + "%）…";
                    }
                };
                menu.Closed += delegate { menuVisible = false; };
            }
            CleanMenuRenderer modern = menu.Renderer as CleanMenuRenderer;
            if (modern != null) modern.ApplyModernStyle(menu);
            menu.BackColor = UiTheme.Card;
            menu.ForeColor = UiTheme.Text;
            menu.Show(this, location);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (menu != null)
                {
                    try { menu.Dispose(); } catch { }
                    menu = null;
                }
                if (pulseTimer != null)
                {
                    try { pulseTimer.Stop(); pulseTimer.Dispose(); } catch { }
                    pulseTimer = null;
                }
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class BufferedPanel : Panel
    {
        public event Action<int> WheelScrolled;

        public BufferedPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.ResizeRedraw, true);
            UpdateStyles();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000; // WS_EX_COMPOSITED：整块列表子树双缓冲合成，切换/滚动不留残影
                return cp;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            Action<int> handler = WheelScrolled;
            if (handler != null) handler(e.Delta);
        }
    }

    internal sealed class SlimScrollBar : Control
    {
        private int maxScroll;
        private int viewport;
        private int value;
        private int dragOffset;
        private bool dragging;
        private bool hover;

        public event Action<int> ScrollRequested;

        public SlimScrollBar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = UiTheme.Bg;
            TabStop = false;
            Visible = false;
        }

        private int TrackPad { get { return UiTheme.S(2); } }

        private int ThumbHeight()
        {
            int trackH = Height - TrackPad * 2;
            if (trackH <= 0) return 0;
            int content = viewport + maxScroll;
            if (content <= 0) return trackH;
            int h = (int)Math.Round(trackH * (double)viewport / content);
            return Math.Max(UiTheme.S(32), Math.Min(trackH, h));
        }

        private int Travel
        {
            get { return Math.Max(0, Height - TrackPad * 2 - ThumbHeight()); }
        }

        private Rectangle ThumbRect()
        {
            int h = ThumbHeight();
            int y = TrackPad + (maxScroll <= 0 ? 0 : (int)Math.Round(Travel * (value / (double)maxScroll)));
            int w = UiTheme.S(5);
            return new Rectangle((Width - w) / 2, y, w, h);
        }

        public void Configure(int max, int view, int val)
        {
            maxScroll = Math.Max(0, max);
            viewport = Math.Max(0, view);
            if (val < 0) val = 0;
            if (val > maxScroll) val = maxScroll;
            value = val;
            bool shouldShow = maxScroll > 0 && viewport > 0;
            if (Visible != shouldShow) Visible = shouldShow;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (maxScroll <= 0) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle thumb = ThumbRect();
            Color c = (dragging || hover) ? UiTheme.ScrollThumbHover : UiTheme.ScrollThumb;
            using (GraphicsPath p = UiTheme.RoundRect(thumb, Math.Max(1, thumb.Width / 2)))
            using (SolidBrush b = new SolidBrush(c))
            {
                g.FillPath(b, p);
            }
        }

        private void UpdateFromY(int y)
        {
            int travel = Travel;
            if (travel <= 0) return;
            double ratio = (y - dragOffset - TrackPad) / (double)travel;
            if (ratio < 0) ratio = 0;
            if (ratio > 1) ratio = 1;
            int v = (int)Math.Round(ratio * maxScroll);
            if (v == value) return;
            value = v;
            Action<int> handler = ScrollRequested;
            if (handler != null) handler(value);
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hover = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hover = false; if (!dragging) Invalidate(); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || maxScroll <= 0) return;
            Rectangle thumb = ThumbRect();
            dragging = true;
            Capture = true;
            if (thumb.Contains(e.Location))
            {
                dragOffset = e.Y - thumb.Y;
            }
            else
            {
                dragOffset = thumb.Height / 2;
                UpdateFromY(e.Y);
            }
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) UpdateFromY(e.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                dragging = false;
                Capture = false;
                Invalidate();
            }
        }
    }

    internal class SafeForm : Form
    {
        private const int WM_GETMINMAXINFO = 0x0024;
        private const int WM_WINDOWPOSCHANGING = 0x0046;
        private const int WM_WINDOWPOSCHANGED = 0x0047;
        private const int WM_DISPLAYCHANGE = 0x007E;
        private const int WM_NCCALCSIZE = 0x0083;
        private const int WM_DPICHANGED = 0x02E0;

        [StructLayout(LayoutKind.Sequential)]
        private struct NativePoint
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeMinMaxInfo
        {
            public NativePoint Reserved;
            public NativePoint MaxSize;
            public NativePoint MaxPosition;
            public NativePoint MinTrackSize;
            public NativePoint MaxTrackSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeMemoryBasicInfo
        {
            public IntPtr BaseAddress;
            public IntPtr AllocationBase;
            public uint AllocationProtect;
            public UIntPtr RegionSize;
            public uint State;
            public uint Protect;
            public uint Type;
        }

        [DllImport("kernel32.dll")]
        private static extern UIntPtr VirtualQuery(IntPtr address, out NativeMemoryBasicInfo buffer, UIntPtr length);

        private static bool IsReadableMemory(IntPtr pointer, int size)
        {
            if (pointer == IntPtr.Zero || size <= 0) return false;
            long address = pointer.ToInt64();
            if (address < 0x10000) return false;
            try
            {
                NativeMemoryBasicInfo info;
                UIntPtr length = new UIntPtr((uint)Marshal.SizeOf(typeof(NativeMemoryBasicInfo)));
                if (VirtualQuery(pointer, out info, length) == UIntPtr.Zero) return false;
                if (info.State != 0x1000) return false;
                if ((info.Protect & 0x100) != 0) return false;
                uint protect = info.Protect & 0xFF;
                bool readable = protect == 0x02 || protect == 0x04 || protect == 0x08 ||
                                protect == 0x20 || protect == 0x40 || protect == 0x80;
                if (!readable) return false;
                long regionEnd = address + (long)info.RegionSize.ToUInt64();
                return regionEnd >= address + size;
            }
            catch
            {
                return false;
            }
        }

        private void HandleGetMinMaxInfo(ref Message m)
        {
            m.Result = IntPtr.Zero;
            if (!IsReadableMemory(m.LParam, Marshal.SizeOf(typeof(NativeMinMaxInfo)))) return;
            try
            {
                NativeMinMaxInfo info = (NativeMinMaxInfo)Marshal.PtrToStructure(m.LParam, typeof(NativeMinMaxInfo));
                int w = Width;
                int h = Height;
                info.MinTrackSize.X = w;
                info.MinTrackSize.Y = h;
                info.MaxTrackSize.X = w;
                info.MaxTrackSize.Y = h;
                info.MaxSize.X = w;
                info.MaxSize.Y = h;
                info.MaxPosition.X = 0;
                info.MaxPosition.Y = 0;
                Marshal.StructureToPtr(info, m.LParam, false);
            }
            catch
            {
            }
        }

        protected virtual bool FixWindowSize
        {
            get { return true; }
        }

        protected override void WndProc(ref Message m)
        {
            int msg = m.Msg;
            if (msg == WM_GETMINMAXINFO)
            {
                if (!FixWindowSize)
                {
                    DefWndProc(ref m);
                    return;
                }
                HandleGetMinMaxInfo(ref m);
                return;
            }
            // 全屏游戏/播放器切换分辨率时，系统会密集派发这些带指针结构的窗口消息。
            // 直接交给 DefWndProc，绕开 WinForms 内部对 lParam 的非托管结构读取，
            // 避免显示模式切换瞬间触发 AccessViolationException 导致整个托盘进程退出。
            if (msg == WM_WINDOWPOSCHANGING || msg == WM_WINDOWPOSCHANGED ||
                msg == WM_NCCALCSIZE || msg == WM_DPICHANGED)
            {
                DefWndProc(ref m);
                return;
            }
            if (msg == WM_DISPLAYCHANGE)
                StateStore.Log("display mode changed");
            base.WndProc(ref m);
        }
    }

    internal sealed class LowBatteryToast : SafeForm
    {
        private static readonly Font TitleFont = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
        private static readonly Font MessageFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
        private static readonly Font IconFont = new Font("Segoe MDL2 Assets", 14f, FontStyle.Regular);
        private static readonly Font CloseFont = new Font("Segoe MDL2 Assets", 8.5f, FontStyle.Regular);
        private readonly Timer autoClose;
        private readonly string titleText;
        private readonly string messageText;
        private readonly Color iconColor;
        private readonly string iconGlyph;
        private readonly int autoCloseInterval;
        private bool hoverClose;
        private Rectangle closeRect;

        public event Action OpenRequested;

        public LowBatteryToast(string title, string message)
            : this(title, message, UiTheme.Bad, "\uE7BA", 8000)
        {
        }

        public LowBatteryToast(string title, string message, Color accentColor, string glyph, int closeAfterMs)
        {
            titleText = title ?? "";
            messageText = message ?? "";
            iconColor = accentColor;
            iconGlyph = string.IsNullOrEmpty(glyph) ? "\uE73E" : glyph;
            autoCloseInterval = closeAfterMs > 0 ? closeAfterMs : 8000;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            ClientSize = new Size(UiTheme.S(344), UiTheme.S(88));
            UpdateRects();
            autoClose = new Timer();
            autoClose.Interval = autoCloseInterval;
            autoClose.Tick += delegate { autoClose.Stop(); Close(); };
            MouseEnter += delegate { autoClose.Stop(); };
            MouseLeave += delegate { hoverClose = false; Cursor = Cursors.Default; autoClose.Start(); Invalidate(); };
            Resize += delegate { UpdateRects(); ApplyRegion(); };
            ApplyRegion();
        }

        private void UpdateRects()
        {
            closeRect = new Rectangle(Width - UiTheme.S(30), UiTheme.S(8), UiTheme.S(22), UiTheme.S(22));
        }

        public void StartAutoClose()
        {
            autoClose.Start();
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x08000000 | 0x00000080;
                return cp;
            }
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(12)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiTheme.RoundRect(rect, UiTheme.S(12)))
            using (SolidBrush fill = new SolidBrush(UiTheme.Card))
            using (Pen border = new Pen(UiTheme.Line, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            int d = UiTheme.S(36);
            Rectangle icon = new Rectangle(UiTheme.S(16), (Height - d) / 2, d, d);
            using (SolidBrush b = new SolidBrush(iconColor))
            {
                g.FillEllipse(b, icon);
            }
            TextRenderer.DrawText(g, iconGlyph, IconFont, icon, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, "\uE711", CloseFont, closeRect, hoverClose ? UiTheme.Bad : UiTheme.Dim,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);

            Rectangle titleRect = new Rectangle(UiTheme.S(62), UiTheme.S(12), Width - UiTheme.S(62) - UiTheme.S(36), UiTheme.S(22));
            TextRenderer.DrawText(g, titleText, TitleFont, titleRect, UiTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            Rectangle msgRect = new Rectangle(UiTheme.S(62), UiTheme.S(36), Width - UiTheme.S(62) - UiTheme.S(14), Height - UiTheme.S(36) - UiTheme.S(8));
            TextRenderer.DrawText(g, messageText, MessageFont, msgRect, UiTheme.BodyText,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hit = closeRect.Contains(e.Location);
            if (hit != hoverClose)
            {
                hoverClose = hit;
                Cursor = Cursors.Hand;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (closeRect.Contains(e.Location))
            {
                Close();
                return;
            }
            Action handler = OpenRequested;
            if (handler != null) handler();
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            try { autoClose.Stop(); autoClose.Dispose(); } catch { }
            base.OnFormClosed(e);
        }
    }

    internal sealed class PanelForm : SafeForm
    {
        private const int FormW = 440;
        private const int FormH = 728;

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out NativeCursorPoint pt);
        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(NativeCursorPoint pt);
        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint flags);
        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

        [StructLayout(LayoutKind.Sequential)]
        private struct NativeCursorPoint
        {
            public int X;
            public int Y;
        }

        private readonly Panel listPanel;
        private readonly TitleBar titleBar;
        private readonly IconButton refreshButton;
        private readonly IconButton closeButton;
        private readonly Label footerLabel;
        private readonly System.Windows.Forms.Timer deviceDebounce;
        private readonly System.Windows.Forms.Timer lightDismissTimer;
        private int lightDismissSuspend;
        private bool lightLeftWasDown;
        private bool lightRightWasDown;
        private int shownTick;
        private readonly LaptopCard laptopCard;
        private readonly TabBar tabBar;
        private readonly HiddenBanner hiddenBanner;
        private readonly SlimScrollBar scrollBar;
        private readonly Label emptyLabel;
        private readonly List<DeviceRow> orderedRows;
        private readonly Dictionary<string, DeviceRow> deviceRows;
        private readonly PollingSettingButton pollButton;
        private readonly ThresholdStepper thresholdStepper;
        private readonly Label lowLabel;
        private readonly Label lowHintLabel;
        private readonly ThemeToggleButton themeButton;
        private readonly LanguageToggleButton langButton;
        private readonly ToolTip rowTip;
        private readonly Panel dropIndicator;
        private readonly System.Windows.Forms.Timer dragScrollTimer;
        private readonly int rowHeight;
        private readonly int rowGap;
        private int listContentTop;
        private DeviceRow dragRow;
        private List<DeviceRow> dragOriginalOrder;
        private int dragOffsetY;
        private int lastDragListY;
        private bool pendingDataDuringDrag;
        private int scrollY;
        private int contentHeight;
        private int maxScroll;
        private int activeTab;
        private LaptopInfo lastLaptop;
        private List<DeviceRecord> lastRecords;
        private string lastError;
        private bool lastAdminNeeded;
        private DateTime lastUpdated;
        private int lastHiddenCount;
        private int globalThreshold = AlertSettings.Default;

        public event Action RefreshRequested;
        public event Action<string> DeviceDeleteRequested;
        public event Action<string> DeviceRestoreRequested;
        public event Action<string, string> DeviceRenameRequested;
        public event Action RestoreHiddenRequested;
        public event Action CloseRequested;
        public event Action<bool> PollingSettingsRequested;
        public event Action GlobalThresholdDialogRequested;
        public event Action<int> LowThresholdRequested;
        public event Action<string, int?> DeviceThresholdRequested;
        public event Action<string> DeviceHistoryRequested;
        public event Action<string, bool> DevicePinRequested;
        public event Action<List<string>> DeviceReorderRequested;
        public event Action BatteryHealthRequested;
        public event Action ThemeToggleRequested;
        public event Action<string> NameLanguageRequested;
        public event Action LightDismissed;

        public PanelForm()
        {
            deviceDebounce = new System.Windows.Forms.Timer();
            deviceDebounce.Interval = 1200;
            deviceDebounce.Tick += delegate
            {
                deviceDebounce.Stop();
                Action handler = RefreshRequested;
                if (handler != null) handler();
            };
            dragScrollTimer = new System.Windows.Forms.Timer();
            dragScrollTimer.Interval = 30;
            dragScrollTimer.Tick += delegate { OnDragScrollTick(); };
            lightDismissTimer = new System.Windows.Forms.Timer();
            lightDismissTimer.Interval = 35;
            lightDismissTimer.Tick += delegate { CheckLightDismiss(); };

            rowHeight = UiTheme.S(56);
            rowGap = UiTheme.S(6);
            activeTab = 0;
            lastLaptop = new LaptopInfo();
            lastRecords = new List<DeviceRecord>();
            lastError = "";
            lastUpdated = DateTime.MinValue;

            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Bg;
            DoubleBuffered = true;
            MaximizeBox = false;
            MinimizeBox = false;
            Text = "外设电量";

            int formW = FormW;
            int formH = FormH;
            try
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                int maxH = (int)Math.Floor((wa.Height - UiTheme.S(16)) / (double)UiTheme.Scale);
                int maxW = (int)Math.Floor((wa.Width - UiTheme.S(16)) / (double)UiTheme.Scale);
                if (formH > maxH) formH = maxH;
                if (formW > maxW) formW = maxW;
            }
            catch { }
            if (formH < 560) formH = 560;
            Size = new Size(UiTheme.S(formW), UiTheme.S(formH));
            MinimumSize = Size;
            MaximumSize = Size;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);

            titleBar = new TitleBar();
            titleBar.Location = new Point(0, 0);
            titleBar.Size = new Size(Width - UiTheme.S(104), UiTheme.S(54));
            Controls.Add(titleBar);

            refreshButton = new IconButton();
            refreshButton.Glyph = "\uE72C";
            refreshButton.GlyphColor = UiTheme.Muted;
            refreshButton.HoverBack = UiTheme.IconHoverBg;
            refreshButton.HoverGlyph = UiTheme.Text;
            refreshButton.Location = new Point(Width - UiTheme.S(92), UiTheme.S(12));
            refreshButton.Size = new Size(UiTheme.S(30), UiTheme.S(30));
            refreshButton.Click += delegate { Action handler = RefreshRequested; if (handler != null) handler(); };
            Controls.Add(refreshButton);

            closeButton = new IconButton();
            closeButton.Glyph = "\uE711";
            closeButton.GlyphColor = UiTheme.Muted;
            closeButton.HoverBack = UiTheme.CloseHoverBg;
            closeButton.HoverGlyph = UiTheme.CloseHoverGlyph;
            closeButton.Location = new Point(Width - UiTheme.S(54), UiTheme.S(12));
            closeButton.Size = new Size(UiTheme.S(30), UiTheme.S(30));
            closeButton.Click += delegate { Action handler = CloseRequested; if (handler != null) handler(); };
            Controls.Add(closeButton);

            langButton = new LanguageToggleButton();
            langButton.Location = new Point(Width - UiTheme.S(104) - UiTheme.S(80), UiTheme.S(15));
            langButton.Size = new Size(UiTheme.S(80), UiTheme.S(24));
            langButton.SetLanguage("zh");
            langButton.LanguageSelected += delegate(string lang)
            {
                Action<string> handler = NameLanguageRequested;
                if (handler != null) handler(lang);
            };
            Controls.Add(langButton);
            langButton.BringToFront();

            laptopCard = new LaptopCard();
            laptopCard.Location = new Point(UiTheme.S(14), UiTheme.S(58));
            laptopCard.Size = new Size(Width - UiTheme.S(28), UiTheme.S(124));
            laptopCard.DetailsClicked += delegate
            {
                Action handler = BatteryHealthRequested;
                if (handler != null) handler();
            };
            Controls.Add(laptopCard);

            tabBar = new TabBar();
            tabBar.Location = new Point(UiTheme.S(14), UiTheme.S(190));
            tabBar.Size = new Size(Width - UiTheme.S(28), UiTheme.S(34));
            tabBar.TabChanged += delegate(int index)
            {
                if (dragRow != null) CancelActiveDrag();
                activeTab = index;
                scrollY = 0;
                ReapplyData();
            };
            Controls.Add(tabBar);

            int listTop = UiTheme.S(232);
            int listBottom = Height - UiTheme.S(126);
            listPanel = new BufferedPanel();
            listPanel.BackColor = UiTheme.Bg;
            listPanel.Location = new Point(UiTheme.S(12), listTop);
            listPanel.Size = new Size(Width - UiTheme.S(24), listBottom - listTop);
            listPanel.TabStop = false;
            ((BufferedPanel)listPanel).WheelScrolled += delegate(int delta) { HandleWheel(delta); };
            Controls.Add(listPanel);

            hiddenBanner = new HiddenBanner();
            hiddenBanner.Location = new Point(UiTheme.S(4), UiTheme.S(2));
            hiddenBanner.Size = new Size(listPanel.Width - UiTheme.S(8), UiTheme.S(24));
            hiddenBanner.Visible = false;
            hiddenBanner.RestoreAllClicked += delegate
            {
                Action handler = RestoreHiddenRequested;
                if (handler != null) handler();
            };
            listPanel.Controls.Add(hiddenBanner);

            scrollBar = new SlimScrollBar();
            scrollBar.Location = new Point(listPanel.Right - UiTheme.S(15), listTop + UiTheme.S(2));
            scrollBar.Size = new Size(UiTheme.S(15), listPanel.Height - UiTheme.S(4));
            scrollBar.ScrollRequested += delegate(int value) { SetScroll(value); };
            Controls.Add(scrollBar);
            scrollBar.BringToFront();

            emptyLabel = new Label();
            emptyLabel.Text = "";
            emptyLabel.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            emptyLabel.ForeColor = UiTheme.Muted;
            emptyLabel.BackColor = UiTheme.Bg;
            emptyLabel.AutoSize = false;
            emptyLabel.TextAlign = ContentAlignment.MiddleCenter;
            emptyLabel.Location = new Point(UiTheme.S(10), UiTheme.S(40));
            emptyLabel.Size = new Size(listPanel.Width - UiTheme.S(32), UiTheme.S(120));
            emptyLabel.Visible = false;
            listPanel.Controls.Add(emptyLabel);
            dropIndicator = new Panel();
            dropIndicator.BackColor = UiTheme.Accent;
            dropIndicator.Visible = false;
            dropIndicator.Size = new Size(UiTheme.S(10), UiTheme.S(3));
            listPanel.Controls.Add(dropIndicator);
            deviceRows = new Dictionary<string, DeviceRow>(StringComparer.OrdinalIgnoreCase);
            orderedRows = new List<DeviceRow>();
            rowTip = new ToolTip();
            rowTip.BackColor = UiTheme.TooltipBg;
            rowTip.ForeColor = UiTheme.Text;
            if (langButton != null) rowTip.SetToolTip(langButton, "一键切换中文 / 英文名称显示\n也可以点击左侧“中文”或右侧“EN”手动选择");

            footerLabel = new FlatLabel();
            footerLabel.Text = "";
            footerLabel.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            footerLabel.ForeColor = UiTheme.Muted;
            footerLabel.BackColor = UiTheme.Bg;
            footerLabel.AutoSize = false;
            footerLabel.Location = new Point(UiTheme.S(18), Height - UiTheme.S(29));
            footerLabel.Size = new Size(Width - UiTheme.S(36) - UiTheme.S(102), UiTheme.S(20));
            footerLabel.TextAlign = ContentAlignment.MiddleLeft;
            footerLabel.AutoEllipsis = true;
            Controls.Add(footerLabel);
            footerLabel.BringToFront();

            themeButton = new ThemeToggleButton();
            themeButton.Location = new Point(Width - UiTheme.S(16) - UiTheme.S(88), Height - UiTheme.S(32));
            themeButton.Size = new Size(UiTheme.S(88), UiTheme.S(24));
            themeButton.SetMode(UiTheme.IsDark ? "dark" : "light", UiTheme.IsDark);
            themeButton.Click += delegate
            {
                Action handler = ThemeToggleRequested;
                if (handler != null) handler();
            };
            Controls.Add(themeButton);
            themeButton.BringToFront();

            int pollY = Height - UiTheme.S(110);

            pollButton = new PollingSettingButton();
            pollButton.Location = new Point(UiTheme.S(18), pollY);
            pollButton.Size = new Size(Width - UiTheme.S(36), UiTheme.S(32));
            pollButton.SetValues(60, 600);
            pollButton.Click += delegate
            {
                Action<bool> handler = PollingSettingsRequested;
                if (handler != null) handler(pollButton.LastClickBackground);
            };
            Controls.Add(pollButton);
            rowTip.SetToolTip(pollButton, "轮询间隔可分别设置：前台运行时 / 后台运行时（1–86400 秒）\n点击对应数值可直接定位到那一项；设备接入或断开时仍会立即刷新");

            int lowY = Height - UiTheme.S(70);

            lowLabel = new FlatLabel();
            lowLabel.Text = "低电量提醒";
            lowLabel.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            lowLabel.ForeColor = UiTheme.Text;
            lowLabel.BackColor = UiTheme.Bg;
            lowLabel.AutoSize = false;
            lowLabel.Location = new Point(UiTheme.S(18), lowY);
            lowLabel.Size = new Size(UiTheme.S(90), UiTheme.S(32));
            lowLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(lowLabel);

            lowHintLabel = new FlatLabel();
            lowHintLabel.Text = "全局默认 · 右键设备可单独设置";
            lowHintLabel.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            lowHintLabel.ForeColor = UiTheme.Muted;
            lowHintLabel.BackColor = UiTheme.Bg;
            lowHintLabel.AutoSize = false;
            lowHintLabel.AutoEllipsis = true;
            lowHintLabel.Location = new Point(UiTheme.S(112), lowY);
            lowHintLabel.Size = new Size(UiTheme.S(170), UiTheme.S(32));
            lowHintLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(lowHintLabel);

            thresholdStepper = new ThresholdStepper();
            thresholdStepper.Location = new Point(Width - UiTheme.S(18) - UiTheme.S(134), lowY);
            thresholdStepper.Size = new Size(UiTheme.S(134), UiTheme.S(32));
            thresholdStepper.SetValue(AlertSettings.Default);
            thresholdStepper.ValueChangeRequested += delegate(int value)
            {
                Action<int> handler = LowThresholdRequested;
                if (handler != null) handler(value);
            };
            thresholdStepper.EditRequested += delegate
            {
                Action handler = GlobalThresholdDialogRequested;
                if (handler != null) handler();
            };
            Controls.Add(thresholdStepper);
            rowTip.SetToolTip(thresholdStepper, "低电量提醒阈值：点击 − / + 以 5% 调整\n点击中间数值可精确输入（1–100%）\n对所有外设生效；右键单个设备可单独设置");

            KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Escape) Hide();
            };
            VisibleChanged += delegate
            {
                if (Visible)
                {
                    lightLeftWasDown = IsMouseKeyDown(0x01);
                    lightRightWasDown = IsMouseKeyDown(0x02);
                    shownTick = Environment.TickCount;
                    lightDismissTimer.Start();
                }
                else
                {
                    lightDismissTimer.Stop();
                }
            };
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        public void SuspendLightDismiss()
        {
            lightDismissSuspend++;
        }

        public void ResumeLightDismiss()
        {
            if (lightDismissSuspend > 0) lightDismissSuspend--;
        }

        private static bool IsMouseKeyDown(int vKey)
        {
            try { return (GetAsyncKeyState(vKey) & 0x8000) != 0; }
            catch { return false; }
        }

        private bool IsAnyRowMenuOpen()
        {
            if (orderedRows == null) return false;
            foreach (DeviceRow row in orderedRows)
            {
                if (row != null && row.IsMenuOpen) return true;
            }
            return false;
        }

        private bool IsOwnedUiHandle(IntPtr hit)
        {
            if (hit == IntPtr.Zero) return false;
            if (hit == Handle) return true;
            try { if (IsChild(Handle, hit)) return true; } catch { }
            IntPtr root = hit;
            try
            {
                IntPtr ancestor = GetAncestor(hit, 2);
                if (ancestor != IntPtr.Zero) root = ancestor;
            }
            catch { }
            if (root == Handle) return true;
            try
            {
                uint pid;
                GetWindowThreadProcessId(root, out pid);
                if (pid != (uint)System.Diagnostics.Process.GetCurrentProcess().Id) return false;
                Control ctl = Control.FromHandle(root);
                if (ctl == null) return false;
                if (ctl is ToolStripDropDown) return true;
                Form form = ctl as Form;
                if (form != null)
                {
                    Form owner = form;
                    while (owner != null)
                    {
                        if (ReferenceEquals(owner, this)) return true;
                        owner = owner.Owner;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void CheckLightDismiss()
        {
            if (!Visible || IsDisposed || lightDismissSuspend > 0 || dragRow != null) return;
            bool left = IsMouseKeyDown(0x01);
            bool right = IsMouseKeyDown(0x02);
            bool newDown = (left && !lightLeftWasDown) || (right && !lightRightWasDown);
            lightLeftWasDown = left;
            lightRightWasDown = right;
            if (!newDown) return;
            NativeCursorPoint pt;
            if (!GetCursorPos(out pt)) return;
            IntPtr hit = WindowFromPoint(pt);
            // 点击面板本身、子控件、所属对话框或弹出菜单都视为“内部”；
            // 点击面板外部（包括桌面、任务栏、其他程序）则立即收起面板。
            if (IsOwnedUiHandle(hit)) return;
            HideFromLightDismiss();
        }

        private void CheckDeactivationDismiss()
        {
            if (!Visible || IsDisposed || lightDismissSuspend > 0 || dragRow != null) return;
            if (unchecked(Environment.TickCount - shownTick) >= 0 && unchecked(Environment.TickCount - shownTick) < 300) return;
            if (IsAnyRowMenuOpen()) return;
            try
            {
                Form active = Form.ActiveForm;
                if (active != null)
                {
                    if (ReferenceEquals(active, this)) return;
                    Form owner = active;
                    while (owner != null)
                    {
                        if (ReferenceEquals(owner, this)) return;
                        owner = owner.Owner;
                    }
                }
            }
            catch { }
            HideFromLightDismiss();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            if (!Visible || IsDisposed) return;
            try { BeginInvoke(new Action(delegate { CheckDeactivationDismiss(); })); }
            catch { }
        }

        private void HideFromLightDismiss()
        {
            if (!Visible || IsDisposed) return;
            if (dragRow != null) CancelActiveDrag();
            try { Hide(); } catch { return; }
            Action handler = LightDismissed;
            if (handler != null)
            {
                try { handler(); } catch { }
            }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // WS_EX_COMPOSITED：主面板首次显示时整棵控件树离屏合成后再一次呈现，避免标题栏、卡片、标签与列表逐块刷出
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        public void SetLowThresholdDisplay(int value)
        {
            value = AlertSettings.Clamp(value);
            globalThreshold = value;
            if (thresholdStepper != null) thresholdStepper.SetValue(value);
        }

        public void SetThemeDisplay(bool dark)
        {
            if (themeButton != null) themeButton.SetMode(dark ? "dark" : "light", dark);
        }

        public void SetThemeDisplay(string mode, bool effectiveDark)
        {
            if (themeButton != null) themeButton.SetMode(mode, effectiveDark);
        }

        public void SetNameLanguageDisplay(string lang)
        {
            if (langButton != null) langButton.SetLanguage(lang);
        }

        public void ApplyTheme()
        {
            BackColor = UiTheme.Bg;
            titleBar.BackColor = UiTheme.Bg;
            refreshButton.BackColor = UiTheme.Bg;
            refreshButton.GlyphColor = UiTheme.Muted;
            refreshButton.HoverBack = UiTheme.IconHoverBg;
            refreshButton.HoverGlyph = UiTheme.Text;
            closeButton.BackColor = UiTheme.Bg;
            closeButton.GlyphColor = UiTheme.Muted;
            closeButton.HoverBack = UiTheme.CloseHoverBg;
            closeButton.HoverGlyph = UiTheme.CloseHoverGlyph;
            laptopCard.BackColor = UiTheme.Bg;
            tabBar.BackColor = UiTheme.Bg;
            hiddenBanner.BackColor = UiTheme.Bg;
            listPanel.BackColor = UiTheme.Bg;
            scrollBar.BackColor = UiTheme.Bg;
            emptyLabel.BackColor = UiTheme.Bg;
            emptyLabel.ForeColor = UiTheme.Muted;
            footerLabel.BackColor = UiTheme.Bg;
            footerLabel.ForeColor = string.IsNullOrEmpty(lastError) ? UiTheme.Muted : UiTheme.Bad;
            pollButton.ApplyTheme();
            lowLabel.BackColor = UiTheme.Bg;
            lowLabel.ForeColor = UiTheme.Text;
            lowHintLabel.BackColor = UiTheme.Bg;
            lowHintLabel.ForeColor = UiTheme.Muted;
            thresholdStepper.ApplyTheme();
            themeButton.BackColor = UiTheme.Bg;
            langButton.BackColor = UiTheme.Bg;
            langButton.Invalidate();
            rowTip.BackColor = UiTheme.TooltipBg;
            rowTip.ForeColor = UiTheme.Text;
            if (dropIndicator != null) dropIndicator.BackColor = UiTheme.Accent;
            foreach (DeviceRow row in deviceRows.Values) row.ApplyTheme();
            Invalidate(true);
        }

        public void SetPollSecondsDisplay(int seconds, int backgroundSeconds)
        {
            if (seconds < 1) seconds = 1;
            if (seconds > 86400) seconds = 86400;
            if (backgroundSeconds < 1) backgroundSeconds = 1;
            if (backgroundSeconds > 86400) backgroundSeconds = 86400;
            if (pollButton != null) pollButton.SetValues(seconds, backgroundSeconds);
        }

        public int HitTestPollPart(Point screenPoint)
        {
            if (pollButton == null) return -1;
            return pollButton.HitTestPart(pollButton.PointToClient(screenPoint));
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);
            if (m.Msg == 0x0219) NotifyDeviceChanged();
        }

        public void NotifyDeviceChanged()
        {
            if (deviceDebounce == null) return;
            deviceDebounce.Stop();
            deviceDebounce.Start();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (deviceDebounce != null)
                {
                    try { deviceDebounce.Stop(); deviceDebounce.Dispose(); } catch { }
                }
                if (lightDismissTimer != null)
                {
                    try { lightDismissTimer.Stop(); lightDismissTimer.Dispose(); } catch { }
                }
                if (rowTip != null)
                {
                    try { rowTip.Dispose(); } catch { }
                }
                if (dragScrollTimer != null)
                {
                    try { dragScrollTimer.Stop(); dragScrollTimer.Dispose(); } catch { }
                }
            }
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.Line, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
            using (Pen divider = new Pen(UiTheme.Divider, 1f))
            {
                e.Graphics.DrawLine(divider, UiTheme.S(18), Height - UiTheme.S(122), Width - UiTheme.S(18), Height - UiTheme.S(122));
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            try
            {
                Point pt = PointToClient(Cursor.Position);
                if (listPanel.Bounds.Contains(pt)) HandleWheel(e.Delta);
            }
            catch { }
        }

        private void HandleWheel(int delta)
        {
            if (maxScroll <= 0 || delta == 0) return;
            int steps = delta / 120;
            if (steps == 0) steps = delta > 0 ? 1 : -1;
            SetScroll(scrollY - steps * UiTheme.S(76));
        }

        private void SetScroll(int value)
        {
            if (value < 0) value = 0;
            if (value > maxScroll) value = maxScroll;
            if (value == scrollY)
            {
                LayoutRows();
                if (dragRow != null) ApplyDragLayout();
                return;
            }
            scrollY = value;
            LayoutRows();
            if (dragRow != null) ApplyDragLayout();
        }

        private int ListViewportHeight
        {
            get { return Math.Max(1, listPanel.ClientSize.Height - listContentTop); }
        }

        private void LayoutRows()
        {
            int step = rowHeight + rowGap;
            for (int i = 0; i < orderedRows.Count; i++)
            {
                DeviceRow row = orderedRows[i];
                if (dragRow != null && ReferenceEquals(row, dragRow)) continue;
                row.Location = new Point(0, listContentTop + i * step - scrollY);
            }
            if (scrollBar != null)
            {
                scrollBar.Configure(maxScroll, ListViewportHeight, scrollY);
            }
        }

        private void HandleRowDragStarted(DeviceRow row)
        {
            if (row == null || row.Record == null || dragRow != null) return;
            if (orderedRows.IndexOf(row) < 0) return;
            dragRow = row;
            pendingDataDuringDrag = false;
            dragOriginalOrder = new List<DeviceRow>(orderedRows);
            Point lp = listPanel.PointToClient(Cursor.Position);
            dragOffsetY = lp.Y - row.Top;
            lastDragListY = lp.Y;
            try { Activate(); } catch { }
            row.SetDragging(true);
            dropIndicator.BackColor = UiTheme.Accent;
            dropIndicator.Visible = true;
            LayoutRows();
            dragScrollTimer.Start();
            UpdateDragTarget(Cursor.Position);
        }

        private void HandleRowDragMoved(DeviceRow row, Point screenPoint)
        {
            if (dragRow == null || !ReferenceEquals(dragRow, row)) return;
            UpdateDragTarget(screenPoint);
        }

        private void HandleRowDragEnded(DeviceRow row, bool canceled)
        {
            if (dragRow == null || !ReferenceEquals(dragRow, row)) return;
            DeviceRow dragged = dragRow;
            dragScrollTimer.Stop();
            dropIndicator.Visible = false;
            dragged.SetDragging(false);
            bool changed = false;
            if (canceled)
            {
                if (dragOriginalOrder != null)
                {
                    orderedRows.Clear();
                    orderedRows.AddRange(dragOriginalOrder);
                }
            }
            else if (dragOriginalOrder != null && dragOriginalOrder.Count == orderedRows.Count)
            {
                for (int i = 0; i < orderedRows.Count; i++)
                {
                    if (!ReferenceEquals(dragOriginalOrder[i], orderedRows[i]))
                    {
                        changed = true;
                        break;
                    }
                }
            }
            dragRow = null;
            dragOriginalOrder = null;
            bool hadPending = pendingDataDuringDrag;
            pendingDataDuringDrag = false;
            LayoutRows();
            Action<List<string>> handler = null;
            if (changed)
            {
                List<string> ids = new List<string>();
                foreach (DeviceRow r in orderedRows)
                {
                    if (r != null && !string.IsNullOrEmpty(r.DeviceId)) ids.Add(r.DeviceId);
                }
                handler = DeviceReorderRequested;
                if (handler != null) handler(ids);
            }
            if (hadPending && !(changed && handler != null)) ReapplyData();
        }

        private void CancelActiveDrag()
        {
            if (dragRow == null) return;
            DeviceRow row = dragRow;
            row.AbortDrag();
            HandleRowDragEnded(row, true);
        }

        private void UpdateDragTarget(Point screenPoint)
        {
            if (dragRow == null) return;
            int count = orderedRows.Count;
            if (count <= 0) return;
            Point lp = listPanel.PointToClient(screenPoint);
            lastDragListY = lp.Y;
            int step = rowHeight + rowGap;
            double center = lp.Y - listContentTop - dragOffsetY + rowHeight / 2.0;
            int raw = (int)Math.Round((center + scrollY - rowHeight / 2.0) / step);
            if (raw < 0) raw = 0;
            if (raw > count - 1) raw = count - 1;
            int minIndex, maxIndex;
            GetAllowedDragRange(dragRow, out minIndex, out maxIndex);
            if (raw < minIndex) raw = minIndex;
            if (raw > maxIndex) raw = maxIndex;
            int oldIndex = orderedRows.IndexOf(dragRow);
            if (oldIndex >= 0 && raw != oldIndex)
            {
                orderedRows.RemoveAt(oldIndex);
                if (raw > orderedRows.Count) raw = orderedRows.Count;
                orderedRows.Insert(raw, dragRow);
            }
            ApplyDragLayout();
        }

        private void GetAllowedDragRange(DeviceRow row, out int minIndex, out int maxIndex)
        {
            int count = orderedRows.Count;
            int pinnedCount = 0;
            for (int i = 0; i < count; i++)
            {
                DeviceRow r = orderedRows[i];
                if (r != null && r.Record != null && r.Record.Pinned) pinnedCount++;
            }
            if (row != null && row.Record != null && row.Record.Pinned)
            {
                minIndex = 0;
                maxIndex = Math.Max(0, pinnedCount - 1);
            }
            else
            {
                minIndex = pinnedCount;
                maxIndex = Math.Max(minIndex, count - 1);
            }
            if (minIndex < 0) minIndex = 0;
            if (maxIndex > count - 1) maxIndex = count - 1;
            if (maxIndex < minIndex) maxIndex = minIndex;
        }

        private void ApplyDragLayout()
        {
            if (dragRow == null) return;
            int step = rowHeight + rowGap;
            for (int i = 0; i < orderedRows.Count; i++)
            {
                DeviceRow row = orderedRows[i];
                if (ReferenceEquals(row, dragRow)) continue;
                row.Location = new Point(0, listContentTop + i * step - scrollY);
            }
            int dragIndex = orderedRows.IndexOf(dragRow);
            if (dragIndex < 0) dragIndex = 0;
            int slotTop = listContentTop + dragIndex * step - scrollY;
            int rowW = Math.Max(UiTheme.S(80), dragRow.Width - UiTheme.S(20));
            dropIndicator.Bounds = new Rectangle(UiTheme.S(10), slotTop - UiTheme.S(2), rowW, Math.Max(3, UiTheme.S(3)));
            dropIndicator.Visible = true;
            dropIndicator.BringToFront();

            int floatTop = lastDragListY - dragOffsetY;
            int minTop = listContentTop - rowHeight / 3;
            int maxTop = listPanel.ClientSize.Height - rowHeight + rowHeight / 3;
            if (floatTop < minTop) floatTop = minTop;
            if (floatTop > maxTop) floatTop = maxTop;
            dragRow.Location = new Point(0, floatTop);
            dragRow.BringToFront();
            if (hiddenBanner != null && hiddenBanner.Visible) hiddenBanner.BringToFront();
        }

        private void OnDragScrollTick()
        {
            if (dragRow == null)
            {
                dragScrollTimer.Stop();
                return;
            }
            if (maxScroll <= 0) return;
            Point lp = listPanel.PointToClient(Cursor.Position);
            int margin = UiTheme.S(28);
            int speed = Math.Max(6, UiTheme.S(8));
            int delta = 0;
            if (lp.Y < listContentTop + margin) delta = -speed;
            else if (lp.Y > listPanel.ClientSize.Height - margin) delta = speed;
            if (delta == 0) return;
            int before = scrollY;
            SetScroll(scrollY + delta);
            if (scrollY != before) UpdateDragTarget(Cursor.Position);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && dragRow != null)
            {
                CancelActiveDrag();
                e.Handled = true;
                e.SuppressKeyPress = true;
                return;
            }
            base.OnKeyDown(e);
        }

        private void HandleRenameRequested(DeviceRow row)
        {
            DeviceRecord r = row == null ? null : row.Record;
            if (r == null) return;
            string current = UiTheme.DisplayName(r);
            SuspendLightDismiss();
            try
            {
                using (RenameDialog dialog = new RenameDialog(current, r.Name))
                {
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        Action<string, string> handler = DeviceRenameRequested;
                        if (handler != null) handler(r.Id, dialog.NewName);
                    }
                }
            }
            finally
            {
                ResumeLightDismiss();
            }
        }

        private void HandleThresholdRequested(DeviceRow row)
        {
            DeviceRecord r = row == null ? null : row.Record;
            if (r == null) return;
            string subtitle = UiTheme.DisplayName(r) + " · 留空或填 0 跟随全局（当前 " + globalThreshold + "%）";
            SuspendLightDismiss();
            try
            {
                using (ThresholdDialog dialog = new ThresholdDialog("低电量提醒阈值", subtitle, r.LowBatteryThreshold, true, globalThreshold))
                {
                    if (dialog.ShowLight(this) == DialogResult.OK)
                    {
                        Action<string, int?> handler = DeviceThresholdRequested;
                        if (handler != null) handler(r.Id, dialog.Threshold);
                    }
                }
            }
            finally
            {
                ResumeLightDismiss();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.WindowsShutDown || e.CloseReason == CloseReason.TaskManagerClosing)
            {
                ShutdownSignal.Notify();
                try { CollectorBridge.SignalExit(); } catch { }
                if (dragRow != null) CancelActiveDrag();
                base.OnFormClosing(e);
                return;
            }
            e.Cancel = true;
            if (dragRow != null) CancelActiveDrag();
            Hide();
        }

        public void ShowNearTray()
        {
            if (dragRow != null) CancelActiveDrag();
            // 在显示窗口前一次性完成滚动归零与列表布局，避免窗口出现后控件跳动、二次重绘造成割裂感
            scrollY = 0;
            LayoutRows();
            Screen screen = Screen.PrimaryScreen;
            Rectangle wa = screen.WorkingArea;
            int x = wa.Right - Width - UiTheme.S(8);
            int y = wa.Bottom - Height - UiTheme.S(8);
            Location = new Point(Math.Max(wa.Left, x), Math.Max(wa.Top, y));
            Show();
            Activate();
        }

        public void FocusDevice(string id)
        {
            if (string.IsNullOrEmpty(id) || lastRecords == null || dragRow != null) return;
            DeviceRecord target = null;
            foreach (DeviceRecord d in lastRecords)
            {
                if (d != null && string.Equals(d.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    target = d;
                    break;
                }
            }
            if (target == null) return;
            int tabIndex = target.Hidden ? 2 : (target.Online ? 0 : 1);
            if (activeTab != tabIndex)
            {
                activeTab = tabIndex;
                tabBar.SelectedIndex = tabIndex;
                scrollY = 0;
                ReapplyData();
            }
            DeviceRow row;
            if (!deviceRows.TryGetValue(target.Id ?? "", out row) || row == null)
            {
                ReapplyData();
                if (!deviceRows.TryGetValue(target.Id ?? "", out row) || row == null) return;
            }
            int index = orderedRows.IndexOf(row);
            if (index < 0) return;
            int step = rowHeight + rowGap;
            int rowTop = index * step;
            int rowBottom = rowTop + rowHeight;
            int viewTop = scrollY;
            int viewBottom = scrollY + ListViewportHeight;
            int targetScroll = scrollY;
            if (rowTop < viewTop) targetScroll = rowTop;
            else if (rowBottom > viewBottom) targetScroll = rowBottom - ListViewportHeight;
            SetScroll(Math.Max(0, Math.Min(maxScroll, targetScroll)));
            row.PulseHighlight();
            listPanel.Invalidate(true);
        }

        private static string BuildTip(DeviceRecord d, bool hiddenView)
        {
            List<string> lines = new List<string>();
            lines.Add(UiTheme.DisplayName(d));
            if (!string.IsNullOrEmpty(d.CustomName) && !string.IsNullOrEmpty(d.Name)) lines.Add("原始名称：" + d.Name);
            if (d.Pinned) lines.Add("已置顶：始终排在列表最前");
            bool hasChinese = !string.IsNullOrEmpty(d.ChineseName) && !string.Equals(d.ChineseName, d.Name, StringComparison.OrdinalIgnoreCase);
            if (hasChinese)
            {
                if (string.IsNullOrEmpty(d.CustomName)) lines.Add("英文名称：" + d.Name);
                lines.Add("中文名称：" + d.ChineseName);
            }
            lines.Add("连接方式：" + UiTheme.TransportLabel(d.Via));
            lines.Add("设备类型：" + UiTheme.KindLabel(d.Kind));
            if (d.Online && d.Level.HasValue) lines.Add("当前电量：" + (d.Estimate ? "约 " : "") + d.Level.Value + "%");
            if (!d.Online)
            {
                string seen = UiTheme.FormatLastSeen(d.LastConnected);
                if (seen.Length > 0) lines.Add("上次连接：" + seen);
            }
            if (hiddenView) lines.Add("点击绿色恢复按钮可取消隐藏");
            else lines.Add("双击设备或点击铅笔可重命名");
            lines.Add("按住设备行上下拖动可调整顺序，置顶设备始终排在最前");
            int threshold = d.LowBatteryThreshold.HasValue ? d.LowBatteryThreshold.Value : AlertSettings.GlobalThreshold;
            lines.Add("低电量提醒：低于 " + threshold + "%" + (d.LowBatteryThreshold.HasValue ? "（单独设置）" : "（跟随全局）"));
            return string.Join("\r\n", lines.ToArray());
        }

        private void ReapplyData()
        {
            SetData(lastLaptop, lastRecords, lastError, lastAdminNeeded, lastUpdated, lastHiddenCount);
        }

        public void SetData(LaptopInfo laptop, List<DeviceRecord> records, string error, bool adminNeeded, DateTime updated, int hiddenCount)
        {
            lastLaptop = laptop ?? new LaptopInfo();
            lastRecords = records ?? new List<DeviceRecord>();
            lastError = error ?? "";
            lastAdminNeeded = adminNeeded;
            lastUpdated = updated;
            lastHiddenCount = hiddenCount;
            if (dragRow != null)
            {
                pendingDataDuringDrag = true;
                return;
            }

            List<DeviceRecord> connected = new List<DeviceRecord>();
            List<DeviceRecord> disconnected = new List<DeviceRecord>();
            List<DeviceRecord> hidden = new List<DeviceRecord>();
            foreach (DeviceRecord d in lastRecords)
            {
                if (d == null) continue;
                if (d.Hidden) hidden.Add(d);
                else if (d.Online) connected.Add(d);
                else disconnected.Add(d);
            }
            connected.Sort(CompareDevices);
            disconnected.Sort(CompareDevices);
            hidden.Sort(CompareDevices);

            laptopCard.SetInfo(lastLaptop);
            tabBar.SetCounts(connected.Count, disconnected.Count, hidden.Count);

            List<DeviceRecord> visible;
            if (activeTab == 0) visible = connected;
            else if (activeTab == 1) visible = disconnected;
            else visible = hidden;
            bool hiddenView = activeTab == 2;

            bool showBanner = hiddenView && hidden.Count > 0;
            listContentTop = showBanner ? UiTheme.S(32) : 0;

            int width = Math.Max(UiTheme.S(220), listPanel.ClientSize.Width - UiTheme.S(15));

            HashSet<string> allIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DeviceRecord d in lastRecords)
            {
                if (d != null) allIds.Add(d.Id ?? "");
            }
            HashSet<string> visibleKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DeviceRecord d in visible)
            {
                if (d != null) visibleKeys.Add(d.Id ?? "");
            }

            listPanel.SuspendLayout();
            hiddenBanner.Visible = showBanner;
            foreach (KeyValuePair<string, DeviceRow> kv in deviceRows)
            {
                if (!visibleKeys.Contains(kv.Key)) kv.Value.Visible = false;
            }

            int y = 0;
            orderedRows.Clear();
            if (visible.Count == 0)
            {
                emptyLabel.Visible = true;
                if (activeTab == 0) emptyLabel.Text = "当前没有已连接的设备" + Environment.NewLine + "连接鼠标、键盘、手柄或耳机后会自动出现在这里";
                else if (activeTab == 1) emptyLabel.Text = "没有未连接的设备" + Environment.NewLine + "曾经连接过的设备断开后会显示在这里";
                else emptyLabel.Text = "没有被隐藏的设备" + Environment.NewLine + "点击设备行右侧 × 可以隐藏设备";
                y = UiTheme.S(160);
            }
            else
            {
                emptyLabel.Visible = false;
                foreach (DeviceRecord d in visible)
                {
                    string key = d.Id ?? "";
                    DeviceRow row;
                    bool isNew = false;
                    if (!deviceRows.TryGetValue(key, out row))
                    {
                        row = new DeviceRow(d);
                        isNew = true;
                        DeviceRow captured = row;
                        row.DeleteClicked += delegate
                        {
                            Action<string> handler = DeviceDeleteRequested;
                            if (handler != null) handler(captured.DeviceId);
                        };
                        row.RestoreClicked += delegate
                        {
                            Action<string> handler = DeviceRestoreRequested;
                            if (handler != null) handler(captured.DeviceId);
                        };
                        row.RenameClicked += delegate { HandleRenameRequested(captured); };
                        row.ThresholdClicked += delegate { HandleThresholdRequested(captured); };
                        row.HistoryClicked += delegate
                        {
                            Action<string> handler = DeviceHistoryRequested;
                            if (handler != null) handler(captured.DeviceId);
                        };
                        row.PinToggleRequested += delegate(bool pinned)
                        {
                            Action<string, bool> handler = DevicePinRequested;
                            if (handler != null) handler(captured.DeviceId, pinned);
                        };
                        row.DragStarted += delegate(DeviceRow dragged) { HandleRowDragStarted(captured); };
                        row.DragMoved += delegate(DeviceRow dragged, Point screenPoint) { HandleRowDragMoved(captured, screenPoint); };
                        row.DragEnded += delegate(DeviceRow dragged, bool canceled) { HandleRowDragEnded(captured, canceled); };
                        row.ResetNameClicked += delegate
                        {
                            Action<string, string> handler = DeviceRenameRequested;
                            if (handler != null) handler(captured.DeviceId, "");
                        };
                        row.WheelScrolled += delegate(int delta) { HandleWheel(delta); };
                        deviceRows[key] = row;
                    }
                    else
                    {
                        row.UpdateRecord(d);
                    }
                    row.SetHiddenView(hiddenView);
                    row.Size = new Size(width, rowHeight);
                    row.ApplyToolTip(rowTip, BuildTip(d, hiddenView));
                    if (isNew)
                    {
                        row.Visible = false;
                        listPanel.Controls.Add(row);
                    }
                    row.Visible = true;
                    orderedRows.Add(row);
                }
                y = orderedRows.Count * (rowHeight + rowGap) - rowGap;
            }

            List<string> removeKeys = new List<string>();
            foreach (KeyValuePair<string, DeviceRow> kv in deviceRows)
            {
                if (!allIds.Contains(kv.Key)) removeKeys.Add(kv.Key);
            }
            foreach (string key in removeKeys)
            {
                DeviceRow row = deviceRows[key];
                listPanel.Controls.Remove(row);
                row.Dispose();
                deviceRows.Remove(key);
            }

            contentHeight = y;
            maxScroll = Math.Max(0, contentHeight - ListViewportHeight);
            if (scrollY > maxScroll) scrollY = maxScroll;
            if (scrollY < 0) scrollY = 0;
            LayoutRows();

            if (!string.IsNullOrEmpty(lastError))
            {
                footerLabel.Text = lastError;
                footerLabel.ForeColor = UiTheme.Bad;
            }
            else
            {
                string updatedText = lastUpdated == DateTime.MinValue ? "尚未刷新" : lastUpdated.ToString("HH:mm:ss");
                string text = "外设数据：BatteryTray (MIT) · 更新 " + updatedText;
                if (lastAdminNeeded) text += " · 部分设备需管理员权限";
                footerLabel.Text = text;
                footerLabel.ForeColor = UiTheme.Muted;
            }
            listPanel.ResumeLayout(false);
            listPanel.PerformLayout();
            if (showBanner) hiddenBanner.BringToFront();
            listPanel.Invalidate(true);
        }

        private static int CompareDevices(DeviceRecord a, DeviceRecord b)
        {
            return UiTheme.CompareDeviceOrder(a, b);
        }
    }

    internal sealed class RenameDialog : SafeForm
    {
        private static readonly Font DialogTitleFont = new Font("Microsoft YaHei UI", 12.5f, FontStyle.Bold);
        private static readonly Font DialogSubFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
        private static readonly Font DialogHintFont = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
        private readonly InputBox input;
        private readonly Label originalLabel;

        public string NewName { get; private set; }

        public RenameDialog(string currentDisplay, string originalName)
        {
            NewName = null;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "重命名设备";
            ClientSize = new Size(UiTheme.S(340), UiTheme.S(198));

            Label title = new Label();
            title.Text = "重命名设备";
            title.Font = DialogTitleFont;
            title.ForeColor = UiTheme.Text;
            title.BackColor = UiTheme.Card;
            title.AutoSize = false;
            title.Location = new Point(UiTheme.S(20), UiTheme.S(16));
            title.Size = new Size(Width - UiTheme.S(40), UiTheme.S(28));
            title.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(title);

            originalLabel = new Label();
            originalLabel.Text = "原始名称：" + (string.IsNullOrEmpty(originalName) ? "—" : originalName);
            originalLabel.Font = DialogSubFont;
            originalLabel.ForeColor = UiTheme.Muted;
            originalLabel.BackColor = UiTheme.Card;
            originalLabel.AutoSize = false;
            originalLabel.AutoEllipsis = true;
            originalLabel.Location = new Point(UiTheme.S(20), UiTheme.S(46));
            originalLabel.Size = new Size(Width - UiTheme.S(40), UiTheme.S(20));
            originalLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(originalLabel);

            input = new InputBox(UiTheme.Card);
            input.Location = new Point(UiTheme.S(20), UiTheme.S(74));
            input.Size = new Size(Width - UiTheme.S(40), UiTheme.S(34));
            input.TextMaxLength = 24;
            input.Value = currentDisplay ?? "";
            input.EnterPressed += delegate { Commit(); };
            input.EscapePressed += delegate { CancelDialog(); };
            Controls.Add(input);

            Label hint = new Label();
            hint.Text = "最多 24 个字 · 留空保存可恢复默认名称";
            hint.Font = DialogHintFont;
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.Location = new Point(UiTheme.S(20), UiTheme.S(114));
            hint.Size = new Size(Width - UiTheme.S(40), UiTheme.S(18));
            hint.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(hint);

            int buttonY = UiTheme.S(150);
            PillButton cancelButton = new PillButton("取消", false, UiTheme.Card);
            cancelButton.Location = new Point(Width - UiTheme.S(20) - UiTheme.S(70) - UiTheme.S(10) - UiTheme.S(76), buttonY);
            cancelButton.Size = new Size(UiTheme.S(70), UiTheme.S(30));
            cancelButton.Click += delegate { CancelDialog(); };
            Controls.Add(cancelButton);

            PillButton saveButton = new PillButton("保存", true, UiTheme.Card);
            saveButton.Location = new Point(Width - UiTheme.S(20) - UiTheme.S(76), buttonY);
            saveButton.Size = new Size(UiTheme.S(76), UiTheme.S(30));
            saveButton.Click += delegate { Commit(); };
            Controls.Add(saveButton);

            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Owner != null)
            {
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            }
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
            input.SelectAllText();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                CancelDialog();
                return;
            }
            base.OnKeyDown(e);
        }

        private void Commit()
        {
            string value = (input.Value ?? "").Trim();
            if (value.Length > 24) value = value.Substring(0, 24);
            NewName = value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelDialog()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    internal sealed class UsageGuideForm : SafeForm
    {
        public event Action OpenPanelRequested;

        public UsageGuideForm()
        {
            Text = "外设电量 · 使用说明";
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            StartPosition = FormStartPosition.Manual;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = true;
            TopMost = true;
            BackColor = UiTheme.Bg;
            ClientSize = new Size(600, 680);
            Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            Color accent = UiTheme.Accent;
            Color ink = UiTheme.Text;
            Color muted = UiTheme.Muted;

            Panel accentBar = new Panel();
            accentBar.BackColor = accent;
            accentBar.Location = new Point(0, 0);
            accentBar.Size = new Size(ClientSize.Width, 5);
            Controls.Add(accentBar);

            Label title = new Label();
            title.Text = "外设电量";
            title.Font = new Font("Microsoft YaHei UI", 21f, FontStyle.Bold);
            title.ForeColor = ink;
            title.BackColor = Color.Transparent;
            title.AutoSize = false;
            title.Location = new Point(30, 22);
            title.Size = new Size(520, 42);
            Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "使用说明 · 一分钟快速上手";
            subtitle.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Regular);
            subtitle.ForeColor = muted;
            subtitle.BackColor = Color.Transparent;
            subtitle.AutoSize = false;
            subtitle.Location = new Point(32, 64);
            subtitle.Size = new Size(520, 24);
            Controls.Add(subtitle);

            Panel card = new Panel();
            card.BackColor = UiTheme.Card;
            card.Location = new Point(26, 102);
            card.Size = new Size(548, 434);
            Controls.Add(card);

            int y = 22;
            AddGuideSection(card, ref y, "1. 打开面板",
                "左键单击任务栏右下角的外设电量图标；点击面板外部任意位置会自动收起。\n顶部显示笔记本电量，下方分已连接、未连接、已隐藏三列查看外设。",
                ink, muted);
            AddGuideSection(card, ref y, "2. 连接设备",
                "插入 2.4G 接收器、USB 线或连接蓝牙后会自动刷新。\n未读到电量时才显示“电量不可用”。",
                ink, muted);
            AddGuideSection(card, ref y, "3. 调整轮询与提醒",
                "点击底部“轮询间隔”按钮，分别设置前台 / 后台运行的间隔，保存即生效。\n低电量提醒可点 − / + 调整，点中间数值精确输入（1–100%）。",
                ink, muted);
            AddGuideSection(card, ref y, "4. 改名、隐藏与恢复",
                "点击铅笔或双击设备可改名；点 × 隐藏设备。\n隐藏设备重新连接后仍留在已隐藏列，点绿色按钮或“全部恢复”才恢复。",
                ink, muted);
            AddGuideSection(card, ref y, "5. 开机自启",
                "右键托盘图标，勾选“开机自启”；下次登录自动运行。",
                ink, muted);

            Label note = new Label();
            note.Text = "提示：部分 2.4G 私有协议需单独适配；设备未提供标准电量时无法读取。";
            note.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            note.ForeColor = muted;
            note.BackColor = Color.Transparent;
            note.AutoSize = false;
            note.Location = new Point(30, 552);
            note.Size = new Size(540, 38);
            note.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(note);

            Button openButton = new Button();
            openButton.Text = "打开面板";
            openButton.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            openButton.ForeColor = Color.White;
            openButton.BackColor = accent;
            openButton.FlatStyle = FlatStyle.Flat;
            openButton.FlatAppearance.BorderSize = 0;
            openButton.Cursor = Cursors.Hand;
            openButton.Location = new Point(336, 612);
            openButton.Size = new Size(124, 40);
            openButton.Click += delegate
            {
                Action handler = OpenPanelRequested;
                if (handler != null) handler();
                Close();
            };
            Controls.Add(openButton);

            Button closeButton = new Button();
            closeButton.Text = "关闭";
            closeButton.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Regular);
            closeButton.ForeColor = ink;
            closeButton.BackColor = UiTheme.Control;
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.FlatAppearance.BorderColor = UiTheme.Line;
            closeButton.FlatAppearance.BorderSize = 1;
            closeButton.Cursor = Cursors.Hand;
            closeButton.Location = new Point(470, 612);
            closeButton.Size = new Size(96, 40);
            closeButton.Click += delegate { Close(); };
            Controls.Add(closeButton);

            Label footer = new Label();
            footer.Text = AppVersion.Display + "  ·  Windows 10/11  ·  .NET Framework 4.8";
            footer.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            footer.ForeColor = UiTheme.Dim;
            footer.BackColor = Color.Transparent;
            footer.AutoSize = false;
            footer.Location = new Point(30, 658);
            footer.Size = new Size(540, 18);
            footer.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(footer);

            AcceptButton = openButton;
            CancelButton = closeButton;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Rectangle wa = Screen.PrimaryScreen.WorkingArea;
            Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
        }

        private static void AddGuideSection(Panel card, ref int y, string heading, string body, Color ink, Color muted)
        {
            Label h = new Label();
            h.Text = heading;
            h.Font = new Font("Microsoft YaHei UI", 11.5f, FontStyle.Bold);
            h.ForeColor = ink;
            h.BackColor = UiTheme.Card;
            h.AutoSize = false;
            h.Location = new Point(26, y);
            h.Size = new Size(496, 26);
            card.Controls.Add(h);

            Label b = new Label();
            b.Text = body;
            b.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            b.ForeColor = UiTheme.BodyText;
            b.BackColor = UiTheme.Card;
            b.AutoSize = false;
            b.Location = new Point(26, y + 28);
            b.Size = new Size(496, 40);
            card.Controls.Add(b);

            y += 80;
        }
    }

    internal class DismissibleDialog : SafeForm, IMessageFilter
    {
        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out CursorPoint pt);
        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern IntPtr WindowFromPoint(CursorPoint pt);
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        [DllImport("kernel32.dll")]
        private static extern uint GetCurrentThreadId();

        [StructLayout(LayoutKind.Sequential)]
        private struct CursorPoint { public int X; public int Y; }

        private System.Windows.Forms.Timer lightDismissTimer;
        private bool mouseWasDown;
        private bool mouseRightWasDown;
        private bool swallowMouseUp;

        protected DismissibleDialog()
        {
            Shown += delegate
            {
                mouseWasDown = (GetAsyncKeyState(0x01) & 0x8000) != 0;
                mouseRightWasDown = (GetAsyncKeyState(0x02) & 0x8000) != 0;
                if (lightDismissTimer == null)
                {
                    lightDismissTimer = new System.Windows.Forms.Timer();
                    lightDismissTimer.Interval = 35;
                    lightDismissTimer.Tick += delegate { CheckOutsideClick(); };
                }
                lightDismissTimer.Start();
            };
            FormClosed += delegate
            {
                if (lightDismissTimer != null)
                {
                    lightDismissTimer.Stop();
                    lightDismissTimer.Dispose();
                    lightDismissTimer = null;
                }
            };
            MouseDown += delegate(object sender, MouseEventArgs e)
            {
                if (e.Button == MouseButtons.Left) DismissFromLightClick();
            };
        }

        // 以非模态方式显示并自行泵消息：不调用 ShowDialog，避免主面板被系统禁用后点击触发提示音。
        public DialogResult ShowLight(Form owner)
        {
            Application.AddMessageFilter(this);
            try
            {
                if (owner != null && owner.Visible) Show(owner);
                else Show();
                try { Activate(); BringToFront(); } catch { }
                while (!IsDisposed && Visible)
                {
                    Application.DoEvents();
                    System.Threading.Thread.Sleep(3);
                }
                return DialogResult;
            }
            finally
            {
                Application.RemoveMessageFilter(this);
            }
        }

        protected virtual bool HandleOwnerMouseDown(Point screenPoint) { return false; }

        private bool IsDialogWindow(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return false;
            if (hwnd == Handle) return true;
            try { return IsChild(Handle, hwnd); }
            catch { return false; }
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (IsDisposed || Disposing || !Visible) return false;
            int msg = m.Msg;
            if (msg == 0x0202 || msg == 0x0205 || msg == 0x0208)
            {
                if (msg == 0x0202) mouseWasDown = false;
                else if (msg == 0x0205) mouseRightWasDown = false;
                else { mouseWasDown = false; mouseRightWasDown = false; }
                if (swallowMouseUp)
                {
                    swallowMouseUp = false;
                    return true;
                }
                return false;
            }
            if (msg == 0x0201 || msg == 0x0203 || msg == 0x0204 || msg == 0x0207)
            {
                // 以消息目标窗口判定内外：点击对话框自身或任意子控件时直接放行，避免被误判为“点外面”而吞掉第一次点击
                if (IsDialogWindow(m.HWnd)) return false;
                if (msg == 0x0204) mouseRightWasDown = true;
                else mouseWasDown = true;
                swallowMouseUp = true;
                CursorPoint pt;
                if (!GetCursorPos(out pt) || !HandleOwnerMouseDown(new Point(pt.X, pt.Y)))
                {
                    DismissFromLightClick();
                }
                return true;
            }
            return false;
        }

        private void CheckOutsideClick()
        {
            if (IsDisposed || Disposing || !Visible) return;
            if (DialogResult != DialogResult.None)
            {
                if (lightDismissTimer != null) lightDismissTimer.Stop();
                return;
            }
            bool isDown = (GetAsyncKeyState(0x01) & 0x8000) != 0;
            bool isRightDown = (GetAsyncKeyState(0x02) & 0x8000) != 0;
            bool newDown = (isDown && !mouseWasDown) || (isRightDown && !mouseRightWasDown);
            if (newDown)
            {
                CursorPoint pt;
                if (GetCursorPos(out pt))
                {
                    IntPtr hit = WindowFromPoint(pt);
                    if (hit == IntPtr.Zero || IsDialogWindow(hit))
                    {
                        mouseWasDown = isDown;
                        mouseRightWasDown = isRightDown;
                        return;
                    }
                    uint pid;
                    uint tid = GetWindowThreadProcessId(hit, out pid);
                    // 同线程窗口的点击由 PreFilterMessage 精确处理（支持点击主面板前台/后台切换），这里只处理其他程序/桌面点击
                    if (tid != 0 && tid != GetCurrentThreadId())
                    {
                        DismissFromLightClick();
                        mouseWasDown = isDown;
                        mouseRightWasDown = isRightDown;
                        return;
                    }
                }
            }
            mouseWasDown = isDown;
            mouseRightWasDown = isRightDown;
        }

        protected void DismissFromLightClick()
        {
            if (IsDisposed || Disposing || DialogResult != DialogResult.None) return;
            if (lightDismissTimer != null) lightDismissTimer.Stop();
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    internal sealed class PollIntervalDialog : DismissibleDialog
    {
        private readonly InputBox activeInput;
        private readonly InputBox backgroundInput;
        private readonly Label hint;
        private bool focusBackground;

        public int Seconds { get; private set; }
        public int BackgroundSeconds { get; private set; }

        public PollIntervalDialog(int current, int backgroundCurrent, bool focusBackground)
        {
            this.focusBackground = focusBackground;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "刷新间隔";
            ClientSize = new Size(UiTheme.S(400), UiTheme.S(236));

            Label titleLabel = new Label();
            titleLabel.Text = "刷新间隔";
            titleLabel.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.Text;
            titleLabel.BackColor = UiTheme.Card;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(UiTheme.S(22), UiTheme.S(14));
            titleLabel.Size = new Size(UiTheme.S(356), UiTheme.S(28));
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);

            Label subLabel = new Label();
            subLabel.Text = "前台与后台可分别设置；全屏或 GPU 高负载时自动降频";
            subLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = UiTheme.Muted;
            subLabel.BackColor = UiTheme.Card;
            subLabel.AutoSize = false;
            subLabel.AutoEllipsis = true;
            subLabel.Location = new Point(UiTheme.S(22), UiTheme.S(44));
            subLabel.Size = new Size(UiTheme.S(356), UiTheme.S(20));
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(subLabel);

            Label activeLabel = new Label();
            activeLabel.Text = "前台运行时";
            activeLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            activeLabel.ForeColor = UiTheme.Muted;
            activeLabel.BackColor = UiTheme.Card;
            activeLabel.AutoSize = false;
            activeLabel.Location = new Point(UiTheme.S(22), UiTheme.S(74));
            activeLabel.Size = new Size(UiTheme.S(150), UiTheme.S(20));
            activeLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(activeLabel);

            activeInput = new InputBox(UiTheme.Card);
            activeInput.Location = new Point(UiTheme.S(22), UiTheme.S(98));
            activeInput.Size = new Size(UiTheme.S(100), UiTheme.S(34));
            activeInput.TextMaxLength = 5;
            activeInput.Value = Math.Max(1, Math.Min(86400, current)).ToString();
            activeInput.EnterPressed += delegate { Commit(); };
            activeInput.EscapePressed += delegate { CancelDialog(); };
            Controls.Add(activeInput);

            Label activeUnit = new Label();
            activeUnit.Text = "秒";
            activeUnit.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            activeUnit.ForeColor = UiTheme.Muted;
            activeUnit.BackColor = UiTheme.Card;
            activeUnit.AutoSize = false;
            activeUnit.Location = new Point(UiTheme.S(126), UiTheme.S(98));
            activeUnit.Size = new Size(UiTheme.S(24), UiTheme.S(34));
            activeUnit.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(activeUnit);

            Label backgroundLabel = new Label();
            backgroundLabel.Text = "后台运行时";
            backgroundLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            backgroundLabel.ForeColor = UiTheme.Muted;
            backgroundLabel.BackColor = UiTheme.Card;
            backgroundLabel.AutoSize = false;
            backgroundLabel.Location = new Point(UiTheme.S(208), UiTheme.S(74));
            backgroundLabel.Size = new Size(UiTheme.S(150), UiTheme.S(20));
            backgroundLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(backgroundLabel);

            backgroundInput = new InputBox(UiTheme.Card);
            backgroundInput.Location = new Point(UiTheme.S(208), UiTheme.S(98));
            backgroundInput.Size = new Size(UiTheme.S(100), UiTheme.S(34));
            backgroundInput.TextMaxLength = 5;
            backgroundInput.Value = Math.Max(1, Math.Min(86400, backgroundCurrent)).ToString();
            backgroundInput.EnterPressed += delegate { Commit(); };
            backgroundInput.EscapePressed += delegate { CancelDialog(); };
            Controls.Add(backgroundInput);

            Label backgroundUnit = new Label();
            backgroundUnit.Text = "秒";
            backgroundUnit.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            backgroundUnit.ForeColor = UiTheme.Muted;
            backgroundUnit.BackColor = UiTheme.Card;
            backgroundUnit.AutoSize = false;
            backgroundUnit.Location = new Point(UiTheme.S(312), UiTheme.S(98));
            backgroundUnit.Size = new Size(UiTheme.S(24), UiTheme.S(34));
            backgroundUnit.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(backgroundUnit);

            hint = new Label();
            hint.Text = "范围 1–86400 秒；默认前台 60 秒、后台 600 秒";
            hint.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.Location = new Point(UiTheme.S(22), UiTheme.S(146));
            hint.Size = new Size(UiTheme.S(356), UiTheme.S(24));
            hint.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(hint);

            int buttonY = UiTheme.S(190);
            Button cancelButton = new Button();
            cancelButton.Text = "取消";
            cancelButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            cancelButton.Location = new Point(UiTheme.S(230), buttonY);
            cancelButton.Size = new Size(UiTheme.S(72), UiTheme.S(30));
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.BackColor = UiTheme.Control;
            cancelButton.ForeColor = UiTheme.Text;
            cancelButton.FlatAppearance.BorderColor = UiTheme.Line;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.Click += delegate { CancelDialog(); };
            Controls.Add(cancelButton);

            Button saveButton = new Button();
            saveButton.Text = "保存";
            saveButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            saveButton.Location = new Point(UiTheme.S(312), buttonY);
            saveButton.Size = new Size(UiTheme.S(66), UiTheme.S(30));
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.BackColor = UiTheme.Accent;
            saveButton.ForeColor = Color.White;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Cursor = Cursors.Hand;
            saveButton.Click += delegate { Commit(); };
            Controls.Add(saveButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            if (Owner != null)
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
            base.OnShown(e);
            SelectFocusedInput();
        }

        private void SelectFocusedInput()
        {
            if (focusBackground) backgroundInput.SelectAllText();
            else activeInput.SelectAllText();
        }

        protected override bool HandleOwnerMouseDown(Point screenPoint)
        {
            PanelForm panel = Owner as PanelForm;
            if (panel == null) return false;
            int part = panel.HitTestPollPart(screenPoint);
            if (part < 0) return false;
            bool background = part == 1;
            if (background == focusBackground)
            {
                DismissFromLightClick();
            }
            else
            {
                focusBackground = background;
                SelectFocusedInput();
            }
            return true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                CancelDialog();
                return;
            }
            base.OnKeyDown(e);
        }

        private void Commit()
        {
            int seconds;
            if (!int.TryParse((activeInput.Value ?? "").Trim(), out seconds) || seconds < 1 || seconds > 86400)
            {
                hint.Text = "前台运行的间隔请输入 1–86400 的整数";
                hint.ForeColor = UiTheme.Bad;
                activeInput.SelectAllText();
                return;
            }
            int backgroundSeconds;
            if (!int.TryParse((backgroundInput.Value ?? "").Trim(), out backgroundSeconds) || backgroundSeconds < 1 || backgroundSeconds > 86400)
            {
                hint.Text = "后台运行的间隔请输入 1–86400 的整数";
                hint.ForeColor = UiTheme.Bad;
                backgroundInput.SelectAllText();
                return;
            }
            Seconds = seconds;
            BackgroundSeconds = backgroundSeconds;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelDialog()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    internal sealed class ThresholdDialog : DismissibleDialog
    {
        private readonly InputBox input;
        private readonly Label hint;
        private readonly bool allowInherit;

        public int? Threshold { get; private set; }

        public ThresholdDialog(string title, string subtitle, int? current, bool allowInherit, int globalDefault)
        {
            this.allowInherit = allowInherit;
            Threshold = current;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = title;
            ClientSize = new Size(UiTheme.S(400), UiTheme.S(200));

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.Text;
            titleLabel.BackColor = UiTheme.Card;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(UiTheme.S(22), UiTheme.S(14));
            titleLabel.Size = new Size(UiTheme.S(356), UiTheme.S(28));
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);

            Label subLabel = new Label();
            subLabel.Text = subtitle ?? "";
            subLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = UiTheme.Muted;
            subLabel.BackColor = UiTheme.Card;
            subLabel.AutoSize = false;
            subLabel.AutoEllipsis = true;
            subLabel.Location = new Point(UiTheme.S(22), UiTheme.S(44));
            subLabel.Size = new Size(UiTheme.S(356), UiTheme.S(20));
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(subLabel);

            input = new InputBox(UiTheme.Card);
            input.Location = new Point(UiTheme.S(22), UiTheme.S(74));
            input.Size = new Size(UiTheme.S(84), UiTheme.S(34));
            input.TextMaxLength = 3;
            input.Value = current.HasValue ? current.Value.ToString() : "";
            input.EnterPressed += delegate { Commit(); };
            input.EscapePressed += delegate { CancelDialog(); };
            Controls.Add(input);

            Label percent = new Label();
            percent.Text = "%";
            percent.Font = new Font("Microsoft YaHei UI", 10.5f, FontStyle.Bold);
            percent.ForeColor = UiTheme.Muted;
            percent.BackColor = UiTheme.Card;
            percent.AutoSize = false;
            percent.Location = new Point(UiTheme.S(112), UiTheme.S(74));
            percent.Size = new Size(UiTheme.S(24), UiTheme.S(34));
            percent.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(percent);

            hint = new Label();
            hint.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.Location = new Point(UiTheme.S(22), UiTheme.S(118));
            hint.Size = new Size(UiTheme.S(356), UiTheme.S(34));
            hint.TextAlign = ContentAlignment.MiddleLeft;
            hint.Text = allowInherit
                ? "范围 1–100；留空或填 0 跟随全局（" + AlertSettings.Clamp(globalDefault) + "%）"
                : "范围 1–100（整数）；低于该阈值时会在右下角弹出提醒";
            Controls.Add(hint);

            int buttonY = UiTheme.S(158);
            Button cancelButton = new Button();
            cancelButton.Text = "取消";
            cancelButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            cancelButton.Location = new Point(UiTheme.S(230), buttonY);
            cancelButton.Size = new Size(UiTheme.S(72), UiTheme.S(30));
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.BackColor = UiTheme.Control;
            cancelButton.ForeColor = UiTheme.Text;
            cancelButton.FlatAppearance.BorderColor = UiTheme.Line;
            cancelButton.Cursor = Cursors.Hand;
            cancelButton.Click += delegate { CancelDialog(); };
            Controls.Add(cancelButton);

            Button saveButton = new Button();
            saveButton.Text = "保存";
            saveButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            saveButton.Location = new Point(UiTheme.S(312), buttonY);
            saveButton.Size = new Size(UiTheme.S(66), UiTheme.S(30));
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.BackColor = UiTheme.Accent;
            saveButton.ForeColor = Color.White;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Cursor = Cursors.Hand;
            saveButton.Click += delegate { Commit(); };
            Controls.Add(saveButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            if (Owner != null)
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
            base.OnShown(e);
            input.SelectAllText();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                CancelDialog();
                return;
            }
            base.OnKeyDown(e);
        }

        private void Commit()
        {
            string text = (input.Value ?? "").Trim();
            if (allowInherit && (text.Length == 0 || text == "0"))
            {
                Threshold = null;
                DialogResult = DialogResult.OK;
                Close();
                return;
            }
            int value;
            if (!int.TryParse(text, out value) || value < AlertSettings.MinThreshold || value > AlertSettings.MaxThreshold)
            {
                hint.Text = "请输入 1–100 的整数" + (allowInherit ? "，或留空跟随全局" : "");
                hint.ForeColor = UiTheme.Bad;
                input.SelectAllText();
                return;
            }
            Threshold = value;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelDialog()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    internal sealed class AlertSettingsDialog : SafeForm
    {
        private readonly InputBox startInput;
        private readonly InputBox endInput;
        private readonly Label hint;

        public bool FullEnabled { get; private set; }
        public bool ConnectEnabled { get; private set; }
        public bool DisconnectEnabled { get; private set; }
        public bool QuietEnabled { get; private set; }
        public int QuietStart { get; private set; }
        public int QuietEnd { get; private set; }

        public AlertSettingsDialog(bool fullEnabled, bool connectEnabled, bool disconnectEnabled, bool quietEnabled, int quietStart, int quietEnd)
        {
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "提醒设置";
            ClientSize = new Size(UiTheme.S(420), UiTheme.S(384));

            Label titleLabel = new Label();
            titleLabel.Text = "提醒设置";
            titleLabel.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.Text;
            titleLabel.BackColor = UiTheme.Card;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(UiTheme.S(22), UiTheme.S(14));
            titleLabel.Size = new Size(UiTheme.S(376), UiTheme.S(28));
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);

            Label subLabel = new Label();
            subLabel.Text = "低电量提醒仍按阈值触发；勿扰时段内所有提醒都会静音。";
            subLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = UiTheme.Muted;
            subLabel.BackColor = UiTheme.Card;
            subLabel.AutoSize = false;
            subLabel.Location = new Point(UiTheme.S(22), UiTheme.S(44));
            subLabel.Size = new Size(UiTheme.S(376), UiTheme.S(20));
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(subLabel);

            CheckBox fullCheck = new CheckBox();
            fullCheck.Text = "设备充满电时提醒";
            fullCheck.Checked = fullEnabled;
            fullCheck.ForeColor = UiTheme.Text;
            fullCheck.BackColor = UiTheme.Card;
            fullCheck.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            fullCheck.Location = new Point(UiTheme.S(22), UiTheme.S(76));
            fullCheck.Size = new Size(UiTheme.S(376), UiTheme.S(26));
            fullCheck.FlatStyle = FlatStyle.Flat;
            Controls.Add(fullCheck);

            CheckBox connectCheck = new CheckBox();
            connectCheck.Text = "新设备接入时提醒";
            connectCheck.Checked = connectEnabled;
            connectCheck.ForeColor = UiTheme.Text;
            connectCheck.BackColor = UiTheme.Card;
            connectCheck.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            connectCheck.Location = new Point(UiTheme.S(22), UiTheme.S(108));
            connectCheck.Size = new Size(UiTheme.S(376), UiTheme.S(26));
            connectCheck.FlatStyle = FlatStyle.Flat;
            Controls.Add(connectCheck);

            CheckBox disconnectCheck = new CheckBox();
            disconnectCheck.Text = "设备断开连接时提醒";
            disconnectCheck.Checked = disconnectEnabled;
            disconnectCheck.ForeColor = UiTheme.Text;
            disconnectCheck.BackColor = UiTheme.Card;
            disconnectCheck.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            disconnectCheck.Location = new Point(UiTheme.S(22), UiTheme.S(140));
            disconnectCheck.Size = new Size(UiTheme.S(376), UiTheme.S(26));
            disconnectCheck.FlatStyle = FlatStyle.Flat;
            Controls.Add(disconnectCheck);

            Label discHint = new Label();
            discHint.Text = "提示：部分无线键盘会自动休眠并断开蓝牙，断连提醒默认关闭以免频繁打扰。";
            discHint.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            discHint.ForeColor = UiTheme.Muted;
            discHint.BackColor = UiTheme.Card;
            discHint.AutoSize = false;
            discHint.Location = new Point(UiTheme.S(42), UiTheme.S(166));
            discHint.Size = new Size(UiTheme.S(356), UiTheme.S(20));
            discHint.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(discHint);

            CheckBox quietCheck = new CheckBox();
            quietCheck.Text = "启用勿扰时段（不弹出任何提醒）";
            quietCheck.Checked = quietEnabled;
            quietCheck.ForeColor = UiTheme.Text;
            quietCheck.BackColor = UiTheme.Card;
            quietCheck.Font = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            quietCheck.Location = new Point(UiTheme.S(22), UiTheme.S(200));
            quietCheck.Size = new Size(UiTheme.S(376), UiTheme.S(26));
            quietCheck.FlatStyle = FlatStyle.Flat;
            Controls.Add(quietCheck);

            Label fromLabel = new Label();
            fromLabel.Text = "从";
            fromLabel.ForeColor = UiTheme.Muted;
            fromLabel.BackColor = UiTheme.Card;
            fromLabel.AutoSize = false;
            fromLabel.Location = new Point(UiTheme.S(42), UiTheme.S(238));
            fromLabel.Size = new Size(UiTheme.S(24), UiTheme.S(32));
            fromLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(fromLabel);

            startInput = new InputBox(UiTheme.Card);
            startInput.Location = new Point(UiTheme.S(68), UiTheme.S(238));
            startInput.Size = new Size(UiTheme.S(54), UiTheme.S(32));
            startInput.TextMaxLength = 2;
            startInput.Value = Math.Max(0, Math.Min(23, quietStart)).ToString();
            Controls.Add(startInput);

            Label midLabel = new Label();
            midLabel.Text = "时    至";
            midLabel.ForeColor = UiTheme.Muted;
            midLabel.BackColor = UiTheme.Card;
            midLabel.AutoSize = false;
            midLabel.Location = new Point(UiTheme.S(132), UiTheme.S(238));
            midLabel.Size = new Size(UiTheme.S(64), UiTheme.S(32));
            midLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(midLabel);

            endInput = new InputBox(UiTheme.Card);
            endInput.Location = new Point(UiTheme.S(202), UiTheme.S(238));
            endInput.Size = new Size(UiTheme.S(54), UiTheme.S(32));
            endInput.TextMaxLength = 2;
            endInput.Value = Math.Max(0, Math.Min(23, quietEnd)).ToString();
            Controls.Add(endInput);

            Label hourLabel = new Label();
            hourLabel.Text = "时（0–23，可跨午夜，如 23 至 7）";
            hourLabel.ForeColor = UiTheme.Muted;
            hourLabel.BackColor = UiTheme.Card;
            hourLabel.AutoSize = false;
            hourLabel.Location = new Point(UiTheme.S(264), UiTheme.S(238));
            hourLabel.Size = new Size(UiTheme.S(150), UiTheme.S(32));
            hourLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(hourLabel);

            hint = new Label();
            hint.Text = "";
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.Location = new Point(UiTheme.S(22), UiTheme.S(280));
            hint.Size = new Size(UiTheme.S(376), UiTheme.S(22));
            hint.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(hint);

            int buttonY = UiTheme.S(334);
            Button cancelButton = new Button();
            cancelButton.Text = "取消";
            cancelButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(UiTheme.S(250), buttonY);
            cancelButton.Size = new Size(UiTheme.S(72), UiTheme.S(30));
            cancelButton.FlatStyle = FlatStyle.Flat;
            cancelButton.BackColor = UiTheme.Control;
            cancelButton.ForeColor = UiTheme.Text;
            cancelButton.FlatAppearance.BorderColor = UiTheme.Line;
            cancelButton.Cursor = Cursors.Hand;
            Controls.Add(cancelButton);

            Button saveButton = new Button();
            saveButton.Text = "保存";
            saveButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            saveButton.Location = new Point(UiTheme.S(332), buttonY);
            saveButton.Size = new Size(UiTheme.S(66), UiTheme.S(30));
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.BackColor = UiTheme.Accent;
            saveButton.ForeColor = Color.White;
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.Cursor = Cursors.Hand;
            saveButton.Click += delegate
            {
                int start, end;
                if (!int.TryParse((startInput.Value ?? "").Trim(), out start) || start < 0 || start > 23 ||
                    !int.TryParse((endInput.Value ?? "").Trim(), out end) || end < 0 || end > 23)
                {
                    hint.Text = "请输入 0–23 之间的整数小时";
                    hint.ForeColor = UiTheme.Bad;
                    return;
                }
                FullEnabled = fullCheck.Checked;
                ConnectEnabled = connectCheck.Checked;
                DisconnectEnabled = disconnectCheck.Checked;
                QuietEnabled = quietCheck.Checked;
                QuietStart = start;
                QuietEnd = end;
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(saveButton);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Owner != null)
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
        }
    }

    internal sealed class BackupRestoreDialog : SafeForm
    {
        public BackupRestoreDialog(AppState backup, string fileName)
        {
            AppState data = backup ?? new AppState();
            int deviceCount = data.Devices != null ? data.Devices.Count : 0;
            int pinnedCount = 0;
            int hiddenCount = 0;
            if (data.Devices != null)
            {
                foreach (DeviceRecord d in data.Devices)
                {
                    if (d == null) continue;
                    if (d.Pinned) pinnedCount++;
                    if (d.Hidden) hiddenCount++;
                }
            }
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "恢复配置备份";
            ClientSize = new Size(UiTheme.S(430), UiTheme.S(274));

            Label title = new Label();
            title.Text = "恢复配置备份";
            title.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            title.ForeColor = UiTheme.Text;
            title.BackColor = UiTheme.Card;
            title.AutoSize = false;
            title.Location = new Point(UiTheme.S(22), UiTheme.S(16));
            title.Size = new Size(UiTheme.S(386), UiTheme.S(28));
            title.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(title);

            Label fileLabel = new Label();
            fileLabel.Text = string.IsNullOrEmpty(fileName) ? "所选备份文件" : fileName;
            fileLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            fileLabel.ForeColor = UiTheme.Muted;
            fileLabel.BackColor = UiTheme.Card;
            fileLabel.AutoSize = false;
            fileLabel.AutoEllipsis = true;
            fileLabel.Location = new Point(UiTheme.S(22), UiTheme.S(46));
            fileLabel.Size = new Size(UiTheme.S(386), UiTheme.S(20));
            fileLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(fileLabel);

            Panel summaryCard = new Panel();
            summaryCard.BackColor = UiTheme.Control;
            summaryCard.Location = new Point(UiTheme.S(22), UiTheme.S(78));
            summaryCard.Size = new Size(UiTheme.S(386), UiTheme.S(92));
            Controls.Add(summaryCard);

            string themeLabel = string.Equals(data.Theme, "light", StringComparison.OrdinalIgnoreCase) ? "浅色"
                : (string.Equals(data.Theme, "system", StringComparison.OrdinalIgnoreCase) ? "跟随系统" : "深色");
            string line1 = "设备 " + deviceCount + " 台  ·  置顶 " + pinnedCount + " 台  ·  已隐藏 " + hiddenCount + " 台";
            string line2 = "低电量 " + data.LowBatteryThreshold + "%  ·  前台 " + UiTheme.FormatDuration(data.PollSeconds) +
                           "  /  后台 " + UiTheme.FormatDuration(data.BackgroundPollSeconds);
            string line3 = "主题 " + themeLabel + "  ·  悬浮条 " + (data.FloatBarVisible ? "开启" : "关闭") +
                           "  ·  设备名称 " + (string.Equals(data.NameLanguage, "en", StringComparison.OrdinalIgnoreCase) ? "英文" : "中文");

            int lineY = UiTheme.S(10);
            string[] lines = { line1, line2, line3 };
            foreach (string lineText in lines)
            {
                Label line = new Label();
                line.Text = lineText;
                line.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
                line.ForeColor = UiTheme.BodyText;
                line.BackColor = UiTheme.Control;
                line.AutoSize = false;
                line.AutoEllipsis = true;
                line.Location = new Point(UiTheme.S(12), lineY);
                line.Size = new Size(UiTheme.S(362), UiTheme.S(22));
                line.TextAlign = ContentAlignment.MiddleLeft;
                summaryCard.Controls.Add(line);
                lineY += UiTheme.S(25);
            }

            Label note = new Label();
            note.Text = "恢复后会立即应用这些设置并重新扫描设备。\r\n当前配置会先自动备份到 data 文件夹，必要时可找回。";
            note.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            note.ForeColor = UiTheme.Muted;
            note.BackColor = UiTheme.Card;
            note.AutoSize = false;
            note.Location = new Point(UiTheme.S(22), UiTheme.S(178));
            note.Size = new Size(UiTheme.S(386), UiTheme.S(36));
            note.TextAlign = ContentAlignment.TopLeft;
            Controls.Add(note);

            int buttonY = UiTheme.S(228);
            PillButton cancelButton = new PillButton("取消", false, UiTheme.Card);
            cancelButton.Location = new Point(UiTheme.S(246), buttonY);
            cancelButton.Size = new Size(UiTheme.S(72), UiTheme.S(30));
            cancelButton.Click += delegate
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            Controls.Add(cancelButton);

            PillButton restoreButton = new PillButton("恢复配置", true, UiTheme.Card);
            restoreButton.Location = new Point(UiTheme.S(326), buttonY);
            restoreButton.Size = new Size(UiTheme.S(82), UiTheme.S(30));
            restoreButton.Click += delegate
            {
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(restoreButton);

            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000;
                return cp;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Owner != null)
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            base.OnKeyDown(e);
        }
    }

    internal sealed class BatteryHealthDialog : SafeForm
    {
        private sealed class BatteryHealthView : Control
        {
            private LaptopInfo info;

            public BatteryHealthView(LaptopInfo value)
            {
                info = value ?? new LaptopInfo();
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                BackColor = UiTheme.Card;
            }

            public void SetInfo(LaptopInfo value)
            {
                info = value ?? new LaptopInfo();
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int pad = UiTheme.S(14);
                if (!info.Present || !info.HealthAvailable || info.HealthPercent < 0)
                {
                    using (Font f1 = new Font("Microsoft YaHei UI", 11f, FontStyle.Bold))
                    using (Font f2 = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
                    {
                        string title = !info.Present ? "未检测到笔记本电池" : "未能读取电池健康信息";
                        TextRenderer.DrawText(g, title, f1,
                            new Rectangle(pad, UiTheme.S(54), Width - pad * 2, UiTheme.S(28)),
                            UiTheme.Text, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                        TextRenderer.DrawText(g, "可能原因：当前设备没有电池，或系统未提供电池报告（powercfg /batteryreport）。", f2,
                            new Rectangle(pad, UiTheme.S(92), Width - pad * 2, UiTheme.S(44)),
                            UiTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                    }
                    return;
                }
                Color healthColor = info.HealthPercent >= 80 ? UiTheme.Good : (info.HealthPercent >= 60 ? UiTheme.Warn : UiTheme.Bad);
                using (Font bigFont = new Font("Microsoft YaHei UI", 28f, FontStyle.Bold))
                using (Font labelFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
                using (Font rowLabelFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular))
                using (Font rowValueFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold))
                using (Font noteFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular))
                {
                    TextRenderer.DrawText(g, info.HealthPercent + "%", bigFont,
                        new Rectangle(pad, UiTheme.S(14), UiTheme.S(118), UiTheme.S(52)),
                        healthColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    TextRenderer.DrawText(g, "电池健康度", labelFont,
                        new Rectangle(pad + UiTheme.S(2), UiTheme.S(68), UiTheme.S(118), UiTheme.S(20)),
                        UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                    int rowX = UiTheme.S(148);
                    int rowW = Width - rowX - pad;
                    int y = UiTheme.S(4);
                    int rowH = UiTheme.S(28);
                    double designedWh = info.DesignedCapacity / 1000.0;
                    double fullWh = info.FullChargeCapacity / 1000.0;
                    double lossWh = Math.Max(0.0, designedWh - fullWh);
                    int lossPercent = info.DesignedCapacity > 0 ? (int)Math.Round(Math.Max(0.0, 100.0 - info.FullChargeCapacity * 100.0 / info.DesignedCapacity)) : 0;

                    DrawDetailRow(g, "设计容量", designedWh.ToString("0.0") + " Wh（" + info.DesignedCapacity.ToString("N0") + " mWh）", rowX, y, rowW, rowH, rowLabelFont, rowValueFont, UiTheme.Text, UiTheme.Muted);
                    y += rowH;
                    DrawDetailRow(g, "实际满容量", fullWh.ToString("0.0") + " Wh（" + info.FullChargeCapacity.ToString("N0") + " mWh）", rowX, y, rowW, rowH, rowLabelFont, rowValueFont, UiTheme.Text, UiTheme.Muted);
                    y += rowH;
                    DrawDetailRow(g, "电池损耗", lossWh.ToString("0.0") + " Wh（" + lossPercent + "%）", rowX, y, rowW, rowH, rowLabelFont, rowValueFont, lossPercent >= 20 ? UiTheme.Warn : UiTheme.Text, UiTheme.Muted);
                    y += rowH;
                    string cycles = info.CycleCount > 0 ? info.CycleCount + " 次" : "系统未提供";
                    DrawDetailRow(g, "循环次数", cycles, rowX, y, rowW, rowH, rowLabelFont, rowValueFont, UiTheme.Text, UiTheme.Muted);

                    int barX = pad;
                    int barY = UiTheme.S(120);
                    int barW = Width - pad * 2;
                    int barH = UiTheme.S(12);
                    using (GraphicsPath track = UiTheme.RoundRect(new Rectangle(barX, barY, barW, barH), barH / 2))
                    using (SolidBrush tb = new SolidBrush(UiTheme.Control))
                    {
                        g.FillPath(tb, track);
                    }
                    int fillW = (int)Math.Round(barW * Math.Max(0, Math.Min(100, info.HealthPercent)) / 100.0);
                    if (fillW > barH)
                    {
                        using (GraphicsPath fp = UiTheme.RoundRect(new Rectangle(barX, barY, fillW, barH), barH / 2))
                        using (SolidBrush fb = new SolidBrush(healthColor))
                        {
                            g.FillPath(fb, fp);
                        }
                    }

                    string status = "";
                    if (info.Percent >= 0)
                    {
                        status = "当前电量 " + info.Percent + "%";
                        if (info.Charging) status += " · 充电中";
                        else if (info.OnAc) status += " · 已接通电源";
                        else status += " · 使用电池";
                    }
                    if (status.Length > 0)
                    {
                        TextRenderer.DrawText(g, status, noteFont,
                            new Rectangle(pad, UiTheme.S(138), Width - pad * 2, UiTheme.S(22)),
                            UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                    string hint = info.HealthPercent >= 80
                        ? "电池状态良好，继续正常使用即可。"
                        : (info.HealthPercent >= 60 ? "电池已有一定损耗，续航会略短于新机，属正常老化范围。" : "电池损耗较明显，若续航明显不足可考虑检修或更换电池。");
                    TextRenderer.DrawText(g, hint, noteFont,
                        new Rectangle(pad, UiTheme.S(166), Width - pad * 2, UiTheme.S(40)),
                        UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
                }
            }

            private static void DrawDetailRow(Graphics g, string label, string value, int x, int y, int width, int height, Font labelFont, Font valueFont, Color valueColor, Color labelColor)
            {
                int labelW = UiTheme.S(78);
                TextRenderer.DrawText(g, label, labelFont,
                    new Rectangle(x, y, labelW, height), labelColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                TextRenderer.DrawText(g, value, valueFont,
                    new Rectangle(x + labelW, y, width - labelW, height), valueColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        public BatteryHealthDialog(LaptopInfo laptop, Action refreshRequested)
        {
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "笔记本电池健康报告";
            ClientSize = new Size(UiTheme.S(470), UiTheme.S(430));

            Label titleLabel = new Label();
            titleLabel.Text = "笔记本电池健康报告";
            titleLabel.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.Text;
            titleLabel.BackColor = UiTheme.Card;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(UiTheme.S(20), UiTheme.S(14));
            titleLabel.Size = new Size(UiTheme.S(420), UiTheme.S(28));
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);

            string sub = "";
            if (laptop != null && laptop.Present)
            {
                sub = string.IsNullOrEmpty(laptop.Model) ? "笔记本电池" : laptop.Model;
                if (!string.IsNullOrEmpty(laptop.BatteryId) && !string.Equals(laptop.BatteryId, laptop.Model, StringComparison.OrdinalIgnoreCase))
                    sub += " · " + laptop.BatteryId;
            }
            Label subLabel = new Label();
            subLabel.Text = sub;
            subLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = UiTheme.Muted;
            subLabel.BackColor = UiTheme.Card;
            subLabel.AutoSize = false;
            subLabel.AutoEllipsis = true;
            subLabel.Location = new Point(UiTheme.S(20), UiTheme.S(42));
            subLabel.Size = new Size(UiTheme.S(430), UiTheme.S(20));
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(subLabel);

            BatteryHealthView view = new BatteryHealthView(laptop);
            view.Location = new Point(UiTheme.S(16), UiTheme.S(68));
            view.Size = new Size(UiTheme.S(438), UiTheme.S(230));
            Controls.Add(view);

            Label hint = new Label();
            hint.Text = "数据来源：Windows 电池报告（powercfg /batteryreport）。健康度 = 实际满容量 ÷ 设计容量，会随充放电循环自然下降，仅供参考。";
            hint.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.Location = new Point(UiTheme.S(20), UiTheme.S(304));
            hint.Size = new Size(UiTheme.S(430), UiTheme.S(54));
            hint.TextAlign = ContentAlignment.TopLeft;
            Controls.Add(hint);

            string modelForRefresh = laptop != null ? (laptop.Model ?? "") : "";
            Button refreshButton = new Button();
            refreshButton.Text = "重新检测";
            refreshButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            refreshButton.Location = new Point(UiTheme.S(282), UiTheme.S(378));
            refreshButton.Size = new Size(UiTheme.S(88), UiTheme.S(30));
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.BackColor = UiTheme.Control;
            refreshButton.ForeColor = UiTheme.Text;
            refreshButton.FlatAppearance.BorderColor = UiTheme.Line;
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.Click += delegate
            {
                refreshButton.Enabled = false;
                refreshButton.Text = "检测中…";
                if (refreshRequested != null) { try { refreshRequested(); } catch { } }
                Task.Run(delegate
                {
                    LaptopInfo fresh = null;
                    try
                    {
                        Backend.RefreshBatteryHealth();
                        fresh = Backend.ReadLaptop(modelForRefresh);
                    }
                    catch { }
                    try
                    {
                        if (!IsDisposed && IsHandleCreated)
                        {
                            BeginInvoke(new Action(delegate
                            {
                                if (fresh != null) view.SetInfo(fresh);
                                hint.Text = "数据来源：Windows 电池报告（powercfg /batteryreport）。最近检测："
                                    + DateTime.Now.ToString("HH:mm:ss")
                                    + "。健康度 = 实际满容量 ÷ 设计容量，会随充放电循环自然下降，仅供参考。";
                                refreshButton.Text = "重新检测";
                                refreshButton.Enabled = true;
                            }));
                        }
                    }
                    catch { }
                });
            };
            Controls.Add(refreshButton);

            Button closeButton = new Button();
            closeButton.Text = "关闭";
            closeButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            closeButton.DialogResult = DialogResult.Cancel;
            closeButton.Location = new Point(UiTheme.S(380), UiTheme.S(378));
            closeButton.Size = new Size(UiTheme.S(70), UiTheme.S(30));
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.BackColor = UiTheme.Control;
            closeButton.ForeColor = UiTheme.Text;
            closeButton.FlatAppearance.BorderColor = UiTheme.Line;
            closeButton.Cursor = Cursors.Hand;
            Controls.Add(closeButton);
            CancelButton = closeButton;
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (Owner != null)
                Location = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
            {
                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                Location = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            base.OnKeyDown(e);
        }
    }

    internal sealed class HistoryDialog : SafeForm
    {
        protected override bool FixWindowSize
        {
            get { return false; }
        }

        private sealed class ChartPanel : Control
        {
            private readonly List<BatterySample> samples;
            private int rangeHours;

            public ChartPanel(List<BatterySample> samples, int rangeHours)
            {
                this.samples = samples ?? new List<BatterySample>();
                this.rangeHours = rangeHours;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                         ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
                BackColor = UiTheme.Card;
            }

            public void SetRange(int hours)
            {
                rangeHours = hours;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                int left = UiTheme.S(36);
                int right = Width - UiTheme.S(12);
                int top = UiTheme.S(12);
                int bottom = Height - UiTheme.S(26);
                int plotW = right - left;
                int plotH = bottom - top;
                if (plotW <= 0 || plotH <= 0) return;

                using (Font axisFont = new Font("Microsoft YaHei UI", 7.5f, FontStyle.Regular))
                {
                    for (int p = 0; p <= 100; p += 25)
                    {
                        int y = bottom - (int)Math.Round(plotH * p / 100.0);
                        using (Pen grid = new Pen(UiTheme.Line, 1f))
                        {
                            g.DrawLine(grid, left, y, right, y);
                        }
                        TextRenderer.DrawText(g, p.ToString(), axisFont,
                            new Rectangle(0, y - UiTheme.S(8), left - UiTheme.S(5), UiTheme.S(16)),
                            UiTheme.Muted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                    DateTime now = DateTime.Now;
                    DateTime start = now.AddHours(-rangeHours);
                    for (int i = 0; i <= 4; i++)
                    {
                        int x = left + (int)Math.Round(plotW * i / 4.0);
                        DateTime t = start.AddSeconds(rangeHours * 3600.0 * i / 4.0);
                        string label = rangeHours <= 24 ? t.ToString("HH:mm") : t.ToString("MM-dd");
                        TextRenderer.DrawText(g, label, axisFont,
                            new Rectangle(x - UiTheme.S(24), bottom + UiTheme.S(4), UiTheme.S(48), UiTheme.S(16)),
                            UiTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.NoPadding);
                    }

                    List<BatterySample> visible = new List<BatterySample>();
                    DateTime startTime = now.AddHours(-rangeHours);
                    foreach (BatterySample s in samples)
                    {
                        DateTime t;
                        if (s == null || !DateTime.TryParse(s.T, out t)) continue;
                        if (t < startTime || t > now) continue;
                        visible.Add(s);
                    }
                    if (visible.Count < 2)
                    {
                        TextRenderer.DrawText(g, "暂无足够数据，继续使用一段时间后显示曲线", Font,
                            new Rectangle(left, top, plotW, plotH),
                            UiTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                        return;
                    }
                    double totalSeconds = Math.Max(1.0, (now - startTime).TotalSeconds);
                    Point prev = Point.Empty;
                    DateTime prevTime = DateTime.MinValue;
                    bool prevCharging = false;
                    for (int i = 0; i < visible.Count; i++)
                    {
                        BatterySample s = visible[i];
                        DateTime t;
                        if (!DateTime.TryParse(s.T, out t)) continue;
                        int lv = Math.Max(0, Math.Min(100, s.L));
                        int x = left + (int)Math.Round(plotW * (t - startTime).TotalSeconds / totalSeconds);
                        int y = bottom - (int)Math.Round(plotH * lv / 100.0);
                        Point cur = new Point(x, y);
                        if (i > 0 && prevTime != DateTime.MinValue)
                        {
                            double gapHours = (t - prevTime).TotalHours;
                            bool chargingSeg = prevCharging || s.C;
                            Color lineColor = chargingSeg ? UiTheme.Orange : UiTheme.Accent;
                            if (gapHours <= Math.Max(2.0, rangeHours / 12.0))
                            {
                                using (Pen pen = new Pen(lineColor, UiTheme.S(2.2f)))
                                {
                                    pen.StartCap = LineCap.Round;
                                    pen.EndCap = LineCap.Round;
                                    g.DrawLine(pen, prev, cur);
                                }
                            }
                        }
                        prev = cur;
                        prevTime = t;
                        prevCharging = s.C;
                    }
                    if (prevTime != DateTime.MinValue)
                    {
                        using (SolidBrush dot = new SolidBrush(UiTheme.Accent))
                        {
                            int r = UiTheme.S(3);
                            g.FillEllipse(dot, prev.X - r, prev.Y - r, r * 2, r * 2);
                        }
                    }
                    using (Font legendFont = new Font("Microsoft YaHei UI", 7.5f, FontStyle.Regular))
                    {
                        using (Pen p = new Pen(UiTheme.Accent, 2f))
                            g.DrawLine(p, right - UiTheme.S(86), top + UiTheme.S(4), right - UiTheme.S(72), top + UiTheme.S(4));
                        TextRenderer.DrawText(g, "放电", legendFont, new Rectangle(right - UiTheme.S(68), top - UiTheme.S(3), UiTheme.S(30), UiTheme.S(15)),
                            UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                        using (Pen p = new Pen(UiTheme.Orange, 2f))
                            g.DrawLine(p, right - UiTheme.S(40), top + UiTheme.S(4), right - UiTheme.S(28), top + UiTheme.S(4));
                        TextRenderer.DrawText(g, "充电", legendFont, new Rectangle(right - UiTheme.S(25), top - UiTheme.S(3), UiTheme.S(30), UiTheme.S(15)),
                            UiTheme.Muted, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    }
                }
            }
        }

        private readonly DeviceRecord record;
        private readonly List<BatterySample> samples;
        private readonly ChartPanel chart;
        private readonly Label titleLabel;
        private readonly Label subLabel;
        private readonly Label summaryLabel;
        private readonly Label estimateLabel;
        private readonly Label hint;
        private readonly Button range24;
        private readonly Button range7d;
        private readonly Button closeButton;
        private int rangeHours;

        public HistoryDialog(DeviceRecord record, List<BatterySample> samples)
        {
            this.record = record;
            this.samples = samples ?? new List<BatterySample>();
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            KeyPreview = true;
            Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Text = "电量历史与续航";
            ClientSize = new Size(UiTheme.S(500), UiTheme.S(478));

            titleLabel = new Label();
            titleLabel.Text = "电量历史与续航";
            titleLabel.Font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.Text;
            titleLabel.BackColor = UiTheme.Card;
            titleLabel.AutoSize = false;
            titleLabel.Location = new Point(UiTheme.S(20), UiTheme.S(14));
            titleLabel.Size = new Size(UiTheme.S(300), UiTheme.S(28));
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(titleLabel);

            subLabel = new Label();
            subLabel.Text = record == null ? "" : UiTheme.DisplayName(record);
            subLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            subLabel.ForeColor = UiTheme.Muted;
            subLabel.BackColor = UiTheme.Card;
            subLabel.AutoSize = false;
            subLabel.AutoEllipsis = true;
            subLabel.Location = new Point(UiTheme.S(20), UiTheme.S(42));
            subLabel.Size = new Size(UiTheme.S(460), UiTheme.S(20));
            subLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(subLabel);

            string currentText = "当前电量：";
            if (record != null && record.Level.HasValue) currentText += (record.Estimate ? "约 " : "") + record.Level.Value + "%";
            else currentText += "未知";
            if (record != null && record.Charging) currentText += " · 充电中";
            else if (record != null && !record.Online) currentText += " · 设备未连接";
            summaryLabel = new Label();
            summaryLabel.Text = currentText;
            summaryLabel.Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold);
            summaryLabel.ForeColor = UiTheme.Text;
            summaryLabel.BackColor = UiTheme.Card;
            summaryLabel.AutoSize = false;
            summaryLabel.AutoEllipsis = true;
            summaryLabel.Location = new Point(UiTheme.S(20), UiTheme.S(68));
            summaryLabel.Size = new Size(UiTheme.S(320), UiTheme.S(24));
            summaryLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(summaryLabel);

            estimateLabel = new Label();
            estimateLabel.Text = BuildEstimate();
            estimateLabel.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
            estimateLabel.ForeColor = UiTheme.Accent;
            estimateLabel.BackColor = UiTheme.Card;
            estimateLabel.AutoSize = false;
            estimateLabel.AutoEllipsis = true;
            estimateLabel.Location = new Point(UiTheme.S(20), UiTheme.S(94));
            estimateLabel.Size = new Size(UiTheme.S(460), UiTheme.S(20));
            estimateLabel.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(estimateLabel);

            rangeHours = 24;
            range24 = new Button();
            range24.Text = "24 小时";
            range24.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            range24.Location = new Point(UiTheme.S(350), UiTheme.S(68));
            range24.Size = new Size(UiTheme.S(62), UiTheme.S(26));
            range24.FlatStyle = FlatStyle.Flat;
            range24.FlatAppearance.BorderSize = 0;
            range24.Cursor = Cursors.Hand;
            range24.Click += delegate { SetRange(24); };
            Controls.Add(range24);

            range7d = new Button();
            range7d.Text = "7 天";
            range7d.Font = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
            range7d.Location = new Point(UiTheme.S(418), UiTheme.S(68));
            range7d.Size = new Size(UiTheme.S(62), UiTheme.S(26));
            range7d.FlatStyle = FlatStyle.Flat;
            range7d.FlatAppearance.BorderSize = 0;
            range7d.Cursor = Cursors.Hand;
            range7d.Click += delegate { SetRange(168); };
            Controls.Add(range7d);
            UpdateRangeButtons();

            chart = new ChartPanel(this.samples, rangeHours);
            chart.Location = new Point(UiTheme.S(18), UiTheme.S(124));
            chart.Size = new Size(UiTheme.S(464), UiTheme.S(252));
            chart.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            Controls.Add(chart);

            hint = new Label();
            hint.Text = "电量变化或每 5 分钟记录一次，最多保留 7 天；曲线中断表示设备未连接或休眠。";
            hint.Font = new Font("Microsoft YaHei UI", 8f, FontStyle.Regular);
            hint.ForeColor = UiTheme.Muted;
            hint.BackColor = UiTheme.Card;
            hint.AutoSize = false;
            hint.AutoEllipsis = false;
            hint.TextAlign = ContentAlignment.MiddleLeft;
            Controls.Add(hint);

            closeButton = new Button();
            closeButton.Text = "关闭";
            closeButton.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
            closeButton.DialogResult = DialogResult.Cancel;
            closeButton.Location = new Point(UiTheme.S(410), UiTheme.S(424));
            closeButton.Size = new Size(UiTheme.S(70), UiTheme.S(30));
            closeButton.FlatStyle = FlatStyle.Flat;
            closeButton.BackColor = UiTheme.Control;
            closeButton.ForeColor = UiTheme.Text;
            closeButton.FlatAppearance.BorderColor = UiTheme.Line;
            closeButton.Cursor = Cursors.Hand;
            Controls.Add(closeButton);
            CancelButton = closeButton;
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
            ApplyResponsiveLayout();
        }

        private static Size ComputeResponsiveClientSize(Rectangle workingArea, int ownerWidth)
        {
            int margin = UiTheme.S(16);
            int availW = Math.Max(1, workingArea.Width - margin);
            int availH = Math.Max(1, workingArea.Height - margin);
            int w = Math.Min(UiTheme.S(500), availW);
            int minW = Math.Min(UiTheme.S(300), availW);
            if (ownerWidth > 0)
            {
                w = Math.Min(w, ownerWidth);
                minW = Math.Min(minW, ownerWidth);
            }
            w = Math.Max(minW, w);
            int h = Math.Min(UiTheme.S(478), availH);
            h = Math.Max(Math.Min(UiTheme.S(300), availH), h);
            return new Size(w, h);
        }

        private void ApplyResponsiveLayout()
        {
            int w = ClientSize.Width;
            int h = ClientSize.Height;
            int pad = UiTheme.S(20);
            int contentW = Math.Max(1, w - pad * 2);

            titleLabel.Location = new Point(pad, UiTheme.S(14));
            titleLabel.Size = new Size(contentW, UiTheme.S(28));

            subLabel.Location = new Point(pad, UiTheme.S(42));
            subLabel.Size = new Size(contentW, UiTheme.S(20));

            int btnW = UiTheme.S(62);
            int btnH = UiTheme.S(26);
            int btnGap = UiTheme.S(6);
            range7d.Size = new Size(btnW, btnH);
            range24.Size = new Size(btnW, btnH);
            range7d.Location = new Point(Math.Max(pad, w - pad - btnW), UiTheme.S(68));
            range24.Location = new Point(Math.Max(pad, range7d.Left - btnGap - btnW), UiTheme.S(68));

            summaryLabel.Location = new Point(pad, UiTheme.S(68));
            summaryLabel.Size = new Size(Math.Max(UiTheme.S(60), range24.Left - UiTheme.S(10) - pad), UiTheme.S(24));

            estimateLabel.Location = new Point(pad, UiTheme.S(94));
            estimateLabel.Size = new Size(contentW, UiTheme.S(20));

            int closeW = UiTheme.S(70);
            int closeH = UiTheme.S(30);
            int bottomPad = UiTheme.S(24);
            int closeY = h - bottomPad - closeH;
            closeButton.Size = new Size(closeW, closeH);
            closeButton.Location = new Point(w - pad - closeW, closeY);

            Size hintSize = TextRenderer.MeasureText(hint.Text, hint.Font, new Size(contentW, UiTheme.S(200)),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
            int hintH = Math.Max(UiTheme.S(20), hintSize.Height + UiTheme.S(2));
            int hintY = closeY - UiTheme.S(12) - hintH;
            hint.Location = new Point(pad, hintY);
            hint.Size = new Size(contentW, hintH);

            int chartTop = UiTheme.S(124);
            int chartBottom = hintY - UiTheme.S(8);
            int chartH = Math.Max(1, chartBottom - chartTop);
            chart.Location = new Point(UiTheme.S(18), chartTop);
            chart.Size = new Size(Math.Max(1, w - UiTheme.S(36)), chartH);
        }

        private void FitToOwnerScreen()
        {
            Screen screen;
            try { screen = Owner != null ? Screen.FromControl(Owner) : Screen.PrimaryScreen; }
            catch { screen = Screen.PrimaryScreen; }
            Rectangle wa = screen.WorkingArea;
            int ownerW = Owner != null && Owner.Width > 0 ? Owner.Width : 0;
            Size target = ComputeResponsiveClientSize(wa, ownerW);
            if (ClientSize != target) ClientSize = target;
            ApplyResponsiveLayout();
            ApplyRegion();

            Point desired;
            if (Owner != null)
                desired = new Point(Owner.Left + (Owner.Width - Width) / 2, Owner.Top + (Owner.Height - Height) / 2);
            else
                desired = new Point(wa.Left + (wa.Width - Width) / 2, wa.Top + (wa.Height - Height) / 2);
            int x = Math.Max(wa.Left, Math.Min(desired.X, wa.Right - Width));
            int y = Math.Max(wa.Top, Math.Min(desired.Y, wa.Bottom - Height));
            Location = new Point(x, y);
        }

        private void SetRange(int hours)
        {
            rangeHours = hours;
            chart.SetRange(hours);
            UpdateRangeButtons();
        }

        private void UpdateRangeButtons()
        {
            bool sel24 = rangeHours <= 24;
            range24.BackColor = sel24 ? UiTheme.Accent : UiTheme.Control;
            range24.ForeColor = sel24 ? Color.White : UiTheme.Text;
            range7d.BackColor = sel24 ? UiTheme.Control : UiTheme.Accent;
            range7d.ForeColor = sel24 ? UiTheme.Text : Color.White;
        }

        private string BuildEstimate()
        {
            if (record == null) return "";
            if (record.Charging || record.FullOnCharger) return "正在充电，暂不估算续航";
            if (!record.Online) return "设备当前未连接，仅显示历史记录";
            if (!record.Level.HasValue) return "当前电量未知，暂无法估算续航";
            int current = record.Level.Value;
            if (current >= 100) return "已充满";
            DateTime now = DateTime.Now;
            BatterySample first = null;
            DateTime firstTime = DateTime.MinValue;
            foreach (BatterySample s in samples)
            {
                if (s == null) continue;
                DateTime t;
                if (!DateTime.TryParse(s.T, out t)) continue;
                double ageHours = (now - t).TotalHours;
                if (ageHours < 0 || ageHours > 6) continue;
                if (s.L <= current) continue;
                if (first == null || t < firstTime)
                {
                    first = s;
                    firstTime = t;
                }
            }
            if (first == null) return "近期电量平稳或数据不足，暂无法估算续航";
            double hours = (now - firstTime).TotalHours;
            int drop = first.L - current;
            if (hours < 0.2 || drop < 2) return "近期数据不足，继续使用一段时间后可估算续航";
            double rate = drop / hours;
            if (rate < 0.15) return "电量消耗很慢，暂无法准确估算";
            double remaining = current / rate;
            if (remaining > 99.0) return "按近期放电速度估算：可用超过 99 小时";
            if (remaining <= 0.1) return "按近期放电速度估算：不足 6 分钟";
            int h = (int)remaining;
            int m = (int)Math.Round((remaining - h) * 60.0);
            if (m >= 60)
            {
                h++;
                m = 0;
            }
            return "按近期放电速度估算：约 " + h + " 小时 " + m + " 分钟";
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width - 1, Height - 1), UiTheme.S(14)))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                e.Graphics.DrawPath(border, path);
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            FitToOwnerScreen();
        }

        protected override void OnShown(EventArgs e)
        {
            FitToOwnerScreen();
            base.OnShown(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                e.Handled = true;
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
            base.OnKeyDown(e);
        }
    }

    internal sealed class FloatingBatteryForm : SafeForm
    {
        private sealed class Row
        {
            public string Id;
            public string Name;
            public string Kind;
            public int? Level;
            public bool Charging;
            public bool IsLaptop;
            public bool Pinned;
            public int SortOrder;
        }

        private const string NoneId = "__none__";
        public event Action OpenRequested;
        public event Action CloseRequested;
        public event Action<bool> TopMostChanged;
        public event Action<double> OpacityChanged;
        public event Action<int, int> Moved;
        public event Action<bool> MiniChanged;
        public event Action<List<string>> DeviceSelectionChanged;

        private readonly List<Row> rows = new List<Row>();
        private readonly List<Row> allRows = new List<Row>();
        private readonly ContextMenuStrip menu;
        private readonly ToolStripMenuItem topMostItem;
        private readonly ToolStripMenuItem opacity100;
        private readonly ToolStripMenuItem opacity88;
        private readonly ToolStripMenuItem opacity75;
        private readonly ToolStripMenuItem devicesMenu;
        private readonly ToolStripMenuItem miniItem;
        private List<string> selectedIds = new List<string>();
        private bool miniValue;
        private bool dragging;
        private Point dragOffset;
        private bool topMostValue;
        private double opacityValue;
        private readonly Font titleFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
        private readonly Font nameFont = new Font("Microsoft YaHei UI", 8.5f, FontStyle.Regular);
        private readonly Font percentFont = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold);
        private readonly Font hintFont = new Font("Microsoft YaHei UI", 7.5f, FontStyle.Regular);

        public FloatingBatteryForm(bool topMost, double opacity, bool mini)
        {
            topMostValue = topMost;
            opacityValue = Math.Max(0.5, Math.Min(1.0, opacity));
            miniValue = mini;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = topMostValue;
            Opacity = opacityValue;
            BackColor = UiTheme.Card;
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Font = nameFont;
            Text = "外设电量悬浮条";
            Size = new Size(UiTheme.S(250), UiTheme.S(84));

            menu = new ContextMenuStrip();
            menu.Renderer = new CleanMenuRenderer();
            menu.ShowImageMargin = false;
            menu.ShowCheckMargin = true;
            menu.BackColor = UiTheme.Card;
            menu.ForeColor = UiTheme.Text;
            menu.Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Regular);
            menu.Padding = new Padding(UiTheme.S(6), UiTheme.S(6), UiTheme.S(6), UiTheme.S(6));
            ToolStripMenuItem openItem = new ToolStripMenuItem("打开主面板");
            openItem.Click += delegate
            {
                Action h = OpenRequested;
                if (h != null) h();
            };
            topMostItem = new ToolStripMenuItem("窗口置顶");
            topMostItem.Checked = topMostValue;
            topMostItem.Click += delegate
            {
                topMostValue = !topMostValue;
                TopMost = topMostValue;
                topMostItem.Checked = topMostValue;
                Action<bool> h = TopMostChanged;
                if (h != null) h(topMostValue);
            };
            ToolStripMenuItem opacityItem = new ToolStripMenuItem("透明度");
            opacityItem.DropDown.Renderer = menu.Renderer;
            opacityItem.DropDown.BackColor = UiTheme.Card;
            opacityItem.DropDown.ForeColor = UiTheme.Text;
            opacity100 = new ToolStripMenuItem("100%");
            opacity88 = new ToolStripMenuItem("88%");
            opacity75 = new ToolStripMenuItem("75%");
            opacity100.Click += delegate { SetOpacity(1.0); };
            opacity88.Click += delegate { SetOpacity(0.88); };
            opacity75.Click += delegate { SetOpacity(0.75); };
            opacityItem.DropDownItems.Add(opacity100);
            opacityItem.DropDownItems.Add(opacity88);
            opacityItem.DropDownItems.Add(opacity75);

            devicesMenu = new ToolStripMenuItem("显示的设备");
            devicesMenu.DropDown.Renderer = menu.Renderer;
            devicesMenu.DropDown.BackColor = UiTheme.Card;
            devicesMenu.DropDown.ForeColor = UiTheme.Text;

            miniItem = new ToolStripMenuItem("迷你模式（仅图标 + 电量）");
            miniItem.Checked = miniValue;
            miniItem.Click += delegate
            {
                miniValue = !miniValue;
                miniItem.Checked = miniValue;
                Action<bool> h = MiniChanged;
                if (h != null) h(miniValue);
            };

            ToolStripMenuItem closeItem = new ToolStripMenuItem("关闭悬浮条");
            closeItem.Click += delegate
            {
                Action h = CloseRequested;
                if (h != null) h();
            };
            menu.Items.Add(openItem);
            menu.Items.Add(topMostItem);
            menu.Items.Add(opacityItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(devicesMenu);
            menu.Items.Add(miniItem);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(closeItem);
            foreach (ToolStripItem item in menu.Items)
            {
                item.Padding = new Padding(UiTheme.S(8), UiTheme.S(5), UiTheme.S(14), UiTheme.S(5));
            }
            menu.Opening += delegate
            {
                UpdateOpacityChecks();
                miniItem.Checked = miniValue;
                RebuildDeviceSelectionMenu();
            };
            CleanMenuRenderer modernMenu = menu.Renderer as CleanMenuRenderer;
            if (modernMenu != null) modernMenu.ApplyModernStyle(menu);
            ContextMenuStrip = menu;
            UpdateOpacityChecks();

            MouseDown += OnBarMouseDown;
            MouseMove += OnBarMouseMove;
            MouseUp += OnBarMouseUp;
            DoubleClick += delegate
            {
                Action h = OpenRequested;
                if (h != null) h();
            };
            Resize += delegate { ApplyRegion(); };
            ApplyRegion();
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000080;
                return cp;
            }
        }

        private void SetOpacity(double value)
        {
            opacityValue = Math.Max(0.5, Math.Min(1.0, value));
            Opacity = opacityValue;
            UpdateOpacityChecks();
            Action<double> h = OpacityChanged;
            if (h != null) h(opacityValue);
        }

        private void UpdateOpacityChecks()
        {
            opacity100.Checked = Math.Abs(opacityValue - 1.0) < 0.02;
            opacity88.Checked = Math.Abs(opacityValue - 0.88) < 0.02;
            opacity75.Checked = Math.Abs(opacityValue - 0.75) < 0.02;
        }

        private void NotifySelection(List<string> ids)
        {
            selectedIds = ids ?? new List<string>();
            Action<List<string>> h = DeviceSelectionChanged;
            if (h != null) h(new List<string>(selectedIds));
        }

        private void RebuildDeviceSelectionMenu()
        {
            if (devicesMenu == null) return;
            devicesMenu.DropDownItems.Clear();
            bool showAll = selectedIds == null || selectedIds.Count == 0;
            ToolStripMenuItem allItem = new ToolStripMenuItem("显示全部设备");
            allItem.Checked = showAll;
            allItem.Click += delegate
            {
                NotifySelection(new List<string>());
            };
            devicesMenu.DropDownItems.Add(allItem);
            devicesMenu.DropDownItems.Add(new ToolStripSeparator());
            int count = 0;
            foreach (Row r in allRows)
            {
                if (r.IsLaptop) continue;
                count++;
                string id = r.Id ?? "";
                ToolStripMenuItem di = new ToolStripMenuItem(r.Name ?? id);
                bool isNone = selectedIds != null && selectedIds.Contains(NoneId);
                bool included = showAll || (!isNone && selectedIds != null && selectedIds.Contains(id));
                di.Checked = included;
                string capturedId = id;
                di.Click += delegate
                {
                    List<string> cur = new List<string>(selectedIds ?? new List<string>());
                    bool wasAll = cur.Count == 0;
                    bool containsNone = cur.Contains(NoneId);
                    if (containsNone) cur.Remove(NoneId);
                    if (wasAll)
                    {
                        foreach (Row rr in allRows)
                        {
                            if (rr.IsLaptop || string.IsNullOrEmpty(rr.Id)) continue;
                            if (!cur.Contains(rr.Id)) cur.Add(rr.Id);
                        }
                        cur.Remove(capturedId);
                        if (cur.Count == 0) cur.Add(NoneId);
                    }
                    else
                    {
                        if (cur.Contains(capturedId)) cur.Remove(capturedId);
                        else cur.Add(capturedId);
                        if (cur.Count == 0) cur.Add(NoneId);
                    }
                    NotifySelection(cur);
                };
                devicesMenu.DropDownItems.Add(di);
            }
            if (count == 0)
            {
                ToolStripMenuItem emptyItem = new ToolStripMenuItem("暂无已连接外设");
                emptyItem.Enabled = false;
                devicesMenu.DropDownItems.Add(emptyItem);
            }
        }

        public void SetData(LaptopInfo laptop, List<DeviceRecord> devices, List<string> selectedDeviceIds, bool mini)
        {
            selectedIds = selectedDeviceIds != null ? new List<string>(selectedDeviceIds) : new List<string>();
            miniValue = mini;
            allRows.Clear();
            if (laptop != null && laptop.Present && laptop.Percent >= 0)
            {
                Row lr = new Row();
                lr.Id = "laptop";
                lr.Name = "笔记本";
                lr.Kind = "laptop";
                lr.Level = laptop.Percent;
                lr.Charging = laptop.Charging;
                lr.IsLaptop = true;
                allRows.Add(lr);
            }
            List<DeviceRecord> online = new List<DeviceRecord>();
            if (devices != null)
            {
                foreach (DeviceRecord d in devices)
                {
                    if (d == null || d.Hidden || !d.Online) continue;
                    online.Add(d);
                }
            }
            online.Sort(UiTheme.CompareDeviceOrder);
            bool showAll = selectedIds.Count == 0;
            bool showNone = selectedIds.Contains(NoneId);
            foreach (DeviceRecord d in online)
            {
                if (!showAll && (showNone || !selectedIds.Contains(d.Id ?? ""))) continue;
                Row r = new Row();
                r.Id = d.Id ?? "";
                r.Name = UiTheme.DisplayName(d);
                r.Kind = d.Kind ?? "";
                r.Level = d.Level;
                r.Charging = d.Charging || d.FullOnCharger;
                r.Pinned = d.Pinned;
                r.SortOrder = d.SortOrder;
                allRows.Add(r);
            }
            rows.Clear();
            int maxRows = miniValue ? 8 : 8;
            for (int i = 0; i < allRows.Count && i < maxRows; i++) rows.Add(allRows[i]);
            int header = miniValue ? UiTheme.S(30) : UiTheme.S(38);
            int newWidth;
            int newHeight;
            if (miniValue)
            {
                newWidth = UiTheme.S(168);
                int cols = 2;
                int chipRows = (rows.Count + cols - 1) / cols;
                if (rows.Count == 0) newHeight = UiTheme.S(66);
                else newHeight = header + chipRows * UiTheme.S(30) + UiTheme.S(10);
            }
            else
            {
                newWidth = UiTheme.S(250);
                int rowH = UiTheme.S(36);
                if (rows.Count == 0) newHeight = UiTheme.S(84);
                else newHeight = header + rows.Count * rowH + UiTheme.S(10) + (allRows.Count > maxRows ? UiTheme.S(18) : 0);
            }
            int oldBottom = Bottom;
            int oldRight = Right;
            Size = new Size(newWidth, newHeight);
            if (oldRight > 0 && Left + Width > Screen.PrimaryScreen.WorkingArea.Right)
                Left = Math.Max(Screen.PrimaryScreen.WorkingArea.Left, Screen.PrimaryScreen.WorkingArea.Right - Width);
            if (oldBottom > 0 && Top + Height > Screen.PrimaryScreen.WorkingArea.Bottom)
                Top = Math.Max(Screen.PrimaryScreen.WorkingArea.Top, Screen.PrimaryScreen.WorkingArea.Bottom - Height);
            ApplyRegion();
            Invalidate();
        }

        public void ApplyTheme()
        {
            BackColor = UiTheme.Card;
            menu.BackColor = UiTheme.Card;
            menu.ForeColor = UiTheme.Text;
            menu.Invalidate();
            foreach (ToolStripItem item in menu.Items)
            {
                ToolStripMenuItem mi = item as ToolStripMenuItem;
                if (mi != null && mi.DropDown != null)
                {
                    mi.DropDown.BackColor = UiTheme.Card;
                    mi.DropDown.ForeColor = UiTheme.Text;
                    mi.DropDown.Invalidate();
                }
            }
            Invalidate();
        }

        private void ApplyRegion()
        {
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(ClientRectangle, UiTheme.S(14)))
                {
                    Region = new Region(path);
                }
            }
            catch { }
        }

        private void OnBarMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            dragging = true;
            dragOffset = e.Location;
        }

        private void OnBarMouseMove(object sender, MouseEventArgs e)
        {
            if (!dragging || e.Button != MouseButtons.Left) return;
            Point screen = PointToScreen(e.Location);
            Location = new Point(screen.X - dragOffset.X, screen.Y - dragOffset.Y);
        }

        private void OnBarMouseUp(object sender, MouseEventArgs e)
        {
            if (!dragging) return;
            dragging = false;
            Action<int, int> h = Moved;
            if (h != null) h(Left, Top);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            double step = e.Delta > 0 ? 0.05 : -0.05;
            SetOpacity(opacityValue + step);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle full = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = UiTheme.RoundRect(full, UiTheme.S(14)))
            using (SolidBrush fill = new SolidBrush(UiTheme.Card))
            using (Pen border = new Pen(UiTheme.DialogBorder, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
            int header = miniValue ? UiTheme.S(30) : UiTheme.S(38);
            Rectangle titleRect = new Rectangle(UiTheme.S(14), UiTheme.S(6), UiTheme.S(90), UiTheme.S(22));
            TextRenderer.DrawText(g, miniValue ? "电量" : "外设电量", titleFont, titleRect, UiTheme.Text,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            string hintText = miniValue ? "双击 · 右键" : "双击开关面板 · 右键设置";
            int hintW = miniValue ? UiTheme.S(68) : UiTheme.S(128);
            Rectangle hintRect = new Rectangle(Width - hintW - UiTheme.S(10), UiTheme.S(6), hintW, UiTheme.S(22));
            TextRenderer.DrawText(g, hintText, hintFont, hintRect, UiTheme.Muted,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            using (Pen sep = new Pen(UiTheme.Line, 1f))
            {
                g.DrawLine(sep, UiTheme.S(12), header - UiTheme.S(1), Width - UiTheme.S(12), header - UiTheme.S(1));
            }
            if (rows.Count == 0)
            {
                TextRenderer.DrawText(g, miniValue ? "暂无设备" : "暂无已连接外设", nameFont,
                    new Rectangle(UiTheme.S(12), header, Width - UiTheme.S(24), Height - header - UiTheme.S(4)),
                    UiTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }
            if (miniValue)
            {
                int pad = UiTheme.S(10);
                int gap = UiTheme.S(6);
                int chipW = (Width - pad * 2 - gap) / 2;
                int chipH = UiTheme.S(26);
                int rowH = UiTheme.S(30);
                for (int i = 0; i < rows.Count; i++)
                {
                    Row r = rows[i];
                    int col = i % 2;
                    int rowIdx = i / 2;
                    int x = pad + col * (chipW + gap);
                    int y = header + rowIdx * rowH;
                    using (GraphicsPath cp = UiTheme.RoundRect(new Rectangle(x, y, chipW, chipH), UiTheme.S(8)))
                    using (SolidBrush cb = new SolidBrush(UiTheme.Control))
                    {
                        g.FillPath(cb, cp);
                    }
                    int dot = UiTheme.S(16);
                    Color dotColor = r.IsLaptop ? UiTheme.Blue : UiTheme.KindColor(r.Kind);
                    using (SolidBrush db = new SolidBrush(dotColor))
                    {
                        g.FillEllipse(db, x + UiTheme.S(5), y + (chipH - dot) / 2, dot, dot);
                    }
                    string glyph = r.IsLaptop ? "本" : UiTheme.KindGlyph(r.Kind);
                    TextRenderer.DrawText(g, glyph, hintFont, new Rectangle(x + UiTheme.S(5), y + (chipH - dot) / 2, dot, dot), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    string percentText = r.Level.HasValue ? ((r.Level.Value) + "%") : "--";
                    Color pctColor = r.Charging ? UiTheme.Blue : (r.Level.HasValue ? UiTheme.LevelColor(r.Level.Value) : UiTheme.Muted);
                    Rectangle chipTextRect = new Rectangle(x + UiTheme.S(23), y, chipW - UiTheme.S(25), chipH);
                    TextRenderer.DrawText(g, percentText, percentFont, chipTextRect, pctColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                }
                return;
            }
            int rowHt = UiTheme.S(36);
            for (int i = 0; i < rows.Count; i++)
            {
                Row r = rows[i];
                int y = header + i * rowHt;
                int dotSize = UiTheme.S(7);
                Color dotColor = r.IsLaptop ? UiTheme.Blue : UiTheme.KindColor(r.Kind);
                using (SolidBrush db = new SolidBrush(dotColor))
                {
                    g.FillEllipse(db, UiTheme.S(14), y + UiTheme.S(17) - dotSize / 2, dotSize, dotSize);
                }
                string percentText = r.Level.HasValue ? ((r.Level.Value) + "%") : "--";
                Rectangle pctRect = new Rectangle(Width - UiTheme.S(58), y + UiTheme.S(4), UiTheme.S(44), UiTheme.S(20));
                Color pctColor = r.Charging ? UiTheme.Blue : (r.Level.HasValue ? UiTheme.LevelColor(r.Level.Value) : UiTheme.Muted);
                TextRenderer.DrawText(g, percentText, percentFont, pctRect, pctColor,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                int nameX = UiTheme.S(26);
                int nameW = Width - UiTheme.S(26) - UiTheme.S(62);
                if (r.Pinned)
                {
                    TextRenderer.DrawText(g, "\uE718", hintFont, new Rectangle(UiTheme.S(25), y + UiTheme.S(5), UiTheme.S(13), UiTheme.S(18)), UiTheme.Accent,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                    nameX = UiTheme.S(39);
                    nameW = Width - UiTheme.S(39) - UiTheme.S(62);
                }
                Rectangle nameRect = new Rectangle(nameX, y + UiTheme.S(4), nameW, UiTheme.S(20));
                TextRenderer.DrawText(g, r.Name ?? "", nameFont, nameRect, UiTheme.Text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                int barX = UiTheme.S(14);
                int barW = Width - UiTheme.S(28);
                int barY = y + UiTheme.S(28);
                int barH = UiTheme.S(4);
                using (GraphicsPath track = UiTheme.RoundRect(new Rectangle(barX, barY, barW, barH), barH / 2))
                using (SolidBrush tb = new SolidBrush(UiTheme.Control))
                {
                    g.FillPath(tb, track);
                }
                if (r.Level.HasValue && r.Level.Value > 0)
                {
                    int fw = Math.Max(barH, (int)Math.Round(barW * Math.Max(0, Math.Min(100, r.Level.Value)) / 100.0));
                    using (GraphicsPath fp = UiTheme.RoundRect(new Rectangle(barX, barY, fw, barH), barH / 2))
                    using (SolidBrush fb = new SolidBrush(r.Charging ? UiTheme.Blue : UiTheme.LevelColor(r.Level.Value)))
                    {
                        g.FillPath(fb, fp);
                    }
                }
            }
            if (allRows.Count > rows.Count)
            {
                Rectangle moreRect = new Rectangle(UiTheme.S(14), header + rows.Count * rowHt + UiTheme.S(2), Width - UiTheme.S(28), UiTheme.S(16));
                TextRenderer.DrawText(g, "还有 " + (allRows.Count - rows.Count) + " 台已连接设备…", hintFont, moreRect, UiTheme.Muted,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try { menu.Dispose(); } catch { }
                try { titleFont.Dispose(); } catch { }
                try { nameFont.Dispose(); } catch { }
                try { percentFont.Dispose(); } catch { }
                try { hintFont.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }
    }
}
