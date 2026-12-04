using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    public enum BootstrapTabStyle
    {
        Tabs,
        Pills,
        Underline
    }

    [ToolboxItem(true)]
    public class BootstrapTabControl : TabControl
    {
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private BootstrapTabStyle _tabStyle = BootstrapTabStyle.Underline;
        private int _hoveredTab = -1;
        private int _borderRadius = 6;

        public BootstrapTabControl()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            DrawMode = TabDrawMode.OwnerDrawFixed;
            SizeMode = TabSizeMode.Fixed;
            ItemSize = new Size(165, 38);
            Font = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            Padding = new Point(16, 6);
        }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapTabStyle.Underline)]
        public BootstrapTabStyle TabStyle { get => _tabStyle; set { _tabStyle = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        public void UpdateTabItemSizes()
        {
            if (TabCount == 0) return;
            int maxWidth = 110;
            using Font activeFont = new Font(Font, FontStyle.Bold);
            foreach (TabPage page in TabPages)
            {
                string title = page.Text ?? string.Empty;
                Size measured = TextRenderer.MeasureText(
                    title,
                    activeFont,
                    new Size(int.MaxValue, int.MaxValue),
                    TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine);
                int requiredWidth = measured.Width + 36;
                if (requiredWidth > maxWidth)
                {
                    maxWidth = requiredWidth;
                }
            }
            if (ItemSize.Width != maxWidth)
            {
                ItemSize = new Size(maxWidth, Math.Max(36, ItemSize.Height));
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (e.Control is TabPage page)
            {
                page.TextChanged += TabPage_TextChanged;
            }
            UpdateTabItemSizes();
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            if (e.Control is TabPage page)
            {
                page.TextChanged -= TabPage_TextChanged;
            }
            UpdateTabItemSizes();
        }

        private void TabPage_TextChanged(object? sender, EventArgs e)
        {
            UpdateTabItemSizes();
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            UpdateTabItemSizes();
            Invalidate();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            UpdateTabItemSizes();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int idx = -1;
            for (int i = 0; i < TabCount; i++)
            {
                if (GetTabRect(i).Contains(e.Location))
                {
                    idx = i;
                    break;
                }
            }
            if (idx != _hoveredTab)
            {
                _hoveredTab = idx;
                Cursor = _hoveredTab >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredTab != -1)
            {
                _hoveredTab = -1;
                Cursor = Cursors.Default;
                Invalidate();
            }
        }

        private Color GetAccentColor() => _variant switch
        {
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            _                        => Color.FromArgb(13, 110, 253)
        };

        private Color ResolveParentBackColor()
        {
            Control? current = Parent;
            while (current != null)
            {
                if (current.BackColor != Color.Transparent && current.BackColor.A == 255)
                {
                    return current.BackColor;
                }
                current = current.Parent;
            }
            return Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            pevent.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color accent = GetAccentColor();
            Color borderGray = Color.FromArgb(222, 226, 230);

            if (TabCount > 0)
            {
                Rectangle firstRect = GetTabRect(0);
                int lineY = firstRect.Bottom;
                if (_tabStyle is BootstrapTabStyle.Tabs or BootstrapTabStyle.Underline)
                {
                    using var baseLinePen = new Pen(borderGray, 1f);
                    g.DrawLine(baseLinePen, 0, lineY, Width, lineY);
                }
            }

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle rect = GetTabRect(i);
                bool isSelected = SelectedIndex == i;
                bool isHovered = _hoveredTab == i;
                string title = TabPages[i].Text ?? string.Empty;

                if (_tabStyle == BootstrapTabStyle.Pills)
                {
                    Rectangle pillRect = Rectangle.Inflate(rect, -3, -3);
                    if (isSelected)
                    {
                        using GraphicsPath p = CreateRoundedPath(pillRect, _borderRadius);
                        using var b = new SolidBrush(accent);
                        g.FillPath(b, p);
                    }
                    else if (isHovered)
                    {
                        using GraphicsPath p = CreateRoundedPath(pillRect, _borderRadius);
                        using var b = new SolidBrush(Color.FromArgb(233, 236, 239));
                        g.FillPath(b, p);
                    }

                    Color fg = isSelected
                        ? (_variant == BootstrapVariant.Warning || _variant == BootstrapVariant.Info ? Color.FromArgb(33, 37, 41) : Color.White)
                        : (isHovered ? accent : Color.FromArgb(73, 80, 87));

                    using Font f = new Font(Font, isSelected ? FontStyle.Bold : FontStyle.Regular);
                    TextRenderer.DrawText(g, title, f, pillRect, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                }
                else if (_tabStyle == BootstrapTabStyle.Tabs)
                {
                    Rectangle tabRect = new Rectangle(rect.X + 1, rect.Y + 2, rect.Width - 2, rect.Height - 1);
                    if (isSelected)
                    {
                        using GraphicsPath p = CreateTopRoundedPath(tabRect, _borderRadius);
                        using (var b = new SolidBrush(Color.White)) g.FillPath(b, p);
                        using (var pen = new Pen(borderGray, 1f)) g.DrawPath(pen, p);
                        using (var coverPen = new Pen(Color.White, 2f)) g.DrawLine(coverPen, tabRect.Left + 1, tabRect.Bottom, tabRect.Right - 1, tabRect.Bottom);
                    }
                    else if (isHovered)
                    {
                        using GraphicsPath p = CreateTopRoundedPath(tabRect, _borderRadius);
                        using var pen = new Pen(Color.FromArgb(233, 236, 239), 1f);
                        g.DrawPath(pen, p);
                    }

                    Color fg = isSelected ? Color.FromArgb(33, 37, 41) : accent;
                    using Font f = new Font(Font, isSelected ? FontStyle.Bold : FontStyle.Regular);
                    TextRenderer.DrawText(g, title, f, tabRect, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                }
                else
                {
                    Color fg = isSelected ? accent : (isHovered ? Color.FromArgb(33, 37, 41) : Color.FromArgb(108, 117, 125));
                    using Font f = new Font(Font, isSelected ? FontStyle.Bold : FontStyle.Regular);
                    TextRenderer.DrawText(g, title, f, rect, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

                    if (isSelected)
                    {
                        using var barBrush = new SolidBrush(accent);
                        g.FillRectangle(barBrush, rect.X + 6, rect.Bottom - 3, Math.Max(8, rect.Width - 12), 3);
                    }
                    else if (isHovered)
                    {
                        using var barBrush = new SolidBrush(Color.FromArgb(206, 212, 218));
                        g.FillRectangle(barBrush, rect.X + 6, rect.Bottom - 2, Math.Max(8, rect.Width - 12), 2);
                    }
                }
            }
        }

        private static GraphicsPath CreateRoundedPath(Rectangle rect, float radius)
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

        private static GraphicsPath CreateTopRoundedPath(Rectangle rect, float radius)
        {
            var path = new GraphicsPath();
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            if (r <= 0f) { path.AddRectangle(rect); return path; }
            float d = r * 2f;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }
    }
}
