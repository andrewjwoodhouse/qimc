using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public partial class FolderConvert : Form
    {
        private sealed record FormatSpec(string DisplayName, MagickFormat Format, string[] Extensions, string OutputExtension);

        private static readonly FormatSpec[] SourceFormats =
        {
            new("JPEG", MagickFormat.Jpeg, new[] { ".jpg", ".jpeg" }, "jpg"),
            new("GIF",  MagickFormat.Gif,  new[] { ".gif" },          "gif"),
            new("BMP",  MagickFormat.Bmp,  new[] { ".bmp" },          "bmp"),
            new("TIFF", MagickFormat.Tiff, new[] { ".tif", ".tiff" }, "tif"),
            new("PNG",  MagickFormat.Png,  new[] { ".png" },          "png"),
            new("PSD",  MagickFormat.Psd,  new[] { ".psd" },          "psd"),
            new("HEIC", MagickFormat.Heic, new[] { ".heic" },         "heic"),
            new("HEIF", MagickFormat.Heif, new[] { ".heif" },         "heif"),
            new("WEBP", MagickFormat.WebP, new[] { ".webp" },         "webp"),
            new("PCX",  MagickFormat.Pcx,  new[] { ".pcx" },          "pcx")
        };

        private static readonly FormatSpec[] TargetFormats =
        {
            new("JPEG", MagickFormat.Jpeg, new[] { ".jpg", ".jpeg" }, "jpg"),
            new("GIF",  MagickFormat.Gif,  new[] { ".gif" },          "gif"),
            new("BMP",  MagickFormat.Bmp,  new[] { ".bmp" },          "bmp"),
            new("TIFF", MagickFormat.Tiff, new[] { ".tif", ".tiff" }, "tif"),
            new("PNG",  MagickFormat.Png,  new[] { ".png" },          "png"),
            new("PSD",  MagickFormat.Psd,  new[] { ".psd" },          "psd"),
            new("WEBP", MagickFormat.WebP, new[] { ".webp" },         "webp"),
            new("PCX",  MagickFormat.Pcx,  new[] { ".pcx" },          "pcx")
        };

        private CancellationTokenSource _cts;
        private bool _isConverting;
        private Font _captionFont;
        private Color _captionColor;

        public FolderConvert()
        {
            InitializeComponent();

            cbFolderExtSel.Items.Clear();
            foreach (var fmt in SourceFormats)
                cbFolderExtSel.Items.Add(fmt.DisplayName);
            cbFolderExtSel.SelectedIndex = 0;

            cbFolderExtSelTarget.Items.Clear();
            foreach (var fmt in TargetFormats)
                cbFolderExtSelTarget.Items.Add(fmt.DisplayName);
            cbFolderExtSelTarget.SelectedIndex = 4; // PNG

            // Caption position presets
            cbCaptionPosition.Items.Clear();
            foreach (var preset in CaptionRenderer.PositionPresets)
                cbCaptionPosition.Items.Add(preset);
            cbCaptionPosition.SelectedItem = "Bottom Right";

            // Default caption font and colour from Settings (without mutating Settings when overridden)
            var settings = Properties.Settings.Default;
            var defaultFont = settings.WatermarkFont ?? Globals.waterMarkFont ?? new Font("Arial", 8.25f);
            _captionFont = (Font)defaultFont.Clone();
            _captionColor = !settings.CaptionColor.IsEmpty
                ? settings.CaptionColor
                : Globals.MagickColorToColor(Globals.captionColor);

            UpdateCaptionFontButton();
            UpdateCaptionColorButton();
            UpdateCaptionControlsEnabled();

            bCaptionColor.Tag = "ColorSwatch";
            ModernTheme.Apply(this, bOK);
            UpdateCaptionColorButton();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isConverting)
            {
                _cts?.Cancel();
            }
            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _captionFont?.Dispose();
            _captionFont = null;
            base.OnFormClosed(e);
        }

        private void UpdateCaptionFontButton()
        {
            string style = (_captionFont.Bold, _captionFont.Italic) switch
            {
                (true, true) => " Bold Italic",
                (true, false) => " Bold",
                (false, true) => " Italic",
                _ => string.Empty
            };
            bCaptionFont.Text = $"{_captionFont.Name} {_captionFont.Size:0.##}pt{style}";
        }

        private void UpdateCaptionColorButton()
        {
            bCaptionColor.BackColor = _captionColor;
            double lum = (0.299 * _captionColor.R + 0.587 * _captionColor.G + 0.114 * _captionColor.B) / 255.0;
            bCaptionColor.ForeColor = lum > 0.5 ? Color.Black : Color.White;
            bCaptionColor.Text = $"#{_captionColor.R:X2}{_captionColor.G:X2}{_captionColor.B:X2}";
        }

        private void UpdateCaptionControlsEnabled()
        {
            bool enabled = cbAddCaption.Checked && !_isConverting;
            lblCaptionText.Enabled = enabled;
            txtCaptionText.Enabled = enabled;
            lblCaptionPosition.Enabled = enabled;
            cbCaptionPosition.Enabled = enabled;
            lblCaptionStyle.Enabled = enabled;
            bCaptionFont.Enabled = enabled;
            bCaptionColor.Enabled = enabled;
        }

        private void SetControlsEnabled(bool enabled)
        {
            bOK.Enabled = enabled;
            bSelectFolder.Enabled = enabled;
            cbFolderExtSel.Enabled = enabled;
            cbFolderExtSelTarget.Enabled = enabled;
            cbFileAppend.Enabled = enabled;
            txtAppend.Enabled = enabled;
            cbStripMetadata.Enabled = enabled;
            cbAddCaption.Enabled = enabled;
            UpdateCaptionControlsEnabled();
        }

        private void cbAddCaption_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCaptionControlsEnabled();
            if (cbAddCaption.Checked)
            {
                txtCaptionText.Focus();
            }
        }

        private void bCaptionFont_Click(object sender, EventArgs e)
        {
            using var fontDialog = new FontDialog { Font = _captionFont };
            if (fontDialog.ShowDialog(this) == DialogResult.OK)
            {
                var oldFont = _captionFont;
                _captionFont = (Font)fontDialog.Font.Clone();
                oldFont?.Dispose();
                UpdateCaptionFontButton();
            }
        }

        private void bCaptionColor_Click(object sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog { Color = _captionColor, FullOpen = true };
            if (colorDialog.ShowDialog(this) == DialogResult.OK)
            {
                _captionColor = colorDialog.Color;
                UpdateCaptionColorButton();
            }
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            if (_isConverting)
            {
                _cts?.Cancel();
                bCancel.Enabled = false;
            }
            else
            {
                Close();
            }
        }

        private void bSelectFolder_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog1.SelectedPath))
            {
                txtFolderPath.Text = folderBrowserDialog1.SelectedPath;
                Globals.folderPath = folderBrowserDialog1.SelectedPath;
            }
        }

        private async void bOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Globals.folderPath) || txtFolderPath.Text == "Not selected" || !Directory.Exists(Globals.folderPath))
            {
                MessageBox.Show("Please select an existing folder and format.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbFolderExtSel.SelectedIndex < 0 || cbFolderExtSelTarget.SelectedIndex < 0)
            {
                MessageBox.Show("Please select both source and target formats.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool addCaption = cbAddCaption.Checked;
            bool stripMetadata = cbStripMetadata.Checked;
            string captionText = txtCaptionText.Text;
            string captionPosition = cbCaptionPosition.SelectedItem?.ToString() ?? "Bottom Right";

            if (addCaption && string.IsNullOrWhiteSpace(captionText))
            {
                MessageBox.Show("Please enter caption text or uncheck 'Add text caption'.", "Caption Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCaptionText.Focus();
                return;
            }

            var sourceSpec = SourceFormats[cbFolderExtSel.SelectedIndex];
            var targetSpec = TargetFormats[cbFolderExtSelTarget.SelectedIndex];

            Globals.folderConvExt = sourceSpec.DisplayName;
            Globals.folderConvExtTarget = targetSpec.DisplayName;

            bool shouldAppend = cbFileAppend.Checked;
            string appendText = shouldAppend ? txtAppend.Text : string.Empty;

            if (sourceSpec.Format == targetSpec.Format && string.IsNullOrEmpty(appendText))
            {
                var overwriteChoice = MessageBox.Show(
                    "Source and target formats are identical with no filename suffix. Existing files may be overwritten. Continue?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (overwriteChoice != DialogResult.Yes)
                    return;
            }

            string folderPath = Globals.folderPath;
            List<string> files;
            try
            {
                files = Directory.EnumerateFiles(folderPath)
                    .Where(file => sourceSpec.Extensions.Any(ext => file.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to read folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (files.Count == 0)
            {
                MessageBox.Show($"No {sourceSpec.DisplayName} image files found in the selected folder.", "No Files Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string captionSummary = addCaption
                ? $"\nCaption: \"{captionText}\" ({captionPosition})"
                : string.Empty;
            string stripSummary = stripMetadata
                ? "\nMetadata: Strip EXIF / GPS"
                : string.Empty;
            string confirmTxt = $"Convert {files.Count} {sourceSpec.DisplayName} image(s) to {targetSpec.DisplayName} in folder:\n{folderPath}{captionSummary}{stripSummary}?";
            if (MessageBox.Show(confirmTxt, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = files.Count;
            progressBar1.Value = 0;
            progressBar1.Visible = true;

            int successCount = 0;
            int failCount = 0;
            var errors = new List<string>();
            uint jpegQuality = Properties.Settings.Default.JpegQuality;
            int captionTransparency = Globals.waterMarkTransparency;

            // Snapshot caption font/color for background thread safety
            using var captionFontSnapshot = addCaption ? (Font)_captionFont.Clone() : null;
            Color captionColorSnapshot = _captionColor;

            _cts = new CancellationTokenSource();
            var token = _cts.Token;
            var progress = new Progress<int>(value =>
            {
                if (!IsDisposed && progressBar1.IsHandleCreated)
                {
                    progressBar1.Value = Math.Clamp(value, progressBar1.Minimum, progressBar1.Maximum);
                }
            });

            _isConverting = true;
            SetControlsEnabled(false);
            Cursor = Cursors.WaitCursor;

            bool canceled = false;
            try
            {
                await Task.Run(() =>
                {
                    // Render caption once and reuse across all converted images
                    using var renderedCaption = addCaption
                        ? CaptionRenderer.RenderCaption(captionText, captionFontSnapshot, captionColorSnapshot, captionTransparency)
                        : null;

                    int processed = 0;
                    foreach (var file in files)
                    {
                        if (token.IsCancellationRequested)
                        {
                            canceled = true;
                            break;
                        }

                        try
                        {
                            using var tmpImg = new MagickImage(file);
                            if (renderedCaption != null || stripMetadata)
                            {
                                tmpImg.AutoOrient();
                            }

                            if (renderedCaption != null)
                            {
                                var pos = CaptionRenderer.CalculatePresetPosition(
                                    (int)tmpImg.Width,
                                    (int)tmpImg.Height,
                                    (int)renderedCaption.Width,
                                    (int)renderedCaption.Height,
                                    captionPosition);
                                tmpImg.Composite(renderedCaption, pos.X, pos.Y, CompositeOperator.Over);
                            }

                            if (stripMetadata)
                            {
                                tmpImg.Strip();
                            }

                            tmpImg.Format = targetSpec.Format;
                            if (targetSpec.Format == MagickFormat.Jpeg)
                            {
                                tmpImg.Quality = jpegQuality;
                            }

                            string dir = Path.GetDirectoryName(file) ?? folderPath;
                            string baseName = Path.GetFileNameWithoutExtension(file);
                            string newFile = Path.Combine(dir, $"{baseName}{appendText}.{targetSpec.OutputExtension}");

                            tmpImg.Write(newFile);
                            Interlocked.Increment(ref successCount);
                        }
                        catch (Exception ex)
                        {
                            Interlocked.Increment(ref failCount);
                            lock (errors)
                            {
                                errors.Add($"{Path.GetFileName(file)}: {ex.Message}");
                            }
                        }

                        processed++;
                        ((IProgress<int>)progress).Report(processed);
                    }
                });
            }
            finally
            {
                _isConverting = false;
                _cts?.Dispose();
                _cts = null;

                if (!IsDisposed)
                {
                    Cursor = Cursors.Default;
                    progressBar1.Visible = false;
                    SetControlsEnabled(true);
                    bCancel.Enabled = true;
                }
            }

            if (IsDisposed)
                return;

            if (canceled)
            {
                MessageBox.Show($"Image conversion canceled.\nCompleted before cancel: {successCount}, Failed: {failCount}", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
                return;
            }

            string resultMsg = $"Image conversion done.\nSuccess: {successCount}, Failed: {failCount}";
            if (failCount > 0)
            {
                resultMsg += "\n\nErrors:\n" + string.Join("\n", errors.Take(20));
                if (errors.Count > 20)
                    resultMsg += $"\n...and {errors.Count - 20} more.";
            }
            MessageBox.Show(resultMsg, "Conversion Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = folderPath,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to open Explorer for '{folderPath}': {ex.Message}");
            }

            Close();
        }
    }
}
