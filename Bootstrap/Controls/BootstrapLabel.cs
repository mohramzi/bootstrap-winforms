using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    public enum BootstrapLabelStyle
    {
        Body,
        H1,
        H2,
        H3,
        H4,
        H5,
        H6,
        Lead,
        Small,
        Muted
    }

    [ToolboxItem(true)]
    [DefaultProperty("Text")]
    public class BootstrapLabel : Control
    {
        private BootstrapLabelStyle _textStyle = BootstrapLabelStyle.Body;
        private BootstrapVariant? _colorVariant;
        private bool _showAccentBar;
        private ContentAlignment _textAlign = ContentAlignment.MiddleLeft;

        public BootstrapLabel()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            AutoSize = true;
            UpdateStyleFont();
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapLabelStyle.Body)]
        public BootstrapLabelStyle TextStyle
        {
            get => _textStyle;
            set { _textStyle = value; UpdateStyleFont(); UpdatePreferredSize(); Invalidate(); }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(null)]
        public BootstrapVariant? ColorVariant
        {
            get => _colorVariant;
            set { _colorVariant = value; Invalidate(); }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool ShowAccentBar
        {
            get => _showAccentBar;
            set { _showAccentBar = value; UpdatePreferredSize(); Invalidate(); }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(ContentAlignment.MiddleLeft)]
        public ContentAlignment TextAlign
        {
            get => _textAlign;
            set { _textAlign = value; Invalidate(); }
        }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public override bool AutoSize
        {
            get => base.AutoSize;
            set { base.AutoSize = value; UpdatePreferredSize(); }
        }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "Transparent")]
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

        private void UpdateStyleFont()
        {
            Font = _textStyle switch
            {
                BootstrapLabelStyle.H1    => new Font("Segoe UI Semibold", 22f, FontStyle.Bold),
                BootstrapLabelStyle.H2    => new Font("Segoe UI Semibold", 18f, FontStyle.Bold),
                BootstrapLabelStyle.H3    => new Font("Segoe UI Semibold", 15f, FontStyle.Bold),
                BootstrapLabelStyle.H4    => new Font("Segoe UI Semibold", 12.5f, FontStyle.Bold),
                BootstrapLabelStyle.H5    => new Font("Segoe UI Semibold", 11f, FontStyle.Bold),
                BootstrapLabelStyle.H6    => new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold),
                BootstrapLabelStyle.Lead  => new Font("Segoe UI", 11.5f, FontStyle.Regular),
                BootstrapLabelStyle.Small => new Font("Segoe UI", 8.5f, FontStyle.Regular),
                BootstrapLabelStyle.Muted => new Font("Segoe UI", 9.25f, FontStyle.Regular),
                _                         => new Font("Segoe UI", 9.75f, FontStyle.Regular)
            };
        }

        private void UpdatePreferredSize()
        {
            if (!AutoSize) return;
            int barOffset = _showAccentBar ? 10 : 0;
            Size ts = string.IsNullOrEmpty(Text)
                ? new Size(20, Font.Height + 4)
                : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            Size = new Size(ts.Width + barOffset + 4, ts.Height + 4);
        }

        private Color ResolveTextColor()
        {
            if (_colorVariant.HasValue)
            {
                return _colorVariant.Value switch
                {
                    BootstrapVariant.Primary   => Color.FromArgb(13, 110, 253),
                    BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
                    BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
                    BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
                    BootstrapVariant.Warning   => Color.FromArgb(180, 130, 0),
                    BootstrapVariant.Info      => Color.FromArgb(11, 155, 185),
                    BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
                    _                        => ForeColor
                };
            }
            return _textStyle == BootstrapLabelStyle.Muted ? Color.FromArgb(108, 117, 125) : ForeColor;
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
            return Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color fg = Enabled ? ResolveTextColor() : Color.FromArgb(173, 181, 189);
            int leftOffset = 0;

            if (_showAccentBar)
            {
                using var barBrush = new SolidBrush(fg);
                g.FillRectangle(barBrush, 0, 3, 3, Math.Max(8, Height - 6));
                leftOffset = 10;
            }

            Rectangle textRect = new Rectangle(leftOffset, 0, Math.Max(10, Width - leftOffset), Height);
            TextFormatFlags flags = TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak;

            flags |= _textAlign switch
            {
                ContentAlignment.TopLeft or ContentAlignment.MiddleLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
                ContentAlignment.TopCenter or ContentAlignment.MiddleCenter or ContentAlignment.BottomCenter => TextFormatFlags.HorizontalCenter,
                _ => TextFormatFlags.Right
            };

            flags |= _textAlign switch
            {
                ContentAlignment.TopLeft or ContentAlignment.TopCenter or ContentAlignment.TopRight => TextFormatFlags.Top,
                ContentAlignment.MiddleLeft or ContentAlignment.MiddleCenter or ContentAlignment.MiddleRight => TextFormatFlags.VerticalCenter,
                _ => TextFormatFlags.Bottom
            };

            TextRenderer.DrawText(g, Text, Font, textRect, fg, flags);
        }
    }
}
