using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace PeripheralBattery
{
    internal enum ModernAccent
    {
        Blue,
        Green,
        Orange,
        Purple,
        Teal,
        Red,
        Slate
    }

    internal enum ModernIcon
    {
        None,
        Panel,
        Refresh,
        Battery,
        FloatBar,
        Sliders,
        Power,
        Exit,
        Clock,
        Globe,
        Eye,
        Info,
        Sun,
        Moon,
        System,
        Theme,
        Language,
        Export,
        Import
    }

    internal sealed class ModernMenuItem
    {
        public string Text = "";
        public string Hint = "";
        public ModernIcon Icon;
        public ModernAccent Accent = ModernAccent.Blue;
        public bool Checked;
        public bool Alert;
        public bool Enabled = true;
        public bool Bold;
        public bool IsSeparator;
        public List<ModernMenuItem> Children;
        public Action Click;

        public ModernMenuItem() { }

        public ModernMenuItem(string text, ModernIcon icon, ModernAccent accent)
        {
            Text = text ?? "";
            Icon = icon;
            Accent = accent;
        }

        public bool HasChildren
        {
            get { return Children != null && Children.Count > 0; }
        }

        public static ModernMenuItem Separator()
        {
            return new ModernMenuItem { IsSeparator = true };
        }
    }

    /// <summary>
    /// 轻量自绘托盘右键菜单：单个双缓冲窗体一次绘制，缓存行布局与命中区域，
    /// 悬停只局部重绘；点击后先收起菜单，再派发动作，避免菜单交互被业务阻塞。
    /// </summary>
    internal sealed class ModernTrayMenu : SafeForm
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private sealed class LayoutRow
        {
            public ModernMenuItem Item;
            public int Index;
            public Rectangle Bounds;
        }

        private static readonly Dictionary<int, SolidBrush> BrushCache = new Dictionary<int, SolidBrush>();

        private readonly List<ModernMenuItem> items;
        private readonly List<LayoutRow> layoutRows = new List<LayoutRow>();
        private readonly ModernTrayMenu parentMenu;
        private readonly bool isSubmenu;
        private readonly SynchronizationContext dispatcher;
        private readonly Font mainFont;
        private readonly Font boldFont;
        private readonly Font hintFont;
        private readonly System.Windows.Forms.Timer submenuTimer;
        private readonly System.Windows.Forms.Timer watchTimer;
        private readonly Dictionary<ModernMenuItem, ModernTrayMenu> childMenus = new Dictionary<ModernMenuItem, ModernTrayMenu>();

        private ModernTrayMenu submenu;
        private int submenuOwnerIndex = -1;
        private int pendingSubmenuIndex = -1;
        private int hoverIndex = -1;
        private int pressedIndex = -1;
        private int regionW = -1;
        private int regionH = -1;
        private bool disposingMenu;

        public ModernTrayMenu(List<ModernMenuItem> menuItems, ModernTrayMenu parent)
        {
            items = menuItems ?? new List<ModernMenuItem>();
            parentMenu = parent;
            isSubmenu = parent != null;
            if (!isSubmenu) dispatcher = SynchronizationContext.Current;

            mainFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Regular);
            boldFont = new Font("Microsoft YaHei UI", 9.5f, FontStyle.Bold);
            hintFont = new Font("Microsoft YaHei UI", 8.25f, FontStyle.Regular);

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            AutoScaleMode = AutoScaleMode.None;
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            KeyPreview = true;
            BackColor = UiTheme.MenuBg;
            Font = mainFont;
            Text = "外设电量";
            ClientSize = new Size(UiTheme.S(240), UiTheme.S(80));

            submenuTimer = new System.Windows.Forms.Timer();
            submenuTimer.Interval = 90;
            submenuTimer.Tick += delegate
            {
                submenuTimer.Stop();
                int idx = pendingSubmenuIndex;
                pendingSubmenuIndex = -1;
                if (idx >= 0 && idx < items.Count && items[idx].HasChildren && items[idx].Enabled)
                {
                    OpenSubmenu(idx, items[idx]);
                }
            };

            watchTimer = new System.Windows.Forms.Timer();
            watchTimer.Interval = 150;
            watchTimer.Tick += delegate
            {
                watchTimer.Stop();
                if (submenu == null || !submenu.Visible) return;
                Point cur = Cursor.Position;
                if (submenu.Bounds.Contains(cur)) return;
                if (Bounds.Contains(cur)) return;
                CloseSubmenu();
            };
        }

        protected override bool ShowWithoutActivation
        {
            get { return isSubmenu; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x00020000; // CS_DROPSHADOW：轻量系统阴影
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int pref = 2; // DWMWCP_ROUND
                DwmSetWindowAttribute(Handle, 33, ref pref, sizeof(int));
            }
            catch { }
            UpdateRoundedRegion();
        }

        private ModernTrayMenu RootMenu
        {
            get
            {
                ModernTrayMenu m = this;
                while (m.parentMenu != null) m = m.parentMenu;
                return m;
            }
        }

        public void ApplyTheme()
        {
            if (IsDisposed) return;
            BackColor = UiTheme.MenuBg;
            Invalidate();
            Update();
            foreach (ModernTrayMenu child in childMenus.Values)
            {
                if (child != null && !child.IsDisposed && child.Visible) child.ApplyTheme();
            }
        }

        private int LastAutoDismissTick;

        public bool ConsumeRecentAutoDismiss(int windowMs)
        {
            int since = unchecked(Environment.TickCount - LastAutoDismissTick);
            if (LastAutoDismissTick != 0 && since >= 0 && since < windowMs)
            {
                LastAutoDismissTick = 0;
                return true;
            }
            return false;
        }

        public void ShowAt(Point screenPoint)
        {
            if (isSubmenu || IsDisposed) return;
            CloseSubmenu();
            StopTimers();
            hoverIndex = -1;
            pressedIndex = -1;
            EnsureLayout();

            Screen scr = Screen.FromPoint(screenPoint);
            Rectangle wa = scr.WorkingArea;
            int x = screenPoint.X - Width + UiTheme.S(22);
            int y = screenPoint.Y - Height - UiTheme.S(10);
            if (y < wa.Top + UiTheme.S(4)) y = screenPoint.Y + UiTheme.S(10);
            x = Math.Max(wa.Left + UiTheme.S(4), Math.Min(wa.Right - Width - UiTheme.S(4), x));
            y = Math.Max(wa.Top + UiTheme.S(4), Math.Min(wa.Bottom - Height - UiTheme.S(4), y));
            Location = new Point(x, y);

            if (!Visible) Show();
            else BringToFront();
            try { Activate(); Focus(); } catch { }
            Invalidate();
            Update();
        }

        private void EnsureLayout()
        {
            int pad = UiTheme.S(6);
            int rowH = UiTheme.S(38);
            int sep = UiTheme.S(9);
            int textX = UiTheme.S(40);
            int rightPad = UiTheme.S(12);
            int minRowW = UiTheme.S(224);
            int maxRowW = minRowW;

            foreach (ModernMenuItem item in items)
            {
                if (item == null || item.IsSeparator) continue;
                Size textSize = MeasureText(item.Text ?? "", item.Bold ? boldFont : mainFont);
                int req = textX + textSize.Width + rightPad;
                if (!string.IsNullOrEmpty(item.Hint))
                {
                    Size hintSize = MeasureText(item.Hint, hintFont);
                    req += UiTheme.S(12) + hintSize.Width;
                }
                if (item.HasChildren) req += UiTheme.S(16);
                if (req > maxRowW) maxRowW = req;
            }

            int width = maxRowW + UiTheme.S(12);
            int y = pad;
            layoutRows.Clear();
            for (int i = 0; i < items.Count; i++)
            {
                ModernMenuItem item = items[i];
                if (item == null) item = new ModernMenuItem();
                int h = item.IsSeparator ? sep : rowH;
                LayoutRow row = new LayoutRow();
                row.Item = item;
                row.Index = i;
                row.Bounds = new Rectangle(UiTheme.S(6), y, width - UiTheme.S(12), h);
                layoutRows.Add(row);
                y += h;
            }
            int height = y + pad;
            if (ClientSize.Width != width || ClientSize.Height != height)
            {
                ClientSize = new Size(width, height);
            }
            UpdateRoundedRegion();
        }

        private static Size MeasureText(string text, Font font)
        {
            if (string.IsNullOrEmpty(text)) return Size.Empty;
            Size s = TextRenderer.MeasureText(text, font, new Size(2000, 100),
                TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            return new Size(s.Width + 2, s.Height);
        }

        private void UpdateRoundedRegion()
        {
            if (Width < 4 || Height < 4) return;
            if (regionW == Width && regionH == Height) return;
            try
            {
                using (GraphicsPath path = UiTheme.RoundRect(new Rectangle(0, 0, Width, Height), UiTheme.S(12)))
                {
                    Region old = Region;
                    Region = new Region(path);
                    if (old != null) old.Dispose();
                    regionW = Width;
                    regionH = Height;
                }
            }
            catch { }
        }

        private Rectangle RowBounds(int index)
        {
            if (index < 0 || index >= layoutRows.Count) return Rectangle.Empty;
            return layoutRows[index].Bounds;
        }

        private void InvalidateRow(int index)
        {
            Rectangle r = RowBounds(index);
            if (r.IsEmpty) return;
            r.Inflate(UiTheme.S(2), UiTheme.S(2));
            r.Intersect(ClientRectangle);
            if (!r.IsEmpty) Invalidate(r);
        }

        private int HitTest(Point pt)
        {
            for (int i = 0; i < layoutRows.Count; i++)
            {
                LayoutRow row = layoutRows[i];
                if (row.Item == null || row.Item.IsSeparator) continue;
                if (row.Bounds.Contains(pt)) return row.Index;
            }
            return -1;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isSubmenu && parentMenu != null) parentMenu.StopWatchTimer();

            int idx = HitTest(e.Location);
            if (idx >= 0 && !items[idx].Enabled) idx = -1;
            if (idx == hoverIndex) return;

            int old = hoverIndex;
            hoverIndex = idx;
            submenuTimer.Stop();
            pendingSubmenuIndex = -1;
            InvalidateRow(old);
            InvalidateRow(idx);

            if (idx >= 0)
            {
                ModernMenuItem item = items[idx];
                if (item.HasChildren)
                {
                    if (submenu == null || submenuOwnerIndex != idx || !submenu.Visible)
                    {
                        pendingSubmenuIndex = idx;
                        submenuTimer.Start();
                    }
                }
                else if (submenu != null)
                {
                    CloseSubmenu();
                }
            }
            Update();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            int old = hoverIndex;
            hoverIndex = -1;
            submenuTimer.Stop();
            pendingSubmenuIndex = -1;
            InvalidateRow(old);
            Update();
            if (parentMenu != null)
            {
                parentMenu.StopWatchTimer();
                parentMenu.StartWatchTimer();
            }
            else
            {
                StartWatchTimer();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            int idx = HitTest(e.Location);
            if (idx < 0 || !items[idx].Enabled) return;
            ModernMenuItem item = items[idx];
            if (item.HasChildren)
            {
                OpenSubmenu(idx, item);
                return;
            }
            pressedIndex = idx;
            InvalidateRow(idx);
            Update();
            try { Capture = true; } catch { }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button != MouseButtons.Left) return;
            int was = pressedIndex;
            pressedIndex = -1;
            try { if (Capture) Capture = false; } catch { }
            if (was >= 0) InvalidateRow(was);
            int idx = HitTest(e.Location);
            if (was >= 0 && idx == was && idx < items.Count && items[idx].Enabled && !items[idx].HasChildren)
            {
                ActivateItem(idx);
                return;
            }
            Update();
        }

        private void MoveHoverFromKeyboard(int delta)
        {
            if (items.Count == 0) return;
            int start = hoverIndex;
            if (start < 0) start = delta > 0 ? -1 : items.Count;
            int idx = start;
            for (int n = 0; n < items.Count; n++)
            {
                idx = (idx + delta + items.Count) % items.Count;
                ModernMenuItem it = items[idx];
                if (it != null && !it.IsSeparator && it.Enabled)
                {
                    int old = hoverIndex;
                    hoverIndex = idx;
                    InvalidateRow(old);
                    InvalidateRow(idx);
                    if (it.HasChildren) OpenSubmenu(idx, it);
                    else if (submenu != null) CloseSubmenu();
                    Update();
                    return;
                }
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys k = keyData & Keys.KeyCode;
            if (k == Keys.Up || k == Keys.Down || k == Keys.Left || k == Keys.Right ||
                k == Keys.Enter || k == Keys.Escape || k == Keys.Space)
                return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                RootMenu.CloseAllInternal();
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                int delta = e.KeyCode == Keys.Down ? 1 : -1;
                if (!isSubmenu && submenu != null && submenu.Visible) submenu.MoveHoverFromKeyboard(delta);
                else MoveHoverFromKeyboard(delta);
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                ModernTrayMenu target = (!isSubmenu && submenu != null && submenu.Visible) ? submenu : this;
                if (target.hoverIndex >= 0 && target.hoverIndex < target.items.Count)
                {
                    ModernMenuItem it = target.items[target.hoverIndex];
                    if (it != null && it.Enabled)
                    {
                        if (it.HasChildren) target.OpenSubmenu(target.hoverIndex, it);
                        else target.ActivateItem(target.hoverIndex);
                    }
                }
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Right)
            {
                if (hoverIndex >= 0 && hoverIndex < items.Count && items[hoverIndex].HasChildren)
                    OpenSubmenu(hoverIndex, items[hoverIndex]);
                e.Handled = true;
                return;
            }
            if (e.KeyCode == Keys.Left)
            {
                if (isSubmenu && parentMenu != null)
                {
                    ModernTrayMenu p = parentMenu;
                    p.CloseSubmenu();
                    try { p.Activate(); p.Focus(); } catch { }
                }
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            RootMenu.ScheduleCloseCheck();
        }

        private void ScheduleCloseCheck()
        {
            if (isSubmenu || !Visible || disposingMenu) return;
            try
            {
                BeginInvoke(new Action(delegate
                {
                    if (!Visible || disposingMenu) return;
                    Form active = Form.ActiveForm;
                    if (active == this || IsInHierarchy(active)) return;
                    RootMenu.CloseAllInternal(true);
                }));
            }
            catch { }
        }

        private bool IsInHierarchy(Form f)
        {
            if (f == null) return false;
            if (ReferenceEquals(f, this)) return true;
            if (submenu != null && submenu.IsInHierarchy(f)) return true;
            return false;
        }

        private void OpenSubmenu(int index, ModernMenuItem item)
        {
            if (item == null || !item.HasChildren || !item.Enabled) return;
            if (submenu != null && submenuOwnerIndex == index && submenu.Visible) return;
            CloseSubmenu();
            submenuTimer.Stop();
            pendingSubmenuIndex = -1;

            ModernTrayMenu child;
            if (!childMenus.TryGetValue(item, out child) || child == null || child.IsDisposed)
            {
                child = new ModernTrayMenu(item.Children, this);
                childMenus[item] = child;
            }
            child.hoverIndex = -1;
            child.pressedIndex = -1;
            child.EnsureLayout();

            Rectangle rowRect = RowBounds(index);
            Point loc = ComputeSubmenuLocation(child.Size, rowRect);
            child.Location = loc;
            submenu = child;
            submenuOwnerIndex = index;
            child.Show(this);
            child.Invalidate();
            child.Update();
        }

        private Point ComputeSubmenuLocation(Size childSize, Rectangle rowRect)
        {
            int overlap = UiTheme.S(4);
            int x = Right - overlap;
            int y = Top + rowRect.Top - UiTheme.S(6);
            Screen scr = Screen.FromPoint(new Point(x, y));
            Rectangle wa = scr.WorkingArea;
            if (x + childSize.Width > wa.Right - UiTheme.S(4))
                x = Left - childSize.Width + overlap;
            if (x < wa.Left + UiTheme.S(4)) x = wa.Left + UiTheme.S(4);
            if (x + childSize.Width > wa.Right - UiTheme.S(4)) x = wa.Right - childSize.Width - UiTheme.S(4);
            if (y + childSize.Height > wa.Bottom - UiTheme.S(4)) y = wa.Bottom - childSize.Height - UiTheme.S(4);
            if (y < wa.Top + UiTheme.S(4)) y = wa.Top + UiTheme.S(4);
            return new Point(x, y);
        }

        private void CloseSubmenu()
        {
            submenuTimer.Stop();
            pendingSubmenuIndex = -1;
            if (submenu != null)
            {
                ModernTrayMenu child = submenu;
                submenu = null;
                submenuOwnerIndex = -1;
                try { child.CloseSubmenu(); } catch { }
                try { child.Hide(); } catch { }
            }
        }

        private void StartWatchTimer()
        {
            if (submenu != null && submenu.Visible) watchTimer.Start();
        }

        private void StopWatchTimer()
        {
            if (watchTimer != null) watchTimer.Stop();
        }

        private void StopTimers()
        {
            if (submenuTimer != null) submenuTimer.Stop();
            if (watchTimer != null) watchTimer.Stop();
            pendingSubmenuIndex = -1;
        }

        private void ActivateItem(int index)
        {
            if (index < 0 || index >= items.Count) return;
            ModernMenuItem item = items[index];
            if (item == null || !item.Enabled || item.IsSeparator) return;
            if (item.HasChildren)
            {
                OpenSubmenu(index, item);
                return;
            }
            Action act = item.Click;
            RootMenu.CloseAllInternal();
            if (act != null) RootMenu.PostAction(act);
        }

        private void PostAction(Action action)
        {
            if (action == null) return;
            if (dispatcher != null)
            {
                dispatcher.Post(delegate
                {
                    try { action(); }
                    catch (Exception ex)
                    {
                        try { StateStore.Log("tray menu action: " + ex.Message); } catch { }
                    }
                }, null);
                return;
            }
            try
            {
                BeginInvoke(new Action(delegate
                {
                    try { action(); } catch { }
                }));
            }
            catch
            {
                try { action(); } catch { }
            }
        }

        public void CloseAllInternal()
        {
            CloseAllInternal(false);
        }

        public void CloseAllInternal(bool autoDismissed)
        {
            StopTimers();
            CloseSubmenu();
            hoverIndex = -1;
            pressedIndex = -1;
            try { if (Capture) Capture = false; } catch { }
            if (Visible)
            {
                if (autoDismissed) LastAutoDismissTick = Environment.TickCount;
                Hide();
            }
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (!Visible)
            {
                StopTimers();
                hoverIndex = -1;
                pressedIndex = -1;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!disposingMenu && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                RootMenu.CloseAllInternal();
                return;
            }
            base.OnFormClosing(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try { PaintMenu(e); }
            catch (Exception ex)
            {
                try { StateStore.Log("modern menu paint: " + ex.Message); } catch { }
            }
        }

        private void PaintMenu(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            g.FillRectangle(BrushFor(UiTheme.MenuBg), new Rectangle(0, 0, w, h));

            Rectangle card = new Rectangle(0, 0, w - 1, h - 1);
            using (GraphicsPath cardPath = UiTheme.RoundRect(card, UiTheme.S(12)))
            using (Pen border = PenFor(UiTheme.MenuBorder, 1f))
            {
                g.DrawPath(border, cardPath);
            }

            for (int i = 0; i < layoutRows.Count; i++)
            {
                LayoutRow row = layoutRows[i];
                ModernMenuItem item = row.Item;
                if (item == null) continue;
                if (!e.ClipRectangle.IntersectsWith(row.Bounds)) continue;

                if (item.IsSeparator)
                {
                    int y = row.Bounds.Top + row.Bounds.Height / 2;
                    int x1 = row.Bounds.Left + UiTheme.S(10);
                    int x2 = row.Bounds.Right - UiTheme.S(10);
                    using (Pen sepPen = PenFor(UiTheme.MenuSeparator, 1f))
                    {
                        g.DrawLine(sepPen, x1, y, x2, y);
                    }
                    continue;
                }

                if (item.Alert && item.Enabled)
                {
                    using (GraphicsPath ap = UiTheme.RoundRect(row.Bounds, UiTheme.S(8)))
                    using (SolidBrush ab = new SolidBrush(Color.FromArgb(UiTheme.IsDark ? 38 : 20, UiTheme.Bad)))
                    {
                        g.FillPath(ab, ap);
                    }
                }

                bool hot = item.Enabled && (row.Index == hoverIndex || row.Index == pressedIndex);
                if (hot)
                {
                    bool pressed = row.Index == pressedIndex;
                    using (GraphicsPath hp = UiTheme.RoundRect(row.Bounds, UiTheme.S(8)))
                    {
                        Color hoverFill = pressed ? UiTheme.MenuHoverPressed : UiTheme.MenuHover;
                        if (item.Alert) hoverFill = UiTheme.Blend(UiTheme.Bad, hoverFill, 0.14);
                        g.FillPath(BrushFor(hoverFill), hp);
                    }
                }

                Rectangle iconTile = new Rectangle(row.Bounds.Left + UiTheme.S(10),
                    row.Bounds.Top + (row.Bounds.Height - UiTheme.S(20)) / 2, UiTheme.S(20), UiTheme.S(20));
                Color accent = UiTheme.MenuAccentColor(item.Accent);

                if (item.Checked)
                {
                    int checkSize = UiTheme.S(16);
                    Rectangle check = new Rectangle(iconTile.Left + (iconTile.Width - checkSize) / 2,
                        iconTile.Top + (iconTile.Height - checkSize) / 2, checkSize, checkSize);
                    g.FillEllipse(BrushFor(item.Enabled ? UiTheme.Accent : UiTheme.Dim), check);
                    using (Pen cp = new Pen(Color.White, Math.Max(1.6f, UiTheme.S(1.8f))))
                    {
                        cp.StartCap = LineCap.Round;
                        cp.EndCap = LineCap.Round;
                        cp.LineJoin = LineJoin.Round;
                        PointF a = new PointF(check.Left + check.Width * 0.25f, check.Top + check.Height * 0.52f);
                        PointF b = new PointF(check.Left + check.Width * 0.43f, check.Top + check.Height * 0.70f);
                        PointF c = new PointF(check.Left + check.Width * 0.76f, check.Top + check.Height * 0.33f);
                        g.DrawLines(cp, new PointF[] { a, b, c });
                    }
                }
                else if (item.Icon != ModernIcon.None)
                {
                    Color tileBg = UiTheme.IsDark
                        ? UiTheme.Blend(accent, UiTheme.MenuBg, 0.20)
                        : UiTheme.Blend(accent, Color.White, 0.13);
                    Color fg = UiTheme.IsDark
                        ? UiTheme.Blend(accent, Color.White, 0.92)
                        : UiTheme.Blend(accent, Color.Black, 0.90);
                    if (!item.Enabled)
                    {
                        tileBg = UiTheme.Blend(UiTheme.MenuSubText, UiTheme.MenuBg, 0.14);
                        fg = UiTheme.Dim;
                    }
                    using (GraphicsPath tp = UiTheme.RoundRect(iconTile, UiTheme.S(6)))
                    {
                        g.FillPath(BrushFor(tileBg), tp);
                    }
                    GraphicsState st = g.Save();
                    RectangleF glyphBox = new RectangleF(iconTile.Left + UiTheme.S(3.2f), iconTile.Top + UiTheme.S(3.2f),
                        iconTile.Width - UiTheme.S(6.4f), iconTile.Height - UiTheme.S(6.4f));
                    g.SetClip(iconTile);
                    DrawModernIcon(g, item.Icon, glyphBox, fg, tileBg);
                    g.Restore(st);
                }

                int right = row.Bounds.Right - UiTheme.S(12);
                int hintW = 0;
                if (!string.IsNullOrEmpty(item.Hint))
                {
                    Size hs = MeasureText(item.Hint, hintFont);
                    hintW = hs.Width;
                    int hx = right - hintW;
                    Rectangle hintRect = new Rectangle(hx, row.Bounds.Top, hintW + UiTheme.S(2), row.Bounds.Height);
                    TextRenderer.DrawText(g, item.Hint, hintFont, hintRect,
                        !item.Enabled ? UiTheme.Dim : (item.Alert ? UiTheme.Bad : UiTheme.MenuSubText),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    right = hx - UiTheme.S(12);
                }

                if (item.HasChildren)
                {
                    int arrowW = UiTheme.S(16);
                    Rectangle arrowRect = new Rectangle(right - arrowW, row.Bounds.Top, arrowW, row.Bounds.Height);
                    using (Pen ap = new Pen(item.Enabled ? UiTheme.MenuSubText : UiTheme.Dim, Math.Max(1.4f, UiTheme.S(1.5f))))
                    {
                        ap.StartCap = LineCap.Round;
                        ap.EndCap = LineCap.Round;
                        float cx = arrowRect.Left + arrowRect.Width / 2f;
                        float cy = arrowRect.Top + arrowRect.Height / 2f;
                        float aw = UiTheme.S(3.4f);
                        float ah = UiTheme.S(4.4f);
                        g.DrawLines(ap, new PointF[]
                        {
                            new PointF(cx - aw, cy - ah),
                            new PointF(cx + aw, cy),
                            new PointF(cx - aw, cy + ah)
                        });
                    }
                    right -= arrowW;
                }

                int textX = row.Bounds.Left + UiTheme.S(40);
                int textW = Math.Max(1, right - textX);
                Rectangle textRect = new Rectangle(textX, row.Bounds.Top, textW, row.Bounds.Height);
                TextRenderer.DrawText(g, item.Text ?? "", item.Bold ? boldFont : mainFont, textRect,
                    !item.Enabled ? UiTheme.Dim : (item.Alert ? UiTheme.Bad : UiTheme.MenuText),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }

        private static SolidBrush BrushFor(Color c)
        {
            int key = c.ToArgb();
            SolidBrush b;
            if (!BrushCache.TryGetValue(key, out b))
            {
                b = new SolidBrush(c);
                BrushCache[key] = b;
            }
            return b;
        }

        private static Pen PenFor(Color c, float width)
        {
            // 每次返回独立 Pen：调用方多用 using 释放，不能共享缓存实例
            return new Pen(c, width);
        }

        private static PointF SP(RectangleF box, float x, float y)
        {
            float s = box.Width / 14f;
            return new PointF(box.X + x * s, box.Y + y * s);
        }

        private static RectangleF SR(RectangleF box, float x, float y, float w, float h)
        {
            float s = box.Width / 14f;
            return new RectangleF(box.X + x * s, box.Y + y * s, w * s, h * s);
        }

        private static GraphicsPath RoundRectF(RectangleF r, float radius)
        {
            float d = Math.Max(1f, Math.Min(radius * 2f, Math.Min(r.Width, r.Height)));
            GraphicsPath path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void DrawModernIcon(Graphics g, ModernIcon icon, RectangleF box, Color fg, Color tileBg)
        {
            float scale = box.Width / 14f;
            float sw = Math.Max(1.25f, 1.3f * scale);
            using (Pen p = new Pen(fg, sw))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;
                p.LineJoin = LineJoin.Round;
                switch (icon)
                {
                    case ModernIcon.Panel:
                        using (GraphicsPath path = RoundRectF(SR(box, 1.1f, 2.0f, 11.8f, 10.0f), 2.2f * scale))
                            g.DrawPath(p, path);
                        g.DrawLine(p, SP(box, 1.4f, 5.0f), SP(box, 12.6f, 5.0f));
                        g.FillEllipse(BrushFor(fg), SR(box, 2.9f, 3.0f, 1.3f, 1.3f));
                        break;
                    case ModernIcon.Refresh:
                        g.DrawArc(p, SR(box, 1.6f, 1.6f, 10.8f, 10.8f), -55f, 292f);
                        g.DrawLines(p, new PointF[]
                        {
                            SP(box, 9.4f, 1.2f), SP(box, 11.9f, 4.6f), SP(box, 8.0f, 4.4f)
                        });
                        break;
                    case ModernIcon.Battery:
                        using (GraphicsPath path = RoundRectF(SR(box, 1.1f, 3.7f, 10.2f, 6.6f), 1.7f * scale))
                            g.DrawPath(p, path);
                        using (GraphicsPath cap = RoundRectF(SR(box, 12.0f, 5.4f, 1.7f, 3.2f), 0.8f * scale))
                            g.FillPath(BrushFor(fg), cap);
                        using (GraphicsPath bar = RoundRectF(SR(box, 2.9f, 5.4f, 4.8f, 3.2f), 0.8f * scale))
                            g.FillPath(BrushFor(fg), bar);
                        break;
                    case ModernIcon.FloatBar:
                        using (GraphicsPath path = RoundRectF(SR(box, 1.1f, 3.6f, 11.8f, 6.8f), 3.4f * scale))
                            g.DrawPath(p, path);
                        g.FillEllipse(BrushFor(fg), SR(box, 3.2f, 5.9f, 2.2f, 2.2f));
                        g.DrawLine(p, SP(box, 6.8f, 7.0f), SP(box, 10.6f, 7.0f));
                        break;
                    case ModernIcon.Sliders:
                        g.DrawLine(p, SP(box, 1.3f, 3.2f), SP(box, 12.7f, 3.2f));
                        g.DrawLine(p, SP(box, 1.3f, 7.0f), SP(box, 12.7f, 7.0f));
                        g.DrawLine(p, SP(box, 1.3f, 10.8f), SP(box, 12.7f, 10.8f));
                        g.FillEllipse(BrushFor(fg), SR(box, 3.3f, 2.1f, 2.2f, 2.2f));
                        g.FillEllipse(BrushFor(fg), SR(box, 8.6f, 5.9f, 2.2f, 2.2f));
                        g.FillEllipse(BrushFor(fg), SR(box, 5.2f, 9.7f, 2.2f, 2.2f));
                        break;
                    case ModernIcon.Power:
                        g.DrawArc(p, SR(box, 1.8f, 2.7f, 10.4f, 10.4f), -50f, 280f);
                        g.DrawLine(p, SP(box, 7.0f, 1.2f), SP(box, 7.0f, 6.4f));
                        break;
                    case ModernIcon.Exit:
                        g.DrawLines(p, new PointF[]
                        {
                            SP(box, 5.8f, 1.8f), SP(box, 1.8f, 1.8f), SP(box, 1.8f, 12.2f), SP(box, 5.8f, 12.2f)
                        });
                        g.DrawLine(p, SP(box, 5.0f, 7.0f), SP(box, 12.4f, 7.0f));
                        g.DrawLines(p, new PointF[] { SP(box, 9.8f, 4.6f), SP(box, 12.4f, 7.0f), SP(box, 9.8f, 9.4f) });
                        break;
                    case ModernIcon.Clock:
                        g.DrawEllipse(p, SR(box, 1.9f, 1.9f, 10.2f, 10.2f));
                        g.DrawLines(p, new PointF[] { SP(box, 7.0f, 4.1f), SP(box, 7.0f, 7.1f), SP(box, 9.6f, 8.6f) });
                        break;
                    case ModernIcon.Globe:
                    case ModernIcon.Language:
                        g.DrawEllipse(p, SR(box, 1.8f, 1.8f, 10.4f, 10.4f));
                        g.DrawEllipse(p, SR(box, 4.4f, 1.8f, 5.2f, 10.4f));
                        g.DrawLine(p, SP(box, 1.8f, 7.0f), SP(box, 12.2f, 7.0f));
                        break;
                    case ModernIcon.Export:
                        g.DrawLines(p, new PointF[]
                        {
                            SP(box, 2.2f, 8.4f), SP(box, 2.2f, 12.0f), SP(box, 11.8f, 12.0f), SP(box, 11.8f, 8.4f)
                        });
                        g.DrawLine(p, SP(box, 7.0f, 9.8f), SP(box, 7.0f, 2.0f));
                        g.DrawLines(p, new PointF[] { SP(box, 4.5f, 4.5f), SP(box, 7.0f, 2.0f), SP(box, 9.5f, 4.5f) });
                        break;
                    case ModernIcon.Import:
                        g.DrawLines(p, new PointF[]
                        {
                            SP(box, 2.2f, 8.4f), SP(box, 2.2f, 12.0f), SP(box, 11.8f, 12.0f), SP(box, 11.8f, 8.4f)
                        });
                        g.DrawLine(p, SP(box, 7.0f, 2.0f), SP(box, 7.0f, 9.8f));
                        g.DrawLines(p, new PointF[] { SP(box, 4.5f, 7.5f), SP(box, 7.0f, 9.8f), SP(box, 9.5f, 7.5f) });
                        break;
                    case ModernIcon.Eye:
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddBezier(SP(box, 0.9f, 7.0f), SP(box, 4.0f, 2.4f), SP(box, 10.0f, 2.4f), SP(box, 13.1f, 7.0f));
                            path.AddBezier(SP(box, 13.1f, 7.0f), SP(box, 10.0f, 11.6f), SP(box, 4.0f, 11.6f), SP(box, 0.9f, 7.0f));
                            path.CloseFigure();
                            g.DrawPath(p, path);
                        }
                        g.FillEllipse(BrushFor(fg), SR(box, 5.3f, 5.3f, 3.4f, 3.4f));
                        break;
                    case ModernIcon.Info:
                        g.DrawEllipse(p, SR(box, 1.8f, 1.8f, 10.4f, 10.4f));
                        g.DrawLine(p, SP(box, 7.0f, 6.2f), SP(box, 7.0f, 10.4f));
                        g.FillEllipse(BrushFor(fg), SR(box, 6.2f, 3.2f, 1.6f, 1.6f));
                        break;
                    case ModernIcon.Sun:
                        g.DrawEllipse(p, SR(box, 4.4f, 4.4f, 5.2f, 5.2f));
                        for (int k = 0; k < 8; k++)
                        {
                            double ang = k * Math.PI / 4.0;
                            float cx = 7.0f, cy = 7.0f;
                            float x1 = cx + (float)Math.Cos(ang) * 4.0f;
                            float y1 = cy + (float)Math.Sin(ang) * 4.0f;
                            float x2 = cx + (float)Math.Cos(ang) * 5.8f;
                            float y2 = cy + (float)Math.Sin(ang) * 5.8f;
                            g.DrawLine(p, SP(box, x1, y1), SP(box, x2, y2));
                        }
                        break;
                    case ModernIcon.Moon:
                        g.FillEllipse(BrushFor(fg), SR(box, 2.0f, 1.4f, 9.8f, 9.8f));
                        g.FillEllipse(BrushFor(tileBg), SR(box, 5.2f, 0.6f, 9.0f, 9.0f));
                        break;
                    case ModernIcon.System:
                        using (GraphicsPath path = RoundRectF(SR(box, 1.3f, 2.2f, 11.4f, 8.2f), 1.8f * scale))
                            g.DrawPath(p, path);
                        g.DrawLine(p, SP(box, 7.0f, 10.4f), SP(box, 7.0f, 12.6f));
                        g.DrawLine(p, SP(box, 5.0f, 12.6f), SP(box, 9.0f, 12.6f));
                        break;
                    case ModernIcon.Theme:
                        RectangleF tr = SR(box, 1.8f, 1.8f, 10.4f, 10.4f);
                        g.FillPie(BrushFor(fg), tr.X, tr.Y, tr.Width, tr.Height, 90f, 180f);
                        g.DrawEllipse(p, tr);
                        break;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                disposingMenu = true;
                try { StopTimers(); } catch { }
                try { submenuTimer.Dispose(); } catch { }
                try { watchTimer.Dispose(); } catch { }
                try { CloseSubmenu(); } catch { }
                foreach (ModernTrayMenu child in childMenus.Values)
                {
                    try { if (child != null && !child.IsDisposed) child.Dispose(); } catch { }
                }
                childMenus.Clear();
                try { mainFont.Dispose(); } catch { }
                try { boldFont.Dispose(); } catch { }
                try { hintFont.Dispose(); } catch { }
            }
            base.Dispose(disposing);
        }
    }
}