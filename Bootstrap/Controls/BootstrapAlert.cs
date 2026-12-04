using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultEvent("Dismissed")]
    [DefaultProperty("Text")]
    public class BootstrapAlert : Control
    {
        private BootstrapVariant _variant = BootstrapVariant.Info;
        private string _heading = string.Empty;
        private bool _dismissible;
        private bool _showIcon = true;
        private int _borderRadius = 6;
        private Rectangle _closeRect = Rectangle.Empty;
        private bool _closeHovered;

        public BootstrapAlert()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Padding = new Padding(14, 10, 14, 10);
            Size = new Size(420, 56);
        }

        public event EventHandler? Dismissed;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Info)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string Heading { get => _heading; set { _heading = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool Dismissible { get => _dismissible; set { _dismissible = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowIcon { get => _showIcon; set { _showIcon = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor { get => base.BackColor; set { base.BackColor = value; Invalidate(); } }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!_dismissible) return;
            bool hov = _closeRect.Contains(e.Location);
            if (hov != _closeHovered)
            {
                _closeHovered = hov;
                Cursor = hov ? Cursors.Hand : Cursors.Default;
                Invalidate(_closeRect);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (_dismissible && e.Button == MouseButtons.Left && _closeRect.Contains(e.Location))
            {
                Visible = false;
                Dismissed?.Invoke(this, EventArgs.Empty);
            }
        }

        private (Color Bg, Color Border, Color Fg) GetPalette() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(226, 227, 229), Color.FromArgb(196, 200, 203), Color.FromArgb(65, 70, 75)),
            BootstrapVariant.Success => (Color.FromArgb(209, 231, 221), Color.FromArgb(163, 207, 187), Color.FromArgb(10, 54, 34)),
            BootstrapVariant.Danger => (Color.FromArgb(248, 215, 218), Color.FromArgb(241, 174, 181), Color.FromArgb(88, 21, 28)),
            BootstrapVariant.Warning => (Color.FromArgb(255, 243, 205), Color.FromArgb(255, 230, 156), Color.FromArgb(102, 77, 3)),
            BootstrapVariant.Info => (Color.FromArgb(207, 244, 252), Color.FromArgb(158, 234, 249), Color.FromArgb(5, 81, 96)),
            BootstrapVariant.Light => (Color.FromArgb(252, 252, 253), Color.FromArgb(233, 236, 239), Color.FromArgb(73, 80, 87)),
            BootstrapVariant.Dark => (Color.FromArgb(206, 212, 218), Color.FromArgb(173, 181, 189), Color.FromArgb(20, 22, 25)),
            _ => (Color.FromArgb(207, 226, 255), Color.FromArgb(158, 197, 254), Color.FromArgb(5, 44, 101))
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            Graphics g = e.Graphics;
            g.Clear(Parent?.BackColor ?? Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var (bg, border, fg) = GetPalette();
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radius = Math.Min(_borderRadius, rect.Height / 2f);

            using GraphicsPath path = CreateRoundedPath(rect, radius);
            using (var b = new SolidBrush(bg)) g.FillPath(b, path);
            using (var p = new Pen(border, 1f)) g.DrawPath(p, path);

            int leftX = Padding.Left;
            int rightX = Width - Padding.Right;

            if (_dismissible)
            {
                _closeRect = new Rectangle(rightX - 22, (Height - 22) / 2, 22, 22);
                rightX = _closeRect.Left - 8;
                using var closePen = new Pen(_closeHovered ? Color.Black : fg, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                int cx = _closeRect.X + 11, cy = _closeRect.Y + 11;
                g.DrawLine(closePen, cx - 4, cy - 4, cx + 4, cy + 4);
                g.DrawLine(closePen, cx + 4, cy - 4, cx - 4, cy + 4);
            }

            if (_showIcon)
            {
                Rectangle iconBox = new Rectangle(leftX, (Height - 20) / 2, 20, 20);
                using (var pen = new Pen(fg, 1.6f)) g.DrawEllipse(pen, iconBox);
                using (var iconFont = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                {
                    string sym = _variant == BootstrapVariant.Danger ? "!" : _variant == BootstrapVariant.Warning ? "!" : _variant == BootstrapVariant.Success ? "✓" : "i";
                    TextRenderer.DrawText(g, sym, iconFont, iconBox, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
                leftX += 30;
            }

            Rectangle textArea = new Rectangle(leftX, Padding.Top, Math.Max(10, rightX - leftX), Height - Padding.Vertical);
            if (!string.IsNullOrWhiteSpace(_heading))
            {
                using var headFont = new Font(Font, FontStyle.Bold);
                int headH = TextRenderer.MeasureText(_heading, headFont, new Size(textArea.Width, 100), TextFormatFlags.NoPrefix).Height;
                Rectangle headRect = new Rectangle(textArea.X, textArea.Y, textArea.Width, headH);
                TextRenderer.DrawText(g, _heading, headFont, headRect, fg, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPrefix);

                Rectangle bodyRect = new Rectangle(textArea.X, headRect.Bottom + 2, textArea.Width, Math.Max(10, textArea.Bottom - headRect.Bottom - 2));
                TextRenderer.DrawText(g, Text, Font, bodyRect, fg, TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
            else
            {
                TextRenderer.DrawText(g, Text, Font, textArea, fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0f) { path.AddRectangle(rect); return path; }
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
