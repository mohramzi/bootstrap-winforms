using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    [DefaultEvent("ValueChanged")]
    [DefaultProperty("Value")]
    public class BootstrapRating : Control
    {
        private int _value = 0;
        private int _maxStars = 5;
        private int _starSize = 24;
        private int _starSpacing = 6;
        private Color _starActiveColor = Color.FromArgb(255, 193, 7);    // Bootstrap Warning #ffc107
        private Color _starInactiveColor = Color.FromArgb(222, 226, 230); // Bootstrap #dee2e6
        private Color _starBorderColor = Color.FromArgb(255, 193, 7);
        private bool _readOnly = false;
        private bool _allowClear = true;

        private int _hoverValue = 0;

        public event EventHandler ValueChanged;

        public BootstrapRating()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            UpdateControlSize();
        }

        [Category("Bootstrap")]
        [Description("Nilai rating saat ini.")]
        [DefaultValue(0)]
        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Max(0, Math.Min(value, _maxStars));
                if (_value != clamped)
                {
                    _value = clamped;
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                    Invalidate();
                }
            }
        }

        [Category("Bootstrap")]
        [Description("Jumlah maksimal bintang.")]
        [DefaultValue(5)]
        public int MaxStars
        {
            get => _maxStars;
            set
            {
                _maxStars = Math.Max(1, value);
                if (_value > _maxStars) _value = _maxStars;
                UpdateControlSize();
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [Description("Ukuran setiap ikon bintang dalam piksel.")]
        [DefaultValue(24)]
        public int StarSize
        {
            get => _starSize;
            set { _starSize = Math.Max(12, value); UpdateControlSize(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Jarak antar bintang dalam piksel.")]
        [DefaultValue(6)]
        public int StarSpacing
        {
            get => _starSpacing;
            set { _starSpacing = Math.Max(0, value); UpdateControlSize(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna bintang saat aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color StarActiveColor
        {
            get => _starActiveColor;
            set { _starActiveColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna bintang saat belum dipilih.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color StarInactiveColor
        {
            get => _starInactiveColor;
            set { _starInactiveColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna garis tepi bintang.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color StarBorderColor
        {
            get => _starBorderColor;
            set { _starBorderColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Jika true, pengguna tidak dapat mengubah nilai rating melalui klik.")]
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get => _readOnly;
            set
            {
                _readOnly = value;
                Cursor = _readOnly ? Cursors.Default : Cursors.Hand;
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [Description("Mengizinkan pengguna mereset rating ke 0 dengan mengklik bintang yang sama.")]
        [DefaultValue(true)]
        public bool AllowClear
        {
            get => _allowClear;
            set => _allowClear = value;
        }

        private void UpdateControlSize()
        {
            Width = (_maxStars * _starSize) + ((_maxStars - 1) * _starSpacing) + 4;
            Height = _starSize + 4;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_readOnly || !Enabled) return;

            int newHover = GetStarIndexAt(e.X);
            if (newHover != _hoverValue)
            {
                _hoverValue = newHover;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoverValue = 0;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (_readOnly || !Enabled || e.Button != MouseButtons.Left) return;

            int clickedStar = GetStarIndexAt(e.X);
            if (clickedStar > 0)
            {
                if (_allowClear && clickedStar == _value)
                    Value = 0;
                else
                    Value = clickedStar;
            }
        }

        private int GetStarIndexAt(int mouseX)
        {
            for (int i = 0; i < _maxStars; i++)
            {
                int starX = 2 + i * (_starSize + _starSpacing);
                if (mouseX >= starX && mouseX <= starX + _starSize + (_starSpacing / 2))
                {
                    return i + 1;
                }
            }
            return 0;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int activeLimit = (_hoverValue > 0 && !_readOnly && Enabled) ? _hoverValue : _value;

            for (int i = 0; i < _maxStars; i++)
            {
                int starX = 2 + i * (_starSize + _starSpacing);
                int starY = (Height - _starSize) / 2;
                RectangleF starRect = new RectangleF(starX, starY, _starSize, _starSize);

                bool isFilled = (i + 1) <= activeLimit;
                Color fill = isFilled ? _starActiveColor : _starInactiveColor;

                if (!Enabled)
                {
                    fill = isFilled ? Color.FromArgb(173, 181, 189) : Color.FromArgb(233, 236, 239);
                }

                using (GraphicsPath starPath = CreateStarPath(starRect))
                {
                    using (SolidBrush brush = new SolidBrush(fill))
                    {
                        g.FillPath(brush, starPath);
                    }
                    if (isFilled && Enabled)
                    {
                        using (Pen pen = new Pen(_starBorderColor, 1f))
                        {
                            g.DrawPath(pen, starPath);
                        }
                    }
                }
            }
        }

        private GraphicsPath CreateStarPath(RectangleF bounds)
        {
            GraphicsPath path = new GraphicsPath();
            PointF[] points = new PointF[10];

            float cx = bounds.X + bounds.Width / 2f;
            float cy = bounds.Y + bounds.Height / 2f;
            float outerRadius = Math.Min(bounds.Width, bounds.Height) / 2f;
            float innerRadius = outerRadius * 0.42f;

            double angle = -Math.PI / 2.0;
            double step = Math.PI / 5.0;

            for (int i = 0; i < 10; i++)
            {
                float r = (i % 2 == 0) ? outerRadius : innerRadius;
                points[i] = new PointF(
                    cx + (float)(Math.Cos(angle) * r),
                    cy + (float)(Math.Sin(angle) * r)
                );
                angle += step;
            }

            path.AddPolygon(points);
            path.CloseFigure();
            return path;
        }
    }
}
