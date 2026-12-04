using System.ComponentModel;
using System.Drawing.Drawing2D;
using Bootstrap;

namespace Bootstrap.Controls
{
    public class BootstrapListItem
    {
        public string Title { get; set; } = string.Empty;
        public string Subtitle { get; set; } = string.Empty;
        public string BadgeText { get; set; } = string.Empty;
        public BootstrapVariant BadgeVariant { get; set; } = BootstrapVariant.Primary;
        public Image? Icon { get; set; }
        public bool Enabled { get; set; } = true;
        public object? Tag { get; set; }
    }

    [ToolboxItem(true)]
    [DefaultEvent("SelectedIndexChanged")]
    public class BootstrapListView : Control
    {
        private readonly VScrollBar _scrollBar;
        private readonly List<BootstrapListItem> _items = new();

        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _borderRadius = 8;
        private int _itemHeight = 48;
        private int _selectedIndex = -1;
        private int _hoveredIndex = -1;
        private bool _flush;
        private bool _showDividers = true;
        private bool _hoverable = true;

        public BootstrapListView()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);

            _scrollBar = new VScrollBar
            {
                Dock = DockStyle.Right,
                Visible = false
            };
            _scrollBar.Scroll += (s, e) => Invalidate();
            Controls.Add(_scrollBar);

            Size = new Size(280, 240);
        }

        public event EventHandler? SelectedIndexChanged;
        public event EventHandler<BootstrapListItem>? ItemClick;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<BootstrapListItem> Items => _items;

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(8)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(48)]
        public int ItemHeight
        {
            get => _itemHeight;
            set { _itemHeight = Math.Clamp(value, 32, 96); UpdateScrollBar(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool Flush
        {
            get => _flush;
            set { _flush = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowDividers
        {
            get => _showDividers;
            set { _showDividers = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool Hoverable
        {
            get => _hoverable;
            set { _hoverable = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                if (_selectedIndex == value) return;
                _selectedIndex = value;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Browsable(false)]
        public BootstrapListItem? SelectedItem =>
            _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        public void AddItem(string title, string subtitle = "", string badgeText = "", BootstrapVariant badgeVariant = BootstrapVariant.Primary, Image? icon = null, object? tag = null)
        {
            _items.Add(new BootstrapListItem
            {
                Title = title,
                Subtitle = subtitle,
                BadgeText = badgeText,
                BadgeVariant = badgeVariant,
                Icon = icon,
                Tag = tag
            });
            UpdateScrollBar();
            Invalidate();
        }

        public void ClearItems()
        {
            _items.Clear();
            _selectedIndex = -1;
            _hoveredIndex = -1;
            UpdateScrollBar();
            Invalidate();
        }

        public void RefreshList()
        {
            UpdateScrollBar();
            Invalidate();
        }

        private void UpdateScrollBar()
        {
            int totalHeight = _items.Count * _itemHeight;
            int visibleHeight = Math.Max(1, Height - 2);
            if (totalHeight > visibleHeight)
            {
                _scrollBar.Visible = true;
                _scrollBar.Minimum = 0;
                _scrollBar.Maximum = totalHeight;
                _scrollBar.LargeChange = visibleHeight;
                _scrollBar.SmallChange = _itemHeight;
                if (_scrollBar.Value > totalHeight - visibleHeight)
                    _scrollBar.Value = Math.Max(0, totalHeight - visibleHeight);
            }
            else
            {
                _scrollBar.Visible = false;
                _scrollBar.Value = 0;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateScrollBar();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (!_scrollBar.Visible) return;
            int newVal = Math.Clamp(_scrollBar.Value - (e.Delta / 120) * _itemHeight, 0, Math.Max(0, _scrollBar.Maximum - _scrollBar.LargeChange));
            _scrollBar.Value = newVal;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int offset = _scrollBar.Visible ? _scrollBar.Value : 0;
            int idx = (e.Y - 1 + offset) / _itemHeight;
            int validIdx = (idx >= 0 && idx < _items.Count && _items[idx].Enabled) ? idx : -1;
            if (_hoveredIndex != validIdx)
            {
                _hoveredIndex = validIdx;
                Cursor = validIdx != -1 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && _hoveredIndex >= 0 && _hoveredIndex < _items.Count)
            {
                Focus();
                SelectedIndex = _hoveredIndex;
                ItemClick?.Invoke(this, _items[_hoveredIndex]);
            }
        }

        private static Color GetVariantColor(BootstrapVariant v) => v switch
        {
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            _                          => Color.FromArgb(13, 110, 253)
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? SystemColors.Control);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF boxRect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radius = _flush ? 0f : _borderRadius;

            using GraphicsPath containerPath = CreateRoundedPath(boxRect, radius);
            using (var bgBrush = new SolidBrush(Color.White))
                g.FillPath(bgBrush, containerPath);

            g.SetClip(containerPath);

            int contentW = Width - (_scrollBar.Visible ? _scrollBar.Width : 0);
            int scrollOffset = _scrollBar.Visible ? _scrollBar.Value : 0;
            Color accent = GetVariantColor(_variant);

            using var titleFont = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
            using var badgeFont = new Font("Segoe UI Semibold", 8f, FontStyle.Bold);

            for (int i = 0; i < _items.Count; i++)
            {
                int y = 1 + i * _itemHeight - scrollOffset;
                if (y + _itemHeight < 0 || y > Height) continue;

                var item = _items[i];
                Rectangle rowRect = new Rectangle(1, y, contentW - 2, _itemHeight);
                bool isSelected = i == _selectedIndex;
                bool isHovered = _hoverable && i == _hoveredIndex && !isSelected;

                if (isSelected)
                {
                    using var selBrush = new SolidBrush(accent);
                    g.FillRectangle(selBrush, rowRect);
                }
                else if (isHovered)
                {
                    using var hovBrush = new SolidBrush(Color.FromArgb(248, 249, 250));
                    g.FillRectangle(hovBrush, rowRect);
                }

                if (_showDividers && i < _items.Count - 1 && !isSelected)
                {
                    using var divPen = new Pen(Color.FromArgb(222, 226, 230), 1f);
                    g.DrawLine(divPen, 1, rowRect.Bottom - 1, contentW - 1, rowRect.Bottom - 1);
                }

                int leftX = 14;
                int rightX = contentW - 14;

                if (item.Icon != null)
                {
                    g.DrawImage(item.Icon, new Rectangle(leftX, y + (_itemHeight - 20) / 2, 20, 20));
                    leftX += 28;
                }

                if (!string.IsNullOrEmpty(item.BadgeText))
                {
                    Size bSize = TextRenderer.MeasureText(item.BadgeText, badgeFont);
                    int pillW = bSize.Width + 12;
                    int pillH = 20;
                    Rectangle pillRect = new Rectangle(rightX - pillW, y + (_itemHeight - pillH) / 2, pillW, pillH);
                    Color badgeBg = isSelected ? Color.White : GetVariantColor(item.BadgeVariant);
                    Color badgeFg = isSelected ? accent : (item.BadgeVariant is BootstrapVariant.Warning or BootstrapVariant.Info ? Color.Black : Color.White);

                    using GraphicsPath pillPath = CreateRoundedPath(pillRect, pillH / 2f);
                    using (var bb = new SolidBrush(badgeBg)) g.FillPath(bb, pillPath);
                    TextRenderer.DrawText(g, item.BadgeText, badgeFont, pillRect, badgeFg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

                    rightX = pillRect.Left - 10;
                }

                Color titleFg = isSelected ? Color.White : (item.Enabled ? Color.FromArgb(33, 37, 41) : Color.FromArgb(173, 181, 189));
                Color subFg = isSelected ? Color.FromArgb(230, 240, 255) : Color.FromArgb(108, 117, 125);

                if (string.IsNullOrEmpty(item.Subtitle))
                {
                    Rectangle tRect = new Rectangle(leftX, y, Math.Max(10, rightX - leftX), _itemHeight);
                    TextRenderer.DrawText(g, item.Title, titleFont, tRect, titleFg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                }
                else
                {
                    int halfH = _itemHeight / 2;
                    Rectangle tRect = new Rectangle(leftX, y + 4, Math.Max(10, rightX - leftX), halfH);
                    Rectangle sRect = new Rectangle(leftX, y + halfH - 2, Math.Max(10, rightX - leftX), halfH);
                    TextRenderer.DrawText(g, item.Title, titleFont, tRect, titleFg, TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                    TextRenderer.DrawText(g, item.Subtitle, subFont, sRect, subFg, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                }
            }

            g.ResetClip();

            if (!_flush)
            {
                using var borderPen = new Pen(Color.FromArgb(222, 226, 230), 1f);
                g.DrawPath(borderPen, containerPath);
            }
            else
            {
                using var flushPen = new Pen(Color.FromArgb(222, 226, 230), 1f);
                g.DrawLine(flushPen, 0, 0, Width, 0);
                g.DrawLine(flushPen, 0, Height - 1, Width, Height - 1);
            }
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            if (r <= 0f) { path.AddRectangle(rect); return path; }
            float d = r * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
