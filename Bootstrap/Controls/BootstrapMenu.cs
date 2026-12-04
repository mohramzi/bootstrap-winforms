using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Bootstrap;

namespace Bootstrap.Controls
{
    public enum BootstrapMenuTheme
    {
        White,
        Light,
        Dark,
        Primary,
        Success,
        Danger,
        Warning,
        Info
    }

    public class BootstrapMenuItem
    {
        public string Text { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Image? Icon { get; set; }
        public string BadgeText { get; set; } = string.Empty;
        public BootstrapVariant BadgeVariant { get; set; } = BootstrapVariant.Primary;
        public bool Enabled { get; set; } = true;
        public bool Visible { get; set; } = true;
        public bool IsSeparator { get; set; } = false;
        public object? Tag { get; set; }
        public List<BootstrapMenuItem> DropDownItems { get; } = new();
        public event EventHandler? Click;

        public BootstrapMenuItem() { }

        public BootstrapMenuItem(string text, EventHandler? onClick = null)
        {
            Text = text;
            if (onClick != null) Click += onClick;
        }

        public static BootstrapMenuItem Separator() => new() { IsSeparator = true };

        internal void RaiseClick()
        {
            if (Enabled && !IsSeparator)
                Click?.Invoke(this, EventArgs.Empty);
        }
    }

    public class BootstrapMenuItemClickedEventArgs : EventArgs
    {
        public BootstrapMenuItem Item { get; }
        public BootstrapMenuItemClickedEventArgs(BootstrapMenuItem item) => Item = item;
    }

    [ToolboxItem(true)]
    [DefaultEvent("ItemClicked")]
    public class BootstrapMenu : Control
    {
        private BootstrapMenuTheme _theme = BootstrapMenuTheme.White;
        private BootstrapVariant _accentVariant = BootstrapVariant.Primary;
        private string _brandText = string.Empty;
        private Image? _brandImage;
        private int _itemSpacing = 4;
        private int _borderRadius = 6;
        private bool _showBottomBorder = true;
        private bool _pillActiveStyle = true;

        private readonly List<BootstrapMenuItem> _items = new();
        private readonly List<Rectangle> _itemRects = new();
        private Rectangle _brandRect = Rectangle.Empty;

        private int _hoveredIndex = -1;
        private int _openIndex = -1;
        private BootstrapMenuDropDown? _activeDropDown;

        public BootstrapMenu()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            Dock = DockStyle.Top;
            Height = 52;
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Padding = new Padding(16, 6, 16, 6);
        }

        public event EventHandler<BootstrapMenuItemClickedEventArgs>? ItemClicked;
        public event EventHandler? BrandClick;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<BootstrapMenuItem> Items => _items;

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapMenuTheme.White)]
        public BootstrapMenuTheme Theme
        {
            get => _theme;
            set { _theme = value; Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant AccentVariant
        {
            get => _accentVariant;
            set { _accentVariant = value; Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string BrandText
        {
            get => _brandText;
            set { _brandText = value ?? string.Empty; RecalculateLayout(); Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(null)]
        public Image? BrandImage
        {
            get => _brandImage;
            set { _brandImage = value; RecalculateLayout(); Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(4)]
        public int ItemSpacing
        {
            get => _itemSpacing;
            set { _itemSpacing = Math.Max(0, value); RecalculateLayout(); Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowBottomBorder
        {
            get => _showBottomBorder;
            set { _showBottomBorder = value; Invalidate(); }
        }

        [Category("Bootstrap Menu")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool PillActiveStyle
        {
            get => _pillActiveStyle;
            set { _pillActiveStyle = value; Invalidate(); }
        }

        public BootstrapMenuItem AddItem(string text, EventHandler? onClick = null, Image? icon = null)
        {
            var item = new BootstrapMenuItem(text, onClick) { Icon = icon };
            _items.Add(item);
            RecalculateLayout();
            Invalidate();
            return item;
        }

        public void ClearItems()
        {
            CloseDropDown();
            _items.Clear();
            RecalculateLayout();
            Invalidate();
        }

        public void RefreshMenu()
        {
            RecalculateLayout();
            Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RecalculateLayout();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            RecalculateLayout();
        }

        private void RecalculateLayout()
        {
            _itemRects.Clear();
            int x = Padding.Left;
            int itemH = Math.Max(26, Height - Padding.Vertical);
            int itemY = (Height - itemH) / 2;

            bool hasBrand = !string.IsNullOrEmpty(_brandText) || _brandImage != null;
            if (hasBrand)
            {
                int bw = 0;
                if (_brandImage != null) bw += 22 + (!string.IsNullOrEmpty(_brandText) ? 8 : 0);
                if (!string.IsNullOrEmpty(_brandText))
                {
                    using var bf = new Font(Font.FontFamily, Font.Size + 1.25f, FontStyle.Bold);
                    bw += TextRenderer.MeasureText(_brandText, bf).Width + 4;
                }
                _brandRect = new Rectangle(x, itemY, bw, itemH);
                x += bw + 18;
            }
            else
            {
                _brandRect = Rectangle.Empty;
            }

            foreach (var item in _items)
            {
                if (!item.Visible)
                {
                    _itemRects.Add(Rectangle.Empty);
                    continue;
                }

                if (item.IsSeparator)
                {
                    _itemRects.Add(new Rectangle(x + 4, itemY + 4, 1, itemH - 8));
                    x += 9 + _itemSpacing;
                    continue;
                }

                int w = 24;
                if (item.Icon != null) w += 16 + (string.IsNullOrEmpty(item.Text) ? 0 : 7);
                if (!string.IsNullOrEmpty(item.Text))
                    w += TextRenderer.MeasureText(item.Text, Font).Width;
                if (!string.IsNullOrEmpty(item.BadgeText))
                {
                    using var badgeFont = new Font(Font.FontFamily, 7.5f, FontStyle.Bold);
                    w += TextRenderer.MeasureText(item.BadgeText, badgeFont).Width + 14;
                }
                if (item.DropDownItems.Count > 0) w += 14;

                _itemRects.Add(new Rectangle(x, itemY, w, itemH));
                x += w + _itemSpacing;
            }
        }

        private (Color Bg, Color Fg, Color MutedFg, Color HoverBg, Color Border) GetThemeColors() => _theme switch
        {
            BootstrapMenuTheme.Light   => (Color.FromArgb(248, 249, 250), Color.FromArgb(33, 37, 41), Color.FromArgb(108, 117, 125), Color.FromArgb(233, 236, 239), Color.FromArgb(222, 226, 230)),
            BootstrapMenuTheme.Dark    => (Color.FromArgb(33, 37, 41), Color.White, Color.FromArgb(173, 181, 189), Color.FromArgb(52, 58, 64), Color.FromArgb(73, 80, 87)),
            BootstrapMenuTheme.Primary => (Color.FromArgb(13, 110, 253), Color.White, Color.FromArgb(207, 226, 255), Color.FromArgb(11, 94, 215), Color.FromArgb(10, 88, 202)),
            BootstrapMenuTheme.Success => (Color.FromArgb(25, 135, 84), Color.White, Color.FromArgb(209, 231, 221), Color.FromArgb(21, 115, 71), Color.FromArgb(20, 108, 67)),
            BootstrapMenuTheme.Danger  => (Color.FromArgb(220, 53, 69), Color.White, Color.FromArgb(248, 215, 218), Color.FromArgb(187, 45, 59), Color.FromArgb(176, 42, 55)),
            BootstrapMenuTheme.Warning => (Color.FromArgb(255, 193, 7), Color.FromArgb(33, 37, 41), Color.FromArgb(73, 80, 87), Color.FromArgb(255, 202, 44), Color.FromArgb(230, 173, 6)),
            BootstrapMenuTheme.Info    => (Color.FromArgb(13, 202, 240), Color.FromArgb(33, 37, 41), Color.FromArgb(73, 80, 87), Color.FromArgb(49, 210, 242), Color.FromArgb(11, 172, 204)),
            _                          => (Color.White, Color.FromArgb(33, 37, 41), Color.FromArgb(108, 117, 125), Color.FromArgb(241, 243, 245), Color.FromArgb(222, 226, 230))
        };

        internal static Color GetVariantColor(BootstrapVariant v) => v switch
        {
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            BootstrapVariant.Light     => Color.FromArgb(248, 249, 250),
            _                          => Color.FromArgb(13, 110, 253)
        };

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int found = -1;
            for (int i = 0; i < _itemRects.Count; i++)
            {
                if (_items[i].Visible && !_items[i].IsSeparator && _items[i].Enabled && _itemRects[i].Contains(e.Location))
                {
                    found = i;
                    break;
                }
            }

            bool onBrand = !_brandRect.IsEmpty && _brandRect.Contains(e.Location);
            Cursor = (found != -1 || onBrand) ? Cursors.Hand : Cursors.Default;

            if (found != _hoveredIndex)
            {
                _hoveredIndex = found;
                Invalidate();

                if (_openIndex != -1 && found != -1 && found != _openIndex && _items[found].DropDownItems.Count > 0)
                {
                    OpenDropDownFor(found);
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;

            if (!_brandRect.IsEmpty && _brandRect.Contains(e.Location))
            {
                CloseDropDown();
                BrandClick?.Invoke(this, EventArgs.Empty);
                return;
            }

            if (_hoveredIndex != -1)
            {
                var item = _items[_hoveredIndex];
                if (item.DropDownItems.Count > 0)
                {
                    if (_openIndex == _hoveredIndex)
                        CloseDropDown();
                    else
                        OpenDropDownFor(_hoveredIndex);
                }
                else
                {
                    CloseDropDown();
                    item.RaiseClick();
                    ItemClicked?.Invoke(this, new BootstrapMenuItemClickedEventArgs(item));
                }
            }
            else
            {
                CloseDropDown();
            }
        }

        private void OpenDropDownFor(int index)
        {
            CloseDropDown();
            if (index < 0 || index >= _items.Count) return;
            var item = _items[index];
            if (item.DropDownItems.Count == 0) return;

            _openIndex = index;
            Invalidate();

            _activeDropDown = new BootstrapMenuDropDown(this, item.DropDownItems);
            _activeDropDown.Closed += (s, e) =>
            {
                _openIndex = -1;
                _activeDropDown = null;
                Invalidate();
            };

            Rectangle r = _itemRects[index];
            _activeDropDown.Show(this, new Point(r.Left, Height + 2));
        }

        private void CloseDropDown()
        {
            if (_activeDropDown != null)
            {
                _activeDropDown.Close();
                _activeDropDown = null;
            }
            _openIndex = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_itemRects.Count != _items.Count) RecalculateLayout();

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var (bg, fg, mutedFg, hoverBg, border) = GetThemeColors();
            g.Clear(bg);

            if (_showBottomBorder)
            {
                using var pen = new Pen(border, 1f);
                g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            }

            // Brand
            if (!_brandRect.IsEmpty)
            {
                int bx = _brandRect.X;
                if (_brandImage != null)
                {
                    g.DrawImage(_brandImage, new Rectangle(bx, _brandRect.Y + (_brandRect.Height - 22) / 2, 22, 22));
                    bx += 30;
                }
                if (!string.IsNullOrEmpty(_brandText))
                {
                    using var bf = new Font(Font.FontFamily, Font.Size + 1.25f, FontStyle.Bold);
                    TextRenderer.DrawText(g, _brandText, bf, new Rectangle(bx, _brandRect.Y, _brandRect.Right - bx, _brandRect.Height), fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
            }

            Color accent = GetVariantColor(_accentVariant);

            // Items
            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                if (!item.Visible) continue;
                Rectangle r = _itemRects[i];

                if (item.IsSeparator)
                {
                    using var sepPen = new Pen(border, 1f);
                    g.DrawLine(sepPen, r.X, r.Y, r.X, r.Bottom);
                    continue;
                }

                bool isOpen = _openIndex == i;
                bool isHovered = _hoveredIndex == i;

                if (isOpen || isHovered)
                {
                    Color itemBg = (isOpen && _pillActiveStyle && (_theme == BootstrapMenuTheme.White || _theme == BootstrapMenuTheme.Light))
                        ? Color.FromArgb(24, accent)
                        : hoverBg;
                    using GraphicsPath path = CreateRoundedPath(r, _borderRadius);
                    using var fillBrush = new SolidBrush(itemBg);
                    g.FillPath(fillBrush, path);
                }

                Color textColor = !item.Enabled
                    ? mutedFg
                    : (isOpen && (_theme == BootstrapMenuTheme.White || _theme == BootstrapMenuTheme.Light) ? accent : fg);

                int cx = r.X + 12;
                if (item.Icon != null)
                {
                    g.DrawImage(item.Icon, new Rectangle(cx, r.Y + (r.Height - 16) / 2, 16, 16));
                    cx += 22;
                }

                if (!string.IsNullOrEmpty(item.Text))
                {
                    int tw = TextRenderer.MeasureText(item.Text, Font).Width;
                    TextRenderer.DrawText(g, item.Text, Font, new Rectangle(cx, r.Y, tw, r.Height), textColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    cx += tw + 6;
                }

                if (!string.IsNullOrEmpty(item.BadgeText))
                {
                    using var badgeFont = new Font(Font.FontFamily, 7.5f, FontStyle.Bold);
                    Size bs = TextRenderer.MeasureText(item.BadgeText, badgeFont);
                    Rectangle br = new Rectangle(cx, r.Y + (r.Height - (bs.Height + 4)) / 2, bs.Width + 10, bs.Height + 4);
                    Color badgeBg = GetVariantColor(item.BadgeVariant);
                    Color badgeFg = (item.BadgeVariant == BootstrapVariant.Warning || item.BadgeVariant == BootstrapVariant.Info || item.BadgeVariant == BootstrapVariant.Light) ? Color.FromArgb(33, 37, 41) : Color.White;
                    using GraphicsPath bp = CreateRoundedPath(br, br.Height / 2f);
                    using var bb = new SolidBrush(badgeBg);
                    g.FillPath(bb, bp);
                    TextRenderer.DrawText(g, item.BadgeText, badgeFont, br, badgeFg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    cx += br.Width + 4;
                }

                if (item.DropDownItems.Count > 0)
                {
                    int ax = r.Right - 14;
                    int ay = r.Y + r.Height / 2;
                    using var pen = new Pen(textColor, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawLine(pen, ax - 3, ay - 2, ax, ay + 2);
                    g.DrawLine(pen, ax, ay + 2, ax + 3, ay - 2);
                }
            }
        }

        internal static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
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

        protected override void Dispose(bool disposing)
        {
            if (disposing) CloseDropDown();
            base.Dispose(disposing);
        }

        private sealed class BootstrapMenuDropDown : ToolStripDropDown
        {
            private readonly DropDownHostPanel _panel;

            public BootstrapMenuDropDown(BootstrapMenu owner, List<BootstrapMenuItem> items)
            {
                Margin = Padding.Empty;
                Padding = Padding.Empty;
                AutoClose = true;
                DropShadowEnabled = true;

                _panel = new DropDownHostPanel(owner, this, items);
                var host = new ToolStripControlHost(_panel)
                {
                    Margin = Padding.Empty,
                    Padding = Padding.Empty,
                    AutoSize = false,
                    Size = _panel.Size
                };
                Items.Add(host);
            }
        }

        private sealed class DropDownHostPanel : Control
        {
            private readonly BootstrapMenu _owner;
            private readonly BootstrapMenuDropDown _dropDown;
            private readonly List<BootstrapMenuItem> _items;
            private readonly List<Rectangle> _rects = new();
            private int _hovered = -1;
            private BootstrapMenuDropDown? _subDropDown;
            private int _subOpenIndex = -1;

            public DropDownHostPanel(BootstrapMenu owner, BootstrapMenuDropDown dropDown, List<BootstrapMenuItem> items)
            {
                _owner = owner;
                _dropDown = dropDown;
                _items = items;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Font = owner.Font;

                int maxW = 190;
                int y = 6;
                foreach (var item in _items)
                {
                    if (!item.Visible)
                    {
                        _rects.Add(Rectangle.Empty);
                        continue;
                    }
                    if (item.IsSeparator)
                    {
                        _rects.Add(new Rectangle(0, y + 4, 0, 1));
                        y += 9;
                    }
                    else
                    {
                        int w = 36 + TextRenderer.MeasureText(item.Text, Font).Width;
                        if (item.Icon != null) w += 22;
                        if (!string.IsNullOrEmpty(item.BadgeText)) w += 36;
                        if (item.DropDownItems.Count > 0) w += 18;
                        maxW = Math.Max(maxW, w);
                        _rects.Add(new Rectangle(6, y, 0, 34));
                        y += 36;
                    }
                }

                for (int i = 0; i < _rects.Count; i++)
                {
                    if (!_rects[i].IsEmpty)
                        _rects[i] = new Rectangle(_rects[i].X, _rects[i].Y, maxW - 12, _rects[i].Height);
                }

                Size = new Size(maxW, y + 4);
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int found = -1;
                for (int i = 0; i < _rects.Count; i++)
                {
                    if (_items[i].Visible && !_items[i].IsSeparator && _items[i].Enabled && _rects[i].Contains(e.Location))
                    {
                        found = i;
                        break;
                    }
                }

                Cursor = found != -1 ? Cursors.Hand : Cursors.Default;
                if (found != _hovered)
                {
                    _hovered = found;
                    Invalidate();

                    if (found != -1 && _items[found].DropDownItems.Count > 0)
                    {
                        if (_subOpenIndex != found)
                        {
                            _subDropDown?.Close();
                            _subOpenIndex = found;
                            _subDropDown = new BootstrapMenuDropDown(_owner, _items[found].DropDownItems);
                            _subDropDown.Show(this, new Point(Width - 2, _rects[found].Top));
                        }
                    }
                    else if (found != -1 && _subDropDown != null)
                    {
                        _subDropDown.Close();
                        _subDropDown = null;
                        _subOpenIndex = -1;
                    }
                }
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button != MouseButtons.Left || _hovered == -1) return;
                var item = _items[_hovered];
                if (item.DropDownItems.Count > 0) return;

                _subDropDown?.Close();
                _owner.CloseDropDown();
                item.RaiseClick();
                _owner.ItemClicked?.Invoke(_owner, new BootstrapMenuItemClickedEventArgs(item));
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                using (var borderPen = new Pen(Color.FromArgb(222, 226, 230)))
                    g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                Color accent = GetVariantColor(_owner.AccentVariant);

                for (int i = 0; i < _items.Count; i++)
                {
                    var item = _items[i];
                    if (!item.Visible) continue;
                    Rectangle r = _rects[i];

                    if (item.IsSeparator)
                    {
                        using var sepPen = new Pen(Color.FromArgb(233, 236, 239));
                        g.DrawLine(sepPen, 1, r.Y, Width - 2, r.Y);
                        continue;
                    }

                    bool isHovered = _hovered == i;
                    if (isHovered)
                    {
                        using GraphicsPath p = CreateRoundedPath(r, 5);
                        using var b = new SolidBrush(Color.FromArgb(241, 243, 245));
                        g.FillPath(b, p);
                    }

                    Color fg = !item.Enabled ? Color.FromArgb(173, 181, 189) : (isHovered ? accent : Color.FromArgb(33, 37, 41));
                    int x = r.X + 10;

                    if (item.Icon != null)
                    {
                        g.DrawImage(item.Icon, new Rectangle(x, r.Y + (r.Height - 16) / 2, 16, 16));
                        x += 22;
                    }

                    TextRenderer.DrawText(g, item.Text, Font, new Rectangle(x, r.Y, r.Right - x - 18, r.Height), fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

                    if (item.DropDownItems.Count > 0)
                    {
                        int ax = r.Right - 10;
                        int ay = r.Y + r.Height / 2;
                        using var pen = new Pen(fg, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                        g.DrawLine(pen, ax - 2, ay - 3, ax + 2, ay);
                        g.DrawLine(pen, ax + 2, ay, ax - 2, ay + 3);
                    }
                }
            }
        }
    }
}
