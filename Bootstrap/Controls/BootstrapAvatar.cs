using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public enum BootstrapAvatarStatus
    {
        None,
        Online,
        Busy,
        Away,
        Offline
    }

    [ToolboxItem(true)]
    public class BootstrapAvatar : Control
    {
        private Image? _image;
        private string _initials = "BS";
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private BootstrapAvatarStatus _status = BootstrapAvatarStatus.None;
        private bool _isCircle = true;

        public BootstrapAvatar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            Font = new Font("Segoe UI Semibold", 12f, FontStyle.Bold);
            Size = new Size(48, 48);
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(null)]
        public Image? Image { get => _image; set { _image = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("BS")]
        public string Initials { get => _initials; set { _initials = value ?? "BS"; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapAvatarStatus.None)]
        public BootstrapAvatarStatus Status { get => _status; set { _status = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool IsCircle { get => _isCircle; set { _isCircle = value; Invalidate(); } }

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

        private Color GetBgColor() => _variant switch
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
            Color parentBg = ResolveParentBackColor();
            g.Clear(parentBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int size = Math.Min(Width, Height) - 2;
            RectangleF rect = new RectangleF(1f, 1f, size, size);

            using GraphicsPath path = new GraphicsPath();
            if (_isCircle)
            {
                path.AddEllipse(rect);
            }
            else
            {
                float d = 16f;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
            }

            g.SetClip(path);
            if (_image != null)
            {
                g.DrawImage(_image, rect);
            }
            else
            {
                using var b = new SolidBrush(GetBgColor());
                g.FillPath(b, path);
                Color fg = (_variant == BootstrapVariant.Warning || _variant == BootstrapVariant.Info) ? Color.FromArgb(33, 37, 41) : Color.White;
                TextRenderer.DrawText(g, _initials, Font, Rectangle.Round(rect), fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            g.ResetClip();

            if (_status != BootstrapAvatarStatus.None)
            {
                Color dotColor = _status switch
                {
                    BootstrapAvatarStatus.Online => Color.FromArgb(25, 135, 84),
                    BootstrapAvatarStatus.Busy   => Color.FromArgb(220, 53, 69),
                    BootstrapAvatarStatus.Away   => Color.FromArgb(255, 193, 7),
                    _                            => Color.FromArgb(108, 117, 125)
                };
                float dotSize = Math.Max(10f, size * 0.26f);
                RectangleF dotRect = new RectangleF(rect.Right - dotSize, rect.Bottom - dotSize, dotSize, dotSize);
                using var ringBrush = new SolidBrush(parentBg);
                g.FillEllipse(ringBrush, RectangleF.Inflate(dotRect, 2f, 2f));
                using var dotBrush = new SolidBrush(dotColor);
                g.FillEllipse(dotBrush, dotRect);
            }
        }
    }
}
