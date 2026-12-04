using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public enum BootstrapDateFormat
    {
        Long,
        Short,
        ISO,
        Custom
    }

    [ToolboxItem(true)]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    public class BootstrapDatePicker : Control
    {
        private readonly System.Windows.Forms.Timer _animTimer;
        private readonly ToolStripDropDown _dropDown;
        private readonly CalendarPopupControl _calendarControl;

        private DateTime? _value = DateTime.Today;
        private DateTime _minDate = new DateTime(1900, 1, 1);
        private DateTime _maxDate = new DateTime(2100, 12, 31);
        private bool _allowNull;
        private string _placeholderText = "Pilih tanggal...";
        private BootstrapDateFormat _format = BootstrapDateFormat.Long;
        private string _customFormat = "dd MMM yyyy";

        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private bool _showFocusRing = true;
        private int _focusRingSize = 3;

        private Color _fillColor = Color.White;
        private Color _disabledFillColor = Color.FromArgb(233, 236, 239);
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Color _iconColor = Color.FromArgb(108, 117, 125);

        private bool _isFocused;
        private bool _isDropDownOpen;
        private float _focusProgress;
        private Rectangle _iconRect = Rectangle.Empty;

        public BootstrapDatePicker()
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
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            Padding = new Padding(10, 5, 10, 5);
            Cursor = Cursors.Hand;

            _calendarControl = new CalendarPopupControl(this);
            var host = new ToolStripControlHost(_calendarControl)
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoSize = false,
                Size = _calendarControl.Size
            };

            _dropDown = new ToolStripDropDown
            {
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                AutoClose = true,
                DropShadowEnabled = true
            };
            _dropDown.Items.Add(host);
            _dropDown.Closed += (s, e) =>
            {
                _isDropDownOpen = false;
                StartAnimation();
                Invalidate();
            };

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += AnimTimer_Tick;

            Size = new Size(220, 36);
        }

        public event EventHandler? ValueChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; _calendarControl.Invalidate(); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime? Value
        {
            get => _value;
            set
            {
                DateTime? normalized = value;
                if (normalized.HasValue)
                {
                    if (normalized.Value.Date < _minDate.Date) normalized = _minDate.Date;
                    if (normalized.Value.Date > _maxDate.Date) normalized = _maxDate.Date;
                }
                else if (!_allowNull)
                {
                    normalized = DateTime.Today;
                }

                if (_value == normalized) return;
                _value = normalized;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool AllowNull
        {
            get => _allowNull;
            set
            {
                _allowNull = value;
                if (!_allowNull && !_value.HasValue) Value = DateTime.Today;
                _calendarControl.UpdateFooterVisibility();
                Invalidate();
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("Pilih tanggal...")]
        public string PlaceholderText { get => _placeholderText; set { _placeholderText = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapDateFormat.Long)]
        public BootstrapDateFormat Format { get => _format; set { _format = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("dd MMM yyyy")]
        public string CustomFormat { get => _customFormat; set { _customFormat = string.IsNullOrWhiteSpace(value) ? "dd/MM/yyyy" : value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime MinDate
        {
            get => _minDate;
            set
            {
                _minDate = value.Date;
                if (_maxDate < _minDate) _maxDate = _minDate;
                if (_value.HasValue && _value.Value.Date < _minDate) Value = _minDate;
                _calendarControl.Invalidate();
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public DateTime MaxDate
        {
            get => _maxDate;
            set
            {
                _maxDate = value.Date;
                if (_minDate > _maxDate) _minDate = _maxDate;
                if (_value.HasValue && _value.Value.Date > _maxDate) Value = _maxDate;
                _calendarControl.Invalidate();
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 0, 5); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowFocusRing { get => _showFocusRing; set { _showFocusRing = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(3)]
        public int FocusRingSize { get => _focusRingSize; set { _focusRingSize = Math.Clamp(value, 1, 6); Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "White")]
        public Color FillColor { get => _fillColor; set { _fillColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        [Category("Bootstrap Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "108, 117, 125")]
        public Color IconColor { get => _iconColor; set { _iconColor = value; Invalidate(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor { get => base.BackColor; set { base.BackColor = value; Invalidate(); } }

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

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float target = (_isFocused || _isDropDownOpen) && Enabled ? 1f : 0f;
            _focusProgress += (target - _focusProgress) * 0.35f;
            if (Math.Abs(target - _focusProgress) < 0.02f) { _focusProgress = target; _animTimer.Stop(); }
            Invalidate();
        }

        private void StartAnimation()
        {
            if (DesignMode) { _focusProgress = (_isFocused || _isDropDownOpen) && Enabled ? 1f : 0f; Invalidate(); return; }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        public void ShowCalendar()
        {
            if (!Enabled || DesignMode) return;
            if (_isDropDownOpen) { _dropDown.Close(); return; }
            _calendarControl.PrepareView(_value ?? DateTime.Today);
            _isDropDownOpen = true;
            StartAnimation();
            _dropDown.Show(this, new Point(0, Height + 2));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled) { Focus(); ShowCalendar(); }
        }

        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); _isFocused = true; StartAnimation(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); _isFocused = false; StartAnimation(); }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;
            if (e.KeyCode is Keys.Space or Keys.Enter || (e.KeyCode == Keys.Down && e.Alt)) { ShowCalendar(); e.Handled = true; }
            else if ((e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete) && _allowNull) { Value = null; e.Handled = true; }
            else if (e.KeyCode == Keys.Left && _value.HasValue) { Value = _value.Value.AddDays(-1); e.Handled = true; }
            else if (e.KeyCode == Keys.Right && _value.HasValue) { Value = _value.Value.AddDays(1); e.Handled = true; }
        }

        private (Color Accent, Color FocusBorder, Color FocusRing) GetVariantTheme() => _variant switch
        {
            BootstrapVariant.Success => (Color.FromArgb(25, 135, 84), Color.FromArgb(117, 183, 152), Color.FromArgb(64, 25, 135, 84)),
            BootstrapVariant.Danger  => (Color.FromArgb(220, 53, 69), Color.FromArgb(234, 134, 143), Color.FromArgb(64, 220, 53, 69)),
            BootstrapVariant.Warning => (Color.FromArgb(255, 193, 7), Color.FromArgb(255, 218, 106), Color.FromArgb(64, 255, 193, 7)),
            BootstrapVariant.Info    => (Color.FromArgb(13, 202, 240), Color.FromArgb(110, 223, 246), Color.FromArgb(64, 13, 202, 240)),
            BootstrapVariant.Dark    => (Color.FromArgb(33, 37, 41), Color.FromArgb(108, 117, 125), Color.FromArgb(64, 33, 37, 41)),
            _                        => (Color.FromArgb(13, 110, 253), Color.FromArgb(134, 183, 254), Color.FromArgb(64, 13, 110, 253))
        };

        private string GetFormattedText()
        {
            if (!_value.HasValue) return _placeholderText;
            CultureInfo culture = CultureInfo.CurrentCulture;
            return _format switch
            {
                BootstrapDateFormat.Short  => _value.Value.ToString("dd/MM/yyyy", culture),
                BootstrapDateFormat.ISO    => _value.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                BootstrapDateFormat.Custom => _value.Value.ToString(_customFormat, culture),
                _                          => _value.Value.ToString("dd MMMM yyyy", culture)
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackground());
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float inset = _showFocusRing ? _focusRingSize : 0.5f;
            RectangleF bodyRect = new RectangleF(inset, inset, Math.Max(1f, Width - inset * 2f), Math.Max(1f, Height - inset * 2f));
            float radius = Math.Min(_borderRadius, Math.Min(bodyRect.Width, bodyRect.Height) / 2f);

            var (_, focusBorder, focusRing) = GetVariantTheme();
            Color currentFill = Enabled ? _fillColor : _disabledFillColor;
            Color currentBorder = LerpColor(_borderColor, focusBorder, _focusProgress);

            if (_showFocusRing && _focusProgress > 0.01f && Enabled)
            {
                RectangleF ringRect = new RectangleF(0.5f, 0.5f, Math.Max(1f, Width - 1f), Math.Max(1f, Height - 1f));
                float ringRadius = Math.Min(radius + _focusRingSize, Math.Min(ringRect.Width, ringRect.Height) / 2f);
                using GraphicsPath ringPath = CreateRoundedPath(ringRect, ringRadius);
                using var ringBrush = new SolidBrush(Color.FromArgb((int)(focusRing.A * _focusProgress), focusRing));
                g.FillPath(ringBrush, ringPath);
            }

            using GraphicsPath bodyPath = CreateRoundedPath(bodyRect, radius);
            using (var fillBrush = new SolidBrush(currentFill)) g.FillPath(fillBrush, bodyPath);

            if (_borderSize > 0)
            {
                using var borderPen = new Pen(currentBorder, _borderSize) { Alignment = PenAlignment.Inset };
                g.DrawPath(borderPen, bodyPath);
            }

            int iconSize = 15;
            int iconX = (int)(bodyRect.Right - Padding.Right - iconSize);
            int iconY = (int)(bodyRect.Y + (bodyRect.Height - iconSize) / 2f);
            _iconRect = new Rectangle(iconX, iconY, iconSize, iconSize);
            DrawCalendarIcon(g, _iconRect, Enabled ? (_isDropDownOpen ? focusBorder : _iconColor) : Color.FromArgb(173, 181, 189));

            int textX = (int)(bodyRect.X + Padding.Left);
            int textWidth = Math.Max(10, iconX - textX - 8);
            Rectangle textRect = new Rectangle(textX, (int)bodyRect.Y, textWidth, (int)bodyRect.Height);
            Color textColor = !_value.HasValue ? Color.FromArgb(108, 117, 125) : (Enabled ? ForeColor : Color.FromArgb(108, 117, 125));

            TextRenderer.DrawText(g, GetFormattedText(), Font, textRect, textColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static void DrawCalendarIcon(Graphics g, Rectangle r, Color color)
        {
            using var pen = new Pen(color, 1.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            Rectangle box = new Rectangle(r.X + 1, r.Y + 2, r.Width - 2, r.Height - 3);
            g.DrawRectangle(pen, box);
            g.DrawLine(pen, box.Left, box.Top + 4, box.Right, box.Top + 4);
            g.DrawLine(pen, box.Left + 3, r.Y, box.Left + 3, box.Top + 2);
            g.DrawLine(pen, box.Right - 3, r.Y, box.Right - 3, box.Top + 2);
        }

        private static Color LerpColor(Color from, Color to, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb((int)Math.Round(from.A + (to.A - from.A) * t), (int)Math.Round(from.R + (to.R - from.R) * t), (int)Math.Round(from.G + (to.G - from.G) * t), (int)Math.Round(from.B + (to.B - from.B) * t));
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            if (r <= 0f) { path.AddRectangle(rect); return path; }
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
            if (disposing) { _animTimer.Stop(); _animTimer.Dispose(); _dropDown.Dispose(); _calendarControl.Dispose(); }
            base.Dispose(disposing);
        }

        private sealed class CalendarPopupControl : Control
        {
            private readonly BootstrapDatePicker _owner;
            private DateTime _viewDate = DateTime.Today;
            private int _viewMode;
            private int _hoveredCell = -1, _hoveredHeader, _hoveredFooter;
            private readonly Rectangle _prevRect = new Rectangle(12, 10, 28, 28);
            private readonly Rectangle _titleRect = new Rectangle(44, 10, 188, 28);
            private readonly Rectangle _nextRect = new Rectangle(236, 10, 28, 28);
            private Rectangle _todayRect, _clearRect;

            public CalendarPopupControl(BootstrapDatePicker owner)
            {
                _owner = owner;
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Font = new Font("Segoe UI", 9.25f, FontStyle.Regular);
                Size = new Size(276, 304);
                UpdateFooterVisibility();
            }

            public void UpdateFooterVisibility()
            {
                if (_owner.AllowNull) { _todayRect = new Rectangle(12, 264, 122, 28); _clearRect = new Rectangle(142, 264, 122, 28); }
                else { _todayRect = new Rectangle(12, 264, 252, 28); _clearRect = Rectangle.Empty; }
                Invalidate();
            }

            public void PrepareView(DateTime targetDate)
            {
                _viewDate = new DateTime(targetDate.Year, targetDate.Month, 1);
                _viewMode = 0; _hoveredCell = -1; _hoveredHeader = 0; _hoveredFooter = 0;
                UpdateFooterVisibility();
                Invalidate();
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int ph = _hoveredHeader, pf = _hoveredFooter, pc = _hoveredCell;
                _hoveredHeader = _prevRect.Contains(e.Location) ? 1 : _titleRect.Contains(e.Location) ? 2 : _nextRect.Contains(e.Location) ? 3 : 0;
                _hoveredFooter = _todayRect.Contains(e.Location) ? 1 : (!_clearRect.IsEmpty && _clearRect.Contains(e.Location)) ? 2 : 0;
                _hoveredCell = GetCellIndexAt(e.Location);
                Cursor = (_hoveredHeader != 0 || _hoveredFooter != 0 || _hoveredCell != -1) ? Cursors.Hand : Cursors.Default;
                if (ph != _hoveredHeader || pf != _hoveredFooter || pc != _hoveredCell) Invalidate();
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                _hoveredHeader = 0; _hoveredFooter = 0; _hoveredCell = -1;
                Invalidate();
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button != MouseButtons.Left) return;
                if (_hoveredHeader == 1) { _viewDate = _viewMode == 0 ? _viewDate.AddMonths(-1) : _viewMode == 1 ? _viewDate.AddYears(-1) : _viewDate.AddYears(-12); Invalidate(); return; }
                if (_hoveredHeader == 3) { _viewDate = _viewMode == 0 ? _viewDate.AddMonths(1) : _viewMode == 1 ? _viewDate.AddYears(1) : _viewDate.AddYears(12); Invalidate(); return; }
                if (_hoveredHeader == 2) { _viewMode = (_viewMode + 1) % 3; Invalidate(); return; }
                if (_hoveredFooter == 1) { _owner.Value = DateTime.Today; _owner._dropDown.Close(); return; }
                if (_hoveredFooter == 2 && _owner.AllowNull) { _owner.Value = null; _owner._dropDown.Close(); return; }
                if (_hoveredCell != -1)
                {
                    if (_viewMode == 0)
                    {
                        DateTime clicked = GetDayCellDate(_hoveredCell);
                        if (clicked >= _owner.MinDate && clicked <= _owner.MaxDate) { _owner.Value = clicked; _owner._dropDown.Close(); }
                    }
                    else if (_viewMode == 1) { _viewDate = new DateTime(_viewDate.Year, _hoveredCell + 1, 1); _viewMode = 0; Invalidate(); }
                    else { int sy = (_viewDate.Year / 12) * 12; _viewDate = new DateTime(sy + _hoveredCell, _viewDate.Month, 1); _viewMode = 1; Invalidate(); }
                }
            }

            private int GetCellIndexAt(Point pt)
            {
                if (_viewMode == 0)
                {
                    if (pt.X < 12 || pt.X >= 264 || pt.Y < 72 || pt.Y >= 252) return -1;
                    return ((pt.Y - 72) / 30) * 7 + ((pt.X - 12) / 36);
                }
                if (pt.X < 12 || pt.X >= 264 || pt.Y < 52 || pt.Y >= 244) return -1;
                return ((pt.Y - 52) / 48) * 3 + ((pt.X - 12) / 84);
            }

            private DateTime GetDayCellDate(int index)
            {
                DateTime firstDay = new DateTime(_viewDate.Year, _viewDate.Month, 1);
                return firstDay.AddDays(index - (int)firstDay.DayOfWeek);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.White);

                var (accent, _, _) = _owner.GetVariantTheme();
                Color hoverBg = Color.FromArgb(241, 243, 245);
                Color textDark = Color.FromArgb(33, 37, 41);
                Color textMuted = Color.FromArgb(173, 181, 189);

                using (var borderPen = new Pen(Color.FromArgb(222, 226, 230))) g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                DrawNavButton(g, _prevRect, "<", _hoveredHeader == 1, hoverBg, textDark);
                DrawNavButton(g, _nextRect, ">", _hoveredHeader == 3, hoverBg, textDark);
                if (_hoveredHeader == 2) { using GraphicsPath p = CreateRoundedPath(_titleRect, 6); using var b = new SolidBrush(hoverBg); g.FillPath(b, p); }

                string headerText = _viewMode switch
                {
                    1 => _viewDate.Year.ToString(),
                    2 => $"{(_viewDate.Year / 12) * 12} - {(_viewDate.Year / 12) * 12 + 11}",
                    _ => _viewDate.ToString("MMMM yyyy", CultureInfo.CurrentCulture)
                };
                using (var tf = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold))
                    TextRenderer.DrawText(g, headerText, tf, _titleRect, textDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                if (_viewMode == 0)
                {
                    string[] dayNames = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedDayNames;
                    using var df = new Font("Segoe UI Semibold", 8f, FontStyle.Bold);
                    for (int col = 0; col < 7; col++)
                    {
                        Rectangle r = new Rectangle(12 + col * 36, 46, 36, 22);
                        string sn = dayNames[col].Length > 3 ? dayNames[col][..3] : dayNames[col];
                        TextRenderer.DrawText(g, sn, df, r, Color.FromArgb(108, 117, 125), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    }
                    for (int i = 0; i < 42; i++)
                    {
                        DateTime cd = GetDayCellDate(i);
                        Rectangle cr = new Rectangle(14 + (i % 7) * 36, 73 + (i / 7) * 30, 32, 28);
                        bool curM = cd.Month == _viewDate.Month;
                        bool dis = cd < _owner.MinDate || cd > _owner.MaxDate;
                        bool sel = _owner.Value.HasValue && cd.Date == _owner.Value.Value.Date;
                        bool tod = cd.Date == DateTime.Today;

                        if (sel) { using GraphicsPath p = CreateRoundedPath(cr, 6); using var b = new SolidBrush(accent); g.FillPath(b, p); }
                        else if (_hoveredCell == i && !dis) { using GraphicsPath p = CreateRoundedPath(cr, 6); using var b = new SolidBrush(hoverBg); g.FillPath(b, p); }
                        if (tod && !sel) { using GraphicsPath p = CreateRoundedPath(cr, 6); using var pen = new Pen(accent, 1.2f); g.DrawPath(pen, p); }

                        Color fg = sel ? Color.White : dis ? Color.FromArgb(206, 212, 218) : curM ? textDark : textMuted;
                        TextRenderer.DrawText(g, cd.Day.ToString(), Font, cr, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    }
                }
                else if (_viewMode == 1)
                {
                    string[] months = CultureInfo.CurrentCulture.DateTimeFormat.AbbreviatedMonthNames;
                    for (int m = 0; m < 12; m++)
                    {
                        Rectangle r = new Rectangle(16 + (m % 3) * 84, 56 + (m / 3) * 48, 76, 40);
                        bool sel = _owner.Value.HasValue && _owner.Value.Value.Year == _viewDate.Year && _owner.Value.Value.Month == m + 1;
                        if (sel) { using GraphicsPath p = CreateRoundedPath(r, 6); using var b = new SolidBrush(accent); g.FillPath(b, p); }
                        else if (_hoveredCell == m) { using GraphicsPath p = CreateRoundedPath(r, 6); using var b = new SolidBrush(hoverBg); g.FillPath(b, p); }
                        TextRenderer.DrawText(g, months[m], Font, r, sel ? Color.White : textDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    }
                }
                else
                {
                    int sy = (_viewDate.Year / 12) * 12;
                    for (int y = 0; y < 12; y++)
                    {
                        int yr = sy + y;
                        Rectangle r = new Rectangle(16 + (y % 3) * 84, 56 + (y / 3) * 48, 76, 40);
                        bool sel = _owner.Value.HasValue && _owner.Value.Value.Year == yr;
                        if (sel) { using GraphicsPath p = CreateRoundedPath(r, 6); using var b = new SolidBrush(accent); g.FillPath(b, p); }
                        else if (_hoveredCell == y) { using GraphicsPath p = CreateRoundedPath(r, 6); using var b = new SolidBrush(hoverBg); g.FillPath(b, p); }
                        TextRenderer.DrawText(g, yr.ToString(), Font, r, sel ? Color.White : textDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    }
                }

                using (var dp = new Pen(Color.FromArgb(233, 236, 239))) g.DrawLine(dp, 12, 256, Width - 12, 256);
                DrawFooterButton(g, _todayRect, "Hari Ini", _hoveredFooter == 1, accent);
                if (!_clearRect.IsEmpty) DrawFooterButton(g, _clearRect, "Hapus", _hoveredFooter == 2, Color.FromArgb(108, 117, 125));
            }

            private static void DrawNavButton(Graphics g, Rectangle r, string text, bool hovered, Color hoverBg, Color fg)
            {
                if (hovered) { using GraphicsPath p = CreateRoundedPath(r, 6); using var b = new SolidBrush(hoverBg); g.FillPath(b, p); }
                TextRenderer.DrawText(g, text, new Font("Segoe UI", 9.5f, FontStyle.Bold), r, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            private static void DrawFooterButton(Graphics g, Rectangle r, string text, bool hovered, Color color)
            {
                using GraphicsPath p = CreateRoundedPath(r, 5);
                using (var b = new SolidBrush(hovered ? color : Color.FromArgb(248, 249, 250))) g.FillPath(b, p);
                using (var pen = new Pen(Color.FromArgb(222, 226, 230))) g.DrawPath(pen, p);
                TextRenderer.DrawText(g, text, new Font("Segoe UI Semibold", 8.75f, FontStyle.Bold), r, hovered ? Color.White : color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
        }
    }
}
