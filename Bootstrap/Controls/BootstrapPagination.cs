using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Bootstrap.Controls
{
    public class PageChangedEventArgs : EventArgs
    {
        public int CurrentPage { get; }
        public int TotalPages { get; }

        public PageChangedEventArgs(int currentPage, int totalPages)
        {
            CurrentPage = currentPage;
            TotalPages = totalPages;
        }
    }

    [DefaultEvent("PageChanged")]
    public class BootstrapPagination : Control
    {
        private int _currentPage = 1;
        private int _totalPages = 5;
        private int _maxVisiblePages = 5;
        private string _previousText = "Previous";
        private string _nextText = "Next";
        private int _borderRadius = 6;

        private Color _activeColor = Color.FromArgb(13, 110, 253); // Bootstrap Primary #0d6efd
        private Color _activeTextColor = Color.White;
        private Color _buttonBackColor = Color.White;
        private Color _buttonHoverColor = Color.FromArgb(233, 236, 239); // #e9ecef
        private Color _buttonTextColor = Color.FromArgb(13, 110, 253);
        private Color _disabledTextColor = Color.FromArgb(108, 117, 125); // #6c757d
        private Color _borderColor = Color.FromArgb(222, 226, 230); // #dee2e6

        private class PageItem
        {
            public string Text { get; set; }
            public int PageNumber { get; set; }
            public bool IsEllipsis { get; set; }
            public bool IsEnabled { get; set; }
            public bool IsActive { get; set; }
            public Rectangle Bounds { get; set; }
        }

        private List<PageItem> _items = new List<PageItem>();
        private int _hoveredIndex = -1;

        public event EventHandler<PageChangedEventArgs> PageChanged;

        public BootstrapPagination()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.UserPaint |
                     ControlStyles.SupportsTransparentBackColor, true);

            Size = new Size(360, 38);
            Font = new Font("Segoe UI", 9.5f);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            BuildItems();
        }

        [Category("Bootstrap")]
        [Description("Halaman aktif saat ini (dimulai dari 1).")]
        [DefaultValue(1)]
        public int CurrentPage
        {
            get => _currentPage;
            set
            {
                int clamped = Math.Max(1, Math.Min(value, Math.Max(1, _totalPages)));
                if (_currentPage != clamped)
                {
                    _currentPage = clamped;
                    BuildItems();
                    PageChanged?.Invoke(this, new PageChangedEventArgs(_currentPage, _totalPages));
                    Invalidate();
                }
            }
        }

        [Category("Bootstrap")]
        [Description("Total jumlah halaman yang tersedia.")]
        [DefaultValue(5)]
        public int TotalPages
        {
            get => _totalPages;
            set
            {
                _totalPages = Math.Max(1, value);
                if (_currentPage > _totalPages) _currentPage = _totalPages;
                BuildItems();
                Invalidate();
            }
        }

        [Category("Bootstrap")]
        [Description("Jumlah maksimal tombol angka halaman yang ditampilkan sebelum dipotong elipsis (...).")]
        [DefaultValue(5)]
        public int MaxVisiblePages
        {
            get => _maxVisiblePages;
            set { _maxVisiblePages = Math.Max(3, value); BuildItems(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Teks untuk tombol halaman sebelumnya.")]
        [DefaultValue("Previous")]
        public string PreviousText
        {
            get => _previousText;
            set { _previousText = value; BuildItems(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Teks untuk tombol halaman berikutnya.")]
        [DefaultValue("Next")]
        public string NextText
        {
            get => _nextText;
            set { _nextText = value; BuildItems(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar tombol halaman yang sedang aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ActiveColor
        {
            get => _activeColor;
            set { _activeColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna teks tombol halaman yang sedang aktif.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ActiveTextColor
        {
            get => _activeTextColor;
            set { _activeTextColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna garis tepi (border) komponen pagination.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar tombol normal.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ButtonBackColor
        {
            get => _buttonBackColor;
            set { _buttonBackColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna latar tombol saat diarahkan kursor (hover).")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ButtonHoverColor
        {
            get => _buttonHoverColor;
            set { _buttonHoverColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Warna teks tombol normal.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public Color ButtonTextColor
        {
            get => _buttonTextColor;
            set { _buttonTextColor = value; Invalidate(); }
        }

        [Category("Bootstrap")]
        [Description("Radius sudut komponen pagination.")]
        [DefaultValue(6)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        public void ConfigureFromTotalRecords(int totalRecords, int pageSize)
        {
            if (pageSize <= 0) pageSize = 10;
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)totalRecords / pageSize));
            CurrentPage = 1;
        }

        private void BuildItems()
        {
            _items.Clear();

            _items.Add(new PageItem
            {
                Text = _previousText,
                PageNumber = _currentPage - 1,
                IsEnabled = _currentPage > 1
            });

            if (_totalPages <= _maxVisiblePages)
            {
                for (int i = 1; i <= _totalPages; i++)
                {
                    _items.Add(new PageItem
                    {
                        Text = i.ToString(),
                        PageNumber = i,
                        IsEnabled = true,
                        IsActive = (i == _currentPage)
                    });
                }
            }
            else
            {
                int half = _maxVisiblePages / 2;
                int start = Math.Max(1, _currentPage - half);
                int end = Math.Min(_totalPages, start + _maxVisiblePages - 1);

                if (end - start + 1 < _maxVisiblePages)
                {
                    start = Math.Max(1, end - _maxVisiblePages + 1);
                }

                if (start > 1)
                {
                    _items.Add(new PageItem { Text = "1", PageNumber = 1, IsEnabled = true, IsActive = (_currentPage == 1) });
                    if (start > 2)
                        _items.Add(new PageItem { Text = "...", IsEllipsis = true, IsEnabled = false });
                }

                for (int i = start; i <= end; i++)
                {
                    _items.Add(new PageItem
                    {
                        Text = i.ToString(),
                        PageNumber = i,
                        IsEnabled = true,
                        IsActive = (i == _currentPage)
                    });
                }

                if (end < _totalPages)
                {
                    if (end < _totalPages - 1)
                        _items.Add(new PageItem { Text = "...", IsEllipsis = true, IsEnabled = false });
                    _items.Add(new PageItem { Text = _totalPages.ToString(), PageNumber = _totalPages, IsEnabled = true, IsActive = (_currentPage == _totalPages) });
                }
            }

            _items.Add(new PageItem
            {
                Text = _nextText,
                PageNumber = _currentPage + 1,
                IsEnabled = _currentPage < _totalPages
            });

            CalculateLayout();
        }

        private void CalculateLayout()
        {
            int currentX = 1;
            int itemHeight = Height - 2;
            int paddingX = 14;

            using (Graphics g = CreateGraphics())
            {
                foreach (var item in _items)
                {
                    Size textSize = TextRenderer.MeasureText(g, item.Text, Font);
                    int itemWidth = Math.Max(itemHeight, textSize.Width + (paddingX * 2));
                    item.Bounds = new Rectangle(currentX, 1, itemWidth, itemHeight);
                    currentX += itemWidth;
                }
            }

            if (currentX + 1 > 0)
            {
                Width = currentX + 1;
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            CalculateLayout();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int newHover = -1;
            for (int i = 0; i < _items.Count; i++)
            {
                if (_items[i].Bounds.Contains(e.Location) && _items[i].IsEnabled && !_items[i].IsEllipsis)
                {
                    newHover = i;
                    break;
                }
            }

            if (newHover != _hoveredIndex)
            {
                _hoveredIndex = newHover;
                Cursor = (_hoveredIndex != -1) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left && _hoveredIndex >= 0 && _hoveredIndex < _items.Count)
            {
                var clickedItem = _items[_hoveredIndex];
                if (clickedItem.IsEnabled && !clickedItem.IsEllipsis && !clickedItem.IsActive)
                {
                    CurrentPage = clickedItem.PageNumber;
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (_items.Count == 0) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle totalRect = new Rectangle(1, 1, Width - 2, Height - 2);
            using (GraphicsPath containerPath = GetRoundedRectPath(totalRect, _borderRadius))
            {
                g.SetClip(containerPath);

                for (int i = 0; i < _items.Count; i++)
                {
                    var item = _items[i];
                    Color bg = _buttonBackColor;
                    Color fg = _buttonTextColor;

                    if (item.IsActive)
                    {
                        bg = _activeColor;
                        fg = _activeTextColor;
                    }
                    else if (!item.IsEnabled || item.IsEllipsis)
                    {
                        bg = _buttonBackColor;
                        fg = _disabledTextColor;
                    }
                    else if (i == _hoveredIndex)
                    {
                        bg = _buttonHoverColor;
                    }

                    using (SolidBrush bgBrush = new SolidBrush(bg))
                    {
                        g.FillRectangle(bgBrush, item.Bounds);
                    }

                    if (i > 0)
                    {
                        using (Pen divPen = new Pen(_borderColor, 1f))
                        {
                            g.DrawLine(divPen, item.Bounds.Left, item.Bounds.Top, item.Bounds.Left, item.Bounds.Bottom);
                        }
                    }

                    TextRenderer.DrawText(g, item.Text, Font, item.Bounds, fg,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }

                g.ResetClip();

                using (Pen borderPen = new Pen(_borderColor, 1f))
                {
                    g.DrawPath(borderPen, containerPath);
                }
            }
        }

        private GraphicsPath GetRoundedRectPath(Rectangle rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
