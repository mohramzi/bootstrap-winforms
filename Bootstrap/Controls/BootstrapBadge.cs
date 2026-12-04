using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    public class BootstrapBadge : Control
    {
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private bool _isPill;
        private bool _isSoft;
        private bool _isOutline;
        private int _borderRadius = 6;

        public BootstrapBadge()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 8.25f, FontStyle.Bold);
            Padding = new Padding(8, 3, 8, 3);
            AutoSize = true;
            UpdatePreferredSize();
        }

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
        [DefaultValue(false)]
        public bool IsPill
        {
            get => _isPill;
            set { _isPill = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsSoft
        {
            get => _isSoft;
            set { _isSoft = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsOutline
        {
            get => _isOutline;
            set { _isOutline = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set { base.AutoSize = value; UpdatePreferredSize(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            UpdatePreferredSize();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdatePreferredSize();
            Invalidate();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            UpdatePreferredSize();
            Invalidate();
        }

        private void UpdatePreferredSize()
        {
            if (!AutoSize) return;
            Size ts = string.IsNullOrEmpty(Text)
                ? new Size(16, 14)
                : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            Size = new Size(ts.Width + Padding.Horizontal, ts.Height + Padding.Vertical);
        }

        private (Color SolidBg, Color SolidFg, Color SoftBg, Color SoftFg) GetPalette() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(108, 117, 125), Color.White, Color.FromArgb(226, 227, 229), Color.FromArgb(65, 70, 75)),
            BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.White, Color.FromArgb(209, 231, 221), Color.FromArgb(15, 81, 50)),
            BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.White, Color.FromArgb(248, 215, 218), Color.FromArgb(132, 32, 41)),
            BootstrapVariant.Warning   => (Color.FromArgb(255, 193, 7), Color.FromArgb(33, 37, 41), Color.FromArgb(255, 243, 205), Color.FromArgb(102, 77, 3)),
            BootstrapVariant.Info      => (Color.FromArgb(13, 202, 240), Color.FromArgb(33, 37, 41), Color.FromArgb(207, 244, 252), Color.FromArgb(5, 81, 96)),
            BootstrapVariant.Light     => (Color.FromArgb(248, 249, 250), Color.FromArgb(33, 37, 41), Color.FromArgb(248, 249, 250), Color.FromArgb(73, 80, 87)),
            BootstrapVariant.Dark      => (Color.FromArgb(33, 37, 41), Color.White, Color.FromArgb(211, 211, 212), Color.FromArgb(20, 22, 25)),
            _                        => (Color.FromArgb(13, 110, 253), Color.White, Color.FromArgb(207, 226, 255), Color.FromArgb(8, 66, 152))
        };

        private Color ResolveParentBackground()
        {
            Control? p = Parent;
            while (p != null)
            {
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255)
                    return p.BackColor;
                p = p.Parent;
            }
            return Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(ResolveParentBackground());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackground());
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var (solidBg, solidFg, softBg, softFg) = GetPalette();
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radius = _isPill ? rect.Height / 2f : Math.Min(_borderRadius, rect.Height / 2f);

            Color bg = _isOutline ? Color.White : (_isSoft ? softBg : solidBg);
            Color fg = _isOutline ? solidBg : (_isSoft ? softFg : solidFg);
            Color border = _isOutline ? solidBg : (_isSoft ? Color.FromArgb(110, solidBg) : solidBg);

            using GraphicsPath path = CreateRoundedPath(rect, radius);
            using (var b = new SolidBrush(bg)) g.FillPath(b, path);
            using (var p = new Pen(border, 1f)) g.DrawPath(p, path);

            TextRenderer.DrawText(
                g,
                Text,
                Font,
                Rectangle.Round(rect),
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }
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
