using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Bootstrap
{
    public enum BootstrapFormHeaderVariant
    {
        White,
        Light,
        Primary,
        Dark,
        Success,
        Danger,
        Warning,
        Info
    }

    public enum BootstrapTitleAlignment
    {
        Left,
        Center
    }

    public class BootstrapForm : Form
    {
        private const int WM_NCHITTEST = 0x0084;
        private const int WM_NCLBUTTONDBLCLK = 0x00A3;
        private const int HTCLIENT = 1;
        private const int HTCAPTION = 2;
        private const int HTLEFT = 10;
        private const int HTRIGHT = 11;
        private const int HTTOP = 12;
        private const int HTTOPLEFT = 13;
        private const int HTTOPRIGHT = 14;
        private const int HTBOTTOM = 15;
        private const int HTBOTTOMLEFT = 16;
        private const int HTBOTTOMRIGHT = 17;

        private const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        private const int DWMWCP_ROUND = 2;
        private const int DWMWCP_DONOTROUND = 1;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private BootstrapFormHeaderVariant _headerVariant = BootstrapFormHeaderVariant.White;
        private BootstrapTitleAlignment _titleAlignment = BootstrapTitleAlignment.Left;
        private int _headerHeight = 44;
        private int _borderRadius = 8;
        private bool _showHeaderBorder = true;
        private bool _showWindowBorder = true;
        private bool _showIcon = true;
        private bool _allowResize = true;
        private Color _windowBorderColor = Color.FromArgb(206, 212, 218);

        private Rectangle _closeRect = Rectangle.Empty;
        private Rectangle _maxRect = Rectangle.Empty;
        private Rectangle _minRect = Rectangle.Empty;

        private int _hoveredButton;
        private int _pressedButton;

        public BootstrapForm()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(248, 249, 250);
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            MinimumSize = new Size(320, 200);

            UpdateContentPadding();
            UpdateButtonRects();
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapFormHeaderVariant.White)]
        public BootstrapFormHeaderVariant HeaderVariant
        {
            get => _headerVariant;
            set { _headerVariant = value; Invalidate(); }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapTitleAlignment.Left)]
        public BootstrapTitleAlignment TitleAlignment
        {
            get => _titleAlignment;
            set { _titleAlignment = value; Invalidate(); }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(44)]
        public int HeaderHeight
        {
            get => _headerHeight;
            set
            {
                _headerHeight = Math.Clamp(value, 32, 72);
                UpdateContentPadding();
                UpdateButtonRects();
                Invalidate();
            }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(8)]
        public int BorderRadius
        {
            get => _borderRadius;
            set
            {
                _borderRadius = Math.Clamp(value, 0, 20);
                ApplyWindowCornerPreference();
                Invalidate();
            }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowHeaderBorder
        {
            get => _showHeaderBorder;
            set { _showHeaderBorder = value; Invalidate(); }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowWindowBorder
        {
            get => _showWindowBorder;
            set { _showWindowBorder = value; UpdateContentPadding(); Invalidate(); }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowWindowIcon
        {
            get => _showIcon;
            set { _showIcon = value; Invalidate(); }
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool AllowResize
        {
            get => _allowResize;
            set => _allowResize = value;
        }

        [Category("Bootstrap Form")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "206, 212, 218")]
        public Color WindowBorderColor
        {
            get => _windowBorderColor;
            set { _windowBorderColor = value; Invalidate(); }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FormBorderStyle FormBorderStyle
        {
            get => base.FormBorderStyle;
            set => base.FormBorderStyle = FormBorderStyle.None;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyWindowCornerPreference();
            MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
        }

        private void ApplyWindowCornerPreference()
        {
            if (!IsHandleCreated || DesignMode) return;
            try
            {
                int preference = (_borderRadius > 0 && WindowState != FormWindowState.Maximized)
                    ? DWMWCP_ROUND
                    : DWMWCP_DONOTROUND;
                DwmSetWindowAttribute(Handle, DWMWA_WINDOW_CORNER_PREFERENCE, ref preference, sizeof(int));
            }
            catch
            {
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (IsHandleCreated)
            {
                MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
                ApplyWindowCornerPreference();
            }
            UpdateButtonRects();
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate(new Rectangle(0, 0, Width, _headerHeight));
        }

        private void UpdateContentPadding()
        {
            int side = _showWindowBorder ? 1 : 0;
            Padding = new Padding(side, _headerHeight, side, side);
        }

        private void UpdateButtonRects()
        {
            int btnWidth = 46;
            int btnHeight = _headerHeight - 1;
            int rightX = Width - (_showWindowBorder ? 1 : 0);

            if (ControlBox)
            {
                rightX -= btnWidth;
                _closeRect = new Rectangle(rightX, 1, btnWidth, btnHeight);
            }
            else
            {
                _closeRect = Rectangle.Empty;
            }

            if (ControlBox && MaximizeBox)
            {
                rightX -= btnWidth;
                _maxRect = new Rectangle(rightX, 1, btnWidth, btnHeight);
            }
            else
            {
                _maxRect = Rectangle.Empty;
            }

            if (ControlBox && MinimizeBox)
            {
                rightX -= btnWidth;
                _minRect = new Rectangle(rightX, 1, btnWidth, btnHeight);
            }
            else
            {
                _minRect = Rectangle.Empty;
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_NCHITTEST && !DesignMode)
            {
                base.WndProc(ref m);
                if ((int)m.Result == HTCLIENT)
                {
                    Point screenPt = new Point((int)(m.LParam.ToInt64() & 0xFFFF), (int)((m.LParam.ToInt64() >> 16) & 0xFFFF));
                    Point clientPt = PointToClient(screenPt);

                    if (_allowResize && WindowState == FormWindowState.Normal)
                    {
                        const int grip = 6;
                        bool left = clientPt.X <= grip;
                        bool right = clientPt.X >= Width - grip;
                        bool top = clientPt.Y <= grip;
                        bool bottom = clientPt.Y >= Height - grip;

                        if (top && left) { m.Result = (IntPtr)HTTOPLEFT; return; }
                        if (top && right) { m.Result = (IntPtr)HTTOPRIGHT; return; }
                        if (bottom && left) { m.Result = (IntPtr)HTBOTTOMLEFT; return; }
                        if (bottom && right) { m.Result = (IntPtr)HTBOTTOMRIGHT; return; }
                        if (left) { m.Result = (IntPtr)HTLEFT; return; }
                        if (right) { m.Result = (IntPtr)HTRIGHT; return; }
                        if (top) { m.Result = (IntPtr)HTTOP; return; }
                        if (bottom) { m.Result = (IntPtr)HTBOTTOM; return; }
                    }

                    if (clientPt.Y < _headerHeight &&
                        !_closeRect.Contains(clientPt) &&
                        !_maxRect.Contains(clientPt) &&
                        !_minRect.Contains(clientPt))
                    {
                        m.Result = (IntPtr)HTCAPTION;
                        return;
                    }
                }
                return;
            }

            if (m.Msg == WM_NCLBUTTONDBLCLK && !MaximizeBox)
            {
                return;
            }

            base.WndProc(ref m);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int prev = _hoveredButton;

            if (_closeRect.Contains(e.Location)) _hoveredButton = 3;
            else if (_maxRect.Contains(e.Location)) _hoveredButton = 2;
            else if (_minRect.Contains(e.Location)) _hoveredButton = 1;
            else _hoveredButton = 0;

            if (prev != _hoveredButton)
            {
                Invalidate(new Rectangle(0, 0, Width, _headerHeight));
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredButton != 0 || _pressedButton != 0)
            {
                _hoveredButton = 0;
                _pressedButton = 0;
                Invalidate(new Rectangle(0, 0, Width, _headerHeight));
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                if (_closeRect.Contains(e.Location)) _pressedButton = 3;
                else if (_maxRect.Contains(e.Location)) _pressedButton = 2;
                else if (_minRect.Contains(e.Location)) _pressedButton = 1;
                else _pressedButton = 0;

                if (_pressedButton != 0)
                {
                    Invalidate(new Rectangle(0, 0, Width, _headerHeight));
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left && _pressedButton != 0)
            {
                int clicked = _pressedButton;
                _pressedButton = 0;
                Invalidate(new Rectangle(0, 0, Width, _headerHeight));

                if (clicked == 3 && _closeRect.Contains(e.Location))
                {
                    Close();
                }
                else if (clicked == 2 && _maxRect.Contains(e.Location))
                {
                    WindowState = WindowState == FormWindowState.Maximized
                        ? FormWindowState.Normal
                        : FormWindowState.Maximized;
                }
                else if (clicked == 1 && _minRect.Contains(e.Location))
                {
                    WindowState = FormWindowState.Minimized;
                }
            }
        }

        private (Color HeaderBg, Color HeaderFg, Color Divider, Color HoverBg) GetHeaderColors()
        {
            return _headerVariant switch
            {
                BootstrapFormHeaderVariant.Light => (
                    Color.FromArgb(248, 249, 250),
                    Color.FromArgb(33, 37, 41),
                    Color.FromArgb(222, 226, 230),
                    Color.FromArgb(233, 236, 239)),

                BootstrapFormHeaderVariant.Primary => (
                    Color.FromArgb(13, 110, 253),
                    Color.White,
                    Color.FromArgb(11, 94, 215),
                    Color.FromArgb(49, 132, 253)),

                BootstrapFormHeaderVariant.Dark => (
                    Color.FromArgb(33, 37, 41),
                    Color.White,
                    Color.FromArgb(52, 58, 64),
                    Color.FromArgb(66, 70, 73)),

                BootstrapFormHeaderVariant.Success => (
                    Color.FromArgb(25, 135, 84),
                    Color.White,
                    Color.FromArgb(21, 115, 71),
                    Color.FromArgb(60, 153, 110)),

                BootstrapFormHeaderVariant.Danger => (
                    Color.FromArgb(220, 53, 69),
                    Color.White,
                    Color.FromArgb(187, 45, 59),
                    Color.FromArgb(225, 83, 97)),

                BootstrapFormHeaderVariant.Warning => (
                    Color.FromArgb(255, 193, 7),
                    Color.FromArgb(33, 37, 41),
                    Color.FromArgb(230, 173, 6),
                    Color.FromArgb(255, 205, 57)),

                BootstrapFormHeaderVariant.Info => (
                    Color.FromArgb(13, 202, 240),
                    Color.FromArgb(33, 37, 41),
                    Color.FromArgb(11, 172, 204),
                    Color.FromArgb(61, 213, 243)),

                _ => (
                    Color.White,
                    Color.FromArgb(33, 37, 41),
                    Color.FromArgb(222, 226, 230),
                    Color.FromArgb(241, 243, 245))
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var (headerBg, headerFg, dividerColor, hoverBg) = GetHeaderColors();

            Rectangle headerRect = new Rectangle(0, 0, Width, _headerHeight);
            using (var headerBrush = new SolidBrush(headerBg))
            {
                g.FillRectangle(headerBrush, headerRect);
            }

            if (_showHeaderBorder)
            {
                using var dividerPen = new Pen(dividerColor, 1f);
                g.DrawLine(dividerPen, 0, _headerHeight - 1, Width, _headerHeight - 1);
            }

            DrawCaptionButtons(g, headerFg, hoverBg);

            int leftMargin = 16;
            int rightLimit = !_minRect.IsEmpty ? _minRect.Left
                           : !_maxRect.IsEmpty ? _maxRect.Left
                           : !_closeRect.IsEmpty ? _closeRect.Left
                           : Width - 16;

            if (_showIcon && Icon != null)
            {
                int iconSize = 18;
                int iconY = (_headerHeight - iconSize) / 2;
                g.DrawIcon(Icon, new Rectangle(leftMargin, iconY, iconSize, iconSize));
                leftMargin += iconSize + 10;
            }

            Rectangle titleRect = new Rectangle(leftMargin, 0, Math.Max(10, rightLimit - leftMargin - 8), _headerHeight);
            using var titleFont = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;
            flags |= _titleAlignment == BootstrapTitleAlignment.Center
                ? TextFormatFlags.HorizontalCenter
                : TextFormatFlags.Left;

            TextRenderer.DrawText(g, Text, titleFont, titleRect, headerFg, flags);

            if (_showWindowBorder && WindowState != FormWindowState.Maximized)
            {
                using var borderPen = new Pen(_windowBorderColor, 1f);
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
        }

        private void DrawCaptionButtons(Graphics g, Color fgColor, Color hoverBg)
        {
            if (!_minRect.IsEmpty)
            {
                if (_hoveredButton == 1 || _pressedButton == 1)
                {
                    using var b = new SolidBrush(hoverBg);
                    g.FillRectangle(b, _minRect);
                }
                using var pen = new Pen(fgColor, 1.3f);
                int cx = _minRect.X + _minRect.Width / 2;
                int cy = _minRect.Y + _minRect.Height / 2;
                g.DrawLine(pen, cx - 5, cy, cx + 5, cy);
            }

            if (!_maxRect.IsEmpty)
            {
                if (_hoveredButton == 2 || _pressedButton == 2)
                {
                    using var b = new SolidBrush(hoverBg);
                    g.FillRectangle(b, _maxRect);
                }
                using var pen = new Pen(fgColor, 1.3f);
                int cx = _maxRect.X + _maxRect.Width / 2;
                int cy = _maxRect.Y + _maxRect.Height / 2;

                if (WindowState == FormWindowState.Maximized)
                {
                    g.DrawRectangle(pen, cx - 3, cy - 5, 8, 8);
                    g.DrawRectangle(pen, cx - 5, cy - 3, 8, 8);
                }
                else
                {
                    g.DrawRectangle(pen, cx - 5, cy - 5, 10, 10);
                }
            }

            if (!_closeRect.IsEmpty)
            {
                Color closeFg = fgColor;
                if (_hoveredButton == 3 || _pressedButton == 3)
                {
                    Color closeBg = _pressedButton == 3
                        ? Color.FromArgb(187, 45, 59)
                        : Color.FromArgb(220, 53, 69);
                    using var b = new SolidBrush(closeBg);
                    g.FillRectangle(b, _closeRect);
                    closeFg = Color.White;
                }

                using var pen = new Pen(closeFg, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                int cx = _closeRect.X + _closeRect.Width / 2;
                int cy = _closeRect.Y + _closeRect.Height / 2;
                g.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy + 5);
                g.DrawLine(pen, cx + 5, cy - 5, cx - 5, cy + 5);
            }
        }
    }
}
