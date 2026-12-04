using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapNumericUpDown : Control
    {
        private decimal _value;
        private decimal _minimum = 0;
        private decimal _maximum = 100;
        private decimal _increment = 1;
        private int _decimalPlaces;
        private bool _thousandsSeparator;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Rectangle _minusRect;
        private Rectangle _plusRect;
        private int _hoverBtn;

        public BootstrapNumericUpDown()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Size = new Size(180, 38);
            UpdateRects();
        }

        public event EventHandler? ValueChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(decimal), "0")]
        public decimal Value
        {
            get => _value;
            set
            {
                decimal clamped = Math.Clamp(value, _minimum, _maximum);
                if (_value == clamped) return;
                _value = clamped;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(decimal), "0")]
        public decimal Minimum { get => _minimum; set { _minimum = value; if (_value < _minimum) Value = _minimum; } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(decimal), "100")]
        public decimal Maximum { get => _maximum; set { _maximum = value; if (_value > _maximum) Value = _maximum; } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(decimal), "1")]
        public decimal Increment { get => _increment; set => _increment = value; }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(0)]
        public int DecimalPlaces { get => _decimalPlaces; set { _decimalPlaces = Math.Clamp(value, 0, 6); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool ThousandsSeparator { get => _thousandsSeparator; set { _thousandsSeparator = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 1, 3); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRects();
        }

        private void UpdateRects()
        {
            int btnW = Math.Max(32, Height - 4);
            _minusRect = new Rectangle(2, 2, btnW, Height - 4);
            _plusRect = new Rectangle(Width - btnW - 2, 2, btnW, Height - 4);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int h = _minusRect.Contains(e.Location) ? 1 : _plusRect.Contains(e.Location) ? 2 : 0;
            if (h != _hoverBtn)
            {
                _hoverBtn = h;
                Cursor = h != 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverBtn = 0;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button != MouseButtons.Left) return;
            if (_minusRect.Contains(e.Location)) Value -= _increment;
            else if (_plusRect.Contains(e.Location)) Value += _increment;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            Value += e.Delta > 0 ? _increment : -_increment;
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

            RectangleF rect = new RectangleF(2.5f, 2.5f, Width - 5f, Height - 5f);
            Color border = Focused ? Color.FromArgb(134, 183, 254) : _borderColor;

            if (Focused)
            {
                using GraphicsPath rp = CreatePath(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), _borderRadius + 2);
                using var rb = new SolidBrush(Color.FromArgb(55, 13, 110, 253));
                g.FillPath(rb, rp);
            }

            using GraphicsPath path = CreatePath(rect, _borderRadius);
            using (var fb = new SolidBrush(Enabled ? Color.White : Color.FromArgb(233, 236, 239)))
                g.FillPath(fb, path);

            if (_hoverBtn == 1)
            {
                using var hb = new SolidBrush(Color.FromArgb(248, 249, 250));
                g.FillRectangle(hb, _minusRect);
            }
            else if (_hoverBtn == 2)
            {
                using var hb = new SolidBrush(Color.FromArgb(248, 249, 250));
                g.FillRectangle(hb, _plusRect);
            }

            using (var div = new Pen(_borderColor, 1f))
            {
                g.DrawLine(div, _minusRect.Right, rect.Top, _minusRect.Right, rect.Bottom);
                g.DrawLine(div, _plusRect.Left, rect.Top, _plusRect.Left, rect.Bottom);
            }

            using (var bp = new Pen(border, _borderSize))
                g.DrawPath(bp, path);

            using (var symPen = new Pen(ForeColor, 1.5f))
            {
                int mx = _minusRect.X + _minusRect.Width / 2, my = _minusRect.Y + _minusRect.Height / 2;
                g.DrawLine(symPen, mx - 5, my, mx + 5, my);

                int px = _plusRect.X + _plusRect.Width / 2, py = _plusRect.Y + _plusRect.Height / 2;
                g.DrawLine(symPen, px - 5, py, px + 5, py);
                g.DrawLine(symPen, px, py - 5, px, py + 5);
            }

            string fmt = (_thousandsSeparator ? "N" : "F") + _decimalPlaces;
            string text = _value.ToString(fmt, CultureInfo.CurrentCulture);
            Rectangle textRect = new Rectangle(_minusRect.Right + 4, 2, Math.Max(10, _plusRect.Left - _minusRect.Right - 8), Height - 4);
            TextRenderer.DrawText(g, text, Font, textRect, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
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
