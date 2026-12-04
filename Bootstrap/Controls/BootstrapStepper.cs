using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapStepper : Control
    {
        private List<string> _steps = new List<string> { "Langkah 1", "Langkah 2", "Langkah 3" };
        private int _currentStep = 0;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private bool _allowClickNavigation = true;

        public event EventHandler<int>? StepChanged;

        public BootstrapStepper()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Size = new Size(450, 64);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            Cursor = Cursors.Hand;
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<string> Steps
        {
            get => _steps;
            set { _steps = value ?? new List<string>(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DefaultValue(0)]
        public int CurrentStep
        {
            get => _currentStep;
            set
            {
                int clamped = Math.Max(0, Math.Min(_steps.Count - 1, value));
                if (_currentStep != clamped)
                {
                    _currentStep = clamped;
                    StepChanged?.Invoke(this, _currentStep);
                    Invalidate();
                }
            }
        }

        [Category("Bootstrap")]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [DefaultValue(true)]
        public bool AllowClickNavigation
        {
            get => _allowClickNavigation;
            set { _allowClickNavigation = value; Cursor = value ? Cursors.Hand : Cursors.Default; }
        }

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

        private Color GetVariantColor() => _variant switch
        {
            BootstrapVariant.Primary => Color.FromArgb(13, 110, 253),
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark => Color.FromArgb(33, 37, 41),
            _ => Color.FromArgb(13, 110, 253)
        };

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            using var brush = new SolidBrush(ResolveParentBackground());
            pevent.Graphics.FillRectangle(brush, ClientRectangle);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackground());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_steps == null || _steps.Count == 0) return;

            int count = _steps.Count;
            int circleRadius = 15;
            int marginX = 48;
            int usableWidth = Math.Max(10, Width - marginX * 2);
            float stepSpacing = count > 1 ? (float)usableWidth / (count - 1) : 0;
            int centerY = 22;

            Color activeColor = GetVariantColor();
            Color inactiveTrack = Color.FromArgb(222, 226, 230);
            Color inactiveText = Color.FromArgb(108, 117, 125);

            // Draw connector lines
            for (int i = 0; i < count - 1; i++)
            {
                float x1 = count > 1 ? marginX + i * stepSpacing : Width / 2f;
                float x2 = marginX + (i + 1) * stepSpacing;
                using var linePen = new Pen(i < _currentStep ? activeColor : inactiveTrack, 2.5f);
                g.DrawLine(linePen, x1 + circleRadius, centerY, x2 - circleRadius, centerY);
            }

            // Draw step circles and labels
            for (int i = 0; i < count; i++)
            {
                float cx = count > 1 ? marginX + i * stepSpacing : Width / 2f;
                RectangleF circleRect = new RectangleF(cx - circleRadius, centerY - circleRadius, circleRadius * 2, circleRadius * 2);

                bool isCompleted = i < _currentStep;
                bool isCurrent = i == _currentStep;

                Color fill = (isCompleted || isCurrent) ? activeColor : Color.White;
                Color border = (isCompleted || isCurrent) ? activeColor : inactiveTrack;
                Color numColor = (isCompleted || isCurrent) ? Color.White : inactiveText;

                using (var fillBrush = new SolidBrush(fill))
                    g.FillEllipse(fillBrush, circleRect);
                using (var borderPen = new Pen(border, 1.5f))
                    g.DrawEllipse(borderPen, circleRect);

                if (isCompleted)
                {
                    using var checkPen = new Pen(Color.White, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    g.DrawLines(checkPen, new[]
                    {
                        new PointF(cx - 5, centerY),
                        new PointF(cx - 1.5f, centerY + 4),
                        new PointF(cx + 5.5f, centerY - 4)
                    });
                }
                else
                {
                    using var numFont = new Font(Font.FontFamily, 9F, FontStyle.Bold);
                    TextRenderer.DrawText(g, (i + 1).ToString(), numFont, Rectangle.Round(circleRect), numColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }

                Rectangle labelRect = new Rectangle((int)(cx - 55), centerY + circleRadius + 4, 110, 20);
                using var lblFont = new Font(Font.FontFamily, 8.5F, isCurrent ? FontStyle.Bold : FontStyle.Regular);
                TextRenderer.DrawText(g, _steps[i], lblFont, labelRect, isCurrent ? Color.FromArgb(33, 37, 41) : inactiveText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (!_allowClickNavigation || _steps == null || _steps.Count == 0) return;

            int count = _steps.Count;
            int marginX = 48;
            int usableWidth = Math.Max(10, Width - marginX * 2);
            float stepSpacing = count > 1 ? (float)usableWidth / (count - 1) : 0;

            for (int i = 0; i < count; i++)
            {
                float cx = count > 1 ? marginX + i * stepSpacing : Width / 2f;
                if (Math.Abs(e.X - cx) <= 24 && e.Y <= 45)
                {
                    CurrentStep = i;
                    break;
                }
            }
        }
    }
}
