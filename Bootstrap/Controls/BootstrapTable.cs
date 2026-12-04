using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using Bootstrap;

namespace Bootstrap.Controls
{
    public enum BootstrapTableMode
    {
        ClientSide,
        ServerSide
    }

    public enum BootstrapTableHeaderVariant
    {
        Light,
        Dark,
        Primary,
        White
    }

    public class BootstrapTableRequestEventArgs : EventArgs
    {
        public int PageIndex { get; init; }
        public int PageSize { get; init; }
        public string SearchText { get; init; } = string.Empty;
        public string SortColumn { get; init; } = string.Empty;
        public bool SortAscending { get; init; } = true;
    }

    [ToolboxItem(true)]
    [DefaultEvent("DataRequested")]
    public class BootstrapTable : UserControl
    {
        private readonly Panel _topBar;
        private readonly Panel _bottomBar;
        private readonly Panel _gridContainer;
        private readonly DataGridView _grid;
        private readonly ComboBox _cboPageSize;
        private readonly Label _lblShowEntries;
        private readonly Label _lblEntriesSuffix;
        private readonly TextBox _txtSearch;
        private readonly Panel _searchBoxPanel;
        private readonly Label _lblInfo;
        private readonly Panel _paginationPanel;
        private readonly System.Windows.Forms.Timer _searchDebounceTimer;

        private BootstrapTableMode _mode = BootstrapTableMode.ClientSide;
        private BootstrapVariant _variant = BootstrapVariant.Primary;
        private BootstrapTableHeaderVariant _headerVariant = BootstrapTableHeaderVariant.Light;

        private bool _striped = true;
        private bool _bordered = false;
        private bool _hoverable = true;
        private bool _showTopBar = true;
        private bool _showBottomBar = true;
        private bool _showSearchBox = true;
        private bool _showPageSizeSelector = true;
        private int _borderRadius = 8;
        private Color _borderColor = Color.FromArgb(222, 226, 230);

        private int _pageIndex = 1;
        private int _pageSize = 10;
        private int _totalRecords = 0;
        private string _searchText = string.Empty;
        private string _sortColumn = string.Empty;
        private bool _sortAscending = true;
        private int _hoveredRowIndex = -1;

        private DataTable? _clientDataTable;
        private List<object>? _clientList;
        private Type? _clientItemType;
        private PropertyInfo[]? _clientItemProps;

        public BootstrapTable()
        {
            SetStyle(
                ControlStyles.UserPaint |
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);

            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
            Size = new Size(760, 440);

            _searchDebounceTimer = new System.Windows.Forms.Timer { Interval = 250 };
            _searchDebounceTimer.Tick += SearchDebounceTimer_Tick;

            // Top Toolbar
            _topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 6)
            };

            _lblShowEntries = new Label
            {
                Text = "Tampilkan",
                AutoSize = true,
                ForeColor = Color.FromArgb(73, 80, 87),
                Location = new Point(12, 14)
            };

            _cboPageSize = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 68,
                Location = new Point(82, 10),
                Font = Font
            };
            _cboPageSize.Items.AddRange(new object[] { 10, 25, 50, 100 });
            _cboPageSize.SelectedIndex = 0;
            _cboPageSize.SelectedIndexChanged += CboPageSize_SelectedIndexChanged;

            _lblEntriesSuffix = new Label
            {
                Text = "entri",
                AutoSize = true,
                ForeColor = Color.FromArgb(73, 80, 87),
                Location = new Point(156, 14)
            };

            _searchBoxPanel = new Panel
            {
                Size = new Size(230, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.White
            };
            _searchBoxPanel.Paint += SearchBoxPanel_Paint;

            _txtSearch = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Location = new Point(10, 7),
                Width = 186,
                Font = Font,
                PlaceholderText = "Cari data...",
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 37, 41)
            };
            _txtSearch.TextChanged += TxtSearch_TextChanged;
            _searchBoxPanel.Controls.Add(_txtSearch);

            _topBar.Controls.Add(_lblShowEntries);
            _topBar.Controls.Add(_cboPageSize);
            _topBar.Controls.Add(_lblEntriesSuffix);
            _topBar.Controls.Add(_searchBoxPanel);
            _topBar.Resize += (s, e) =>
            {
                _searchBoxPanel.Location = new Point(_topBar.Width - _searchBoxPanel.Width - 12, 7);
            };

            // Grid Container
            _gridContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(1, 0, 1, 0)
            };

            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false,
                ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(222, 226, 230),
                RowTemplate = { Height = 38 },
                ColumnHeadersHeight = 42,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            _grid.ColumnHeaderMouseClick += Grid_ColumnHeaderMouseClick;
            _grid.CellMouseEnter += Grid_CellMouseEnter;
            _grid.CellMouseLeave += Grid_CellMouseLeave;
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) RowDoubleClicked?.Invoke(this, e); };
            _grid.SelectionChanged += (s, e) => SelectionChanged?.Invoke(this, e);

            _gridContainer.Controls.Add(_grid);

            // Bottom Pagination Bar
            _bottomBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                BackColor = Color.White,
                Padding = new Padding(12, 8, 12, 8)
            };
            _bottomBar.Paint += (s, e) =>
            {
                using var pen = new Pen(_borderColor);
                e.Graphics.DrawLine(pen, 0, 0, _bottomBar.Width, 0);
            };

            _lblInfo = new Label
            {
                Text = "Menampilkan 0 sampai 0 dari 0 data",
                AutoSize = true,
                ForeColor = Color.FromArgb(108, 117, 125),
                Location = new Point(12, 15)
            };

            _paginationPanel = new Panel
            {
                Height = 32,
                Width = 340,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                BackColor = Color.Transparent
            };

            _bottomBar.Controls.Add(_lblInfo);
            _bottomBar.Controls.Add(_paginationPanel);
            _bottomBar.Resize += (s, e) =>
            {
                _paginationPanel.Location = new Point(_bottomBar.Width - _paginationPanel.Width - 12, 8);
            };

            Padding = new Padding(1);
            Controls.Add(_gridContainer);
            Controls.Add(_topBar);
            Controls.Add(_bottomBar);

            ApplyTableStyles();
            RenderPaginationButtons();
        }

        public event EventHandler<BootstrapTableRequestEventArgs>? DataRequested;
        public event EventHandler<DataGridViewCellEventArgs>? RowDoubleClicked;
        public event EventHandler? SelectionChanged;

        #region Properties

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapTableMode.ClientSide)]
        public BootstrapTableMode Mode
        {
            get => _mode;
            set { _mode = value; _pageIndex = 1; RefreshData(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapVariant.Primary)]
        public BootstrapVariant Variant
        {
            get => _variant;
            set { _variant = value; ApplyTableStyles(); RenderPaginationButtons(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(BootstrapTableHeaderVariant.Light)]
        public BootstrapTableHeaderVariant HeaderVariant
        {
            get => _headerVariant;
            set { _headerVariant = value; ApplyTableStyles(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool Striped
        {
            get => _striped;
            set { _striped = value; ApplyTableStyles(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(false)]
        public bool Bordered
        {
            get => _bordered;
            set { _bordered = value; ApplyTableStyles(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool Hoverable
        {
            get => _hoverable;
            set { _hoverable = value; }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowTopBar
        {
            get => _showTopBar;
            set { _showTopBar = value; _topBar.Visible = value; }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowBottomBar
        {
            get => _showBottomBar;
            set { _showBottomBar = value; _bottomBar.Visible = value; }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowSearchBox
        {
            get => _showSearchBox;
            set { _showSearchBox = value; _searchBoxPanel.Visible = value; }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(true)]
        public bool ShowPageSizeSelector
        {
            get => _showPageSizeSelector;
            set
            {
                _showPageSizeSelector = value;
                _lblShowEntries.Visible = value;
                _cboPageSize.Visible = value;
                _lblEntriesSuffix.Visible = value;
            }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(8)]
        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); UpdateRoundedRegion(); Invalidate(); }
        }

        [Category("Bootstrap")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [DefaultValue(10)]
        public int PageSize
        {
            get => _pageSize;
            set
            {
                _pageSize = Math.Max(1, value);
                if (!_cboPageSize.Items.Contains(_pageSize))
                    _cboPageSize.Items.Insert(0, _pageSize);
                _cboPageSize.SelectedItem = _pageSize;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentPage => _pageIndex;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TotalRecords => _totalRecords;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TotalPages => Math.Max(1, (int)Math.Ceiling(_totalRecords / (double)_pageSize));

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DataGridView InnerGrid => _grid;

        #endregion

        #region Public Data API

        public void SetData(DataTable? table)
        {
            _mode = BootstrapTableMode.ClientSide;
            _clientDataTable = table;
            _clientList = null;
            _clientItemType = null;
            _clientItemProps = null;
            _pageIndex = 1;
            ApplyClientSideQuery();
        }

        public void SetData<T>(IEnumerable<T>? items)
        {
            _mode = BootstrapTableMode.ClientSide;
            _clientDataTable = null;
            _clientList = items?.Cast<object>().ToList() ?? new List<object>();
            _clientItemType = typeof(T);
            _clientItemProps = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            _pageIndex = 1;
            ApplyClientSideQuery();
        }

        public void SetServerData(object? pageData, int totalRecords)
        {
            _mode = BootstrapTableMode.ServerSide;
            _totalRecords = Math.Max(0, totalRecords);
            _grid.DataSource = pageData;
            UpdateInfoAndPagination();
        }

        public void RequestServerData()
        {
            _mode = BootstrapTableMode.ServerSide;
            DataRequested?.Invoke(this, new BootstrapTableRequestEventArgs
            {
                PageIndex = _pageIndex,
                PageSize = _pageSize,
                SearchText = _searchText,
                SortColumn = _sortColumn,
                SortAscending = _sortAscending
            });
        }

        public void RefreshData()
        {
            if (_mode == BootstrapTableMode.ClientSide)
                ApplyClientSideQuery();
            else
                RequestServerData();
        }

        public void GoToPage(int page)
        {
            int target = Math.Clamp(page, 1, TotalPages);
            if (_pageIndex == target && _totalRecords > 0) return;
            _pageIndex = target;
            RefreshData();
        }

        #endregion

        #region Client-Side Querying

        private void ApplyClientSideQuery()
        {
            if (_clientDataTable != null)
            {
                DataView view = _clientDataTable.DefaultView;

                if (!string.IsNullOrWhiteSpace(_searchText))
                {
                    string escaped = _searchText.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");
                    var filters = new List<string>();
                    foreach (DataColumn col in _clientDataTable.Columns)
                    {
                        filters.Add($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{escaped}%'");
                    }
                    view.RowFilter = string.Join(" OR ", filters);
                }
                else
                {
                    view.RowFilter = string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(_sortColumn) && _clientDataTable.Columns.Contains(_sortColumn))
                {
                    view.Sort = $"[{_sortColumn}] {(_sortAscending ? "ASC" : "DESC")}";
                }
                else
                {
                    view.Sort = string.Empty;
                }

                _totalRecords = view.Count;
                if (_pageIndex > TotalPages) _pageIndex = TotalPages;

                DataTable pageTable = _clientDataTable.Clone();
                int start = (_pageIndex - 1) * _pageSize;
                int end = Math.Min(start + _pageSize, _totalRecords);

                for (int i = start; i < end; i++)
                {
                    pageTable.ImportRow(view[i].Row);
                }

                _grid.DataSource = pageTable;
                UpdateInfoAndPagination();
                return;
            }

            if (_clientList != null && _clientItemProps != null)
            {
                IEnumerable<object> query = _clientList;

                if (!string.IsNullOrWhiteSpace(_searchText))
                {
                    string keyword = _searchText.Trim();
                    query = query.Where(item => _clientItemProps.Any(p =>
                    {
                        object? val = p.GetValue(item);
                        return val != null && val.ToString()!.Contains(keyword, StringComparison.OrdinalIgnoreCase);
                    }));
                }

                if (!string.IsNullOrWhiteSpace(_sortColumn))
                {
                    PropertyInfo? sortProp = _clientItemProps.FirstOrDefault(p =>
                        string.Equals(p.Name, _sortColumn, StringComparison.OrdinalIgnoreCase));
                    if (sortProp != null)
                    {
                        query = _sortAscending
                            ? query.OrderBy(x => sortProp.GetValue(x))
                            : query.OrderByDescending(x => sortProp.GetValue(x));
                    }
                }

                List<object> filtered = query.ToList();
                _totalRecords = filtered.Count;
                if (_pageIndex > TotalPages) _pageIndex = TotalPages;

                List<object> pageItems = filtered
                    .Skip((_pageIndex - 1) * _pageSize)
                    .Take(_pageSize)
                    .ToList();

                if (_clientItemType != null)
                {
                    IList typedList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(_clientItemType))!;
                    foreach (object obj in pageItems) typedList.Add(obj);
                    _grid.DataSource = typedList;
                }
                else
                {
                    _grid.DataSource = pageItems;
                }

                UpdateInfoAndPagination();
                return;
            }

            _totalRecords = 0;
            _grid.DataSource = null;
            UpdateInfoAndPagination();
        }

        #endregion

        #region Events & Pagination UI

        private void CboPageSize_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_cboPageSize.SelectedItem is int newSize && newSize != _pageSize)
            {
                _pageSize = newSize;
                _pageIndex = 1;
                RefreshData();
            }
        }

        private void TxtSearch_TextChanged(object? sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchDebounceTimer.Start();
        }

        private void SearchDebounceTimer_Tick(object? sender, EventArgs e)
        {
            _searchDebounceTimer.Stop();
            _searchText = _txtSearch.Text;
            _pageIndex = 1;
            RefreshData();
        }

        private void Grid_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || e.ColumnIndex < 0) return;

            DataGridViewColumn col = _grid.Columns[e.ColumnIndex];
            string colName = string.IsNullOrEmpty(col.DataPropertyName) ? col.Name : col.DataPropertyName;
            if (string.IsNullOrEmpty(colName)) return;

            if (string.Equals(_sortColumn, colName, StringComparison.OrdinalIgnoreCase))
                _sortAscending = !_sortAscending;
            else
            {
                _sortColumn = colName;
                _sortAscending = true;
            }

            foreach (DataGridViewColumn c in _grid.Columns)
                c.HeaderCell.SortGlyphDirection = SortOrder.None;

            col.HeaderCell.SortGlyphDirection = _sortAscending ? SortOrder.Ascending : SortOrder.Descending;
            RefreshData();
        }

        private void Grid_CellMouseEnter(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_hoverable || e.RowIndex < 0 || e.RowIndex == _hoveredRowIndex) return;
            ResetHoveredRowStyle();
            _hoveredRowIndex = e.RowIndex;
            _grid.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(236, 240, 245);
        }

        private void Grid_CellMouseLeave(object? sender, DataGridViewCellEventArgs e)
        {
            if (!_hoverable || e.RowIndex < 0) return;
            ResetHoveredRowStyle();
            _hoveredRowIndex = -1;
        }

        private void ResetHoveredRowStyle()
        {
            if (_hoveredRowIndex >= 0 && _hoveredRowIndex < _grid.Rows.Count)
            {
                _grid.Rows[_hoveredRowIndex].DefaultCellStyle.BackColor = Color.Empty;
            }
        }

        private void UpdateInfoAndPagination()
        {
            int from = _totalRecords == 0 ? 0 : ((_pageIndex - 1) * _pageSize) + 1;
            int to = Math.Min(_pageIndex * _pageSize, _totalRecords);
            _lblInfo.Text = $"Menampilkan {from:N0} sampai {to:N0} dari {_totalRecords:N0} data";
            RenderPaginationButtons();
        }

        private void RenderPaginationButtons()
        {
            _paginationPanel.SuspendLayout();
            foreach (Control c in _paginationPanel.Controls) c.Dispose();
            _paginationPanel.Controls.Clear();

            int totalPages = TotalPages;
            var items = new List<(string Text, int Page, bool Enabled, bool Active)>();

            items.Add(("‹", _pageIndex - 1, _pageIndex > 1, false));

            foreach (int p in BuildPageNumbers(_pageIndex, totalPages))
            {
                if (p == -1)
                    items.Add(("…", -1, false, false));
                else
                    items.Add((p.ToString(), p, true, p == _pageIndex));
            }

            items.Add(("›", _pageIndex + 1, _pageIndex < totalPages && _totalRecords > 0, false));

            Color accent = GetAccentColor();
            int btnW = 32;
            int btnH = 30;
            int totalW = items.Count * btnW;
            _paginationPanel.Width = totalW;
            _paginationPanel.Location = new Point(_bottomBar.Width - totalW - 12, 9);

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                var btn = new PageButton(item.Text, item.Active, item.Enabled, accent, i == 0, i == items.Count - 1)
                {
                    Location = new Point(i * btnW, 1),
                    Size = new Size(btnW + (i < items.Count - 1 ? 1 : 0), btnH)
                };

                if (item.Enabled && !item.Active && item.Page > 0)
                {
                    int targetPage = item.Page;
                    btn.Click += (s, e) => GoToPage(targetPage);
                }

                _paginationPanel.Controls.Add(btn);
            }

            _paginationPanel.ResumeLayout();
        }

        private static List<int> BuildPageNumbers(int current, int total)
        {
            var result = new List<int>();
            if (total <= 7)
            {
                for (int i = 1; i <= total; i++) result.Add(i);
                return result;
            }

            result.Add(1);
            if (current > 3) result.Add(-1);

            int start = Math.Max(2, current - 1);
            int end = Math.Min(total - 1, current + 1);
            for (int i = start; i <= end; i++) result.Add(i);

            if (current < total - 2) result.Add(-1);
            result.Add(total);
            return result;
        }

        #endregion

        #region Styling & Painting

        private Color GetAccentColor() => _variant switch
        {
            BootstrapVariant.Secondary => Color.FromArgb(108, 117, 125),
            BootstrapVariant.Success   => Color.FromArgb(25, 135, 84),
            BootstrapVariant.Danger    => Color.FromArgb(220, 53, 69),
            BootstrapVariant.Warning   => Color.FromArgb(255, 193, 7),
            BootstrapVariant.Info      => Color.FromArgb(13, 202, 240),
            BootstrapVariant.Dark      => Color.FromArgb(33, 37, 41),
            _                          => Color.FromArgb(13, 110, 253)
        };

        private void ApplyTableStyles()
        {
            Color accent = GetAccentColor();
            Color softSelect = Color.FromArgb(231, 241, 255);

            _grid.CellBorderStyle = _bordered
                ? DataGridViewCellBorderStyle.Single
                : DataGridViewCellBorderStyle.SingleHorizontal;

            _grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = Color.FromArgb(33, 37, 41),
                SelectionBackColor = softSelect,
                SelectionForeColor = Color.FromArgb(33, 37, 41),
                Font = Font,
                Padding = new Padding(10, 4, 10, 4)
            };

            _grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = _striped ? Color.FromArgb(248, 249, 250) : Color.White,
                ForeColor = Color.FromArgb(33, 37, 41),
                SelectionBackColor = softSelect,
                SelectionForeColor = Color.FromArgb(33, 37, 41),
                Font = Font,
                Padding = new Padding(10, 4, 10, 4)
            };

            (Color hBg, Color hFg) = _headerVariant switch
            {
                BootstrapTableHeaderVariant.Dark    => (Color.FromArgb(33, 37, 41), Color.White),
                BootstrapTableHeaderVariant.Primary => (accent, Color.White),
                BootstrapTableHeaderVariant.White   => (Color.White, Color.FromArgb(33, 37, 41)),
                _                                   => (Color.FromArgb(248, 249, 250), Color.FromArgb(33, 37, 41))
            };

            _grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = hBg,
                ForeColor = hFg,
                SelectionBackColor = hBg,
                SelectionForeColor = hFg,
                Font = new Font(Font.FontFamily, Font.Size, FontStyle.Bold),
                Padding = new Padding(10, 4, 10, 4)
            };
        }

        private void SearchBoxPanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, _searchBoxPanel.Width - 1f, _searchBoxPanel.Height - 1f);
            using GraphicsPath path = CreateRoundedPath(rect, 6);
            using var pen = new Pen(_borderColor, 1f);
            g.DrawPath(pen, path);

            // Ikon kaca pembesar di kanan
            int cx = _searchBoxPanel.Width - 20;
            int cy = (_searchBoxPanel.Height - 12) / 2;
            using var iconPen = new Pen(Color.FromArgb(108, 117, 125), 1.4f);
            g.DrawEllipse(iconPen, cx, cy, 9, 9);
            g.DrawLine(iconPen, cx + 8, cy + 8, cx + 11, cy + 11);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateRoundedRegion();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath path = CreateRoundedPath(new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f), _borderRadius);
            using var pen = new Pen(_borderColor, 1f);
            g.DrawPath(pen, path);
        }

        private void UpdateRoundedRegion()
        {
            if (Width <= 0 || Height <= 0) return;
            using GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, Width, Height), _borderRadius);
            Region = new Region(path);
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
                _searchDebounceTimer.Stop();
                _searchDebounceTimer.Dispose();
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Pagination Item Button

        private sealed class PageButton : Control
        {
            private readonly string _text;
            private readonly bool _active;
            private readonly bool _enabled;
            private readonly Color _accent;
            private readonly bool _roundLeft;
            private readonly bool _roundRight;
            private bool _hovered;

            public PageButton(string text, bool active, bool enabled, Color accent, bool roundLeft, bool roundRight)
            {
                _text = text;
                _active = active;
                _enabled = enabled;
                _accent = accent;
                _roundLeft = roundLeft;
                _roundRight = roundRight;

                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
                Font = new Font("Segoe UI", 9f, active ? FontStyle.Bold : FontStyle.Regular);
                Cursor = enabled && !active ? Cursors.Hand : Cursors.Default;
            }

            protected override void OnMouseEnter(EventArgs e)
            {
                base.OnMouseEnter(e);
                if (_enabled && !_active) { _hovered = true; Invalidate(); }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (_hovered) { _hovered = false; Invalidate(); }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Color bg = _active ? _accent : _hovered ? Color.FromArgb(233, 236, 239) : Color.White;
                Color fg = _active ? Color.White : !_enabled ? Color.FromArgb(173, 181, 189) : _accent;
                Color border = _active ? _accent : Color.FromArgb(222, 226, 230);

                RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1f, Height - 1f);
                using GraphicsPath path = CreateCornerPath(rect, _roundLeft ? 5f : 0f, _roundRight ? 5f : 0f);
                using (var b = new SolidBrush(bg)) g.FillPath(b, path);
                using (var p = new Pen(border, 1f)) g.DrawPath(p, path);

                TextRenderer.DrawText(g, _text, Font, ClientRectangle, fg, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            private static GraphicsPath CreateCornerPath(RectangleF r, float leftR, float rightR)
            {
                var path = new GraphicsPath();
                if (leftR > 0) path.AddArc(r.X, r.Y, leftR * 2, leftR * 2, 180, 90);
                else path.AddLine(r.X, r.Y, r.X, r.Y);

                if (rightR > 0) path.AddArc(r.Right - rightR * 2, r.Y, rightR * 2, rightR * 2, 270, 90);
                else path.AddLine(r.Right, r.Y, r.Right, r.Y);

                if (rightR > 0) path.AddArc(r.Right - rightR * 2, r.Bottom - rightR * 2, rightR * 2, rightR * 2, 0, 90);
                else path.AddLine(r.Right, r.Bottom, r.Right, r.Bottom);

                if (leftR > 0) path.AddArc(r.X, r.Bottom - leftR * 2, leftR * 2, leftR * 2, 90, 90);
                else path.AddLine(r.X, r.Bottom, r.X, r.Bottom);

                path.CloseFigure();
                return path;
            }
        }

        #endregion
    }
}
