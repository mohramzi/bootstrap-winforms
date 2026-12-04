using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapCheckBox : Control
    {
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private bool _checked;
        private bool _isSwitch;
        private int _boxSize = 18;
        private bool _isHovered;

        public BootstrapCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            AutoSize = true;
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
                Invalidate();
                CheckedChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool IsSwitch { get => _isSwitch; set { _isSwitch = value; UpdatePreferredSize(); Invalidate(); } }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public override bool AutoSize { get => base.AutoSize; set { base.AutoSize = value; UpdatePreferredSize(); } }

        protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); UpdatePreferredSize(); Invalidate(); }
        protected override void OnFontChanged(EventArgs e) { base.OnFontChanged(e); UpdatePreferredSize(); Invalidate(); }

        private void UpdatePreferredSize()
        {
            if (!AutoSize) return;
            int indW = _isSwitch ? 34 : _boxSize;
            Size ts = string.IsNullOrEmpty(Text) ? Size.Empty : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
            Size = new Size(indW + (string.IsNullOrEmpty(Text) ? 0 : 8 + ts.Width) + 6, Math.Max(_boxSize + 8, ts.Height + 6));
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _isHovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _isHovered = false; Invalidate(); }
        protected override void OnClick(EventArgs e) { Focus(); Checked = !Checked; base.OnClick(e); }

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

        private Color GetAccentColor() => _variant switch
        {
            BootstrapVariant.Success => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark => Color.FromArgb(33, 37, 41),
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            _ => Color.FromArgb(13, 110, 253)
        };

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color accent = GetAccentColor();
            int indW = _isSwitch ? 34 : _boxSize;
            int indH = _boxSize;
            RectangleF rect = new RectangleF(2, (Height - indH) / 2f, indW, indH);

            if (_isSwitch)
            {
                using GraphicsPath track = CreatePath(rect, indH / 2f);
                using (var tb = new SolidBrush(_checked ? accent : Color.White)) g.FillPath(tb, track);
                using (var tp = new Pen(_checked ? accent : (_isHovered ? Color.FromArgb(134, 183, 254) : Color.FromArgb(173, 181, 189)), 1.2f)) g.DrawPath(tp, track);

                float knobD = indH - 6f;
                float knobX = _checked ? rect.Right - knobD - 3f : rect.X + 3f;
                using var kb = new SolidBrush(_checked ? Color.White : Color.FromArgb(173, 181, 189));
                g.FillEllipse(kb, knobX, rect.Y + 3f, knobD, knobD);
            }
            else
            {
                using GraphicsPath box = CreatePath(rect, 4f);
                using (var bb = new SolidBrush(_checked ? accent : Color.White)) g.FillPath(bb, box);
                using (var bp = new Pen(_checked ? accent : (_isHovered ? Color.FromArgb(134, 183, 254) : Color.FromArgb(173, 181, 189)), 1.2f)) g.DrawPath(bp, box);

                if (_checked)
                {
                    using var pen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
                    float cx = rect.X + rect.Width / 2f, cy = rect.Y + rect.Height / 2f;
                    g.DrawLines(pen, new[] { new PointF(cx - 4.5f, cy), new PointF(cx - 1.2f, cy + 3.5f), new PointF(cx + 5f, cy - 3.5f) });
                }
            }

            if (!string.IsNullOrEmpty(Text))
            {
                Rectangle tr = new Rectangle(indW + 10, 0, Math.Max(10, Width - indW - 10), Height);
                TextRenderer.DrawText(g, Text, Font, tr, Enabled ? ForeColor : Color.FromArgb(108, 117, 125), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
        }

        private static GraphicsPath CreatePath(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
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
