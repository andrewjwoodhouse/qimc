using ImageMagick;
using System.Drawing.Drawing2D;
using System.Reflection;

namespace qimc
{
    public partial class fMain : Form
    {
        private ActionCard _cardOpenImage;
        private ActionCard _cardConvertFolder;
        private ActionCard _cardSettings;
        private Panel _dropZonePanel;
        private Label _dropZoneLabel;
        private bool _isDragOver;
        private bool _isImageOpen;

        public fMain()
        {
            InitializeComponent();
            BuildModernLauncherUI();
            ModernTheme.Apply(this);

            DragEnter += fMain_DragEnter;
            DragLeave += fMain_DragLeave;
            DragDrop += fMain_DragDrop;
        }

        private void BuildModernLauncherUI()
        {
            // Hero header
            var headerPanel = new Panel
            {
                Location = new Point(28, 44),
                Size = new Size(684, 72),
                BackColor = ModernTheme.Background,
                Tag = "PreserveColors"
            };

            var logoBox = new PictureBox
            {
                Image = Properties.Resources.qimc_icon,
                SizeMode = PictureBoxSizeMode.Zoom,
                Location = new Point(0, 6),
                Size = new Size(56, 56),
                BackColor = Color.Transparent
            };

            var titleLabel = new Label
            {
                Text = "Quick Image Converter",
                Font = ModernTheme.CreateFont(19f, FontStyle.Bold),
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(70, 6),
                AutoSize = true,
                Tag = "PreserveColors"
            };

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            string verStr = version != null ? $"v{version.Major}.{version.Minor}.{Math.Max(0, version.Build)}" : "v6.1.0";

            var badgeLabel = new Label
            {
                Text = verStr,
                Font = ModernTheme.CreateFont(8.5f, FontStyle.Bold),
                ForeColor = ModernTheme.Accent,
                BackColor = ModernTheme.AccentSubtle,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(54, 22),
                Location = new Point(368, 14),
                Tag = "PreserveColors"
            };
            ModernTheme.ApplyRoundedRegion(badgeLabel, 10);

            var subtitleLabel = new Label
            {
                Text = "16-bit image editor and converter",
                Font = ModernTheme.CreateFont(10f, FontStyle.Regular),
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(72, 42),
                AutoSize = true,
                Tag = "Muted"
            };

            headerPanel.Controls.AddRange(new Control[] { logoBox, titleLabel, badgeLabel, subtitleLabel });

            // 3 Fluent Action Cards
            const int cardY = 134;
            const int cardW = 216;
            const int cardH = 156;
            const int gap = 18;

            _cardOpenImage = new ActionCard(
                "Open Image",
                "Edit, adjust a single image.",
                Properties.Resources.icons8_edit_image_48,
                isPrimaryAccent: true)
            {
                Location = new Point(28, cardY),
                Size = new Size(cardW, cardH)
            };
            _cardOpenImage.CardClicked += (s, e) => OpenImageFile();
            toolTip1.SetToolTip(_cardOpenImage, "Open a single image for editing (Ctrl+O)");

            _cardConvertFolder = new ActionCard(
                "Convert Folder",
                "Bulk convert images",
                Properties.Resources.icons8_pictures_folder_40)
            {
                Location = new Point(28 + cardW + gap, cardY),
                Size = new Size(cardW, cardH)
            };
            _cardConvertFolder.CardClicked += (s, e) => ShowFolderConvertDialog();
            toolTip1.SetToolTip(_cardConvertFolder, "Batch convert all images in a folder");

            _cardSettings = new ActionCard(
                "Settings",
                "QIMC configuration",
                Properties.Resources.icons8_settings_48)
            {
                Location = new Point(28 + (cardW + gap) * 2, cardY),
                Size = new Size(cardW, cardH)
            };
            _cardSettings.CardClicked += (s, e) => ShowSettingsDialog();
            toolTip1.SetToolTip(_cardSettings, "Configure application settings");

            // Sleek drag-and-drop footer zone
            _dropZonePanel = new Panel
            {
                Location = new Point(28, 310),
                Size = new Size(684, 54),
                BackColor = ModernTheme.Surface,
                Tag = "PreserveColors",
                Cursor = Cursors.Hand
            };
            _dropZonePanel.Paint += DropZonePanel_Paint;
            _dropZonePanel.Click += (s, e) => OpenImageFile();

            _dropZoneLabel = new Label
            {
                Text = "Drag & drop any image here  •  Click to browse  •  Press Ctrl+V to paste from clipboard",
                Font = ModernTheme.CreateFont(9.5f, FontStyle.Regular),
                ForeColor = ModernTheme.TextSecondary,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                Tag = "PreserveColors",
                Cursor = Cursors.Hand
            };
            _dropZoneLabel.Click += (s, e) => OpenImageFile();
            _dropZonePanel.Controls.Add(_dropZoneLabel);

            Controls.Add(headerPanel);
            Controls.Add(_cardOpenImage);
            Controls.Add(_cardConvertFolder);
            Controls.Add(_cardSettings);
            Controls.Add(_dropZonePanel);
        }

        private void DropZonePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(1, 1, _dropZonePanel.Width - 3, _dropZonePanel.Height - 3);

            using var path = ModernTheme.CreateRoundedRectanglePath(rect, 8);
            using var fill = new SolidBrush(_isDragOver ? ModernTheme.AccentSubtle : ModernTheme.Surface);
            using var pen = new Pen(_isDragOver ? ModernTheme.Accent : ModernTheme.Border, _isDragOver ? 2f : 1.2f)
            {
                DashStyle = DashStyle.Dash
            };
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }

        private void fMain_DragEnter(object sender, DragEventArgs e)
        {
            if (!_isImageOpen && e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                e.Effect = DragDropEffects.Copy;
                _isDragOver = true;
                _dropZoneLabel.Text = "Drop image to open in Quick Image Converter";
                _dropZoneLabel.ForeColor = ModernTheme.TextPrimary;
                _dropZonePanel.Invalidate();
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void fMain_DragLeave(object sender, EventArgs e)
        {
            ResetDropZoneVisual();
        }

        private void fMain_DragDrop(object sender, DragEventArgs e)
        {
            ResetDropZoneVisual();

            if (_isImageOpen || e.Data == null)
                return;

            if (e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0 && File.Exists(files[0]))
            {
                OpenSpecificImageFile(files[0]);
            }
        }

        private void ResetDropZoneVisual()
        {
            _isDragOver = false;
            _dropZoneLabel.Text = "Drag & drop any image here  •  Click to browse  •  Press Ctrl+V to paste from clipboard";
            _dropZoneLabel.ForeColor = ModernTheme.TextSecondary;
            _dropZonePanel.Invalidate();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenImageFile();
        }

        private void pasteClipboardToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenImageFromClipboard();
        }

        private void OpenImageFromClipboard()
        {
            if (_isImageOpen)
                return;

            try
            {
                if (!ImageFormatCatalog.TryGetMagickImageFromClipboard(out var clipImg))
                {
                    MessageBox.Show("The clipboard does not currently contain an image.", "Paste Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                LaunchImageDisplay(clipImg, originalFilePath: null);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to paste image from clipboard:\n{ex.Message}", "Paste Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenImageFile()
        {
            if (_isImageOpen)
                return;

            openFileDialog1.Filter = ImageFormatCatalog.OpenFileDialogFilter;
            openFileDialog1.Title = "Open Image File";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.CheckFileExists = true;
            openFileDialog1.FileName = string.Empty;

            if (string.IsNullOrEmpty(openFileDialog1.InitialDirectory))
            {
                openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            }

            if (openFileDialog1.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            OpenSpecificImageFile(openFileDialog1.FileName);
        }

        private async void OpenSpecificImageFile(string fileNameToOpen)
        {
            if (_isImageOpen)
                return;

            _isImageOpen = true;
            _cardOpenImage.Enabled = false;
            openToolStripMenuItem.Enabled = false;
            pasteClipboardToolStripMenuItem.Enabled = false;
            string prevHint = _dropZoneLabel.Text;
            _dropZoneLabel.Text = $"Loading {Path.GetFileName(fileNameToOpen)}...";
            Cursor = Cursors.WaitCursor;

            MagickImage loadedImage = null;
            try
            {
                loadedImage = await Task.Run(() =>
                {
                    var img = ImageFormatCatalog.LoadImage(fileNameToOpen);
                    img.AutoOrient();
                    return img;
                });
            }
            catch (Exception ex)
            {
                loadedImage?.Dispose();
                _isImageOpen = false;
                _cardOpenImage.Enabled = true;
                openToolStripMenuItem.Enabled = true;
                pasteClipboardToolStripMenuItem.Enabled = true;
                _dropZoneLabel.Text = prevHint;
                Cursor = Cursors.Default;
                MessageBox.Show($"Error loading image file:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _dropZoneLabel.Text = prevHint;
            Cursor = Cursors.Default;

            if (IsDisposed)
            {
                loadedImage?.Dispose();
                return;
            }

            LaunchImageDisplay(loadedImage, fileNameToOpen);
        }

        private void LaunchImageDisplay(MagickImage loadedImage, string originalFilePath)
        {
            Globals.originalFilename = originalFilePath;
            Globals.SetImage(loadedImage);

            _isImageOpen = true;
            _cardOpenImage.Enabled = false;
            openToolStripMenuItem.Enabled = false;
            pasteClipboardToolStripMenuItem.Enabled = false;

            var myImageDisplay = new ImageDisplay();
            myImageDisplay.FormClosed += (s, args) =>
            {
                _isImageOpen = false;
                _cardOpenImage.Enabled = true;
                openToolStripMenuItem.Enabled = true;
                pasteClipboardToolStripMenuItem.Enabled = true;
                Globals.SetImage(null);
            };
            myImageDisplay.Show();
        }

        private void qimcHelpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            const string helpText =
                "Quick Image Converter (QIMC) is a high-precision 16-bit (Q16) photo editor, bulk folder converter, and OCR studio.\n\n" +
                "SUPPORTED FORMATS\n" +
                "• Open & Edit: JPEG, PNG, WebP, AVIF, JPEG XL (JXL), HEIC/HEIF, TIFF, GIF, BMP, TGA, ICO, SVG (300 DPI), PSD, PCX, and Camera RAW (DNG, CR2, CR3, NEF, ARW, ORF, RW2).\n" +
                "• Save & Export: JPEG, PNG, WebP, AVIF, JPEG XL, TIFF, GIF, BMP, TGA, Multi-Size Windows Icon (.ico), PBM, and PDF.\n\n" +
                "EDITING & GEOMETRY\n" +
                "• Multi-step Undo (Ctrl+Z) & Redo (Ctrl+Y), Revert to Original, and Unsaved Changes protection.\n" +
                "• Crop (hold Shift for 1:1 square), Resize (linked pixels or %, quick presets, resampling filters), Straighten / Fine Rotate (with grid & auto-crop), Rotate/Flip, Auto-Trim, De-Skew, Add Border, and Strip EXIF/GPS Metadata.\n\n" +
                "COLOUR & PHOTOGRAPHIC ADJUSTMENTS\n" +
                "• Levels, Contrast, Brightness, Saturation, Hue & White Balance (Temperature/Tint) with live RGB histogram (Ctrl+L).\n" +
                "• Auto-Level, Auto-Gamma, Colour Replacement, Make Colour Transparent (background removal), Greyscale, Quantize, sRGB/CMYK conversion, Enhance, Despeckle, Adaptive Sharpen & Blur.\n\n" +
                "CREATIVE EFFECTS & INTERACTIVE TOOLS\n" +
                "• Interactive Vignette Studio (presets, intensity, midpoint, feather, roundness, colour, and draggable focal point), Sepia, Cartoonify, Oil Paint, Charcoal, Emboss, Solarize, and Negate.\n" +
                "• Brushes: Paintbrush / Airbrush / Watercolor, Blur Brush (with edge threshold), and Pixelate / Mosaic Brush (press [ or ] to resize).\n" +
                "• Live WYSIWYG Image Watermark (drag to move, drag corners to resize, live opacity) and Text Captions.\n" +
                "• OCR text extraction powered by Tesseract (configure in Settings).\n\n" +
                "EXPORTING & BATCH FOLDER CONVERSION\n" +
                "• Optimize & Export (Ctrl+Shift+S): Compare JPEG, WebP, AVIF, JXL, and PNG with live file-size savings and preview before saving.\n" +
                "• Convert Folder: Multi-threaded batch conversion with optional separate Target Folder, Subfolder support, Batch Resize, Text Captions, and Metadata stripping.\n\n" +
                "INSPECTORS & KEYBOARD SHORTCUTS\n" +
                "• Modern EXIF Metadata Inspector (with Google Maps GPS link) and live Application Memory Usage monitor (View menu).\n" +
                "• Shortcuts: Ctrl+O (Open), Ctrl+V / Ctrl+C (Paste / Copy image), ← / → (Previous / Next image in folder), Ctrl+Z / Ctrl+Y (Undo / Redo), Ctrl+L (Levels), Ctrl+Shift+S (Optimize & Export), Ctrl+W (Close image), [ / ] (Resize brush or watermark).";

            FluentInfoDialog.Show(this, helpText, "Quick Image Converter — Help & Features", width: 640);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var about = new AboutBox1();
            about.ShowDialog(this);
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowSettingsDialog();
        }

        private void ShowSettingsDialog()
        {
            using var settingsForm = new fSettings();
            settingsForm.ShowDialog(this);
        }

        private void ShowFolderConvertDialog()
        {
            using var folderConvert = new FolderConvert();
            folderConvert.ShowDialog(this);
        }

        /// <summary>
        /// Modern rounded Fluent card control with smooth hover highlight and accent indicator.
        /// </summary>
        private sealed class ActionCard : Panel
        {
            private readonly bool _isPrimaryAccent;
            private bool _isHovered;

            public event EventHandler CardClicked;

            public ActionCard(string title, string description, Image icon, bool isPrimaryAccent = false)
            {
                _isPrimaryAccent = isPrimaryAccent;
                DoubleBuffered = true;
                BackColor = ModernTheme.Surface;
                Cursor = Cursors.Hand;
                Tag = "PreserveColors";

                var iconContainer = new Panel
                {
                    Location = new Point(18, 18),
                    Size = new Size(46, 46),
                    BackColor = isPrimaryAccent ? ModernTheme.AccentSubtle : ModernTheme.SurfaceElevated,
                    Tag = "PreserveColors",
                    Cursor = Cursors.Hand
                };
                ModernTheme.ApplyRoundedRegion(iconContainer, 10);

                var pic = new PictureBox
                {
                    Image = icon,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Location = new Point(7, 7),
                    Size = new Size(32, 32),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };
                iconContainer.Controls.Add(pic);

                var lblTitle = new Label
                {
                    Text = title,
                    Font = ModernTheme.CreateFont(11.5f, FontStyle.Bold),
                    ForeColor = ModernTheme.TextPrimary,
                    Location = new Point(16, 76),
                    Size = new Size(184, 24),
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors",
                    Cursor = Cursors.Hand
                };

                var lblDesc = new Label
                {
                    Text = description,
                    Font = ModernTheme.CreateFont(8.8f, FontStyle.Regular),
                    ForeColor = ModernTheme.TextSecondary,
                    Location = new Point(16, 102),
                    Size = new Size(184, 42),
                    BackColor = Color.Transparent,
                    Tag = "PreserveColors",
                    Cursor = Cursors.Hand
                };

                Controls.AddRange(new Control[] { iconContainer, lblTitle, lblDesc });

                WireInteractions(this);
                WireInteractions(iconContainer);
                WireInteractions(pic);
                WireInteractions(lblTitle);
                WireInteractions(lblDesc);
            }

            private void WireInteractions(Control ctrl)
            {
                ctrl.MouseEnter += (s, e) =>
                {
                    if (!Enabled) return;
                    _isHovered = true;
                    Invalidate();
                };
                ctrl.MouseLeave += (s, e) =>
                {
                    if (!ClientRectangle.Contains(PointToClient(Cursor.Position)))
                    {
                        _isHovered = false;
                        Invalidate();
                    }
                };
                ctrl.Click += (s, e) =>
                {
                    if (Enabled)
                        CardClicked?.Invoke(this, EventArgs.Empty);
                };
            }

            protected override void OnEnabledChanged(EventArgs e)
            {
                base.OnEnabledChanged(e);
                if (!Enabled) _isHovered = false;
                Cursor = Enabled ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Parent?.BackColor ?? ModernTheme.Background);

                var rect = new Rectangle(1, 1, Width - 3, Height - 3);
                using var path = ModernTheme.CreateRoundedRectanglePath(rect, 10);

                Color fillColor = !Enabled
                    ? Color.FromArgb(25, 27, 33)
                    : _isHovered ? ModernTheme.SurfaceElevated : ModernTheme.Surface;

                Color borderColor = !Enabled
                    ? Color.FromArgb(40, 44, 54)
                    : _isHovered
                        ? ModernTheme.Accent
                        : _isPrimaryAccent ? Color.FromArgb(65, 95, 150) : ModernTheme.Border;

                using var brush = new SolidBrush(fillColor);
                using var pen = new Pen(borderColor, _isHovered ? 1.8f : 1f);
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }
        }
    }
}
