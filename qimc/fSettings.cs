using ByteSizeLib;
using ImageMagick;
using System.Diagnostics;
using System.Globalization;

namespace qimc
{
    public partial class fSettings : Form
    {
        private readonly ulong _totalMemBytes;
        private Font _selectedCaptionFont;
        private Color _selectedCaptionColor;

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

            bCaptionColor.Tag = "ColorSwatch";
            label3.Tag = "Muted";
            ModernTheme.Apply(this, bOK);
            UpdateCaptionColorButton();
        }

        private void UpdateCaptionFontButton()
        {
            bCaptionFont.Text = $"{_selectedCaptionFont.Name} {_selectedCaptionFont.Size:F1}pt";
        }

        private void UpdateCaptionColorButton()
        {
            bCaptionColor.BackColor = _selectedCaptionColor;
            double luminance = (0.299 * _selectedCaptionColor.R + 0.587 * _selectedCaptionColor.G + 0.114 * _selectedCaptionColor.B) / 255.0;
            bCaptionColor.ForeColor = luminance > 0.5 ? Color.Black : Color.White;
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
