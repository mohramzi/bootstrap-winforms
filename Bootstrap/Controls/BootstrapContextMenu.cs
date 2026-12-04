using System.ComponentModel;
using System.Drawing.Drawing2D;
using Bootstrap;

namespace Bootstrap.Controls
{
    public class BootstrapContextMenuItem
    {
        public string Text { get; set; } = string.Empty;
        public string ShortcutText { get; set; } = string.Empty;
        public string BadgeText { get; set; } = string.Empty;
        public Image? Icon { get; set; }
        public bool Enabled { get; set; } = true;
        public bool Checked { get; set; }
        public bool IsSeparator { get; set; }
        public BootstrapVariant Variant { get; set; } = BootstrapVariant.Dark;
        public object? Tag { get; set; }
        public List<BootstrapContextMenuItem> SubItems { get; } = new();
        public event EventHandler? Click;

        internal void RaiseClick() => Click?.Invoke(this, EventArgs.Empty);

        public static BootstrapContextMenuItem Separator() => new() { IsSeparator = true };
    }

    [ToolboxItem(true)]
    public class BootstrapContextMenu : Component
    {
        private readonly ToolStripDropDown _dropDown;
        private readonly ContextMenuCanvas _canvas;

        public BootstrapContextMenu()
        {
            _canvas = new ContextMenuCanvas(this);
            var host = new ToolStripControlHost(_canvas)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false
            };

            _dropDown = new ToolStripDropDown
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoClose = true,
                DropShadowEnabled = true
            };
            _dropDown.Items.Add(host);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<BootstrapContextMenuItem> Items { get; } = new();

        [Category("Bootstrap")]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant AccentVariant { get; set; } = BootstrapVariant.Primary;

        [Category("Bootstrap")]
        [DefaultValue(false)]
        public bool DarkMode { get; set; }

        [Category("Bootstrap")]
        [DefaultValue(8)]
        public int BorderRadius { get; set; } = 8;

        public void Show(Control control, Point position)
        {
            if (Items.Count == 0) return;
            _canvas.RecalculateSize();
            ((ToolStripControlHost)_dropDown.Items[0]).Size = _canvas.Size;
            _dropDown.Show(control, position);
        }

        public void Show(Point screenLocation)
        {
            if (Items.Count == 0) return;
            _canvas.RecalculateSize();
            ((ToolStripControlHost)_dropDown.Items[0]).Size = _canvas.Size;
            _dropDown.Show(screenLocation);
        }

        public void Close() => _dropDown.Close();

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _dropDown.Dispose();
                _canvas.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class ContextMenuCanvas : Control
        {
            private readonly BootstrapContextMenu _owner;
            private readonly List<Rectangle> _itemRects = new();
            private int _hoveredIndex = -1;

            public ContextMenuCanvas(BootstrapContextMenu owner)
            {
                _owner = owner;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            }

            public void RecalculateSize()
            {
                _itemRects.Clear();
                int y = 6;
                int maxWidth = 190;

                foreach (var item in _owner.Items)
                {
                    if (item.IsSeparator)
                    {
                        _itemRects.Add(new Rectangle(0, y, maxWidth, 9));
                        y += 9;
                        continue;
                    }

                    int textW = TextRenderer.MeasureText(item.Text, Font).Width;
                    int shortW = string.IsNullOrEmpty(item.ShortcutText) ? 0 : TextRenderer.MeasureText(item.ShortcutText, Font).Width + 24;
                    int badgeW = string.IsNullOrEmpty(item.BadgeText) ? 0 : TextRenderer.MeasureText(item.BadgeText, Font).Width + 24;
                    int totalW = 36 + textW + shortW + badgeW + 20;
                    if (totalW > maxWidth) maxWidth = totalW;

                    _itemRects.Add(new Rectangle(6, y, maxWidth - 12, 32));
                    y += 34;
                }

                for (int i = 0; i < _itemRects.Count; i++)
                {
                    var r = _itemRects[i];
                    _itemRects[i] = _owner.Items[i].IsSeparator
                        ? new Rectangle(0, r.Y, maxWidth, r.Height)
                        : new Rectangle(6, r.Y, maxWidth - 12, r.Height);
                }

                Size = new Size(maxWidth, y + 4);
                _hoveredIndex = -1;
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int idx = -1;
                for (int i = 0; i < _itemRects.Count; i++)
                {
                    if (!_owner.Items[i].IsSeparator && _owner.Items[i].Enabled && _itemRects[i].Contains(e.Location))
                    {
                        idx = i;
                        break;
                    }
                }
                if (_hoveredIndex != idx)
                {
                    _hoveredIndex = idx;
                    Cursor = idx != -1 ? Cursors.Hand : Cursors.Default;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hoveredIndex = -1;
                Invalidate();
            }

            protected override void OnMouseUp(MouseEventArgs e)
            {
                base.OnMouseUp(e);
                if (e.Button == MouseButtons.Left && _hoveredIndex >= 0 && _hoveredIndex < _owner.Items.Count)
                {
                    var item = _owner.Items[_hoveredIndex];
                    if (item.Enabled && !item.IsSeparator)
                    {
                        _owner.Close();
                        item.RaiseClick();
                    }
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = _owner.DarkMode ? Color.FromArgb(33, 37, 41) : Color.White;
                Color border = _owner.DarkMode ? Color.FromArgb(73, 80, 87) : Color.FromArgb(222, 226, 230);
                Color hoverBg = _owner.DarkMode ? Color.FromArgb(52, 58, 64) : Color.FromArgb(248, 249, 250);
                Color fgNormal = _owner.DarkMode ? Color.FromArgb(248, 249, 250) : Color.FromArgb(33, 37, 41);
                Color fgMuted = Color.FromArgb(108, 117, 125);

                g.Clear(bg);
                using (var borderPen = new Pen(border, 1f))
                    g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                for (int i = 0; i < _owner.Items.Count; i++)
                {
                    var item = _owner.Items[i];
                    var rect = _itemRects[i];

                    if (item.IsSeparator)
                    {
                        using var sepPen = new Pen(border, 1f);
                        g.DrawLine(sepPen, 1, rect.Y + 4, Width - 2, rect.Y + 4);
                        continue;
                    }

                    bool hovered = i == _hoveredIndex && item.Enabled;
                    if (hovered)
                    {
                        using GraphicsPath p = CreateRoundedPath(rect, 5);
                        using var hb = new SolidBrush(hoverBg);
                        g.FillPath(hb, p);
                    }

                    Color itemColor = !item.Enabled
                        ? fgMuted
                        : item.Variant == BootstrapVariant.Danger
                            ? Color.FromArgb(220, 53, 69)
                            : fgNormal;

                    if (item.Checked)
                    {
                        using var chkPen = new Pen(Color.FromArgb(13, 110, 253), 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                        int cx = rect.X + 12, cy = rect.Y + rect.Height / 2;
                        g.DrawLines(chkPen, new[] { new Point(cx - 4, cy), new Point(cx - 1, cy + 3), new Point(cx + 5, cy - 4) });
                    }
                    else if (item.Icon != null)
                    {
                        g.DrawImage(item.Icon, new Rectangle(rect.X + 8, rect.Y + (rect.Height - 16) / 2, 16, 16));
                    }

                    Rectangle textRect = new Rectangle(rect.X + 30, rect.Y, rect.Width - 36, rect.Height);
                    TextRenderer.DrawText(g, item.Text, Font, textRect, itemColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);

                    if (!string.IsNullOrEmpty(item.ShortcutText))
                    {
                        TextRenderer.DrawText(g, item.ShortcutText, Font, textRect, fgMuted, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    }
                }
            }

            private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
            {
                var path = new GraphicsPath();
                float d = radius * 2f;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                return path;
            }
        }
    }
}
