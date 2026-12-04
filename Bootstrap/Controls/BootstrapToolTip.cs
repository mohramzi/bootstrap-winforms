using System.ComponentModel;
using System.Drawing.Drawing2D;
using Bootstrap;

namespace Bootstrap.Controls
{
    public enum BootstrapTooltipPlacement
    {
        Top,
        Bottom,
        Left,
        Right
    }

    [ToolboxItem(true)]
    [ProvideProperty("BootstrapTooltip", typeof(Control))]
    public class BootstrapToolTip : Component, IExtenderProvider
    {
        private readonly Dictionary<Control, string> _tips = new();
        private readonly System.Windows.Forms.Timer _delayTimer;
        private readonly TooltipPopupForm _popup;
        private Control? _pendingControl;

        public BootstrapToolTip()
        {
            _popup = new TooltipPopupForm();
            _delayTimer = new System.Windows.Forms.Timer { Interval = 350 };
            _delayTimer.Tick += (s, e) =>
            {
                _delayTimer.Stop();
                if (_pendingControl != null && _tips.TryGetValue(_pendingControl, out string? text) && !string.IsNullOrEmpty(text))
                {
                    _popup.ShowTip(_pendingControl, text, Variant, Placement, BorderRadius);
                }
            };
        }

        [Category("Bootstrap")]
        [DefaultValue(BootstrapVariant.Dark)]
        public BootstrapVariant Variant { get; set; } = BootstrapVariant.Dark;

        [Category("Bootstrap")]
        [DefaultValue(BootstrapTooltipPlacement.Top)]
        public BootstrapTooltipPlacement Placement { get; set; } = BootstrapTooltipPlacement.Top;

        [Category("Bootstrap")]
        [DefaultValue(6)]
        public int BorderRadius { get; set; } = 6;

        [Category("Bootstrap")]
        [DefaultValue(350)]
        public int InitialDelay
        {
            get => _delayTimer.Interval;
            set => _delayTimer.Interval = Math.Max(50, value);
        }

        public bool CanExtend(object extendee) => extendee is Control and not Form;

        [Category("Bootstrap")]
        [Description("Teks tooltip bergaya Bootstrap 5.")]
        [DefaultValue("")]
        public string GetBootstrapTooltip(Control control)
        {
            return _tips.TryGetValue(control, out string? val) ? val : string.Empty;
        }

        public void SetBootstrapTooltip(Control control, string? value)
        {
            if (control == null) return;

            if (string.IsNullOrWhiteSpace(value))
            {
                if (_tips.Remove(control))
                {
                    control.MouseEnter -= Control_MouseEnter;
                    control.MouseLeave -= Control_MouseLeave;
                    control.MouseDown -= Control_MouseLeave;
                }
                return;
            }

            if (!_tips.ContainsKey(control))
            {
                control.MouseEnter += Control_MouseEnter;
                control.MouseLeave += Control_MouseLeave;
                control.MouseDown += Control_MouseLeave;
            }
            _tips[control] = value;
        }

        private void Control_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Control ctrl)
            {
                _pendingControl = ctrl;
                _delayTimer.Stop();
                _delayTimer.Start();
            }
        }

        private void Control_MouseLeave(object? sender, EventArgs e)
        {
            _delayTimer.Stop();
            _pendingControl = null;
            _popup.Hide();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _delayTimer.Stop();
                _delayTimer.Dispose();
                _popup.Dispose();
            }
            base.Dispose(disposing);
        }

        private sealed class TooltipPopupForm : Form
        {
            private string _text = string.Empty;
            private BootstrapVariant _variant = BootstrapVariant.Dark;
            private int _radius = 6;
            private readonly Font _tipFont = new("Segoe UI", 9f, FontStyle.Regular);

            public TooltipPopupForm()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                TopMost = true;
                DoubleBuffered = true;
            }

            protected override bool ShowWithoutActivation => true;

            public void ShowTip(Control target, string text, BootstrapVariant variant, BootstrapTooltipPlacement placement, int radius)
            {
                _text = text;
                _variant = variant;
                _radius = radius;

                Size textSize = TextRenderer.MeasureText(_text, _tipFont, new Size(260, 400), TextFormatFlags.WordBreak);
                int w = textSize.Width + 20;
                int h = textSize.Height + 12;
                Size = new Size(w, h);

                Point screenPos = target.PointToScreen(Point.Empty);
                int gap = 6;

                Point loc = placement switch
                {
                    BootstrapTooltipPlacement.Bottom => new Point(screenPos.X + (target.Width - w) / 2, screenPos.Y + target.Height + gap),
                    BootstrapTooltipPlacement.Left   => new Point(screenPos.X - w - gap, screenPos.Y + (target.Height - h) / 2),
                    BootstrapTooltipPlacement.Right  => new Point(screenPos.X + target.Width + gap, screenPos.Y + (target.Height - h) / 2),
                    _                                => new Point(screenPos.X + (target.Width - w) / 2, screenPos.Y - h - gap)
                };

                Rectangle screenBounds = Screen.FromControl(target).WorkingArea;
                loc.X = Math.Clamp(loc.X, screenBounds.Left + 4, Math.Max(screenBounds.Left + 4, screenBounds.Right - w - 4));
                loc.Y = Math.Clamp(loc.Y, screenBounds.Top + 4, Math.Max(screenBounds.Top + 4, screenBounds.Bottom - h - 4));

                using GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, w, h), _radius);
                Region = new Region(path);

                Location = loc;
                if (!Visible) Show();
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                (Color bg, Color fg) = _variant switch
                {
                    BootstrapVariant.Primary   => (Color.FromArgb(13, 110, 253), Color.White),
                    BootstrapVariant.Secondary => (Color.FromArgb(108, 117, 125), Color.White),
                    BootstrapVariant.Success   => (Color.FromArgb(25, 135, 84), Color.White),
                    BootstrapVariant.Danger    => (Color.FromArgb(220, 53, 69), Color.White),
                    BootstrapVariant.Warning   => (Color.FromArgb(255, 193, 7), Color.Black),
                    BootstrapVariant.Info      => (Color.FromArgb(13, 202, 240), Color.Black),
                    BootstrapVariant.Light     => (Color.FromArgb(248, 249, 250), Color.Black),
                    _                          => (Color.FromArgb(33, 37, 41), Color.White)
                };

                g.Clear(bg);
                TextRenderer.DrawText(
                    g,
                    _text,
                    _tipFont,
                    new Rectangle(10, 6, Width - 20, Height - 12),
                    fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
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
        }
    }
}
