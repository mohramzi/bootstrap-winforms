using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultProperty("HeaderText")]
    public class BootstrapCard : Panel
    {
        private string _headerText = string.Empty;
        private string _subTitleText = string.Empty;
        private string _footerText = string.Empty;
        private bool _showHeader = true;
        private bool _showFooter;
        private bool _showShadow = true;
        private bool _hoverElevate;
        private int _borderRadius = 8;
        private int _borderSize = 1;
        private Color _cardBackColor = Color.White;
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Color _headerBackColor = Color.FromArgb(248, 249, 250);
        private Color _headerForeColor = Color.FromArgb(33, 37, 41);
        private Color _footerBackColor = Color.FromArgb(248, 249, 250);
        private Color _footerForeColor = Color.FromArgb(108, 117, 125);
        private BootstrapVariant? _borderVariant;
        private bool _isHovered;

        public BootstrapCard()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Padding = new Padding(16);
            Size = new Size(340, 220);
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string HeaderText { get => _headerText; set { _headerText = value ?? string.Empty; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string SubTitleText { get => _subTitleText; set { _subTitleText = value ?? string.Empty; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string FooterText { get => _footerText; set { _footerText = value ?? string.Empty; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowHeader { get => _showHeader; set { _showHeader = value; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool ShowFooter { get => _showFooter; set { _showFooter = value; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowShadow { get => _showShadow; set { _showShadow = value; PerformLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool HoverElevate { get => _hoverElevate; set { _hoverElevate = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(8)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 0, 5); Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color CardBackColor { get => _cardBackColor; set { _cardBackColor = value; BackColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HeaderBackColor { get => _headerBackColor; set { _headerBackColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color HeaderForeColor { get => _headerForeColor; set { _headerForeColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FooterBackColor { get => _footerBackColor; set { _footerBackColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color FooterForeColor { get => _footerForeColor; set { _footerForeColor = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(null)]
        public BootstrapVariant? BorderVariant { get => _borderVariant; set { _borderVariant = value; Invalidate(); } }

        private int GetHeaderHeight()
        {
            if (!_showHeader || (string.IsNullOrWhiteSpace(_headerText) && string.IsNullOrWhiteSpace(_subTitleText)))
                return 0;
            return string.IsNullOrWhiteSpace(_subTitleText) ? 42 : 58;
        }

        private int GetFooterHeight()
        {
            if (!_showFooter || string.IsNullOrWhiteSpace(_footerText))
                return 0;
            return 36;
        }

        public override Rectangle DisplayRectangle
        {
            get
            {
                int shadowPad = _showShadow ? 4 : 0;
                int headerH = GetHeaderHeight();
                int footerH = GetFooterHeight();
                return new Rectangle(
                    shadowPad + Padding.Left,
                    shadowPad + headerH + Padding.Top,
                    Math.Max(10, Width - (shadowPad * 2) - Padding.Horizontal),
                    Math.Max(10, Height - (shadowPad * 2) - headerH - footerH - Padding.Vertical));
            }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (_hoverElevate) { _isHovered = true; Invalidate(); }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoverElevate) { _isHovered = false; Invalidate(); }
        }

        private Color ResolveEffectiveBorderColor()
        {
            if (!_borderVariant.HasValue) return _borderColor;
            return _borderVariant.Value switch
            {
                BootstrapVariant.Primary   => Color.FromArgb(13, 110, 253),
                BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
                BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
                BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
                BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
                BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
                BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
                _                        => _borderColor
            };
        }

        private Color ResolveParentBackColor()
        {
            Control? current = Parent;
            while (current != null)
            {
                if (current.BackColor != Color.Transparent && current.BackColor.A == 255)
                {
                    return current.BackColor;
                }
                current = current.Parent;
            }
            return Color.FromArgb(248, 249, 250);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int shadowPad = _showShadow ? 4 : 0;
            RectangleF cardRect = new RectangleF(
                shadowPad + 0.5f,
                shadowPad + 0.5f,
                Math.Max(1f, Width - (shadowPad * 2) - 1f),
                Math.Max(1f, Height - (shadowPad * 2) - 1f));

            float radius = Math.Min(_borderRadius, Math.Min(cardRect.Width, cardRect.Height) / 2f);

            if (_showShadow)
            {
                int layers = (_hoverElevate && _isHovered) ? 4 : 2;
                for (int i = layers; i >= 1; i--)
                {
                    RectangleF sRect = new RectangleF(cardRect.X, cardRect.Y + i, cardRect.Width, cardRect.Height);
                    using GraphicsPath sPath = CreateRoundedPath(sRect, radius);
                    using var sBrush = new SolidBrush(Color.FromArgb(10 * (layers - i + 1), 0, 0, 0));
                    g.FillPath(sBrush, sPath);
                }
            }

            using GraphicsPath cardPath = CreateRoundedPath(cardRect, radius);
            using (var bgBrush = new SolidBrush(_cardBackColor))
            {
                g.FillPath(bgBrush, cardPath);
            }

            g.SetClip(cardPath);

            int headerH = GetHeaderHeight();
            if (headerH > 0)
            {
                RectangleF headerRect = new RectangleF(cardRect.X, cardRect.Y, cardRect.Width, headerH);
                using (var hBrush = new SolidBrush(_headerBackColor))
                {
                    g.FillRectangle(hBrush, headerRect);
                }

                using (var linePen = new Pen(_borderColor, 1f))
                {
                    g.DrawLine(linePen, cardRect.X, cardRect.Y + headerH, cardRect.Right, cardRect.Y + headerH);
                }

                if (string.IsNullOrWhiteSpace(_subTitleText))
                {
                    Rectangle titleRect = new Rectangle((int)cardRect.X + 16, (int)cardRect.Y, (int)cardRect.Width - 32, headerH);
                    using var titleFont = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
                    TextRenderer.DrawText(g, _headerText, titleFont, titleRect, _headerForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
                else
                {
                    Rectangle titleRect = new Rectangle((int)cardRect.X + 16, (int)cardRect.Y + 8, (int)cardRect.Width - 32, 22);
                    Rectangle subRect = new Rectangle((int)cardRect.X + 16, (int)cardRect.Y + 30, (int)cardRect.Width - 32, 20);
                    using var titleFont = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);
                    using var subFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                    Color subColor = _headerForeColor == Color.White ? Color.FromArgb(225, 255, 255, 255) : Color.FromArgb(108, 117, 125);

                    TextRenderer.DrawText(g, _headerText, titleFont, titleRect, _headerForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                    TextRenderer.DrawText(g, _subTitleText, subFont, subRect, subColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                }
            }

            int footerH = GetFooterHeight();
            if (footerH > 0)
            {
                RectangleF footerRect = new RectangleF(cardRect.X, cardRect.Bottom - footerH, cardRect.Width, footerH);
                using (var fBrush = new SolidBrush(_footerBackColor))
                {
                    g.FillRectangle(fBrush, footerRect);
                }

                using (var linePen = new Pen(_borderColor, 1f))
                {
                    g.DrawLine(linePen, cardRect.X, footerRect.Y, cardRect.Right, footerRect.Y);
                }

                Rectangle fTextRect = new Rectangle((int)cardRect.X + 16, (int)footerRect.Y, (int)cardRect.Width - 32, footerH);
                using var fFont = new Font("Segoe UI", 8.5f, FontStyle.Regular);
                TextRenderer.DrawText(g, _footerText, fFont, fTextRect, _footerForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }

            g.ResetClip();

            if (_borderSize > 0)
            {
                using var borderPen = new Pen(ResolveEffectiveBorderColor(), _borderSize) { Alignment = PenAlignment.Inset };
                g.DrawPath(borderPen, cardPath);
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
