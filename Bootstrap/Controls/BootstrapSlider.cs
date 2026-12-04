using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    [ToolboxItem(true)]
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    public class BootstrapSlider : Control
    {
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _minimum = 0;
        private int _maximum = 100;
        private int _value = 50;
        private bool _dragging;
        private bool _hovered;

        public BootstrapSlider()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            Font = new Font("Segoe UI", 9f, FontStyle.Regular);
            Size = new Size(260, 28);
            Cursor = Cursors.Hand;
        }

        public event EventHandler? ValueChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(0)]
        public int Minimum { get => _minimum; set { _minimum = value; if (_maximum < _minimum) _maximum = _minimum; Value = _value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(100)]
        public int Maximum { get => _maximum; set { _maximum = value; if (_minimum > _maximum) _minimum = _maximum; Value = _value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(50)]
        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Clamp(value, _minimum, _maximum);
                if (_value == clamped) return;
                _value = clamped;
                Invalidate();
                ValueChanged?.Invoke(this, EventArgs.Empty);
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
            return SystemColors.Control;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(ResolveParentBackColor());
        }

        private (Color Accent, Color Ring) GetColors() => _variant switch
        {
            BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.FromArgb(64, 25, 135, 84)),
            BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.FromArgb(64, 220, 53, 69)),
            BootstrapVariant.Warning   => (Color.FromArgb(255, 193, 7), Color.FromArgb(64, 255, 193, 7)),
            BootstrapVariant.Info      => (Color.FromArgb(13, 202, 240), Color.FromArgb(64, 13, 202, 240)),
            BootstrapVariant.Dark      => (Color.FromArgb(33, 37, 41), Color.FromArgb(64, 33, 37, 41)),
            _                        => (Color.FromArgb(13, 110, 253), Color.FromArgb(64, 13, 110, 253))
        };

        private void UpdateValueFromMouse(int mouseX)
        {
            int pad = 12;
            int trackW = Math.Max(1, Width - pad * 2);
            float ratio = Math.Clamp((mouseX - pad) / (float)trackW, 0f, 1f);
            Value = _minimum + (int)Math.Round(ratio * (_maximum - _minimum));
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                Focus();
                _dragging = true;
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_dragging) UpdateValueFromMouse(e.X);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _dragging = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var (accent, ring) = GetColors();
            int pad = 12;
            int trackH = 6;
            int trackY = (Height - trackH) / 2;
            int trackW = Math.Max(1, Width - pad * 2);

            float ratio = (_maximum > _minimum) ? (_value - _minimum) / (float)(_maximum - _minimum) : 0f;
            int filledW = (int)(trackW * ratio);

            // Background track
            using (var trackBg = new SolidBrush(Color.FromArgb(222, 226, 230)))
                g.FillRectangle(trackBg, pad, trackY, trackW, trackH);

            // Active track
            if (filledW > 0)
            {
                using var activeBrush = new SolidBrush(Enabled ? accent : Color.FromArgb(173, 181, 189));
                g.FillRectangle(activeBrush, pad, trackY, filledW, trackH);
            }

            // Thumb
            int thumbSize = 18;
            int thumbX = pad + filledW - thumbSize / 2;
            int thumbY = (Height - thumbSize) / 2;

            if ((_dragging || _hovered) && Enabled)
            {
                using var rb = new SolidBrush(ring);
                g.FillEllipse(rb, thumbX - 4, thumbY - 4, thumbSize + 8, thumbSize + 8);
            }

            using (var tb = new SolidBrush(Enabled ? accent : Color.FromArgb(173, 181, 189)))
                g.FillEllipse(tb, thumbX, thumbY, thumbSize, thumbSize);
            using (var tp = new Pen(Color.White, 2f))
                g.DrawEllipse(tp, thumbX + 1, thumbY + 1, thumbSize - 2, thumbSize - 2);
        }
    }
}
