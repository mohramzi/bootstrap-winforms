using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class BootstrapMultiSelect : Control
    {
        private readonly ObservableCollection<object> _items = new();
        private readonly HashSet<int> _checkedIndices = new();
        private readonly ToolStripDropDown _dropDown;
        private readonly CheckedListBox _checkList;
        private string _placeholderText = "Pilih beberapa opsi...";
        private bool _showSearchBox = true;
        private bool _showSelectAll = true;
        private int _borderRadius = 6;
        private int _borderSize = 1;
        private Color _borderColor = Color.FromArgb(222, 226, 230);

        public BootstrapMultiSelect()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Cursor = Cursors.Hand;
            Size = new Size(260, 38);

            _checkList = new CheckedListBox { BorderStyle = BorderStyle.None, CheckOnClick = true, Font = Font };
            _checkList.ItemCheck += (s, e) =>
            {
                if (e.NewValue == CheckState.Checked) _checkedIndices.Add(e.Index);
                else _checkedIndices.Remove(e.Index);
                Invalidate();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            };

            var host = new ToolStripControlHost(_checkList) { Margin = Padding.Empty, Padding = Padding.Empty, AutoSize = false };
            _dropDown = new ToolStripDropDown { Margin = Padding.Empty, Padding = Padding.Empty, AutoClose = true };
            _dropDown.Items.Add(host);

            _items.CollectionChanged += (s, e) => SyncItems();
        }

        public event EventHandler? SelectionChanged;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ObservableCollection<object> Items => _items;

        [Browsable(false)]
        public IReadOnlyList<object> SelectedItems => _checkedIndices.OrderBy(i => i).Where(i => i >= 0 && i < _items.Count).Select(i => _items[i]).ToList();

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue("Pilih beberapa opsi...")]
        public string PlaceholderText { get => _placeholderText; set { _placeholderText = value ?? string.Empty; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowSearchBox { get => _showSearchBox; set => _showSearchBox = value; }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool ShowSelectAll { get => _showSelectAll; set => _showSelectAll = value; }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(1)]
        public int BorderSize { get => _borderSize; set { _borderSize = Math.Clamp(value, 1, 3); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        public void SetItemChecked(int index, bool value)
        {
            if (index < 0 || index >= _items.Count) return;
            if (value) _checkedIndices.Add(index);
            else _checkedIndices.Remove(index);
            if (index < _checkList.Items.Count) _checkList.SetItemChecked(index, value);
            Invalidate();
        }

        private void SyncItems()
        {
            _checkList.BeginUpdate();
            _checkList.Items.Clear();
            for (int i = 0; i < _items.Count; i++)
                _checkList.Items.Add(_items[i], _checkedIndices.Contains(i));
            _checkList.EndUpdate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button != MouseButtons.Left || !Enabled) return;
            if (_dropDown.Visible) { _dropDown.Close(); return; }
            int h = Math.Min(8, Math.Max(1, _items.Count)) * 28 + 8;
            _checkList.Size = new Size(Width - 4, h);
            _dropDown.Items[0].Size = _checkList.Size;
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

            var selected = SelectedItems;
            if (selected.Count == 0)
            {
                Rectangle tr = new Rectangle(12, 2, Math.Max(10, rightX - 12), Height - 4);
                TextRenderer.DrawText(g, _placeholderText, Font, tr, Color.FromArgb(108, 117, 125), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }
            else
            {
                int curX = 10;
                using var badgeFont = new Font("Segoe UI Semibold", 8.25f, FontStyle.Bold);
                for (int i = 0; i < selected.Count; i++)
                {
                    string label = selected[i]?.ToString() ?? "";
                    int bw = TextRenderer.MeasureText(label, badgeFont, new Size(200, 30), TextFormatFlags.NoPrefix).Width + 14;
                    if (curX + bw > rightX - 36 && i < selected.Count - 1)
                    {
                        string more = $"+{selected.Count - i}";
                        int mw = TextRenderer.MeasureText(more, badgeFont).Width + 12;
                        DrawPill(g, new Rectangle(curX, (Height - 22) / 2, mw, 22), more, badgeFont);
                        break;
                    }
                    if (curX + bw > rightX) break;
                    DrawPill(g, new Rectangle(curX, (Height - 22) / 2, bw, 22), label, badgeFont);
                    curX += bw + 6;
                }
            }
        }

        private static void DrawPill(Graphics g, Rectangle r, string text, Font font)
        {
            using GraphicsPath p = CreatePath(r, 4f);
            using (var b = new SolidBrush(Color.FromArgb(207, 226, 255))) g.FillPath(b, p);
            TextRenderer.DrawText(g, text, font, r, Color.FromArgb(8, 66, 152), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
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
