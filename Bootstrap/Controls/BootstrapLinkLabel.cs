using System.ComponentModel;
using Bootstrap;

namespace Bootstrap.Controls
{
    public enum BootstrapUnderlineBehavior
    {
        HoverUnderline,
        AlwaysUnderline,
        NeverUnderline
    }

    [ToolboxItem(true)]
    [DefaultEvent("Click")]
    [DefaultProperty("Text")]
    public class BootstrapLinkLabel : Control
    {
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private BootstrapUnderlineBehavior _underlineBehavior = BootstrapUnderlineBehavior.HoverUnderline;
        private bool _visited;
        private bool _isHovered;
        private bool _isPressed;
        private bool _autoSize = true;

        public BootstrapLinkLabel()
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
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            AdjustSize();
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
        [DefaultValue(BootstrapUnderlineBehavior.HoverUnderline)]
        public BootstrapUnderlineBehavior UnderlineBehavior
        {
            get => _underlineBehavior;
            set { _underlineBehavior = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool Visited
        {
            get => _visited;
            set { _visited = value; Invalidate(); }
        }

        [Category("Layout")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public override bool AutoSize
        {
            get => _autoSize;
            set { _autoSize = value; AdjustSize(); Invalidate(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            AdjustSize();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            AdjustSize();
            Invalidate();
        }

        private void AdjustSize()
        {
            if (!_autoSize) return;
            string sample = string.IsNullOrEmpty(Text) ? "Link" : Text;
            Size sz = TextRenderer.MeasureText(sample, Font);
            Size = new Size(sz.Width + 4, sz.Height + 4);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                Focus();
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_isPressed)
            {
                _isPressed = false;
                if (ClientRectangle.Contains(e.Location))
                {
                    _visited = true;
                }
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                _visited = true;
                Invalidate();
                OnClick(EventArgs.Empty);
            }
        }

        private (Color Normal, Color Hover) GetLinkColors() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(108, 117, 125), Color.FromArgb(73, 80, 87)),
            BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.FromArgb(20, 108, 67)),
            BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.FromArgb(176, 42, 55)),
            BootstrapVariant.Warning   => (Color.FromArgb(204, 154, 6), Color.FromArgb(153, 116, 4)),
            BootstrapVariant.Info      => (Color.FromArgb(11, 172, 204), Color.FromArgb(8, 121, 144)),
            BootstrapVariant.Light     => (Color.FromArgb(248, 249, 250), Color.FromArgb(211, 212, 213)),
            BootstrapVariant.Dark      => (Color.FromArgb(33, 37, 41), Color.FromArgb(0, 0, 0)),
            _                          => (Color.FromArgb(13, 110, 253), Color.FromArgb(10, 88, 202))
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            var (normal, hover) = GetLinkColors();

            Color fg = !Enabled
                ? Color.FromArgb(173, 181, 189)
                : (_isHovered || _isPressed)
                    ? hover
                    : _visited
                        ? ControlPaint.Dark(normal, 0.1f)
                        : normal;

            bool drawUnderline = _underlineBehavior switch
            {
                BootstrapUnderlineBehavior.AlwaysUnderline => true,
                BootstrapUnderlineBehavior.NeverUnderline  => false,
                _                                          => _isHovered || _isPressed
            };

            Font drawFont = drawUnderline ? new Font(Font, Font.Style | FontStyle.Underline) : Font;
            try
            {
                TextRenderer.DrawText(
                    g,
                    Text,
                    drawFont,
                    ClientRectangle,
                    fg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }
            finally
            {
                if (drawUnderline) drawFont.Dispose();
            }

            if (Focused && Enabled)
            {
                using var focusPen = new Pen(Color.FromArgb(128, normal), 1f) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot };
                g.DrawRectangle(focusPen, 0, 0, Width - 1, Height - 1);
            }
        }
    }
}
