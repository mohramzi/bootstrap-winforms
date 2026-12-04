using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapSelect : Control
    {
        private readonly ObservableCollection<object> _items = new();
        private readonly ToolStripDropDown _dropDown;
        private readonly ListBox _listBox;
        private int _selectedIndex = -1;
        private string _placeholderText = "Pilih opsi...";
        private bool _allowClear;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private Color _borderColor = Color.FromArgb(222, 226, 230);
        private Rectangle _clearRect;

        public BootstrapSelect()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            Size = new Size(240, 38);

            _listBox = new ListBox
            {
                BorderStyle = BorderStyle.None,
                Font = Font,
                IntegralHeight = false,
                ItemHeight = 32,
                DrawMode = DrawMode.OwnerDrawFixed
            };
            _listBox.DrawItem += ListBox_DrawItem;
            _listBox.MouseClick += (s, e) =>
            {
                int idx = _listBox.IndexFromPoint(e.Location);
                if (idx >= 0) { SelectedIndex = idx; _dropDown.Close(); }
            };

            var host = new ToolStripControlHost(_listBox) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false };
            _dropDown = new ToolStripDropDown { Margin = Padding.Empty, Padding = Padding.Empty, AutoClose = true };
            _dropDown.Items.Add(host);

            _items.CollectionChanged += (s, e) => SyncListBox();
        }

        public event EventHandler? SelectedIndexChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ObservableCollection<object> Items => _items;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(-1)]
        public int SelectedIndex
        {
            get => _selectedIndex;
            set
            {
                int next = value >= 0 && value < _items.Count ? value : -1;
                if (_selectedIndex == next) return;
                _selectedIndex = next;
                Invalidate();
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Browsable(false)]
        public object? SelectedItem => _selectedIndex >= 0 && _selectedIndex < _items.Count ? _items[_selectedIndex] : null;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("Pilih opsi...")]
        public string PlaceholderText { get => _placeholderText; set { _placeholderText = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool AllowClear { get => _allowClear; set { _allowClear = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 1, 3); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        private void SyncListBox()
        {
            _listBox.BeginUpdate();
            _listBox.Items.Clear();
            foreach (var item in _items) _listBox.Items.Add(item);
            _listBox.EndUpdate();
        }

        private void ListBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= _listBox.Items.Count) return;
            bool selected = e.Index == _selectedIndex;
            bool hovered = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color bg = selected ? Color.FromArgb(13, 110, 253) : hovered ? Color.FromArgb(241, 243, 245) : Color.White;
            Color fg = selected ? Color.White : ForeColor;

            using (var b = new SolidBrush(bg)) e.Graphics.FillRectangle(b, e.Bounds);
            Rectangle tr = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, e.Bounds.Width - 24, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, _listBox.Items[e.Index]?.ToString() ?? string.Empty, Font, tr, fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button != MouseButtons.Left || !Enabled) return;
            if (_allowClear && _selectedIndex >= 0 && _clearRect.Contains(e.Location))
            {
                SelectedIndex = -1;
                return;
            }
            if (_dropDown.Visible) { _dropDown.Close(); return; }
            int count = Math.Min(8, Math.Max(1, _items.Count));
            _listBox.Size = new Size(Width - 4, count * 32 + 4);
            _dropDown.Items[0].Size = _listBox.Size;
            _dropDown.Show(this, new Point(2, Height + 2));
        }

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

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(ResolveParentBackColor());
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackColor());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF rect = new RectangleF(2.5f, 2.5f, Width - 5f, Height - 5f);
            Color border = (Focused || _dropDown.Visible) ? Color.FromArgb(134, 183, 254) : _borderColor;

            if (Focused || _dropDown.Visible)
            {
                using GraphicsPath rp = CreatePath(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), _borderRadius + 2);
                using var rb = new SolidBrush(Color.FromArgb(55, 13, 110, 253));
                g.FillPath(rb, rp);
            }

            using GraphicsPath path = CreatePath(rect, _borderRadius);
            using (var fb = new SolidBrush(Enabled ? Color.White : Color.FromArgb(233, 236, 239))) g.FillPath(fb, path);
            using (var bp = new Pen(border, _borderSize)) g.DrawPath(bp, path);

            int rightX = Width - 14;
            using (var arrowPen = new Pen(Color.FromArgb(108, 117, 125), 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                int cy = Height / 2;
                g.DrawLine(arrowPen, rightX - 8, cy - 2, rightX - 4, cy + 2);
                g.DrawLine(arrowPen, rightX - 4, cy + 2, rightX, cy - 2);
            }
            rightX -= 16;

            if (_allowClear && _selectedIndex >= 0)
            {
                _clearRect = new Rectangle(rightX - 16, (Height - 16) / 2, 16, 16);
                using var xPen = new Pen(Color.FromArgb(108, 117, 125), 1.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(xPen, _clearRect.X + 4, _clearRect.Y + 4, _clearRect.Right - 4, _clearRect.Bottom - 4);
                g.DrawLine(xPen, _clearRect.Right - 4, _clearRect.Y + 4, _clearRect.X + 4, _clearRect.Bottom - 4);
                rightX -= 22;
            }
            else _clearRect = Rectangle.Empty;

            string text = SelectedItem?.ToString() ?? _placeholderText;
            Color fg = SelectedItem == null ? Color.FromArgb(108, 117, 125) : ForeColor;
            Rectangle tr = new Rectangle(12, 2, Math.Max(10, rightX - 12), Height - 4);
            TextRenderer.DrawText(g, text, Font, tr, fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private static GraphicsPath CreatePath(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            if (rad <= 0) { p.AddRectangle(r); return p; }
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
