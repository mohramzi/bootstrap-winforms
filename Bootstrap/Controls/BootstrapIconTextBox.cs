using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapIconTextBox : Control
    {
        private readonly TextBox _textBox;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private BootstrapValidationState _validationState = BootstrapValidationState.None;
        private BootstrapInputIconType _iconType = BootstrapInputIconType.Search;
        private bool _iconOnRight = true;
        private bool _isPassword;
        private bool _passwordVisible;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Color _fillColor = Color.White;
        private Color _iconColor = Color.FromArgb(108, 117, 125);
        private string _placeholderText = string.Empty;
        private bool _isFocused;
        private bool _isHovered;
        private Rectangle _iconRect;

        public BootstrapIconTextBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Size = new Size(240, 38);

            _textBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = _fillColor,
                ForeColor = ForeColor,
                Font = Font
            };
            _textBox.GotFocus += (s, e) => { _isFocused = true; Invalidate(); };
            _textBox.LostFocus += (s, e) => { _isFocused = false; Invalidate(); };
            _textBox.TextChanged += (s, e) => OnTextChanged(e);
            Controls.Add(_textBox);
            UpdateLayout();
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapValidationState.None)]
        public BootstrapValidationState ValidationState { get => _validationState; set { _validationState = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapInputIconType.Search)]
        public BootstrapInputIconType IconType { get => _iconType; set { _iconType = value; UpdateLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool IconOnRight { get => _iconOnRight; set { _iconOnRight = value; UpdateLayout(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                if (_isPassword && _iconType == BootstrapInputIconType.Search)
                    _iconType = BootstrapInputIconType.PasswordEye;
                UpdatePasswordChar();
                UpdateLayout();
                Invalidate();
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string PlaceholderText
        {
            get => _placeholderText;
            set { _placeholderText = value ?? string.Empty; _textBox.PlaceholderText = _placeholderText; }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 1, 3); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text { get => _textBox.Text; set => _textBox.Text = value; }

        private void UpdatePasswordChar()
        {
            _textBox.UseSystemPasswordChar = _isPassword && !_passwordVisible;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateLayout();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (_textBox != null) _textBox.Font = Font;
            UpdateLayout();
        }

        private void UpdateLayout()
        {
            if (_textBox == null) return;
            int padX = 12;
            int iconSpace = _iconType == BootstrapInputIconType.None ? 0 : 28;
            int left = padX + (!_iconOnRight ? iconSpace : 0);
            int right = Width - padX - (_iconOnRight ? iconSpace : 0);
            int tbH = _textBox.PreferredHeight;
            _textBox.Location = new Point(left, Math.Max(4, (Height - tbH) / 2));
            _textBox.Width = Math.Max(20, right - left);

            int iconSize = 16;
            int iconX = _iconOnRight ? Width - padX - iconSize : padX;
            _iconRect = new Rectangle(iconX, (Height - iconSize) / 2, iconSize, iconSize);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hov = _iconType != BootstrapInputIconType.None && _iconRect.Contains(e.Location);
            if (hov != _isHovered)
            {
                _isHovered = hov;
                Cursor = (_isPassword || _iconType == BootstrapInputIconType.PasswordEye) && hov ? Cursors.Hand : Cursors.IBeam;
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && _iconRect.Contains(e.Location) && (_isPassword || _iconType == BootstrapInputIconType.PasswordEye))
            {
                _passwordVisible = !_passwordVisible;
                UpdatePasswordChar();
                Invalidate(_iconRect);
            }
            else
            {
                _textBox.Focus();
            }
        }

        private Color ResolveParentBackColor()
        {
            Control? p = Parent;
            while (p != null)
            {
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255) return p.BackColor;
                p = p.Parent;
            }
            return Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color border = _borderColor;
            Color ring = Color.Transparent;

            if (_validationState == BootstrapValidationState.Valid)
            {
                border = Color.FromArgb(25, 135, 84);
                ring = Color.FromArgb(45, 25, 135, 84);
            }
            else if (_validationState == BootstrapValidationState.Invalid)
            {
                border = Color.FromArgb(220, 53, 69);
                ring = Color.FromArgb(45, 220, 53, 69);
            }
            else if (_isFocused)
            {
                border = Color.FromArgb(134, 183, 254);
                ring = Color.FromArgb(55, 13, 110, 253);
            }

            RectangleF rect = new RectangleF(2.5f, 2.5f, Width - 5f, Height - 5f);
            if (_isFocused && ring != Color.Transparent)
            {
                RectangleF ringRect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                using GraphicsPath rp = CreatePath(ringRect, _borderRadius + 2);
                using var rb = new SolidBrush(ring);
                g.FillPath(rb, rp);
            }

            using GraphicsPath path = CreatePath(rect, _borderRadius);
            using (var fb = new SolidBrush(Enabled ? _fillColor : Color.FromArgb(233, 236, 239)))
                g.FillPath(fb, path);
            using (var bp = new Pen(border, _borderSize))
                g.DrawPath(bp, path);

            DrawIcon(g);
        }

        private void DrawIcon(Graphics g)
        {
            if (_iconType == BootstrapInputIconType.None) return;
            using var pen = new Pen(_iconColor, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            int x = _iconRect.X, y = _iconRect.Y, w = _iconRect.Width, h = _iconRect.Height;

            if (_iconType == BootstrapInputIconType.Search)
            {
                g.DrawEllipse(pen, x + 1, y + 1, 10, 10);
                g.DrawLine(pen, x + 10, y + 10, x + 14, y + 14);
            }
            else if (_iconType == BootstrapInputIconType.PasswordEye || _isPassword)
            {
                g.DrawArc(pen, x + 1, y + 3, w - 2, h - 6, 0, 360);
                g.DrawEllipse(pen, x + 6, y + 6, 4, 4);
                if (_passwordVisible)
                    g.DrawLine(pen, x + 2, y + h - 2, x + w - 2, y + 2);
            }
            else
            {
                g.DrawEllipse(pen, x + 4, y + 2, 8, 8);
                g.DrawArc(pen, x + 2, y + 10, 12, 8, 180, 180);
            }
        }

        private static GraphicsPath CreatePath(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            if (rad <= 0) { p.AddRectangle(r); return p; }
            float d = rad * 2f;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }
}
