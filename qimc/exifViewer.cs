using ImageMagick;
using System.Drawing.Drawing2D;
using System.Reflection;

namespace qimc
{
    public partial class exifViewer : Form
    {
        private readonly Font _titleFont;
        private readonly Font _subtitleFont;
        private readonly Font _metricLabelFont;
        private readonly Font _metricValueFont;
        private readonly Font _headerFont;
        private readonly Font _cellFont;
        private readonly Font _cellBoldFont;
        private readonly Font _pillFont;

        private readonly List<ExifDisplayRow> _allRows;
        private readonly Dictionary<string, Button> _categoryButtons = new();
        private string _activeCategory = "All";

        private PictureBox _thumbBox;
        private Bitmap _thumbnailBitmap;
        private TextBox _searchBox;
        private Label _lblFooterStatus;
        private Button _btnCopySelected;
        private System.Windows.Forms.Timer _statusResetTimer;

        public exifViewer()
        {
            InitializeComponent();

            // Modern dialog chrome: hide legacy menu bar in favor of integrated Fluent header & footer action bar
            menuStrip1.Visible = false;

            _titleFont = ModernTheme.CreateFont(12.5f, FontStyle.Bold);
            _subtitleFont = ModernTheme.CreateFont(9.25f, FontStyle.Regular);
            _metricLabelFont = ModernTheme.CreateFont(7.75f, FontStyle.Bold);
            _metricValueFont = ModernTheme.CreateFont(12f, FontStyle.Bold);
            _headerFont = ModernTheme.CreateFont(9.25f, FontStyle.Bold);
            _cellFont = ModernTheme.CreateFont(9.25f, FontStyle.Regular);
            _cellBoldFont = ModernTheme.CreateFont(9.25f, FontStyle.Bold);
            _pillFont = ModernTheme.CreateFont(8.5f, FontStyle.Bold);

            string fileName = !string.IsNullOrEmpty(Globals.originalFilename)
                ? Path.GetFileName(Globals.originalFilename)
                : "Clipboard Image";
            Text = $"EXIF Metadata — {fileName}";
            ClientSize = new Size(900, 670);
            MinimumSize = new Size(740, 520);
            StartPosition = FormStartPosition.CenterParent;

            var exifProfile = Globals.myImage?.GetExifProfile();
            bool hasGps = ExifGpsHelper.TryExtractGps(exifProfile, out GpsLocation gpsLocation);
            var summary = ExifMetadataHelper.ExtractSummary(exifProfile);
            _allRows = ExifMetadataHelper.BuildDisplayRows(exifProfile, hasGps, gpsLocation);

            var rootLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = hasGps ? 6 : 5,
                Padding = new Padding(16, 14, 16, 14),
                BackColor = ModernTheme.Background,
                Tag = "PreserveColors"
            };
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));

            int rowIdx = 0;

            // 1. Hero Header Card (thumbnail + filename + camera/lens + specs + date/tag badge)
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 102f));
            rootLayout.Controls.Add(BuildHeroHeaderCard(fileName, summary), 0, rowIdx++);

            // 2. Exposure / Photography Summary Strip (4 metric cards)
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76f));
            rootLayout.Controls.Add(BuildExposureMetricStrip(summary), 0, rowIdx++);

            // 3. Optional GPS Location Card
            Button mapButton = null;
            if (hasGps)
            {
                rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62f));
                var (gpsCard, openMapBtn) = BuildGpsCard(gpsLocation);
                mapButton = openMapBtn;
                rootLayout.Controls.Add(gpsCard, 0, rowIdx++);
            }

            // 4. Search Box + Category Filter Pills
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44f));
            rootLayout.Controls.Add(BuildFilterBar(), 0, rowIdx++);

            // 5. Modern Styled Metadata Table
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            rootLayout.Controls.Add(BuildMetadataGridContainer(), 0, rowIdx++);

            // 6. Footer Action Bar
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46f));
            var (footerBar, closeButton) = BuildFooterBar();
            rootLayout.Controls.Add(footerBar, 0, rowIdx);

            Controls.Add(rootLayout);
            rootLayout.BringToFront();

            AcceptButton = closeButton;
            CancelButton = closeButton;

            if (mapButton != null)
                ModernTheme.Apply(this, closeButton, mapButton);
            else
                ModernTheme.Apply(this, closeButton);

            // Re-apply bespoke grid & pill styling after theme pass
            StyleMetadataGrid();
            UpdateCategoryPillStyles();
            PopulateFilteredRows();
        }

        private Panel BuildHeroHeaderCard(string fileName, ExifSummary summary)
        {
            var card = CreateRoundedCardPanel(margin: new Padding(0, 0, 0, 10));

            // Thumbnail preview
            _thumbnailBitmap = ImagePerformanceHelpers.CreateDisplayBitmap(Globals.myImage, 160);
            _thumbBox = new PictureBox
            {
                Image = _thumbnailBitmap,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(12, 10),
                Size = new Size(72, 72),
                BackColor = ModernTheme.Canvas,
                Tag = "PreserveColors"
            };
            ModernTheme.ApplyRoundedRegion(_thumbBox, 8);

            // File name
            var lblFileName = new Label
            {
                Text = fileName,
                Font = _titleFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(98, 12),
                AutoSize = true,
                AutoEllipsis = true,
                MaximumSize = new Size(520, 26),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            // Camera + lens subtitle
            string camLine = (summary.CameraName, summary.LensName) switch
            {
                (not null, not null) => $"{summary.CameraName}  •  {summary.LensName}",
                (not null, null) => summary.CameraName,
                (null, not null) => summary.LensName,
                _ => "Embedded EXIF Metadata"
            };
            var lblCamera = new Label
            {
                Text = camLine,
                Font = _subtitleFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(99, 39),
                AutoSize = true,
                AutoEllipsis = true,
                MaximumSize = new Size(520, 20),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            // Image technical specs
            string specsLine = BuildImageSpecsSummary();
            var lblSpecs = new Label
            {
                Text = specsLine,
                Font = _pillFont,
                ForeColor = Color.FromArgb(132, 142, 160),
                Location = new Point(99, 62),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            // Right-side Date Taken & Tag Count badge
            var lblTagBadge = new Label
            {
                Text = $"{_allRows.Count} tags",
                Font = _pillFont,
                ForeColor = ModernTheme.Accent,
                BackColor = ModernTheme.AccentSubtle,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(78, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Tag = "PreserveColors"
            };
            ModernTheme.ApplyRoundedRegion(lblTagBadge, 10);

            Label lblDateTaken = null;
            if (!string.IsNullOrEmpty(summary.DateTaken))
            {
                lblDateTaken = new Label
                {
                    Text = summary.DateTaken,
                    Font = _subtitleFont,
                    ForeColor = ModernTheme.TextSecondary,
                    AutoSize = true,
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors"
                };
            }

            void PositionRightBadges()
            {
                int right = card.ClientSize.Width - 14;
                lblTagBadge.Location = new Point(right - lblTagBadge.Width, 14);
                if (lblDateTaken != null)
                {
                    lblDateTaken.Location = new Point(right - lblDateTaken.Width, 46);
                }
            }

            card.Resize += (s, e) => PositionRightBadges();
            card.Controls.AddRange(new Control[] { _thumbBox, lblFileName, lblCamera, lblSpecs, lblTagBadge });
            if (lblDateTaken != null)
                card.Controls.Add(lblDateTaken);
            PositionRightBadges();

            return card;
        }

        private TableLayoutPanel BuildExposureMetricStrip(ExifSummary summary)
        {
            var strip = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 10),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            for (int i = 0; i < 4; i++)
                strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
            strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var metrics = new (string Label, string Value)[]
            {
                ("APERTURE", summary.Aperture),
                ("SHUTTER SPEED", summary.ShutterSpeed),
                ("ISO", summary.Iso),
                ("FOCAL LENGTH", summary.FocalLength)
            };

            for (int i = 0; i < metrics.Length; i++)
            {
                var pad = new Padding(i == 0 ? 0 : 5, 0, i == 3 ? 0 : 5, 0);
                var card = CreateRoundedCardPanel(margin: pad);

                var lblKey = new Label
                {
                    Text = metrics[i].Label,
                    Font = _metricLabelFont,
                    ForeColor = ModernTheme.TextSecondary,
                    Location = new Point(14, 11),
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors"
                };

                bool isEmpty = metrics[i].Value == "—";
                var lblVal = new Label
                {
                    Text = metrics[i].Value,
                    Font = _metricValueFont,
                    ForeColor = isEmpty ? ModernTheme.TextSecondary : ModernTheme.TextPrimary,
                    Location = new Point(13, 30),
                    AutoSize = true,
                    AutoEllipsis = true,
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors"
                };

                card.Controls.Add(lblKey);
                card.Controls.Add(lblVal);
                strip.Controls.Add(card, i, 0);
            }

            return strip;
        }

        private (Panel card, Button openMapBtn) BuildGpsCard(GpsLocation gpsLocation)
        {
            var card = CreateRoundedCardPanel(margin: new Padding(0, 0, 0, 10), accentLeftStrip: true);

            var lblTitle = new Label
            {
                Text = "GPS LOCATION",
                Font = _metricLabelFont,
                ForeColor = ModernTheme.Accent,
                Location = new Point(16, 8),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblCoords = new Label
            {
                Text = gpsLocation.FormattedCoordinates,
                Font = _cellBoldFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(16, 24),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var mapBtn = new Button
            {
                Text = "Open in Google Maps",
                Size = new Size(162, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            mapBtn.Click += (s, e) => ExifGpsHelper.OpenInGoogleMaps(gpsLocation, this);

            var copyBtn = new Button
            {
                Text = "Copy Coords",
                Size = new Size(106, 32),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            copyBtn.Click += (s, e) =>
            {
                Clipboard.SetText(gpsLocation.DecimalPair);
                ShowTransientStatus("Copied GPS coordinates to clipboard");
            };

            void PositionButtons()
            {
                int right = card.ClientSize.Width - 12;
                mapBtn.Location = new Point(right - mapBtn.Width, 10);
                copyBtn.Location = new Point(mapBtn.Left - copyBtn.Width - 8, 10);
            }

            card.Resize += (s, e) => PositionButtons();
            card.Controls.AddRange(new Control[] { lblTitle, lblCoords, copyBtn, mapBtn });
            PositionButtons();

            return (card, mapBtn);
        }

        private Panel BuildFilterBar()
        {
            var bar = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 6),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _searchBox = new TextBox
            {
                PlaceholderText = "Search EXIF tags or values...",
                Location = new Point(0, 6),
                Size = new Size(250, 26),
                Font = _cellFont
            };
            _searchBox.TextChanged += (s, e) => PopulateFilteredRows();

            var pillFlow = new FlowLayoutPanel
            {
                Location = new Point(262, 4),
                Height = 32,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var populatedCategories = new HashSet<string>(_allRows.Select(r => r.Category), StringComparer.OrdinalIgnoreCase);

            foreach (var category in ExifMetadataHelper.Categories)
            {
                if (category != "All" && !populatedCategories.Contains(category))
                    continue;

                int count = category == "All" ? _allRows.Count : _allRows.Count(r => r.Category == category);
                var pill = new Button
                {
                    Text = $"{category} ({count})",
                    AutoSize = true,
                    MinimumSize = new Size(56, 28),
                    Height = 28,
                    Padding = new Padding(8, 0, 8, 0),
                    Margin = new Padding(0, 0, 6, 0),
                    Font = _pillFont,
                    Tag = "ColorSwatch", // Prevent ModernTheme from overriding our custom active/inactive pill colours
                    Cursor = Cursors.Hand
                };
                string capturedCat = category;
                pill.Click += (s, e) =>
                {
                    _activeCategory = capturedCat;
                    UpdateCategoryPillStyles();
                    PopulateFilteredRows();
                };

                _categoryButtons[category] = pill;
                pillFlow.Controls.Add(pill);
            }

            bar.Resize += (s, e) =>
            {
                pillFlow.Width = Math.Max(100, bar.ClientSize.Width - pillFlow.Left);
            };
            bar.Controls.Add(_searchBox);
            bar.Controls.Add(pillFlow);
            return bar;
        }

        private Panel BuildMetadataGridContainer()
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(1),
                BackColor = ModernTheme.Border,
                Margin = new Padding(0, 0, 0, 10),
                Tag = "PreserveColors"
            };

            Controls.Remove(dataGridView0);
            dataGridView0.Visible = true;
            dataGridView0.Dock = DockStyle.Fill;
            dataGridView0.BorderStyle = BorderStyle.None;
            dataGridView0.RowHeadersVisible = false;
            dataGridView0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView0.MultiSelect = true;
            dataGridView0.AllowUserToAddRows = false;
            dataGridView0.AllowUserToDeleteRows = false;
            dataGridView0.AllowUserToResizeRows = false;
            dataGridView0.ReadOnly = true;
            dataGridView0.EnableHeadersVisualStyles = false;
            dataGridView0.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView0.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridView0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Enable double-buffering on DataGridView for butter-smooth scrolling
            typeof(DataGridView).InvokeMember(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.SetProperty,
                null,
                dataGridView0,
                new object[] { true });

            dataGridView0.Columns.Clear();
            var colCat = new DataGridViewTextBoxColumn
            {
                Name = "Category",
                HeaderText = "Category",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 104,
                ReadOnly = true
            };
            var colProp = new DataGridViewTextBoxColumn
            {
                Name = "Property",
                HeaderText = "Property",
                FillWeight = 38,
                ReadOnly = true
            };
            var colVal = new DataGridViewTextBoxColumn
            {
                Name = "Value",
                HeaderText = "Value",
                FillWeight = 62,
                ReadOnly = true
            };

            dataGridView0.Columns.AddRange(colCat, colProp, colVal);
            dataGridView0.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                    CopySelectedRows();
            };
            dataGridView0.KeyDown += (s, e) =>
            {
                if (e.Control && e.KeyCode == Keys.C)
                {
                    CopySelectedRows();
                    e.Handled = true;
                }
            };
            dataGridView0.SelectionChanged += (s, e) =>
            {
                if (_btnCopySelected != null)
                    _btnCopySelected.Enabled = dataGridView0.SelectedRows.Count > 0;
            };

            container.Controls.Add(dataGridView0);
            return container;
        }

        private (Panel footer, Button closeButton) BuildFooterBar()
        {
            var footer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _lblFooterStatus = new Label
            {
                Text = string.Empty,
                Font = _subtitleFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(0, 12),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var btnClose = new Button
            {
                Text = "Close",
                Size = new Size(92, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.Click += button1_Click;

            var btnExport = new Button
            {
                Text = "Export CSV...",
                Size = new Size(116, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnExport.Click += exportToolStripMenuItem_Click;

            _btnCopySelected = new Button
            {
                Text = "Copy Selected",
                Size = new Size(122, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = false
            };
            _btnCopySelected.Click += (s, e) => CopySelectedRows();

            void PositionButtons()
            {
                int right = footer.ClientSize.Width;
                btnClose.Location = new Point(right - btnClose.Width, 6);
                btnExport.Location = new Point(btnClose.Left - btnExport.Width - 8, 6);
                _btnCopySelected.Location = new Point(btnExport.Left - _btnCopySelected.Width - 8, 6);
            }

            footer.Resize += (s, e) => PositionButtons();
            footer.Controls.AddRange(new Control[] { _lblFooterStatus, _btnCopySelected, btnExport, btnClose });
            PositionButtons();

            return (footer, btnClose);
        }

        private void StyleMetadataGrid()
        {
            dataGridView0.BackgroundColor = ModernTheme.Surface;
            dataGridView0.GridColor = Color.FromArgb(44, 49, 62);

            dataGridView0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView0.ColumnHeadersHeight = 34;
            dataGridView0.ColumnHeadersDefaultCellStyle.BackColor = ModernTheme.SurfaceElevated;
            dataGridView0.ColumnHeadersDefaultCellStyle.ForeColor = ModernTheme.TextSecondary;
            dataGridView0.ColumnHeadersDefaultCellStyle.SelectionBackColor = ModernTheme.SurfaceElevated;
            dataGridView0.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            dataGridView0.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 8, 0);

            dataGridView0.RowTemplate.Height = 30;
            dataGridView0.DefaultCellStyle.BackColor = ModernTheme.Surface;
            dataGridView0.DefaultCellStyle.ForeColor = ModernTheme.TextPrimary;
            dataGridView0.DefaultCellStyle.SelectionBackColor = ModernTheme.AccentSubtle;
            dataGridView0.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView0.DefaultCellStyle.Font = _cellFont;
            dataGridView0.DefaultCellStyle.Padding = new Padding(10, 0, 8, 0);

            dataGridView0.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(26, 29, 36);
            dataGridView0.AlternatingRowsDefaultCellStyle.ForeColor = ModernTheme.TextPrimary;
            dataGridView0.AlternatingRowsDefaultCellStyle.SelectionBackColor = ModernTheme.AccentSubtle;
            dataGridView0.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

            if (dataGridView0.Columns.Count >= 3)
            {
                dataGridView0.Columns[0].DefaultCellStyle.ForeColor = ModernTheme.TextSecondary;
                dataGridView0.Columns[1].DefaultCellStyle.Font = _cellBoldFont;
            }
        }

        private void UpdateCategoryPillStyles()
        {
            foreach (var (cat, btn) in _categoryButtons)
            {
                bool active = cat == _activeCategory;
                btn.FlatStyle = FlatStyle.Flat;
                btn.BackColor = active ? ModernTheme.Accent : ModernTheme.SurfaceElevated;
                btn.ForeColor = active ? Color.White : ModernTheme.TextSecondary;
                btn.FlatAppearance.BorderSize = active ? 0 : 1;
                btn.FlatAppearance.BorderColor = ModernTheme.Border;
                btn.FlatAppearance.MouseOverBackColor = active ? ModernTheme.AccentHover : ModernTheme.SurfaceHover;
                ModernTheme.ApplyRoundedRegion(btn, 14);
            }
        }

        private void PopulateFilteredRows()
        {
            string query = _searchBox?.Text?.Trim() ?? string.Empty;

            dataGridView0.SuspendLayout();
            dataGridView0.Rows.Clear();

            int shown = 0;
            foreach (var item in _allRows)
            {
                if (_activeCategory != "All" && item.Category != _activeCategory)
                    continue;

                if (!string.IsNullOrEmpty(query) &&
                    !item.FriendlyName.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !item.RawTagName.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !item.FormattedValue.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !item.Category.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                int idx = dataGridView0.Rows.Add(item.Category, item.FriendlyName, item.FormattedValue);
                dataGridView0.Rows[idx].Tag = item;
                shown++;
            }

            dataGridView0.ResumeLayout();
            UpdateDefaultFooterStatus(shown);
        }

        private void UpdateDefaultFooterStatus(int shownCount)
        {
            if (_lblFooterStatus == null)
                return;

            string countPart = shownCount == _allRows.Count
                ? $"{_allRows.Count} metadata tags"
                : $"Showing {shownCount} of {_allRows.Count} tags";
            _lblFooterStatus.Text = $"{countPart}  •  Double-click a row to copy";
            _lblFooterStatus.ForeColor = ModernTheme.TextSecondary;
        }

        private void ShowTransientStatus(string message)
        {
            if (_lblFooterStatus == null)
                return;

            _lblFooterStatus.Text = message;
            _lblFooterStatus.ForeColor = ModernTheme.Accent;

            if (_statusResetTimer == null)
            {
                _statusResetTimer = new System.Windows.Forms.Timer { Interval = 2400 };
                _statusResetTimer.Tick += (s, e) =>
                {
                    _statusResetTimer.Stop();
                    UpdateDefaultFooterStatus(dataGridView0.Rows.Count);
                };
            }
            _statusResetTimer.Stop();
            _statusResetTimer.Start();
        }

        private void CopySelectedRows()
        {
            if (dataGridView0.SelectedRows.Count == 0)
                return;

            var lines = dataGridView0.SelectedRows
                .Cast<DataGridViewRow>()
                .OrderBy(r => r.Index)
                .Select(r => $"{r.Cells[1].Value}: {r.Cells[2].Value}")
                .ToList();

            if (lines.Count > 0)
            {
                Clipboard.SetText(string.Join(Environment.NewLine, lines));
                ShowTransientStatus(lines.Count == 1
                    ? "Copied property to clipboard"
                    : $"Copied {lines.Count} properties to clipboard");
            }
        }

        private static string BuildImageSpecsSummary()
        {
            var img = Globals.myImage;
            if (img == null)
                return string.Empty;

            double mp = (img.Width * (double)img.Height) / 1_000_000.0;
            var parts = new List<string>
            {
                $"{img.Width} × {img.Height} px",
                $"{mp:F1} MP",
                img.Format.ToString(),
                "16-bit"
            };

            if (!string.IsNullOrEmpty(Globals.originalFilename) && File.Exists(Globals.originalFilename))
            {
                long len = new FileInfo(Globals.originalFilename).Length;
                string sizeStr = len >= 1024 * 1024
                    ? $"{len / (1024.0 * 1024.0):F2} MB"
                    : $"{len / 1024.0:F1} KB";
                parts.Add(sizeStr);
            }

            return string.Join("  •  ", parts);
        }

        private static Panel CreateRoundedCardPanel(Padding margin, bool accentLeftStrip = false)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = margin,
                BackColor = ModernTheme.Surface,
                Tag = "PreserveColors"
            };

            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var borderPath = ModernTheme.CreateRoundedRectanglePath(rect, 8);
                using var borderPen = new Pen(ModernTheme.Border, 1f);
                g.DrawPath(borderPen, borderPath);

                if (accentLeftStrip)
                {
                    using var accentBrush = new SolidBrush(ModernTheme.Accent);
                    g.FillRectangle(accentBrush, 0, 8, 3, Math.Max(4, panel.Height - 16));
                }
            };

            ModernTheme.ApplyRoundedRegion(panel, 8);
            return panel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _statusResetTimer?.Stop();
            _statusResetTimer?.Dispose();
            _statusResetTimer = null;

            if (_thumbBox != null)
            {
                _thumbBox.Image = null;
            }
            _thumbnailBitmap?.Dispose();
            _thumbnailBitmap = null;

            _titleFont?.Dispose();
            _subtitleFont?.Dispose();
            _metricLabelFont?.Dispose();
            _metricValueFont?.Dispose();
            _headerFont?.Dispose();
            _cellFont?.Dispose();
            _cellBoldFont?.Dispose();
            _pillFont?.Dispose();

            base.OnFormClosed(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView0.Rows.Count == 0)
            {
                MessageBox.Show("No EXIF data found to export.", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string defaultName = !string.IsNullOrEmpty(Globals.originalFilename)
                ? Path.GetFileNameWithoutExtension(Globals.originalFilename) + "_exif.csv"
                : "exif_metadata.csv";

            using var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Export EXIF Metadata",
                FileName = defaultName
            };

            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using (var writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("Category,Property,RawTag,Value");
                        foreach (DataGridViewRow row in dataGridView0.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                var item = row.Tag as ExifDisplayRow;
                                string cat = CsvEscape(item?.Category ?? row.Cells[0].Value?.ToString());
                                string prop = CsvEscape(item?.FriendlyName ?? row.Cells[1].Value?.ToString());
                                string raw = CsvEscape(item?.RawTagName ?? string.Empty);
                                string val = CsvEscape(item?.FormattedValue ?? row.Cells[2].Value?.ToString());
                                writer.WriteLine($"\"{cat}\",\"{prop}\",\"{raw}\",\"{val}\"");
                            }
                        }
                    }

                    ShowTransientStatus($"Exported {dataGridView0.Rows.Count} tags to {Path.GetFileName(saveFileDialog.FileName)}");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export EXIF data: {ex.Message}", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string CsvEscape(string s) => (s ?? string.Empty).Replace("\"", "\"\"");
    }
}
