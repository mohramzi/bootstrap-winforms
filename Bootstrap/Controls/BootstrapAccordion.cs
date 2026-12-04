using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace Bootstrap.Controls
{
    public class BootstrapAccordionItem
    {
        private string _title = "Accordion Item";
        private string _contentText = string.Empty;
        private bool _isExpanded;

        internal float CurrentContentHeight { get; set; }
        internal float ExpandProgress { get; set; }
        internal Rectangle HeaderBounds { get; set; }

        public event EventHandler? PropertyChanged;

        [Category("Bootstrap"), DefaultValue("Accordion Item")]
        public string Title
        {
            get => _title;
            set { _title = value ?? string.Empty; PropertyChanged?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Bootstrap"), DefaultValue("")]
        public string ContentText
        {
            get => _contentText;
            set { _contentText = value ?? string.Empty; PropertyChanged?.Invoke(this, EventArgs.Empty); }
        }

        [Category("Bootstrap"), DefaultValue(false)]
        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded == value) return;
                _isExpanded = value;
                PropertyChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    [ToolboxItem(true)]
    [DefaultEvent("ItemExpandedChanged")]
    public class BootstrapAccordion : Control
    {
        private readonly ObservableCollection<BootstrapAccordionItem> _items = new();
        private readonly System.Windows.Forms.Timer _animTimer;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private int _borderRadius = 6;
        private int _headerHeight = 44;
        private bool _alwaysOpen;
        private bool _smoothAnimation = true;
        private float _animationSpeed = 0.20f;
        private int _hoveredIndex = -1;
        private bool _initializedHeights;

        public BootstrapAccordion()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            ForeColor = Color.FromArgb(33, 37, 41);
            Font = new Font("Segoe UI", 9.75f, FontStyle.Regular);
            Size = new Size(380, 260);

            _items.CollectionChanged += Items_CollectionChanged;

            _animTimer = new System.Windows.Forms.Timer { Interval = 15 };
            _animTimer.Tick += AnimTimer_Tick;
        }

        public event EventHandler<int>? ItemExpandedChanged;

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ObservableCollection<BootstrapAccordionItem> Items => _items;

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant { get => _variant; set { _variant = value; Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(6)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = Math.Max(0, value); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(44)]
        public int HeaderHeight { get => _headerHeight; set { _headerHeight = Math.Clamp(value, 32, 72); Invalidate(); } }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false)]
        public bool AlwaysOpen { get => _alwaysOpen; set => _alwaysOpen = value; }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(true)]
        public bool SmoothAnimation { get => _smoothAnimation; set => _smoothAnimation = value; }

        [Category("Bootstrap"), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(0.16f)]
        public float AnimationSpeed
        {
            get => _animationSpeed;
            set => _animationSpeed = Math.Clamp(value, 0.05f, 0.6f);
        }

        private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (BootstrapAccordionItem item in e.NewItems)
                {
                    item.PropertyChanged += Item_PropertyChanged;
                    int targetH = item.IsExpanded ? MeasureContentHeight(item) : 0;
                    item.CurrentContentHeight = targetH;
                    item.ExpandProgress = item.IsExpanded ? 1f : 0f;
                }
            }
            if (e.OldItems != null)
            {
                foreach (BootstrapAccordionItem item in e.OldItems)
                    item.PropertyChanged -= Item_PropertyChanged;
            }
            StartAnimation();
            Invalidate();
        }

        private void Item_PropertyChanged(object? sender, EventArgs e)
        {
            if (sender is BootstrapAccordionItem changed && changed.IsExpanded && !_alwaysOpen)
            {
                foreach (var other in _items)
                {
                    if (!ReferenceEquals(other, changed) && other.IsExpanded)
                        other.IsExpanded = false;
                }
            }
            StartAnimation();
        }

        private void StartAnimation()
        {
            if (DesignMode || !_smoothAnimation)
            {
                foreach (var item in _items)
                {
                    item.CurrentContentHeight = item.IsExpanded ? MeasureContentHeight(item) : 0f;
                    item.ExpandProgress = item.IsExpanded ? 1f : 0f;
                }
                Invalidate();
                return;
            }

            if (!_animTimer.Enabled)
                _animTimer.Start();
        }

        private void AnimTimer_Tick(object? sender, EventArgs e)
        {
            bool anyMoving = false;
            foreach (var item in _items)
            {
                float targetH = item.IsExpanded ? MeasureContentHeight(item) : 0f;
                float targetP = item.IsExpanded ? 1f : 0f;

                float diffH = targetH - item.CurrentContentHeight;
                float diffP = targetP - item.ExpandProgress;

                if (Math.Abs(diffH) > 0.4f || Math.Abs(diffP) > 0.01f)
                {
                    item.CurrentContentHeight += diffH * _animationSpeed;
                    item.ExpandProgress += diffP * _animationSpeed;
                    anyMoving = true;
                }
                else
                {
                    item.CurrentContentHeight = targetH;
                    item.ExpandProgress = targetP;
                }
            }

            Invalidate();
            if (!anyMoving)
                _animTimer.Stop();
        }

        private int MeasureContentHeight(BootstrapAccordionItem item)
        {
            if (string.IsNullOrWhiteSpace(item.ContentText)) return 44;
            int textWidth = Math.Max(60, Width - 34);
            Size sz = TextRenderer.MeasureText(
                item.ContentText,
                Font,
                new Size(textWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            return Math.Max(44, sz.Height + 26);
        }

        private (Color ActiveBg, Color ActiveFg, Color FocusRing) GetTheme() => _variant switch
        {
            BootstrapVariant.Secondary => (Color.FromArgb(233, 236, 239), Color.FromArgb(33, 37, 41), Color.FromArgb(64, 108, 117, 125)),
            BootstrapVariant.Success   => (Color.FromArgb(209, 231, 221), Color.FromArgb(10, 54, 34), Color.FromArgb(64, 25, 135, 84)),
            BootstrapVariant.Danger    => (Color.FromArgb(248, 215, 218), Color.FromArgb(88, 21, 28), Color.FromArgb(64, 220, 53, 69)),
            BootstrapVariant.Warning   => (Color.FromArgb(255, 243, 205), Color.FromArgb(102, 77, 3), Color.FromArgb(64, 255, 193, 7)),
            BootstrapVariant.Info      => (Color.FromArgb(207, 244, 252), Color.FromArgb(5, 81, 96), Color.FromArgb(64, 13, 202, 240)),
            BootstrapVariant.Dark      => (Color.FromArgb(206, 212, 218), Color.FromArgb(20, 22, 25), Color.FromArgb(64, 33, 37, 41)),
            _                        => (Color.FromArgb(207, 226, 255), Color.FromArgb(5, 44, 101), Color.FromArgb(64, 13, 110, 253))
        };

        private Color ResolveParentBackground()
        {
            Control? p = Parent;
            while (p != null)
            {
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255)
                    return p.BackColor;
                p = p.Parent;
            }
            return Color.FromArgb(248, 249, 250);
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            using var b = new SolidBrush(ResolveParentBackground());
            pevent.Graphics.FillRectangle(b, ClientRectangle);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hov = -1;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].HeaderBounds.Contains(e.Location)) { hov = i; break; }
            }
            if (hov != _hoveredIndex)
            {
                _hoveredIndex = hov;
                Cursor = hov >= 0 ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredIndex != -1) { _hoveredIndex = -1; Invalidate(); }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left || _hoveredIndex < 0 || _hoveredIndex >= _items.Count) return;

            var target = _items[_hoveredIndex];
            bool nextState = !target.IsExpanded;
            if (nextState && !_alwaysOpen)
            {
                for (int i = 0; i < _items.Count; i++)
                {
                    if (i != _hoveredIndex && _items[i].IsExpanded)
                        _items[i].IsExpanded = false;
                }
            }
            target.IsExpanded = nextState;
            ItemExpandedChanged?.Invoke(this, _hoveredIndex);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            if (!_initializedHeights && _items.Count > 0)
            {
                foreach (var it in _items)
                {
                    it.CurrentContentHeight = it.IsExpanded ? MeasureContentHeight(it) : 0f;
                    it.ExpandProgress = it.IsExpanded ? 1f : 0f;
                }
                _initializedHeights = true;
            }

            Graphics g = e.Graphics;
            g.Clear(ResolveParentBackground());
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (_items.Count == 0) return;

            var (activeBg, activeFg, _) = GetTheme();
            Color borderColor = Color.FromArgb(222, 226, 230);

            float totalHeight = 0f;
            foreach (var it in _items)
                totalHeight += _headerHeight + it.CurrentContentHeight;

            RectangleF outerRect = new RectangleF(0.5f, 0.5f, Width - 1f, Math.Min(Height - 1f, Math.Max(_headerHeight, totalHeight)));
            using GraphicsPath outerPath = CreateRoundedPath(outerRect, _borderRadius);

            using (var bgBrush = new SolidBrush(Color.White))
                g.FillPath(bgBrush, outerPath);

            Region prevClip = g.Clip;
            g.SetClip(outerPath);

            float y = 0.5f;
            using var headerFont = new Font("Segoe UI Semibold", 9.75f, FontStyle.Bold);

            for (int i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                RectangleF headerRectF = new RectangleF(0.5f, y, Width - 1f, _headerHeight);
                item.HeaderBounds = Rectangle.Round(headerRectF);

                Color hBg = LerpColor(
                    _hoveredIndex == i ? Color.FromArgb(248, 249, 250) : Color.White,
                    activeBg,
                    item.ExpandProgress);
                Color hFg = LerpColor(ForeColor, activeFg, item.ExpandProgress);

                using (var hb = new SolidBrush(hBg))
                    g.FillRectangle(hb, headerRectF);

                Rectangle textRect = new Rectangle(16, (int)y, Math.Max(20, Width - 48), _headerHeight);
                TextRenderer.DrawText(
                    g,
                    item.Title,
                    headerFont,
                    textRect,
                    hFg,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                DrawChevron(g, Width - 24, y + _headerHeight / 2f, item.ExpandProgress, hFg);

                y += _headerHeight;

                if (item.CurrentContentHeight > 0.5f)
                {
                    using (var sepPen = new Pen(Color.FromArgb(233, 236, 239), 1f))
                        g.DrawLine(sepPen, 1f, y, Width - 1f, y);

                    RectangleF bodyRectF = new RectangleF(1f, y, Math.Max(1f, Width - 2f), item.CurrentContentHeight);
                    Region prevClipR = g.Clip;
                    g.SetClip(bodyRectF, CombineMode.Intersect);

                    int fullH = MeasureContentHeight(item);
                    float slideOffset = fullH - item.CurrentContentHeight;
                    RectangleF textRectF = new RectangleF(16f, y + 12f - slideOffset, Math.Max(20f, Width - 32f), fullH);

                    using (var textBrush = new SolidBrush(Color.FromArgb(73, 80, 87)))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near })
                    {
                        g.DrawString(item.ContentText, Font, textBrush, textRectF, sf);
                    }

                    g.Clip = prevClipR;
                    y += item.CurrentContentHeight;
                }

                if (i < _items.Count - 1)
                {
                    using var divPen = new Pen(borderColor, 1f);
                    g.DrawLine(divPen, 0.5f, y, Width - 0.5f, y);
                }
            }

            g.Clip = prevClip;
            using (var borderPen = new Pen(borderColor, 1f))
                g.DrawPath(borderPen, outerPath);
        }

        private static void DrawChevron(Graphics g, float cx, float cy, float progress, Color color)
        {
            var state = g.Save();
            g.TranslateTransform(cx, cy);
            g.RotateTransform(progress * 180f);
            using var pen = new Pen(color, 1.6f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
            g.DrawLines(pen, new[]
            {
                new PointF(-4.5f, -2f),
                new PointF(0f, 2.5f),
                new PointF(4.5f, -2f)
            });
            g.Restore(state);
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t));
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
