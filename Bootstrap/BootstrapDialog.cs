using System.Drawing.Drawing2D;
using Bootstrap;

namespace Bootstrap.Controls
{
    public enum BootstrapDialogType
    {
        Information,
        Success,
        Warning,
        Danger,
        Question
    }

    public enum BootstrapDialogButtons
    {
        OK,
        OKCancel,
        YesNo,
        YesNoCancel,
        RetryCancel
    }

    public sealed class BootstrapDialog : Form
    {
        private readonly BootstrapDialogType _type;
        private readonly BootstrapDialogButtons _buttons;
        private readonly string _title;
        private readonly string _message;
        private readonly int _borderRadius = 10;

        private Point _dragStart;
        private bool _isDragging;

        private BootstrapDialog(string message, string title, BootstrapDialogType type, BootstrapDialogButtons buttons)
        {
            _message = message;
            _title = title;
            _type = type;
            _buttons = buttons;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            ShowInTaskbar = false;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            DoubleBuffered = true;
            KeyPreview = true;

            BuildLayout();
        }

        public static DialogResult Show(
            string message,
            string title = "Informasi",
            BootstrapDialogType type = BootstrapDialogType.Information,
            BootstrapDialogButtons buttons = BootstrapDialogButtons.OK,
            IWin32Window? owner = null)
        {
            using var dlg = new BootstrapDialog(message, title, type, buttons);
            if (owner == null)
            {
                dlg.StartPosition = FormStartPosition.CenterScreen;
                return dlg.ShowDialog();
            }
            return dlg.ShowDialog(owner);
        }

        private void BuildLayout()
        {
            int dialogWidth = 430;
            int padding = 24;
            int iconSize = 42;
            int iconGap = 16;
            int textX = padding + iconSize + iconGap;
            int textWidth = dialogWidth - textX - padding;

            using var titleFont = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold);
            using var msgFont = new Font("Segoe UI", 9.75f, FontStyle.Regular);

            Size titleSize = TextRenderer.MeasureText(
                _title,
                titleFont,
                new Size(textWidth, 200),
                TextFormatFlags.WordBreak);

            Size msgSize = TextRenderer.MeasureText(
                _message,
                msgFont,
                new Size(textWidth, 1000),
                TextFormatFlags.WordBreak);

            int contentHeight = Math.Max(iconSize, titleSize.Height + 6 + msgSize.Height);
            int bodyHeight = padding + contentHeight + padding;
            int footerHeight = 64;

            ClientSize = new Size(dialogWidth, bodyHeight + footerHeight);
            UpdateRoundedRegion();

            var bodyPanel = new Panel
            {
                Location = new Point(1, 1),
                Size = new Size(dialogWidth - 2, bodyHeight - 1),
                BackColor = Color.White
            };
            bodyPanel.Paint += BodyPanel_Paint;
            bodyPanel.MouseDown += Drag_MouseDown;
            bodyPanel.MouseMove += Drag_MouseMove;
            bodyPanel.MouseUp += Drag_MouseUp;

            var closeLabel = new Label
            {
                Text = "✕",
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                ForeColor = Color.FromArgb(108, 117, 125),
                BackColor = Color.Transparent,
                AutoSize = false,
                Size = new Size(32, 32),
                Location = new Point(dialogWidth - 38, 6),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            closeLabel.MouseEnter += (s, e) => closeLabel.ForeColor = Color.FromArgb(33, 37, 41);
            closeLabel.MouseLeave += (s, e) => closeLabel.ForeColor = Color.FromArgb(108, 117, 125);
            closeLabel.Click += (s, e) =>
            {
                DialogResult = GetCancelResult();
                Close();
            };
            bodyPanel.Controls.Add(closeLabel);

            var lblTitle = new Label
            {
                Text = _title,
                Font = new Font("Segoe UI Semibold", 11.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 37, 41),
                BackColor = Color.Transparent,
                Location = new Point(textX, padding - 2),
                Size = new Size(textWidth - 20, titleSize.Height + 2)
            };
            lblTitle.MouseDown += Drag_MouseDown;
            lblTitle.MouseMove += Drag_MouseMove;
            lblTitle.MouseUp += Drag_MouseUp;
            bodyPanel.Controls.Add(lblTitle);

            var lblMessage = new Label
            {
                Text = _message,
                Font = new Font("Segoe UI", 9.75f, FontStyle.Regular),
                ForeColor = Color.FromArgb(73, 80, 87),
                BackColor = Color.Transparent,
                Location = new Point(textX, lblTitle.Bottom + 6),
                Size = new Size(textWidth, msgSize.Height + 4)
            };
            lblMessage.MouseDown += Drag_MouseDown;
            lblMessage.MouseMove += Drag_MouseMove;
            lblMessage.MouseUp += Drag_MouseUp;
            bodyPanel.Controls.Add(lblMessage);

            var footerPanel = new Panel
            {
                Location = new Point(1, bodyHeight),
                Size = new Size(dialogWidth - 2, footerHeight - 1),
                BackColor = Color.FromArgb(248, 249, 250)
            };
            footerPanel.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(222, 226, 230));
                e.Graphics.DrawLine(pen, 0, 0, footerPanel.Width, 0);
            };

            AddFooterButtons(footerPanel);

            Controls.Add(bodyPanel);
            Controls.Add(footerPanel);
        }

        private void AddFooterButtons(Panel footer)
        {
            BootstrapVariant primaryVariant = _type switch
            {
                BootstrapDialogType.Danger => BootstrapVariant.Danger,
                BootstrapDialogType.Success => BootstrapVariant.Success,
                BootstrapDialogType.Warning => BootstrapVariant.Warning,
                _ => BootstrapVariant.Primary
            };

            var btnSpecs = new List<(string Text, DialogResult Result, BootstrapVariant Variant, bool IsOutline, bool IsDefault)>();

            switch (_buttons)
            {
                case BootstrapDialogButtons.OK:
                    btnSpecs.Add(("OK", DialogResult.OK, primaryVariant, false, true));
                    break;

                case BootstrapDialogButtons.OKCancel:
                    btnSpecs.Add(("Batal", DialogResult.Cancel, BootstrapVariant.Secondary, true, false));
                    btnSpecs.Add(("OK", DialogResult.OK, primaryVariant, false, true));
                    break;

                case BootstrapDialogButtons.YesNo:
                    btnSpecs.Add(("Tidak", DialogResult.No, BootstrapVariant.Secondary, true, false));
                    btnSpecs.Add(("Ya", DialogResult.Yes, primaryVariant, false, true));
                    break;

                case BootstrapDialogButtons.YesNoCancel:
                    btnSpecs.Add(("Batal", DialogResult.Cancel, BootstrapVariant.Secondary, true, false));
                    btnSpecs.Add(("Tidak", DialogResult.No, BootstrapVariant.Secondary, true, false));
                    btnSpecs.Add(("Ya", DialogResult.Yes, primaryVariant, false, true));
                    break;

                case BootstrapDialogButtons.RetryCancel:
                    btnSpecs.Add(("Batal", DialogResult.Cancel, BootstrapVariant.Secondary, true, false));
                    btnSpecs.Add(("Coba Lagi", DialogResult.Retry, primaryVariant, false, true));
                    break;
            }

            int rightX = footer.Width - 20;
            int btnHeight = 36;
            int btnY = (footer.Height - btnHeight) / 2;
            int gap = 8;

            for (int i = btnSpecs.Count - 1; i >= 0; i--)
            {
                var spec = btnSpecs[i];
                int btnWidth = Math.Max(92, TextRenderer.MeasureText(spec.Text, Font).Width + 32);
                rightX -= btnWidth;

                var btn = new BootstrapButton
                {
                    Text = spec.Text,
                    Variant = spec.Variant,
                    IsOutline = spec.IsOutline,
                    DialogResult = spec.Result,
                    Size = new Size(btnWidth, btnHeight),
                    Location = new Point(rightX, btnY),
                    BorderRadius = 6
                };

                btn.Click += (s, e) =>
                {
                    DialogResult = spec.Result;
                    Close();
                };

                footer.Controls.Add(btn);

                if (spec.IsDefault)
                {
                    AcceptButton = btn;
                }

                rightX -= gap;
            }
        }

        private DialogResult GetCancelResult() => _buttons switch
        {
            BootstrapDialogButtons.OK => DialogResult.OK,
            BootstrapDialogButtons.YesNo => DialogResult.No,
            _ => DialogResult.Cancel
        };

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = GetCancelResult();
                Close();
            }
        }

        private void BodyPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle iconRect = new Rectangle(24, 24, 42, 42);
            (Color bgColor, Color fgColor) = _type switch
            {
                BootstrapDialogType.Success => (Color.FromArgb(209, 231, 221), Color.FromArgb(25, 135, 84)),
                BootstrapDialogType.Warning => (Color.FromArgb(255, 243, 205), Color.FromArgb(153, 116, 4)),
                BootstrapDialogType.Danger => (Color.FromArgb(248, 215, 218), Color.FromArgb(220, 53, 69)),
                BootstrapDialogType.Question => (Color.FromArgb(207, 226, 255), Color.FromArgb(13, 110, 253)),
                _ => (Color.FromArgb(207, 244, 252), Color.FromArgb(13, 110, 253))
            };

            using (var circleBrush = new SolidBrush(bgColor))
            {
                g.FillEllipse(circleBrush, iconRect);
            }

            using var iconPen = new Pen(fgColor, 2.5f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            float cx = iconRect.X + iconRect.Width / 2f;
            float cy = iconRect.Y + iconRect.Height / 2f;

            switch (_type)
            {
                case BootstrapDialogType.Success:
                    g.DrawLines(iconPen, new[]
                    {
                        new PointF(cx - 8f, cy + 0.5f),
                        new PointF(cx - 2.5f, cy + 6f),
                        new PointF(cx + 8.5f, cy - 5.5f)
                    });
                    break;

                case BootstrapDialogType.Danger:
                    g.DrawLine(iconPen, cx - 6.5f, cy - 6.5f, cx + 6.5f, cy + 6.5f);
                    g.DrawLine(iconPen, cx + 6.5f, cy - 6.5f, cx - 6.5f, cy + 6.5f);
                    break;

                case BootstrapDialogType.Warning:
                    g.DrawLine(iconPen, cx, cy - 7f, cx, cy + 2f);
                    using (var dotBrush = new SolidBrush(fgColor))
                        g.FillEllipse(dotBrush, cx - 1.6f, cy + 5.5f, 3.2f, 3.2f);
                    break;

                case BootstrapDialogType.Question:
                    using (var qFont = new Font("Segoe UI", 16f, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(
                            g,
                            "?",
                            qFont,
                            iconRect,
                            fgColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    }
                    break;

                case BootstrapDialogType.Information:
                default:
                    using (var dotBrush = new SolidBrush(fgColor))
                        g.FillEllipse(dotBrush, cx - 1.6f, cy - 8f, 3.2f, 3.2f);
                    g.DrawLine(iconPen, cx, cy - 2f, cx, cy + 7.5f);
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using GraphicsPath path = CreateRoundedPath(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), _borderRadius);
            using var borderPen = new Pen(Color.FromArgb(206, 212, 218), 1f);
            g.DrawPath(borderPen, path);
        }

        private void UpdateRoundedRegion()
        {
            using GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), _borderRadius);
            Region = new Region(path);
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            var path = new GraphicsPath();
            float d = radius * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Drag_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                _dragStart = Cursor.Position;
            }
        }

        private void Drag_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                Point current = Cursor.Position;
                Location = new Point(Location.X + (current.X - _dragStart.X), Location.Y + (current.Y - _dragStart.Y));
                _dragStart = current;
            }
        }

        private void Drag_MouseUp(object? sender, MouseEventArgs e)
        {
            _isDragging = false;
        }
    }
}
