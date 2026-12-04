using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public enum BootstrapToastPosition
    {
        BottomRight,
        BottomLeft,
        TopRight,
        TopLeft
    }

    public class BootstrapToast : Form
    {
        private readonly System.Windows.Forms.Timer _lifeTimer;
        private readonly System.Windows.Forms.Timer _fadeTimer;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private string _title = "Notifikasi";
        private string _message = string.Empty;
        private int _duration = 3500;
        private bool _closing;
        private int _elapsed;
        private Rectangle _closeRect = Rectangle.Empty;
        private bool _closeHovered;

        public BootstrapToast()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            Size = new Size(340, 86);
            Opacity = 0.0;

            _lifeTimer = new System.Windows.Forms.Timer { Interval = 50 };
            _lifeTimer.Tick += LifeTimer_Tick;

            _fadeTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _fadeTimer.Tick += FadeTimer_Tick;
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("Notifikasi")]
        public string Title { get => _title; set { _title = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("")]
        public string Message { get => _message; set { _message = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(3500)]
        public int Duration { get => _duration; set => _duration = Math.Max(1000, value); }

        public static void Show(string message, string title = "Notifikasi", BootstrapVariant variant = BootstrapVariant.Primary, BootstrapToastPosition position = BootstrapToastPosition.BottomRight, int durationMs = 3500, Control? owner = null)
        {
            var toast = new BootstrapToast
            {
                Title = title,
                Message = message,
                Variant = variant,
                Duration = durationMs
            };

            Rectangle area = owner != null ? owner.RectangleToScreen(owner.ClientRectangle) : Screen.PrimaryScreen!.WorkingArea;
            int margin = 16;
            int x = (position == BootstrapToastPosition.BottomRight || position == BootstrapToastPosition.TopRight)
                ? area.Right - toast.Width - margin
                : area.Left + margin;
            int y = (position == BootstrapToastPosition.BottomRight || position == BootstrapToastPosition.BottomLeft)
                ? area.Bottom - toast.Height - margin
                : area.Top + margin;

            toast.Location = new Point(x, y);
            toast.Show();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _closing = false;
            _fadeTimer.Start();
            _lifeTimer.Start();
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            if (!_closing)
            {
                if (Opacity < 0.98) Opacity = Math.Min(1.0, Opacity + 0.12);
                else _fadeTimer.Stop();
            }
            else
            {
                if (Opacity > 0.05) Opacity = Math.Max(0.0, Opacity - 0.12);
                else
                {
                    _fadeTimer.Stop();
                    Close();
                    Dispose();
                }
            }
        }

        private void LifeTimer_Tick(object? sender, EventArgs e)
        {
            _elapsed += _lifeTimer.Interval;
            Invalidate(new Rectangle(0, Height - 4, Width, 4));
            if (_elapsed >= _duration)
            {
                _lifeTimer.Stop();
                StartClose();
            }
        }

        private void StartClose()
        {
            _closing = true;
            _fadeTimer.Start();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            bool hov = _closeRect.Contains(e.Location);
            if (hov != _closeHovered)
            {
                _closeHovered = hov;
                Cursor = hov ? Cursors.Hand : Cursors.Default;
                Invalidate(_closeRect);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && _closeRect.Contains(e.Location))
            {
                _lifeTimer.Stop();
                StartClose();
            }
        }

        private Color GetAccent() => _variant switch
        {
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            _                        => Color.FromArgb(13, 110, 253)
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            Color accent = GetAccent();
            using (var borderPen = new Pen(Color.FromArgb(222, 226, 230), 1f))
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

            // Header bar
            Rectangle headerRect = new Rectangle(1, 1, Width - 2, 30);
            using (var hb = new SolidBrush(Color.FromArgb(248, 249, 250)))
                g.FillRectangle(hb, headerRect);
            using (var div = new Pen(Color.FromArgb(233, 236, 239)))
                g.DrawLine(div, 1, 31, Width - 2, 31);

            using (var badgeBrush = new SolidBrush(accent))
                g.FillEllipse(badgeBrush, 12, 9, 12, 12);

            using (var titleFont = new Font("Segoe UI Semibold", 9f, FontStyle.Bold))
                TextRenderer.DrawText(g, _title, titleFont, new Rectangle(30, 1, Width - 65, 30), Color.FromArgb(33, 37, 41), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            _closeRect = new Rectangle(Width - 28, 4, 22, 22);
            using (var cp = new Pen(_closeHovered ? Color.Black : Color.FromArgb(108, 117, 125), 1.4f))
            {
                int cx = _closeRect.X + 11, cy = _closeRect.Y + 11;
                g.DrawLine(cp, cx - 4, cy - 4, cx + 4, cy + 4);
                g.DrawLine(cp, cx + 4, cy - 4, cx - 4, cy + 4);
            }

            using (var msgFont = new Font("Segoe UI", 9f, FontStyle.Regular))
                TextRenderer.DrawText(g, _message, msgFont, new Rectangle(12, 36, Width - 24, Height - 44), Color.FromArgb(73, 80, 87), TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

            // Progress bar timer
            float ratio = Math.Clamp(1f - (_elapsed / (float)_duration), 0f, 1f);
            using (var pb = new SolidBrush(accent))
                g.FillRectangle(pb, 1, Height - 4, (int)((Width - 2) * ratio), 3);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _lifeTimer.Dispose();
                _fadeTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
