using ByteSizeLib;
using ImageMagick;
using InfoBox;
using System.Diagnostics;
using System.Globalization;

namespace qimc
{
    public partial class fSettings : Form
    {
        private readonly ulong _totalMemBytes;
        private Font _selectedCaptionFont;
        private Font _captionColorButtonPreviewFont;
        private Color _selectedCaptionColor;
        private ComboBox _cbBatchWorkers;
        private readonly List<int> _batchWorkerValues = new();

        public fSettings()
        {
            InitializeComponent();

            _totalMemBytes = Globals.GetTotalPhysicalMemory();
            var settings = Properties.Settings.Default;

            // Temp directory
            string tempDir = string.IsNullOrWhiteSpace(settings.TempDirectory) || !Directory.Exists(settings.TempDirectory)
                ? Path.GetTempPath()
                : settings.TempDirectory;
            settingTempDir.Text = tempDir;

            // System & max memory
            var totalMemGiB = ByteSize.FromBytes(_totalMemBytes);
            settingTotalMem.Text = totalMemGiB.ToString("GiB");

            float maxMemPct = (settings.MaxMemPct > 0f && settings.MaxMemPct <= 1f)
                ? settings.MaxMemPct
                : 0.25f;
            settingMaxMem.Text = maxMemPct.ToString("0.##", CultureInfo.InvariantCulture);
            UpdateAssignedMemoryLabel(maxMemPct);

            // Watermark & caption settings
            watermarkTransparency.Value = Math.Clamp(settings.WatermarkTransparency, (int)watermarkTransparency.Minimum, (int)watermarkTransparency.Maximum);
            tbWatermarkWidth.Text = Math.Max(1u, settings.WatermarkWidth).ToString();
            tbWatermarkHeight.Text = Math.Max(1u, settings.WatermarkHeight).ToString();

            _selectedCaptionFont = settings.WatermarkFont ?? new Font("Arial", 8.25F);
            UpdateCaptionFontButton();

            _selectedCaptionColor = settings.CaptionColor.IsEmpty ? Color.Red : settings.CaptionColor;
            UpdateCaptionColorButton();

            // Image processing settings
            settingJpegQuality.Value = Math.Clamp(settings.JpegQuality, (uint)settingJpegQuality.Minimum, (uint)settingJpegQuality.Maximum);
            numericQuantizeColours.Value = Math.Clamp(settings.QuantizeColours, (uint)numericQuantizeColours.Minimum, (uint)numericQuantizeColours.Maximum);
            settingSkewPct.Value = Math.Clamp(settings.SkewPct, (uint)settingSkewPct.Minimum, (uint)settingSkewPct.Maximum);

            // OCR settings
            txtOCRDataPath.Text = string.IsNullOrEmpty(settings.OCRDataPath) ? "-" : settings.OCRDataPath;
            cbEnableOCR.Checked = settings.OCREnabled;

            InitializeBatchWorkersControls(settings.BatchWorkerThreads);
            AddSettingInfoButtons();

            bCaptionColor.Tag = "ColorSwatch";
            label3.Tag = "Muted";
            ModernTheme.Apply(this, bOK);
            UpdateCaptionColorButton();
        }

        private void AddSettingInfoButtons()
        {
            // Temp Directory
            AddInfoButton(
                groupBox1,
                new Point(116, 46),
                "What is the Temp Directory used for?",
                "About Temp Directory",
                "ImageMagick uses this folder to store temporary pixel cache files whenever an image is too large to fit inside the Max Memory limit.\n\n" +
                "• By default, it uses your Windows temporary folder.\n" +
                "• You only need to change this if your system drive is low on free space and you want to point it to a larger or faster drive (such as an SSD).");

            // JPEG Quality
            AddInfoButton(
                groupBox3,
                new Point(258, 52),
                "What does JPEG Quality control?",
                "About JPEG Quality",
                "Controls the compression level (0 to 100) whenever you save an image as JPEG or batch-convert a folder to JPEG.\n\n" +
                "• Higher values (90–100) keep sharper detail but produce larger files.\n" +
                "• Lower values create much smaller files but can introduce blocky compression artifacts.\n" +
                "• 85–92 is ideal for most photographs (default: 90).");

            // Quantize Colors
            AddInfoButton(
                groupBox3,
                new Point(258, 102),
                "What does Quantize Colors do?",
                "About Quantize Colors",
                "Sets the maximum number of distinct colours used when you run Adjustments → Quantize.\n\n" +
                "• Lower values (e.g. 8–32) simplify the colour palette for a posterized/retro art look or smaller GIF files.\n" +
                "• Higher values (e.g. 128–256) preserve smoother colour gradients while still reducing colour count.");

            // Skew Percent
            AddInfoButton(
                groupBox3,
                new Point(258, 147),
                "What does Skew Percent control?",
                "About Skew Percent",
                "Sets the edge-detection threshold used by Edit → De-Skew to automatically straighten crooked scanned documents or photos.\n\n" +
                "• 40% is ImageMagick's recommended default and works well for most dark-on-light scans.\n" +
                "• Adjust up or down if De-Skew under-corrects or misreads faint page edges.");

            // Watermark / Caption Transparency
            AddInfoButton(
                groupBox2,
                new Point(464, 41),
                "How does Transparency work?",
                "About Watermark & Caption Transparency",
                "Controls how see-through Image Watermarks and Text Captions appear (including captions added during folder conversion).\n\n" +
                "• 0 = Completely solid (fully opaque)\n" +
                "• 50 = Semi-transparent (ideal for subtle watermarks)\n" +
                "• 100 = Completely invisible (fully transparent)");

            // OCR
            AddInfoButton(
                groupBox4,
                new Point(122, 31),
                "How do I set up OCR?",
                "About OCR (Text Extraction)",
                "OCR (Optical Character Recognition) uses the Tesseract engine to extract editable text from images via Tools → OCR.\n\n" +
                "Setup steps:\n" +
                "1. Click 'Download Training Data' and download 'eng.traineddata'.\n" +
                "2. Save it in a folder on your PC, then click 'Select' to choose that folder.\n" +
                "3. Tick 'Enable OCR' and click OK.");
        }

        private void InitializeBatchWorkersControls(int savedWorkers)
        {
            int cores = Math.Max(1, Environment.ProcessorCount);
            int autoCount = Math.Clamp(cores / 2, 1, 4);

            var lblBatchWorkers = new Label
            {
                Text = "Batch Workers",
                AutoSize = true,
                Location = new Point(17, 178)
            };

            _cbBatchWorkers = new ComboBox
            {
                Location = new Point(166, 174),
                Size = new Size(231, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            toolTip1.SetToolTip(_cbBatchWorkers, "Number of images converted simultaneously during Convert Folder");

            _batchWorkerValues.Clear();
            _batchWorkerValues.Add(0);
            _cbBatchWorkers.Items.Add($"Auto (Recommended — {autoCount} workers)");

            _batchWorkerValues.Add(1);
            _cbBatchWorkers.Items.Add("1 (Sequential — lowest RAM)");

            int[] candidates = { 2, 3, 4, 6, 8, 12, 16, 24, 32 };
            foreach (int c in candidates)
            {
                if (c <= cores && !_batchWorkerValues.Contains(c))
                {
                    _batchWorkerValues.Add(c);
                    _cbBatchWorkers.Items.Add($"{c} workers");
                }
            }
            if (cores > 1 && !_batchWorkerValues.Contains(cores))
            {
                _batchWorkerValues.Add(cores);
                _cbBatchWorkers.Items.Add($"{cores} workers (all cores)");
            }

            int selectedIdx = _batchWorkerValues.IndexOf(savedWorkers);
            if (selectedIdx < 0 && savedWorkers > 0)
            {
                int clamped = Math.Clamp(savedWorkers, 1, cores);
                _batchWorkerValues.Add(clamped);
                _cbBatchWorkers.Items.Add($"{clamped} workers");
                selectedIdx = _batchWorkerValues.Count - 1;
            }
            _cbBatchWorkers.SelectedIndex = Math.Max(0, selectedIdx);

            var lblCpuCoresTitle = new Label
            {
                Text = "CPU Cores Available",
                AutoSize = true,
                Location = new Point(445, 178)
            };

            var lblCpuCoresVal = new Label
            {
                Text = cores.ToString(),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(578, 178)
            };

            groupBox1.Controls.AddRange(new Control[]
            {
                lblBatchWorkers, _cbBatchWorkers, lblCpuCoresTitle, lblCpuCoresVal
            });

            AddInfoButton(
                groupBox1,
                new Point(116, 173),
                "What does Batch Workers control?",
                "About Batch Workers",
                $"Controls how many images Convert Folder processes at the same time (this PC has {cores} logical CPU cores).\n\n" +
                $"• Auto (Recommended): Uses {autoCount} workers for a fast, balanced speedup without overloading memory.\n" +
                "• Higher values: Faster batch conversion on multi-core PCs, but uses more CPU and RAM.\n" +
                "• 1 (Sequential): Converts one image at a time — best for huge 50+ MP RAW/TIFF files or keeping your PC quiet.");
        }

        private void AddInfoButton(Control parent, Point location, string tooltip, string title, string message)
        {
            var btn = new Button
            {
                Text = "i",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Location = location,
                Size = new Size(24, 24),
                TabStop = false
            };
            toolTip1.SetToolTip(btn, tooltip);
            btn.Click += (s, e) => InformationBox.Show(message, title: title, sound: InformationBoxSound.None);
            parent.Controls.Add(btn);
        }

        private void UpdateCaptionFontButton()
        {
            bCaptionFont.Text = $"{_selectedCaptionFont.Name} {_selectedCaptionFont.Size:F1}pt";
        }

        private void UpdateCaptionColorButton()
        {
            bCaptionColor.ForeColor = _selectedCaptionColor;

            // Use a neutral dark or light button surface so the foreground colour is always clearly legible
            double luminance = (0.299 * _selectedCaptionColor.R + 0.587 * _selectedCaptionColor.G + 0.114 * _selectedCaptionColor.B) / 255.0;
            bCaptionColor.BackColor = luminance < 0.25
                ? Color.FromArgb(226, 232, 240)
                : ModernTheme.SurfaceElevated;

            if (_selectedCaptionFont != null)
            {
                float previewSize = Math.Clamp(_selectedCaptionFont.Size, 8f, 16f);
                var oldPreviewFont = _captionColorButtonPreviewFont;
                try
                {
                    _captionColorButtonPreviewFont = new Font(_selectedCaptionFont.FontFamily, previewSize, _selectedCaptionFont.Style);
                }
                catch
                {
                    _captionColorButtonPreviewFont = new Font(_selectedCaptionFont.FontFamily, previewSize);
                }
                bCaptionColor.Font = _captionColorButtonPreviewFont;
                oldPreviewFont?.Dispose();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            bCaptionColor.Font = Font;
            _captionColorButtonPreviewFont?.Dispose();
            _captionColorButtonPreviewFont = null;
            base.OnFormClosed(e);
        }

        private void UpdateAssignedMemoryLabel(float maxMemPct)
        {
            double maxAssignedMem = _totalMemBytes * (double)maxMemPct;
            var maxAssignedMemVal = ByteSize.FromBytes(maxAssignedMem);
            settingMaxMemoryAssigned.Text = maxAssignedMemVal.ToString("GiB");
        }

        private static bool TryParseMaxMemPct(string text, out float value)
        {
            if (float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value) ||
                float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
            {
                return value > 0f && value <= 1f;
            }
            return false;
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            // Validate temp directory
            string tempDir = settingTempDir.Text.Trim();
            if (string.IsNullOrWhiteSpace(tempDir) || !Directory.Exists(tempDir))
            {
                MessageBox.Show("Please select an existing Temporary Directory.", "Invalid Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                settingTempDir.Focus();
                return;
            }

            // Validate max memory percentage
            if (!TryParseMaxMemPct(settingMaxMem.Text.Trim(), out float maxMemPct))
            {
                MessageBox.Show("Max Memory must be a number greater than 0 and at most 1.0 (e.g. 0.25 for 25%).", "Invalid Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                settingMaxMem.Focus();
                return;
            }

            // Validate watermark dimensions
            if (!uint.TryParse(tbWatermarkWidth.Text.Trim(), out uint watermarkWidth) || watermarkWidth == 0)
            {
                MessageBox.Show("Watermark width must be a positive whole number.", "Invalid Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbWatermarkWidth.Focus();
                return;
            }

            if (!uint.TryParse(tbWatermarkHeight.Text.Trim(), out uint watermarkHeight) || watermarkHeight == 0)
            {
                MessageBox.Show("Watermark height must be a positive whole number.", "Invalid Setting", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbWatermarkHeight.Focus();
                return;
            }

            string ocrPath = txtOCRDataPath.Text == "-" ? string.Empty : txtOCRDataPath.Text.Trim();
            if (cbEnableOCR.Checked && (string.IsNullOrWhiteSpace(ocrPath) || !Directory.Exists(ocrPath)))
            {
                MessageBox.Show("OCR is enabled, but the Tesseract training data folder is not set or does not exist. Please select a valid folder or disable OCR.", "Invalid OCR Path", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Commit to user settings
            var settings = Properties.Settings.Default;
            settings.TempDirectory = tempDir;
            settings.MaxMemPct = maxMemPct;
            settings.JpegQuality = (uint)settingJpegQuality.Value;
            settings.QuantizeColours = (uint)numericQuantizeColours.Value;
            settings.SkewPct = (uint)settingSkewPct.Value;
            settings.WatermarkTransparency = (int)watermarkTransparency.Value;
            settings.WatermarkWidth = watermarkWidth;
            settings.WatermarkHeight = watermarkHeight;
            settings.WatermarkFont = _selectedCaptionFont;
            settings.CaptionColor = _selectedCaptionColor;
            settings.OCREnabled = cbEnableOCR.Checked;
            settings.OCRDataPath = ocrPath;
            settings.BatchWorkerThreads = (_cbBatchWorkers != null && _cbBatchWorkers.SelectedIndex >= 0 && _cbBatchWorkers.SelectedIndex < _batchWorkerValues.Count)
                ? _batchWorkerValues[_cbBatchWorkers.SelectedIndex]
                : 0;
            settings.Save();

            // Refresh Globals and apply runtime configuration
            Globals.LoadFromSettings();

            try
            {
                Globals.ApplyMemoryLimit(Globals.myMaxMemPct);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to apply memory limit: {ex.Message}", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Update OCR menu item if ImageDisplay is open
            if (Application.OpenForms["ImageDisplay"] is ImageDisplay imageDisplay)
            {
                imageDisplay.SetOCRMenuItemState(Globals.OCREnabled);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void settingMaxMem_TextChanged(object sender, EventArgs e)
        {
            if (TryParseMaxMemPct(settingMaxMem.Text.Trim(), out float parsedPct))
            {
                UpdateAssignedMemoryLabel(parsedPct);
            }
            else
            {
                settingMaxMemoryAssigned.Text = "Invalid (0.01 - 1.0)";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (Directory.Exists(settingTempDir.Text))
            {
                folderBrowserDialog1.SelectedPath = settingTempDir.Text;
            }

            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog1.SelectedPath))
            {
                settingTempDir.Text = folderBrowserDialog1.SelectedPath;
            }
        }

        private void bCaptionFont_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = _selectedCaptionFont;
            if (fontDialog1.ShowDialog(this) == DialogResult.OK)
            {
                _selectedCaptionFont = (Font)fontDialog1.Font.Clone();
                UpdateCaptionFontButton();
                UpdateCaptionColorButton();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            colorDialog1.Color = _selectedCaptionColor;
            if (colorDialog1.ShowDialog(this) == DialogResult.OK)
            {
                _selectedCaptionColor = colorDialog1.Color;
                UpdateCaptionColorButton();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (Directory.Exists(txtOCRDataPath.Text))
            {
                folderBrowserDialogOCRPath.SelectedPath = txtOCRDataPath.Text;
            }

            if (folderBrowserDialogOCRPath.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialogOCRPath.SelectedPath))
            {
                txtOCRDataPath.Text = folderBrowserDialogOCRPath.SelectedPath;
            }
        }

        private void bMaxMemInfo_Click(object sender, EventArgs e)
        {
            InformationBox.Show(
                "Max Memory sets the maximum fraction of your system RAM that ImageMagick's pixel cache can use (for example, 0.25 = 25%).\n\n" +
                "• It does not reserve or pre-allocate RAM up front.\n" +
                "• When image processing exceeds this limit, ImageMagick spills pixel data to temporary files in your Temp Directory.\n" +
                "• Higher values keep large 16-bit images and edits in RAM for faster performance; lower values reduce memory usage at the cost of slower disk caching.\n\n" +
                "The default of 0.25 (25%) is recommended for most systems.",
                title: "About Max Memory",
                sound: InformationBoxSound.None);
        }

        private void bDlTestData_Click(object sender, EventArgs e)
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "https://github.com/tesseract-ocr/tessdata",
                    UseShellExecute = true
                };
                Process.Start(psi);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open the URL. Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
