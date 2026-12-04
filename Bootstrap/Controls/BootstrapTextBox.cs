using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap
{
    [ToolboxItem(true)]
    [DefaultEvent("TextChanged")]
    [DefaultProperty("Text")]
    public class BootstrapTextBox : Control
    {
        private readonly TextBox _textBox;
        private readonly System.Windows.Forms.Timer _animTimer;

        private int _borderRadius = 6;
        private int _borderSize = 1;
        private bool _showFocusRing = true;
        private int _focusRingSize = 3;
        private BootstrapValidationState _validationState = BootstrapValidationState.None;

        private Image? _iconImage;
        private int _iconSize = 16;
        private int _iconPadding = 8;
        private bool _iconVisible = true;
        private BootstrapIconPosition _iconPosition = BootstrapIconPosition.Right;
        private Cursor _iconCursor = Cursors.Hand;

        private Color _fillColor = Color.White;
        private Color _disabledFillColor = Color.FromArgb(233, 236, 239);
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Color _focusBorderColor = Color.FromArgb(134, 183, 254);
        private Color _focusRingColor = Color.FromArgb(64, 13, 110, 253);

        private bool _isFocused;
        private float _focusProgress;
        private Rectangle _iconRect = Rectangle.Empty;

        public BootstrapTextBox()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = _fillColor,
                ForeColor = Color.FromArgb(33, 37, 41),
                Font = new Font("Segoe UI", 10f, FontStyle.Regular)
            };

            _textBox.TextChanged += (s, e) => OnTextChanged(e);
            _textBox.KeyDown += (s, e) => OnKeyDown(e);
            _textBox.KeyPress += (s, e) => OnKeyPress(e);
            _textBox.KeyUp += (s, e) => OnKeyUp(e);
            _textBox.GotFocus += (s, e) =>
            {
                _isFocused = true;
                StartAnimation();
                OnGotFocus(e);
            };
            _textBox.LostFocus += (s, e) =>
            {
                _isFocused = false;
                StartAnimation();
                OnLostFocus(e);
            };

            Controls.Add(_textBox);

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += AnimTimer_Tick;

            base.BackColor = Color.Transparent;
            base.ForeColor = Color.FromArgb(33, 37, 41);
            base.Font = _textBox.Font;
            base.Padding = new Padding(10, 6, 10, 6);
            Size = new Size(240, 42);

            UpdateInnerLayout();
        }

        public event EventHandler? IconClick;

        #region Properties - Bootstrap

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
        [DefaultValue(1)]
        public int BorderSize
        {
            get => _borderSize;
            set { _borderSize = Math.Clamp(value, 0, 5); UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowFocusRing
        {
            get => _showFocusRing;
            set { _showFocusRing = value; UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(3)]
        public int FocusRingSize
        {
            get => _focusRingSize;
            set { _focusRingSize = Math.Clamp(value, 1, 6); UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapValidationState.None)]
        public BootstrapValidationState ValidationState
        {
            get => _validationState;
            set { _validationState = value; Invalidate(); }
        }

        [Category("Bootstrap Colors")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "White")]
        public Color FillColor
        {
            get => _fillColor;
            set
            {
                _fillColor = value;
                if (_textBox != null && Enabled) _textBox.BackColor = value;
                Invalidate();
            }
        }

        [Category("Bootstrap Colors")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Bootstrap Colors")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "134, 183, 254")]
        public Color FocusBorderColor
        {
            get => _focusBorderColor;
            set { _focusBorderColor = value; Invalidate(); }
        }

        [Category("Bootstrap Colors")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "64, 13, 110, 253")]
        public Color FocusRingColor
        {
            get => _focusRingColor;
            set { _focusRingColor = value; Invalidate(); }
        }

        #endregion

        #region Properties - Icon

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(null)]
        public Image? IconImage
        {
            get => _iconImage;
            set { _iconImage = value; UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(16)]
        public int IconSize
        {
            get => _iconSize;
            set { _iconSize = Math.Max(8, value); UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(8)]
        public int IconPadding
        {
            get => _iconPadding;
            set { _iconPadding = Math.Max(0, value); UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool IconVisible
        {
            get => _iconVisible;
            set { _iconVisible = value; UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapIconPosition.Right)]
        public BootstrapIconPosition IconPosition
        {
            get => _iconPosition;
            set { _iconPosition = value; UpdateInnerLayout(); Invalidate(); }
        }

        [Category("Bootstrap Icon")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Cursor IconCursor
        {
            get => _iconCursor;
            set => _iconCursor = value ?? Cursors.Default;
        }

        public bool ShouldSerializeIconCursor() => _iconCursor != Cursors.Hand;
        public void ResetIconCursor() => _iconCursor = Cursors.Hand;

        #endregion

        #region Properties - TextBox Forwarding

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public override string Text
        {
            get => _textBox?.Text ?? string.Empty;
            set { if (_textBox != null) _textBox.Text = value; }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue("")]
        public string PlaceholderText
        {
            get => _textBox?.PlaceholderText ?? string.Empty;
            set { if (_textBox != null) _textBox.PlaceholderText = value ?? string.Empty; }
        }

        [Category("Appearance")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(HorizontalAlignment.Left)]
        public HorizontalAlignment TextAlign
        {
            get => _textBox?.TextAlign ?? HorizontalAlignment.Left;
            set { if (_textBox != null) _textBox.TextAlign = value; }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool UseSystemPasswordChar
        {
            get => _textBox?.UseSystemPasswordChar ?? false;
            set { if (_textBox != null) _textBox.UseSystemPasswordChar = value; }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue('\0')]
        public char PasswordChar
        {
            get => _textBox?.PasswordChar ?? '\0';
            set { if (_textBox != null) _textBox.PasswordChar = value; }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => _textBox?.ReadOnly ?? false;
            set
            {
                if (_textBox == null) return;
                _textBox.ReadOnly = value;
                _textBox.BackColor = Enabled && !value ? _fillColor : _disabledFillColor;
                Invalidate();
            }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(32767)]
        public int MaxLength
        {
            get => _textBox?.MaxLength ?? 32767;
            set { if (_textBox != null) _textBox.MaxLength = value; }
        }

        [Category("Behavior")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool Multiline
        {
            get => _textBox?.Multiline ?? false;
            set
            {
                if (_textBox == null) return;
                _textBox.Multiline = value;
                UpdateInnerLayout();
                Invalidate();
            }
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor
        {
            get => base.BackColor;
            set => base.BackColor = value;
        }

        public override Color ForeColor
        {
            get => base.ForeColor;
            set
            {
                base.ForeColor = value;
                if (_textBox != null) _textBox.ForeColor = value;
                Invalidate();
            }
        }

        public override Font Font
        {
            get => base.Font;
            set
            {
                base.Font = value;
                if (_textBox != null) _textBox.Font = value;
                UpdateInnerLayout();
                Invalidate();
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextBox InnerTextBox => _textBox;

        public void SelectAll() => _textBox?.SelectAll();
        public void Clear() => _textBox?.Clear();

        #endregion

        #region Layout & Animation

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float target = _isFocused && Enabled ? 1f : 0f;
            _focusProgress += (target - _focusProgress) * 0.35f;

            if (Math.Abs(target - _focusProgress) < 0.02f)
            {
                _focusProgress = target;
                _animTimer.Stop();
            }

            Invalidate();
        }

        private void StartAnimation()
        {
            if (DesignMode)
            {
                _focusProgress = _isFocused && Enabled ? 1f : 0f;
                Invalidate();
                return;
            }

            if (!_animTimer.Enabled)
                _animTimer.Start();
        }

        private void UpdateInnerLayout()
        {
            if (_textBox == null) return;

            int inset = _showFocusRing ? _focusRingSize : 1;
            int bodyLeft = inset + _borderSize;
            int bodyTop = inset + _borderSize;
            int bodyWidth = Math.Max(10, Width - (inset + _borderSize) * 2);
            int bodyHeight = Math.Max(10, Height - (inset + _borderSize) * 2);

            bool hasIcon = _iconVisible && _iconImage != null;

            int textLeft = bodyLeft + Padding.Left;
            int textRight = bodyLeft + bodyWidth - Padding.Right;

            if (hasIcon)
            {
                int iconY = bodyTop + (bodyHeight - _iconSize) / 2;
                if (_iconPosition == BootstrapIconPosition.Right)
                {
                    int iconX = bodyLeft + bodyWidth - _iconPadding - _iconSize;
                    _iconRect = new Rectangle(iconX, iconY, _iconSize, _iconSize);
                    textRight = iconX - _iconPadding;
                }
                else
                {
                    int iconX = bodyLeft + _iconPadding;
                    _iconRect = new Rectangle(iconX, iconY, _iconSize, _iconSize);
                    textLeft = iconX + _iconSize + _iconPadding;
                }
            }
            else
            {
                _iconRect = Rectangle.Empty;
            }

            int textWidth = Math.Max(10, textRight - textLeft);

            if (_textBox.Multiline)
            {
                int textHeight = Math.Max(10, bodyHeight - Padding.Vertical);
                _textBox.Location = new Point(textLeft, bodyTop + Padding.Top);
                _textBox.Size = new Size(textWidth, textHeight);
            }
            else
            {
                int textHeight = _textBox.PreferredHeight;
                int textY = bodyTop + (bodyHeight - textHeight) / 2;
                _textBox.Location = new Point(textLeft, textY);
                _textBox.Size = new Size(textWidth, textHeight);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateInnerLayout();
        }

        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);
            UpdateInnerLayout();
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (_textBox != null)
            {
                _textBox.Enabled = Enabled;
                _textBox.BackColor = Enabled && !ReadOnly ? _fillColor : _disabledFillColor;
            }
            if (!Enabled)
            {
                _isFocused = false;
                StartAnimation();
            }
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_iconVisible && _iconImage != null && _iconRect.Contains(e.Location))
            {
                Cursor = _iconCursor;
            }
            else
            {
                Cursor = Cursors.IBeam;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                if (_iconVisible && _iconImage != null && _iconRect.Contains(e.Location))
                {
                    IconClick?.Invoke(this, EventArgs.Empty);
                    return;
                }
                _textBox?.Focus();
            }
        }

        #endregion

        #region Painting

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            if (Parent == null && BackColor == Color.Transparent)
            {
                pevent.Graphics.Clear(SystemColors.Control);
                return;
            }
            base.OnPaintBackground(pevent);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float inset = _showFocusRing ? _focusRingSize : 0.5f;
            RectangleF bodyRect = new RectangleF(
                inset,
                inset,
                Math.Max(1f, Width - (inset * 2f)),
                Math.Max(1f, Height - (inset * 2f)));

            float radius = Math.Min(_borderRadius, Math.Min(bodyRect.Width, bodyRect.Height) / 2f);

            (Color targetBorder, Color targetRing) = GetStateColors();

            Color currentFill = Enabled && !ReadOnly ? _fillColor : _disabledFillColor;
            Color currentBorder = LerpColor(_borderColor, targetBorder, _focusProgress);

            if (_validationState != BootstrapValidationState.None && Enabled)
            {
                currentBorder = targetBorder;
            }

            if (_showFocusRing && _focusProgress > 0.01f && Enabled)
            {
                RectangleF ringRect = new RectangleF(0.5f, 0.5f, Math.Max(1f, Width - 1f), Math.Max(1f, Height - 1f));
                float ringRadius = Math.Min(radius + _focusRingSize, Math.Min(ringRect.Width, ringRect.Height) / 2f);

                Color animatedRingColor = Color.FromArgb((int)(targetRing.A * _focusProgress), targetRing);
                using GraphicsPath ringPath = CreateRoundedRectPath(ringRect, ringRadius);
                using var ringBrush = new SolidBrush(animatedRingColor);
                g.FillPath(ringBrush, ringPath);
            }

            using GraphicsPath bodyPath = CreateRoundedRectPath(bodyRect, radius);
            using (var fillBrush = new SolidBrush(currentFill))
            {
                g.FillPath(fillBrush, bodyPath);
            }

            if (_borderSize > 0)
            {
                using var borderPen = new Pen(currentBorder, _borderSize) { Alignment = PenAlignment.Inset };
                g.DrawPath(borderPen, bodyPath);
            }

            if (_iconVisible && _iconImage != null && !_iconRect.IsEmpty)
            {
                g.DrawImage(_iconImage, _iconRect);
            }
        }

        private (Color Border, Color Ring) GetStateColors()
        {
            return _validationState switch
            {
                BootstrapValidationState.Valid => (
                    Color.FromArgb(25, 135, 84),
                    Color.FromArgb(64, 25, 135, 84)),

                BootstrapValidationState.Invalid => (
                    Color.FromArgb(220, 53, 69),
                    Color.FromArgb(64, 220, 53, 69)),

                _ => (_focusBorderColor, _focusRingColor)
            };
        }

        private static Color LerpColor(Color from, Color to, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            int a = (int)Math.Round(from.A + (to.A - from.A) * t);
            int r = (int)Math.Round(from.R + (to.R - from.R) * t);
            int g = (int)Math.Round(from.G + (to.G - from.G) * t);
            int b = (int)Math.Round(from.B + (to.B - from.B) * t);
            return Color.FromArgb(a, r, g, b);
        }

        private static GraphicsPath CreateRoundedRectPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            if (r <= 0f)
            {
                path.AddRectangle(rect);
                return path;
            }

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
            if (disposing)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _textBox?.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion
    }
}
