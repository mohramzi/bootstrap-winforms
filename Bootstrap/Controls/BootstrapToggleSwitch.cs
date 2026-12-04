using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    public class BootstrapToggleSwitch : Control
    {
        private bool _checked = false;
        private string _onText = "";
        private string _offText = "";
        private Color _activeColor = Color.FromArgb(13, 110, 253); // Bootstrap Primary #0d6efd
        private Color _inactiveColor = Color.FromArgb(255, 255, 255);
        private Color _borderColor = Color.FromArgb(173, 181, 189); // #adb5bd
        private Color _thumbInactiveColor = Color.FromArgb(173, 181, 189);
        private Color _thumbActiveColor = Color.White;
        private bool _showFocusRing = true;

        private float _thumbPosition = 0f;
        private System.Windows.Forms.Timer _animationTimer;
        private bool _isHovered = false;

        public event EventHandler CheckedChanged;

        public BootstrapToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.Selectable, true);

            Size = new Size(120, 26);
            Font = new Font("Segoe UI", 9.5f);
            ForeColor = Color.FromArgb(33, 37, 41);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;

            _animationTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animationTimer.Tick += AnimationTimer_Tick;
        }

        [Category("Bootstrap")]
        [Description("Menentukan apakah switch dalam keadaan aktif (Checked) atau tidak.")]
        [DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    if (!DesignMode)
                        _animationTimer.Start();
                    else
                        _thumbPosition = _checked ? 1f : 0f;

                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        [Category("Bootstrap")]
        [Description("Teks yang ditampilkan saat kondisi aktif (opsional, jika kosong akan menggunakan properti Text).")]
        [DefaultValue("")]
        public string OnText
        {
            get => _onText;
            set { _onText = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Teks yang ditampilkan saat kondisi tidak aktif (opsional, jika kosong akan menggunakan properti Text).")]
        [DefaultValue("")]
        public string OffText
        {
            get => _offText;
            set { _offText = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar belakang switch saat aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ActiveColor
        {
            get => _activeColor;
            set { _activeColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar belakang switch saat tidak aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color InactiveColor
        {
            get => _inactiveColor;
            set { _inactiveColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna garis tepi switch saat tidak aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Menampilkan efek focus ring khas Bootstrap saat kontrol memiliki fokus.")]
        [DefaultValue(true)]
        public bool ShowFocusRing
        {
            get => _showFocusRing;
            set { _showFocusRing = value; Invalidate(); }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            float target = _checked ? 1f : 0f;
            float speed = 0.2f;

            if (Math.Abs(_thumbPosition - target) <= speed)
            {
                _thumbPosition = target;
                _animationTimer.Stop();
            }
            else
            {
                _thumbPosition += (_checked ? speed : -speed);
            }
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Focus();
            Checked = !Checked;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                Checked = !Checked;
                e.Handled = true;
            }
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
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int trackWidth = 36;
            int trackHeight = 18;
            int paddingLeft = 4;
            int trackY = (Height - trackHeight) / 2;
            Rectangle trackRect = new Rectangle(paddingLeft, trackY, trackWidth, trackHeight);

            if (Focused && _showFocusRing && Enabled)
            {
                Rectangle focusRect = new Rectangle(trackRect.X - 3, trackRect.Y - 3, trackRect.Width + 6, trackRect.Height + 6);
                using (GraphicsPath focusPath = GetRoundedRectPath(focusRect, (trackHeight + 6) / 2f))
                using (Pen focusPen = new Pen(Color.FromArgb(65, _activeColor), 3f))
                {
                    g.DrawPath(focusPen, focusPath);
                }
            }

            Color currentTrackColor = InterpolateColor(_inactiveColor, _activeColor, _thumbPosition);
            if (!Enabled)
            {
                currentTrackColor = Color.FromArgb(233, 236, 239);
            }

            using (GraphicsPath trackPath = GetRoundedRectPath(trackRect, trackHeight / 2f))
            {
                using (SolidBrush trackBrush = new SolidBrush(currentTrackColor))
                {
                    g.FillPath(trackBrush, trackPath);
                }

                Color currentBorder = _checked ? _activeColor : (_isHovered && Enabled ? _activeColor : _borderColor);
                if (!Enabled) currentBorder = Color.FromArgb(206, 212, 218);

                using (Pen borderPen = new Pen(currentBorder, 1.2f))
                {
                    g.DrawPath(borderPen, trackPath);
                }
            }

            int thumbSize = trackHeight - 6;
            int minThumbX = trackRect.X + 3;
            int maxThumbX = trackRect.Right - thumbSize - 3;
            float currentThumbX = minThumbX + (maxThumbX - minThumbX) * _thumbPosition;
            RectangleF thumbRect = new RectangleF(currentThumbX, trackRect.Y + 3, thumbSize, thumbSize);

            Color currentThumbColor = InterpolateColor(_thumbInactiveColor, _thumbActiveColor, _thumbPosition);
            if (!Enabled) currentThumbColor = Color.FromArgb(173, 181, 189);

            using (SolidBrush thumbBrush = new SolidBrush(currentThumbColor))
            {
                g.FillEllipse(thumbBrush, thumbRect);
            }

            string displayText = Text;
            if (_checked && !string.IsNullOrEmpty(_onText)) displayText = _onText;
            else if (!_checked && !string.IsNullOrEmpty(_offText)) displayText = _offText;

            if (!string.IsNullOrEmpty(displayText))
            {
                Rectangle textRect = new Rectangle(trackRect.Right + 8, 0, Width - (trackRect.Right + 8), Height);
                Color textColor = Enabled ? ForeColor : Color.FromArgb(108, 117, 125);
                TextRenderer.DrawText(g, displayText, Font, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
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

        private Color InterpolateColor(Color c1, Color c2, float t)
        {
            int r = (int)(c1.R + (c2.R - c1.R) * t);
            int g = (int)(c1.G + (c2.G - c1.G) * t);
            int b = (int)(c1.B + (c2.B - c1.B) * t);
            return Color.FromArgb(r, g, b);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
