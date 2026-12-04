using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class SidebarItem
    {
        public string Key { get; set; }
        public string Text { get; set; }
        public string BadgeText { get; set; }
        public Image Icon { get; set; }
        public Rectangle Bounds { get; internal set; }

        public SidebarItem(string key, string text, Image icon = null, string badgeText = "")
        {
            Key = key;
            Text = text;
            Icon = icon;
            BadgeText = badgeText;
        }
    }

    public class SidebarItemEventArgs : EventArgs
    {
        public SidebarItem Item { get; }
        public int Index { get; }

        public SidebarItemEventArgs(SidebarItem item, int index)
        {
            Item = item;
            Index = index;
        }
    }

    [DefaultEvent("ItemSelected")]
    public class BootstrapSidebar : Panel
    {
        private List<SidebarItem> _items = new List<SidebarItem>();
        private int _selectedIndex = 0;
        private int _hoveredIndex = -1;
        private bool _isCollapsed = false;
        private int _expandedWidth = 240;
        private int _collapsedWidth = 64;
        private string _brandTitle = "Dashboard";
        private bool _darkMode = false;

        private Color _primaryColor = Color.FromArgb(13, 110, 253); // Bootstrap #0d6efd
        private System.Windows.Forms.Timer _slideTimer;
        private int _targetWidth;

        public event EventHandler<SidebarItemEventArgs> ItemSelected;

        public BootstrapSidebar()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint, true);

            Dock = DockStyle.Left;
            Width = _expandedWidth;
            Font = new Font("Segoe UI", 9.5f);
            Cursor = Cursors.Hand;

            _slideTimer = new System.Windows.Forms.Timer { Interval = 12 };
            _slideTimer.Tick += SlideTimer_Tick;

            _items.Add(new SidebarItem("home", "Home"));
            _items.Add(new SidebarItem("orders", "Orders", null, "3"));
            _items.Add(new SidebarItem("products", "Products"));
            _items.Add(new SidebarItem("customers", "Customers"));
        }

        [Category("Bootstrap")]
        [Description("Judul aplikasi atau merek di bagian atas sidebar.")]
        [DefaultValue("Dashboard")]
        public string BrandTitle
        {
            get => _brandTitle;
            set { _brandTitle = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Mengaktifkan mode gelap (Dark Mode) pada sidebar.")]
        [DefaultValue(false)]
        public bool DarkMode
        {
            get => _darkMode;
            set { _darkMode = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna aksen utama untuk item yang aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color PrimaryColor
        {
            get => _primaryColor;
            set { _primaryColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Menentukan apakah sidebar dalam keadaan diperkecil (collapsed).")]
        [DefaultValue(false)]
        public bool IsCollapsed
        {
            get => _isCollapsed;
            set
            {
                if (_isCollapsed != value)
                {
                    _isCollapsed = value;
                    _targetWidth = _isCollapsed ? _collapsedWidth : _expandedWidth;
                    if (!DesignMode)
                        _slideTimer.Start();
                    else
                        Width = _targetWidth;
                    Invalidate();
                }
            }
        }

        [Category("Bootstrap")]
        [Description("Lebar sidebar saat terbuka penuh.")]
        [DefaultValue(240)]
        public int ExpandedWidth
        {
            get => _expandedWidth;
            set
            {
                _expandedWidth = Math.Max(150, value);
                if (!_isCollapsed) Width = _expandedWidth;
            }
        }

        [Category("Bootstrap")]
        [Description("Lebar sidebar saat diperkecil.")]
        [DefaultValue(64)]
        public int CollapsedWidth
        {
            get => _collapsedWidth;
            set
            {
                _collapsedWidth = Math.Max(48, value);
                if (_isCollapsed) Width = _collapsedWidth;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (value >= 0 && value < _items.Count && _selectedIndex != value)
                {
                    _selectedIndex = value;
                    ItemSelected?.Invoke(this, new SidebarItemEventArgs(_items[_selectedIndex], _selectedIndex));
                    Invalidate();
                }
            }
        }

        public void AddItem(string key, string text, Image icon = null, string badgeText = "")
        {
            _items.Add(new SidebarItem(key, text, icon, badgeText));
            Invalidate();
        }

        public void ClearItems()
        {
            _items.Clear();
            _selectedIndex = -1;
            Invalidate();
        }

        public void Toggle()
        {
            IsCollapsed = !IsCollapsed;
        }

        private void SlideTimer_Tick(object sender, EventArgs e)
        {
            int step = 24;
            if (Math.Abs(Width - _targetWidth) <= step)
            {
                Width = _targetWidth;
                _slideTimer.Stop();
            }
            else
            {
                Width += (Width < _targetWidth) ? step : -step;
            }
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int newHover = -1;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Bounds.Contains(e.Location))
                {
                    newHover = i;
                    break;
                }
            }

            if (newHover != _hoveredIndex)
            {
                _hoveredIndex = newHover;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left)
            {
                Rectangle toggleBtnRect = new Rectangle(Width - 40, 14, 28, 28);
                if (toggleBtnRect.Contains(e.Location))
                {
                    Toggle();
                    return;
                }

                if (_hoveredIndex >= 0 && _hoveredIndex < _items.Count)
                {
                    SelectedIndex = _hoveredIndex;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bgColor = _darkMode ? Color.FromArgb(33, 37, 41) : Color.FromArgb(248, 249, 250);
            Color fgColor = _darkMode ? Color.White : Color.FromArgb(33, 37, 41);
            Color borderColor = _darkMode ? Color.FromArgb(73, 80, 87) : Color.FromArgb(222, 226, 230);
            Color hoverBg = _darkMode ? Color.FromArgb(52, 58, 64) : Color.FromArgb(233, 236, 239);

            using (SolidBrush bgBrush = new SolidBrush(bgColor))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            using (Pen borderPen = new Pen(borderColor, 1f))
            {
                g.DrawLine(borderPen, Width - 1, 0, Width - 1, Height);
            }

            int headerHeight = 56;
            if (!_isCollapsed && Width > 110)
            {
                using (Font brandFont = new Font(Font.FontFamily, 12f, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, _brandTitle, brandFont, new Rectangle(16, 0, Width - 56, headerHeight), fgColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }

            int btnX = _isCollapsed ? (Width - 24) / 2 : Width - 38;
            using (Pen iconPen = new Pen(fgColor, 1.8f))
            {
                g.DrawLine(iconPen, btnX + 4, 22, btnX + 20, 22);
                g.DrawLine(iconPen, btnX + 4, 28, btnX + 20, 28);
                g.DrawLine(iconPen, btnX + 4, 34, btnX + 20, 34);
            }

            using (Pen divPen = new Pen(borderColor, 1f))
            {
                g.DrawLine(divPen, 12, headerHeight, Width - 12, headerHeight);
            }

            int startY = headerHeight + 12;
            int itemHeight = 40;
            int marginX = 10;

            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                Rectangle itemRect = new Rectangle(marginX, startY + i * (itemHeight + 4), Width - (marginX * 2), itemHeight);
                item.Bounds = itemRect;

                bool isSelected = (i == _selectedIndex);
                bool isHovered = (i == _hoveredIndex);

                if (isSelected || isHovered)
                {
                    Color itemBg = isSelected ? _primaryColor : hoverBg;
                    using (GraphicsPath itemPath = GetRoundedRectPath(itemRect, 6f))
                    using (SolidBrush itemBrush = new SolidBrush(itemBg))
                    {
                        g.FillPath(itemBrush, itemPath);
                    }
                }

                Color itemFg = isSelected ? Color.White : fgColor;

                int contentX = itemRect.X + 12;
                if (item.Icon != null)
                {
                    int iconSize = 18;
                    int iconX = _isCollapsed ? itemRect.X + (itemRect.Width - iconSize) / 2 : contentX;
                    g.DrawImage(item.Icon, new Rectangle(iconX, itemRect.Y + (itemHeight - iconSize) / 2, iconSize, iconSize));
                    contentX += iconSize + 10;
                }
                else if (_isCollapsed)
                {
                    string initial = string.IsNullOrEmpty(item.Text) ? "?" : item.Text.Substring(0, 1).ToUpper();
                    TextRenderer.DrawText(g, initial, Font, itemRect, itemFg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                if (!_isCollapsed && Width > 110)
                {
                    int textWidth = itemRect.Right - contentX - 8;
                    if (!string.IsNullOrEmpty(item.BadgeText))
                    {
                        Size badgeSize = TextRenderer.MeasureText(item.BadgeText, Font);
                        int badgeW = badgeSize.Width + 10;
                        int badgeH = 20;
                        Rectangle badgeRect = new Rectangle(itemRect.Right - badgeW - 8, itemRect.Y + (itemHeight - badgeH) / 2, badgeW, badgeH);
                        textWidth -= (badgeW + 12);

                        Color badgeBg = isSelected ? Color.White : _primaryColor;
                        Color badgeFg = isSelected ? _primaryColor : Color.White;

                        using (GraphicsPath badgePath = GetRoundedRectPath(badgeRect, 10f))
                        using (SolidBrush badgeBrush = new SolidBrush(badgeBg))
                        {
                            g.FillPath(badgeBrush, badgePath);
                        }
                        using (Font badgeFont = new Font(Font.FontFamily, 8f, FontStyle.Bold))
                        {
                            TextRenderer.DrawText(g, item.BadgeText, badgeFont, badgeRect, badgeFg,
                                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        }
                    }

                    Rectangle textRect = new Rectangle(contentX, itemRect.Y, Math.Max(10, textWidth), itemHeight);
                    TextRenderer.DrawText(g, item.Text, Font, textRect, itemFg,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _slideTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
