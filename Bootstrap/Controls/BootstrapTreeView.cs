using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Bootstrap;

namespace Bootstrap.Controls
{
    public class BootstrapTreeNode
    {
        private bool _isExpanded = true;
        private bool _isChecked;

        public string Text { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public Image? Icon { get; set; }
        public Image? ExpandedIcon { get; set; }
        public string BadgeText { get; set; } = string.Empty;
        public BootstrapVariant BadgeVariant { get; set; } = BootstrapVariant.Secondary;
        public object? Tag { get; set; }
        public BootstrapTreeNode? Parent { get; internal set; }
        public List<BootstrapTreeNode> Nodes { get; } = new();

        public bool IsExpanded
        {
            get => _isExpanded;
            set => _isExpanded = value;
        }

        public bool IsChecked
        {
            get => _isChecked;
            set => _isChecked = value;
        }

        public int Level
        {
            get
            {
                int lvl = 0;
                var p = Parent;
                while (p != null) { lvl++; p = p.Parent; }
                return lvl;
            }
        }

        public BootstrapTreeNode() { }
        public BootstrapTreeNode(string text, Image? icon = null)
        {
            Text = text;
            Icon = icon;
        }

        public BootstrapTreeNode AddChild(string text, Image? icon = null)
        {
            var child = new BootstrapTreeNode(text, icon) { Parent = this };
            Nodes.Add(child);
            return child;
        }

        public void ExpandAll()
        {
            IsExpanded = true;
            foreach (var n in Nodes) n.ExpandAll();
        }

        public void CollapseAll()
        {
            IsExpanded = false;
            foreach (var n in Nodes) n.CollapseAll();
        }
    }

    public class BootstrapTreeNodeEventArgs : EventArgs
    {
        public BootstrapTreeNode Node { get; }
        public BootstrapTreeNodeEventArgs(BootstrapTreeNode node) => Node = node;
    }

    [ToolboxItem(true)]
    [DefaultEvent("AfterSelect")]
    public class BootstrapTreeView : Control
    {
        private readonly VScrollBar _vScroll;
        private readonly List<BootstrapTreeNode> _nodes = new();
        private readonly List<(BootstrapTreeNode Node, Rectangle RowRect, Rectangle ExpanderRect, Rectangle CheckRect)> _visibleRows = new();

        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _itemHeight = 36;
        private int _indentWidth = 22;
        private int _borderRadius = 6;
        private bool _showCheckBoxes;
        private bool _showLines;
        private bool _showBorder = true;
        private bool _fullRowSelect = true;
        private bool _softSelection = false;
        private Color _borderColor = Color.FromArgb(222, 226, 230);

        private BootstrapTreeNode? _selectedNode;
        private BootstrapTreeNode? _hoveredNode;
        private int _hoveredPart; // 0 = row, 1 = expander, 2 = checkbox

        public BootstrapTreeView()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.Selectable,
                true);

            BackColor = Color.White;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Padding = new Padding(8);
            Size = new Size(260, 320);

            _vScroll = new VScrollBar
            {
                Dock = DockStyle.Right,
                Visible = false
            };
            _vScroll.Scroll += (s, e) => Invalidate();
            Controls.Add(_vScroll);
        }

        public event EventHandler<BootstrapTreeNodeEventArgs>? AfterSelect;
        public event EventHandler<BootstrapTreeNodeEventArgs>? AfterCheck;
        public event EventHandler<BootstrapTreeNodeEventArgs>? NodeDoubleClick;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<BootstrapTreeNode> Nodes => _nodes;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BootstrapTreeNode? SelectedNode
        {
            get => _selectedNode;
            set
            {
                if (ReferenceEquals(_selectedNode, value)) return;
                _selectedNode = value;
                Invalidate();
                if (_selectedNode != null)
                    AfterSelect?.Invoke(this, new BootstrapTreeNodeEventArgs(_selectedNode));
            }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant
        {
            get => _variant;
            set { _variant = value; Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(36)]
        public int ItemHeight
        {
            get => _itemHeight;
            set { _itemHeight = Math.Clamp(value, 24, 60); RebuildVisibleRows(); Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(22)]
        public int IndentWidth
        {
            get => _indentWidth;
            set { _indentWidth = Math.Clamp(value, 12, 48); Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool ShowCheckBoxes
        {
            get => _showCheckBoxes;
            set { _showCheckBoxes = value; RebuildVisibleRows(); Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool ShowLines
        {
            get => _showLines;
            set { _showLines = value; Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowBorder
        {
            get => _showBorder;
            set { _showBorder = value; Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool FullRowSelect
        {
            get => _fullRowSelect;
            set { _fullRowSelect = value; Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool SoftSelection
        {
            get => _softSelection;
            set { _softSelection = value; Invalidate(); }
        }

        [Category("Bootstrap TreeView")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(typeof(Color), "222, 226, 230")]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public BootstrapTreeNode AddRootNode(string text, Image? icon = null)
        {
            var node = new BootstrapTreeNode(text, icon);
            _nodes.Add(node);
            RefreshTree();
            return node;
        }

        public void ExpandAll()
        {
            foreach (var n in _nodes) n.ExpandAll();
            RefreshTree();
        }

        public void CollapseAll()
        {
            foreach (var n in _nodes) n.CollapseAll();
            RefreshTree();
        }

        public void RefreshTree()
        {
            FixParentLinks(_nodes, null);
            RebuildVisibleRows();
            Invalidate();
        }

        private static void FixParentLinks(List<BootstrapTreeNode> list, BootstrapTreeNode? parent)
        {
            foreach (var n in list)
            {
                n.Parent = parent;
                if (n.Nodes.Count > 0) FixParentLinks(n.Nodes, n);
            }
        }

        private void RebuildVisibleRows()
        {
            if (_vScroll == null) return;

            _visibleRows.Clear();
            var flat = new List<BootstrapTreeNode>();
            CollectVisible(_nodes, flat);

            int totalHeight = flat.Count * (_itemHeight + 2) + Padding.Vertical;
            int viewHeight = Math.Max(1, Height);

            if (totalHeight > viewHeight)
            {
                _vScroll.Visible = true;
                _vScroll.Maximum = totalHeight;
                _vScroll.LargeChange = viewHeight;
                _vScroll.SmallChange = _itemHeight;
                if (_vScroll.Value > _vScroll.Maximum - _vScroll.LargeChange)
                    _vScroll.Value = Math.Max(0, _vScroll.Maximum - _vScroll.LargeChange);
            }
            else
            {
                _vScroll.Visible = false;
                _vScroll.Value = 0;
            }

            int scrollOffset = _vScroll.Visible ? _vScroll.Value : 0;
            int contentWidth = Width - Padding.Horizontal - (_vScroll.Visible ? _vScroll.Width : 0);

            for (int i = 0; i < flat.Count; i++)
            {
                var node = flat[i];
                int y = Padding.Top + i * (_itemHeight + 2) - scrollOffset;
                Rectangle rowRect = new Rectangle(Padding.Left, y, Math.Max(20, contentWidth), _itemHeight);

                int x = rowRect.X + 8 + (node.Level * _indentWidth);
                Rectangle expRect = node.Nodes.Count > 0
                    ? new Rectangle(x, y + (_itemHeight - 18) / 2, 18, 18)
                    : Rectangle.Empty;
                x += 22;

                Rectangle chkRect = _showCheckBoxes
                    ? new Rectangle(x, y + (_itemHeight - 16) / 2, 16, 16)
                    : Rectangle.Empty;

                _visibleRows.Add((node, rowRect, expRect, chkRect));
            }
        }

        private static void CollectVisible(List<BootstrapTreeNode> source, List<BootstrapTreeNode> target)
        {
            foreach (var n in source)
            {
                target.Add(n);
                if (n.IsExpanded && n.Nodes.Count > 0)
                    CollectVisible(n.Nodes, target);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            RebuildVisibleRows();
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (_vScroll.Visible)
            {
                int next = _vScroll.Value - (e.Delta / 120) * (_itemHeight * 2);
                int maxVal = Math.Max(0, _vScroll.Maximum - _vScroll.LargeChange);
                _vScroll.Value = Math.Clamp(next, 0, maxVal);
                RebuildVisibleRows();
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            BootstrapTreeNode? foundNode = null;
            int part = 0;

            foreach (var row in _visibleRows)
            {
                if (row.RowRect.Contains(e.Location))
                {
                    foundNode = row.Node;
                    if (!row.ExpanderRect.IsEmpty && row.ExpanderRect.Contains(e.Location)) part = 1;
                    else if (!row.CheckRect.IsEmpty && row.CheckRect.Contains(e.Location)) part = 2;
                    else part = 0;
                    break;
                }
            }

            Cursor = foundNode != null ? Cursors.Hand : Cursors.Default;
            if (!ReferenceEquals(foundNode, _hoveredNode) || part != _hoveredPart)
            {
                _hoveredNode = foundNode;
                _hoveredPart = part;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredNode != null)
            {
                _hoveredNode = null;
                _hoveredPart = 0;
                Invalidate();
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button != MouseButtons.Left || _hoveredNode == null) return;

            if (_hoveredPart == 1 && _hoveredNode.Nodes.Count > 0)
            {
                _hoveredNode.IsExpanded = !_hoveredNode.IsExpanded;
                RebuildVisibleRows();
                Invalidate();
                return;
            }

            if (_hoveredPart == 2 && _showCheckBoxes)
            {
                _hoveredNode.IsChecked = !_hoveredNode.IsChecked;
                Invalidate();
                AfterCheck?.Invoke(this, new BootstrapTreeNodeEventArgs(_hoveredNode));
                return;
            }

            SelectedNode = _hoveredNode;
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.Button == MouseButtons.Left && _hoveredNode != null && _hoveredPart == 0)
            {
                if (_hoveredNode.Nodes.Count > 0)
                {
                    _hoveredNode.IsExpanded = !_hoveredNode.IsExpanded;
                    RebuildVisibleRows();
                    Invalidate();
                }
                NodeDoubleClick?.Invoke(this, new BootstrapTreeNodeEventArgs(_hoveredNode));
            }
        }

        private static Color GetVariantColor(BootstrapVariant v) => v switch
        {
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            BootstrapVariant.Light     => Color.FromArgb(248, 249, 250),
            _                          => Color.FromArgb(13, 110, 253)
        };

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_visibleRows.Count == 0 && _nodes.Count > 0) RebuildVisibleRows();

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.Clear(BackColor);

            Color accent = GetVariantColor(_variant);
            Color hoverBg = Color.FromArgb(241, 243, 245);
            Color softBg = Color.FromArgb(28, accent);

            foreach (var (node, rowRect, expRect, chkRect) in _visibleRows)
            {
                if (rowRect.Bottom < 0 || rowRect.Top > Height) continue;

                bool isSelected = ReferenceEquals(node, _selectedNode);
                bool isHovered = ReferenceEquals(node, _hoveredNode);

                // Row background
                if (isSelected)
                {
                    Color selBg = _softSelection ? softBg : accent;
                    using GraphicsPath p = CreateRoundedPath(rowRect, _borderRadius);
                    using var b = new SolidBrush(selBg);
                    g.FillPath(b, p);
                }
                else if (isHovered)
                {
                    using GraphicsPath p = CreateRoundedPath(rowRect, _borderRadius);
                    using var b = new SolidBrush(hoverBg);
                    g.FillPath(b, p);
                }

                Color fg = (isSelected && !_softSelection)
                    ? ((_variant == BootstrapVariant.Warning || _variant == BootstrapVariant.Info || _variant == BootstrapVariant.Light) ? Color.FromArgb(33, 37, 41) : Color.White)
                    : (isSelected && _softSelection ? accent : ForeColor);

                // Hierarchy Guide Lines
                if (_showLines && node.Level > 0)
                {
                    using var linePen = new Pen(isSelected && !_softSelection ? Color.FromArgb(120, fg) : Color.FromArgb(222, 226, 230), 1f);
                    int lineX = rowRect.X + 8 + ((node.Level - 1) * _indentWidth) + 9;
                    int midY = rowRect.Y + rowRect.Height / 2;
                    g.DrawLine(linePen, lineX, rowRect.Top, lineX, midY);
                    g.DrawLine(linePen, lineX, midY, lineX + 10, midY);
                }

                // Expander Chevron
                if (!expRect.IsEmpty)
                {
                    Color chevColor = (isSelected && !_softSelection) ? fg : Color.FromArgb(108, 117, 125);
                    using var chevPen = new Pen(chevColor, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                    int cx = expRect.X + expRect.Width / 2;
                    int cy = expRect.Y + expRect.Height / 2;
                    if (node.IsExpanded)
                    {
                        g.DrawLine(chevPen, cx - 4, cy - 2, cx, cy + 2);
                        g.DrawLine(chevPen, cx, cy + 2, cx + 4, cy - 2);
                    }
                    else
                    {
                        g.DrawLine(chevPen, cx - 2, cy - 4, cx + 2, cy);
                        g.DrawLine(chevPen, cx + 2, cy, cx - 2, cy + 4);
                    }
                }

                int contentX = rowRect.X + 8 + (node.Level * _indentWidth) + 22;

                // Checkbox
                if (_showCheckBoxes && !chkRect.IsEmpty)
                {
                    using GraphicsPath cp = CreateRoundedPath(chkRect, 4);
                    if (node.IsChecked)
                    {
                        Color chkFill = (isSelected && !_softSelection) ? Color.White : accent;
                        Color chkTick = (isSelected && !_softSelection) ? accent : Color.White;
                        using var cb = new SolidBrush(chkFill);
                        g.FillPath(cb, cp);
                        using var cpen = new Pen(chkTick, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                        g.DrawLines(cpen, new[]
                        {
                            new PointF(chkRect.X + 3.5f, chkRect.Y + 8.5f),
                            new PointF(chkRect.X + 6.5f, chkRect.Y + 11.5f),
                            new PointF(chkRect.X + 12.5f, chkRect.Y + 4.5f)
                        });
                    }
                    else
                    {
                        using var cb = new SolidBrush(Color.White);
                        g.FillPath(cb, cp);
                        using var cpen = new Pen(Color.FromArgb(206, 212, 218), 1.2f);
                        g.DrawPath(cpen, cp);
                    }
                    contentX += 22;
                }

                // Node Icon
                Image? activeIcon = (node.IsExpanded && node.ExpandedIcon != null) ? node.ExpandedIcon : node.Icon;
                if (activeIcon != null)
                {
                    g.DrawImage(activeIcon, new Rectangle(contentX, rowRect.Y + (_itemHeight - 16) / 2, 16, 16));
                    contentX += 22;
                }

                // Right Badge
                int rightLimit = rowRect.Right - 8;
                if (!string.IsNullOrEmpty(node.BadgeText))
                {
                    using var bf = new Font(Font.FontFamily, 7.75f, FontStyle.Bold);
                    Size bs = TextRenderer.MeasureText(node.BadgeText, bf);
                    int bw = bs.Width + 12;
                    int bh = bs.Height + 4;
                    Rectangle br = new Rectangle(rightLimit - bw, rowRect.Y + (_itemHeight - bh) / 2, bw, bh);

                    Color bBg = (isSelected && !_softSelection) ? Color.FromArgb(45, Color.White) : GetVariantColor(node.BadgeVariant);
                    Color bFg = (isSelected && !_softSelection)
                        ? fg
                        : ((node.BadgeVariant == BootstrapVariant.Warning || node.BadgeVariant == BootstrapVariant.Info || node.BadgeVariant == BootstrapVariant.Light) ? Color.FromArgb(33, 37, 41) : Color.White);

                    using GraphicsPath bp = CreateRoundedPath(br, bh / 2f);
                    using var bb = new SolidBrush(bBg);
                    g.FillPath(bb, bp);
                    TextRenderer.DrawText(g, node.BadgeText, bf, br, bFg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                    rightLimit = br.Left - 8;
                }

                // Node Text
                Rectangle textRect = new Rectangle(contentX, rowRect.Y, Math.Max(10, rightLimit - contentX), _itemHeight);
                TextRenderer.DrawText(g, node.Text, Font, textRect, fg, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            if (_showBorder)
            {
                using var borderPen = new Pen(_borderColor, 1f);
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }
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
