using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultEvent("CheckedChanged")]
    [DefaultProperty("Checked")]
    public class BootstrapRadio : Control
    {
        private readonly System.Windows.Forms.Timer _animTimer;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private bool _checked;
        private bool _showFocusRing = true;
        private int _circleSize = 18;
        private int _gap = 8;

        private bool _isHovered;
        private bool _isFocused;
        private float _checkProgress;

        public BootstrapRadio()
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
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            AutoSize = true;

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += AnimTimer_Tick;
            UpdatePreferredSize();
        }

        public event EventHandler? CheckedChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked == value) return;
                _checked = value;
                if (_checked && Parent != null)
                {
                    foreach (Control c in Parent.Controls)
                    {
                        if (c is BootstrapRadio rb && !ReferenceEquals(rb, this) && rb.Checked)
                            rb.Checked = false;
                    }
                }
                StartAnimation();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowFocusRing { get => _showFocusRing; set { _showFocusRing = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(18)]
        public int CircleSize { get => _circleSize; set { _circleSize = Math.Clamp(value, 14, 28); UpdatePreferredSize(); Invalidate(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public override bool AutoSize { get => base.AutoSize; set { base.AutoSize = value; UpdatePreferredSize(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "Transparent")]
        public override Color BackColor { get => base.BackColor; set { base.BackColor = value; Invalidate(); } }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); UpdatePreferredSize(); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdatePreferredSize(); Invalidate(); }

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

        private void UpdatePreferredSize()
        {
            if (!AutoSize) return;
            Size textSize = string.IsNullOrEmpty(Text)
                ? Size.Empty
                : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);

            int totalW = _circleSize + (string.IsNullOrEmpty(Text) ? 0 : _gap + textSize.Width) + 8;
            int totalH = Math.Max(_circleSize + 8, textSize.Height + 6);
            Size = new Size(totalW, totalH);
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            float target = _checked ? 1f : 0f;
            _checkProgress += (target - _checkProgress) * 0.35f;
            if (Math.Abs(target - _checkProgress) < 0.02f) { _checkProgress = target; _animTimer.Stop(); }
            Invalidate();
        }

        private void StartAnimation()
        {
            if (DesignMode) { _checkProgress = _checked ? 1f : 0f; Invalidate(); return; }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; Invalidate(); }
        protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); _isFocused = true; Invalidate(); }
        protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); _isFocused = false; Invalidate(); }

        protected override void OnClick(EventArgs e)
        {
            Focus();
            if (!Checked) Checked = true;
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Space) { OnClick(EventArgs.Empty); e.Handled = true; }
        }

        private (Color Accent, Color Ring) GetColors() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(108, 117, 125), Color.FromArgb(64, 108, 117, 125)),
            BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.FromArgb(64, 25, 135, 84)),
            BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.FromArgb(64, 220, 53, 69)),
            BootstrapVariant.Warning   => (Color.FromArgb(255, 193, 7), Color.FromArgb(64, 255, 193, 7)),
            BootstrapVariant.Info      => (Color.FromArgb(13, 202, 240), Color.FromArgb(64, 13, 202, 240)),
            BootstrapVariant.Dark      => (Color.FromArgb(33, 37, 41), Color.FromArgb(64, 33, 37, 41)),
            _                        => (Color.FromArgb(13, 110, 253), Color.FromArgb(64, 13, 110, 253))
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackground());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var (accent, ringColor) = GetColors();
            int x = 4;
            int y = (Height - _circleSize) / 2;
            RectangleF rect = new RectangleF(x, y, _circleSize, _circleSize);

            if (_showFocusRing && _isFocused && Enabled)
            {
                RectangleF ringRect = RectangleF.Inflate(rect, 3f, 3f);
                using var rb = new SolidBrush(ringColor);
                g.FillEllipse(rb, ringRect);
            }

            Color bg = LerpColor(Color.White, accent, _checkProgress);
            Color border = LerpColor(_isHovered ? Color.FromArgb(134, 183, 254) : Color.FromArgb(173, 181, 189), accent, _checkProgress);

            using (var b = new SolidBrush(Enabled ? bg : Color.FromArgb(233, 236, 239))) g.FillEllipse(b, rect);
            using (var p = new Pen(border, 1.2f)) g.DrawEllipse(p, rect);

            if (_checkProgress > 0.05f)
            {
                float dotSize = (_circleSize * 0.42f) * _checkProgress;
                float dotX = rect.X + (rect.Width - dotSize) / 2f;
                float dotY = rect.Y + (rect.Height - dotSize) / 2f;
                using var db = new SolidBrush(Color.White);
                g.FillEllipse(db, dotX, dotY, dotSize, dotSize);
            }

            if (!string.IsNullOrEmpty(Text))
            {
                Rectangle textRect = new Rectangle(x + _circleSize + _gap, 0, Math.Max(10, Width - (x + _circleSize + _gap)), Height);
                Color fg = Enabled ? ForeColor : Color.FromArgb(108, 117, 125);
                TextRenderer.DrawText(g, Text, Font, textRect, fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb((int)(a.A + (b.A - a.A) * t), (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) { _animTimer.Stop(); _animTimer.Dispose(); }
            base.Dispose(disposing);
        }
    }
}
