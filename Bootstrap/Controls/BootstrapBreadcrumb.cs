using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BreadcrumbItemClickedEventArgs : EventArgs
    {
        public int Index { get; }
        public string Text { get; }
        public BreadcrumbItemClickedEventArgs(int index, string text) { Index = index; Text = text; }
    }

    [ToolboxItem(true)]
    public class BootstrapBreadcrumb : Control
    {
        private readonly ObservableCollection<string> _items = new();
        private string _separator = "/";
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _hoveredIndex = -1;
        private Rectangle[] _itemRects = Array.Empty<Rectangle>();

        public BootstrapBreadcrumb()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(233, 236, 239);
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Size = new Size(420, 38);
            _items.CollectionChanged += (s, e) => Invalidate();
        }

        public event EventHandler<BreadcrumbItemClickedEventArgs>? ItemClicked;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ObservableCollection<string> Items => _items;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("/")]
        public string Separator { get => _separator; set { _separator = string.IsNullOrEmpty(value) ? "/" : value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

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

        private Color GetLinkColor() => _variant switch
        {
            BootstrapVariant.Success => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger  => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Dark    => Color.FromArgb(33, 37, 41),
            _                        => Color.FromArgb(13, 110, 253)
        };

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int found = -1;
            for (int i = 0; i < _itemRects.Length - 1; i++)
            {
                if (_itemRects[i].Contains(e.Location)) { found = i; break; }
            }
            if (found != _hoveredIndex)
            {
                _hoveredIndex = found;
                Cursor = found >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && _hoveredIndex >= 0 && _hoveredIndex < _items.Count - 1)
            {
                ItemClicked?.Invoke(this, new BreadcrumbItemClickedEventArgs(_hoveredIndex, _items[_hoveredIndex]));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
            using (var path = new GraphicsPath())
            {
                float d = 12f;
                path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                using var bg = new SolidBrush(BackColor);
                g.FillPath(bg, path);
            }

            if (_items.Count == 0) return;

            _itemRects = new Rectangle[_items.Count];
            int x = 14;
            Color linkColor = GetLinkColor();
            Color mutedColor = Color.FromArgb(108, 117, 125);

            for (int i = 0; i < _items.Count; i++)
            {
                bool isLast = i == _items.Count - 1;
                string text = _items[i];
                Size ts = TextRenderer.MeasureText(text, Font, new Size(int.MaxValue, Height), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                Rectangle itemRect = new Rectangle(x, 0, ts.Width, Height);
                _itemRects[i] = itemRect;

                using Font drawFont = (!isLast && _hoveredIndex == i) ? new Font(Font, FontStyle.Underline) : new Font(Font, FontStyle.Regular);
                TextRenderer.DrawText(g, text, drawFont, itemRect, isLast ? mutedColor : linkColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                x += ts.Width + 6;

                if (!isLast)
                {
                    Size ss = TextRenderer.MeasureText(_separator, Font, new Size(int.MaxValue, Height), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                    TextRenderer.DrawText(g, _separator, Font, new Rectangle(x, 0, ss.Width, Height), mutedColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                    x += ss.Width + 6;
                }
            }
        }
    }
}
