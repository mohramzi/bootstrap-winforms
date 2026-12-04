using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultProperty("Value")]
    public class BootstrapProgressBar : Control
    {
        private readonly System.Windows.Forms.Timer _stripeTimer;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _minimum;
        private int _maximum = 100;
        private int _value = 50;
        private int _borderRadius = 6;
        private bool _isStriped;
        private bool _isAnimated;
        private bool _showLabel = true;
        private string _customLabel = string.Empty;
        private Color _trackColor = Color.FromArgb(233, 236, 239);
        private float _stripeOffset;

        public BootstrapProgressBar()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 8.5f, FontStyle.Bold);
            Size = new Size(260, 22);

            _stripeTimer = new System.Windows.Forms.Timer { Interval = 30 };
            _stripeTimer.Tick += (s, e) =>
            {
                _stripeOffset = (_stripeOffset + 1.5f) % 24f;
                Invalidate();
            };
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
        [DefaultValue(0)]
        public int Minimum
        {
            get => _minimum;
            set
            {
                _minimum = value;
                if (_maximum < _minimum) _maximum = _minimum;
                if (_value < _minimum) _value = _minimum;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(100)]
        public int Maximum
        {
            get => _maximum;
            set
            {
                _maximum = Math.Max(_minimum + 1, value);
                if (_value > _maximum) _value = _maximum;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(50)]
        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Clamp(value, _minimum, _maximum);
                if (_value == clamped) return;
                _value = clamped;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsStriped
        {
            get => _isStriped;
            set { _isStriped = value; UpdateAnimationState(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool IsAnimated
        {
            get => _isAnimated;
            set { _isAnimated = value; UpdateAnimationState(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowLabel
        {
            get => _showLabel;
            set { _showLabel = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string CustomLabel
        {
            get => _customLabel;
            set { _customLabel = value ?? string.Empty; Invalidate(); }
        }

        [Category("Bootstrap Colors")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "233, 236, 239")]
        public Color TrackColor
        {
            get => _trackColor;
            set { _trackColor = value; Invalidate(); }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set { base.BackColor = value; Invalidate(); }
        }

        private void UpdateAnimationState()
        {
            if (DesignMode)
            {
                _stripeTimer.Stop();
                return;
            }
            if (_isStriped && _isAnimated) _stripeTimer.Start();
            else _stripeTimer.Stop();
        }

        private (Color BarBg, Color LabelFg) GetColors() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(108, 117, 125), Color.White),
            BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.White),
            BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.White),
            BootstrapVariant.Warning   => (Color.FromArgb(255, 193, 7), Color.FromArgb(33, 37, 41)),
            BootstrapVariant.Info      => (Color.FromArgb(13, 202, 240), Color.FromArgb(33, 37, 41)),
            BootstrapVariant.Dark      => (Color.FromArgb(33, 37, 41), Color.White),
            _                        => (Color.FromArgb(13, 110, 253), Color.White)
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

            RectangleF trackRect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            float radius = Math.Min(_borderRadius, trackRect.Height / 2f);

            using GraphicsPath trackPath = CreateRoundedPath(trackRect, radius);
            using (var trackBrush = new SolidBrush(_trackColor))
            {
                g.FillPath(trackBrush, trackPath);
            }

            float ratio = (_maximum > _minimum) ? (float)(_value - _minimum) / (_maximum - _minimum) : 0f;
            float fillWidth = trackRect.Width * ratio;

            var (barBg, labelFg) = GetColors();

            if (fillWidth > 0.5f)
            {
                GraphicsState state = g.Save();
                g.SetClip(trackPath);

                RectangleF fillRect = new RectangleF(trackRect.X, trackRect.Y, fillWidth, trackRect.Height);
                using (var barBrush = new SolidBrush(barBg))
                {
                    g.FillRectangle(barBrush, fillRect);
                }

                if (_isStriped)
                {
                    using var stripeBrush = new SolidBrush(Color.FromArgb(45, Color.White));
                    float stripeW = 12f;
                    for (float x = -24f + _stripeOffset; x < fillWidth + 24f; x += 24f)
                    {
                        PointF[] poly =
                        {
                            new PointF(trackRect.X + x, trackRect.Bottom),
                            new PointF(trackRect.X + x + stripeW, trackRect.Bottom),
                            new PointF(trackRect.X + x + stripeW + trackRect.Height, trackRect.Top),
                            new PointF(trackRect.X + x + trackRect.Height, trackRect.Top)
                        };
                        g.FillPolygon(stripeBrush, poly);
                    }
                }

                g.Restore(state);
            }

            using (var borderPen = new Pen(Color.FromArgb(222, 226, 230), 1f))
            {
                g.DrawPath(borderPen, trackPath);
            }

            if (_showLabel)
            {
                int percent = (int)Math.Round(ratio * 100f);
                string text = string.IsNullOrEmpty(_customLabel) ? $"{percent}%" : _customLabel;
                Color textFg = ratio >= 0.45f ? labelFg : Color.FromArgb(33, 37, 41);

                TextRenderer.DrawText(
                    g,
                    text,
                    Font,
                    Rectangle.Round(trackRect),
                    textFg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _stripeTimer.Stop();
                _stripeTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
