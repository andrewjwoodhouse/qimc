using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public partial class FolderConvert : Form
    {
        private sealed record FormatSpec(string DisplayName, MagickFormat? Format, string[] Extensions, string OutputExtension);

        private static readonly FormatSpec[] SourceFormats =
        {
            new("All Supported Images", null, ImageFormatCatalog.AllSupportedOpenExtensions, string.Empty),
            new("JPEG",       MagickFormat.Jpeg, new[] { ".jpg", ".jpeg" }, "jpg"),
            new("PNG",        MagickFormat.Png,  new[] { ".png" },          "png"),
            new("WEBP",       MagickFormat.WebP, new[] { ".webp" },         "webp"),
            new("AVIF",       MagickFormat.Avif, new[] { ".avif" },         "avif"),
            new("JPEG XL",    MagickFormat.Jxl,  new[] { ".jxl" },          "jxl"),
            new("HEIC",       MagickFormat.Heic, new[] { ".heic" },         "heic"),
            new("HEIF",       MagickFormat.Heif, new[] { ".heif" },         "heif"),
            new("GIF",        MagickFormat.Gif,  new[] { ".gif" },          "gif"),
            new("BMP",        MagickFormat.Bmp,  new[] { ".bmp" },          "bmp"),
            new("TIFF",       MagickFormat.Tiff, new[] { ".tif", ".tiff" }, "tif"),
            new("TGA",        MagickFormat.Tga,  new[] { ".tga" },          "tga"),
            new("ICO",        MagickFormat.Ico,  new[] { ".ico" },          "ico"),
            new("SVG",        MagickFormat.Svg,  new[] { ".svg" },          "svg"),
            new("PSD",        MagickFormat.Psd,  new[] { ".psd" },          "psd"),
            new("PCX",        MagickFormat.Pcx,  new[] { ".pcx" },          "pcx"),
            new("Camera RAW", null, new[] { ".dng", ".cr2", ".cr3", ".nef", ".arw", ".orf", ".rw2" }, string.Empty)
        };

        private static readonly FormatSpec[] TargetFormats =
        {
            new("JPEG",       MagickFormat.Jpeg, new[] { ".jpg", ".jpeg" }, "jpg"),
            new("PNG",        MagickFormat.Png,  new[] { ".png" },          "png"),
            new("WEBP",       MagickFormat.WebP, new[] { ".webp" },         "webp"),
            new("AVIF",       MagickFormat.Avif, new[] { ".avif" },         "avif"),
            new("JPEG XL",    MagickFormat.Jxl,  new[] { ".jxl" },          "jxl"),
            new("TIFF",       MagickFormat.Tiff, new[] { ".tif", ".tiff" }, "tif"),
            new("GIF",        MagickFormat.Gif,  new[] { ".gif" },          "gif"),
            new("BMP",        MagickFormat.Bmp,  new[] { ".bmp" },          "bmp"),
            new("TGA",        MagickFormat.Tga,  new[] { ".tga" },          "tga"),
            new("ICO (Multi)",MagickFormat.Ico,  new[] { ".ico" },          "ico"),
            new("PSD",        MagickFormat.Psd,  new[] { ".psd" },          "psd"),
            new("PCX",        MagickFormat.Pcx,  new[] { ".pcx" },          "pcx")
        };

        private CancellationTokenSource _cts;
        private bool _isConverting;
        private Font _captionFont;
        private Color _captionColor;
        private string _targetFolderPath = string.Empty;

        public FolderConvert()
        {
            InitializeComponent();

            cbFolderExtSel.Items.Clear();
            foreach (var fmt in SourceFormats)
                cbFolderExtSel.Items.Add(fmt.DisplayName);
            cbFolderExtSel.SelectedIndex = 0; // All Supported Images

            cbFolderExtSelTarget.Items.Clear();
            foreach (var fmt in TargetFormats)
                cbFolderExtSelTarget.Items.Add(fmt.DisplayName);
            cbFolderExtSelTarget.SelectedIndex = 1; // PNG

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
            UpdateResizeControlsEnabled();
            UpdateTargetFolderControlsEnabled();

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
            bCaptionColor.ForeColor = ModernTheme.GetContrastingTextColor(_captionColor);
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

        private void UpdateResizeControlsEnabled()
        {
            bool enabled = cbBatchResize.Checked && !_isConverting;
            lblMaxWidth.Enabled = enabled;
            numMaxWidth.Enabled = enabled;
            lblMaxHeight.Enabled = enabled;
            numMaxHeight.Enabled = enabled;
        }

        private void UpdateTargetFolderControlsEnabled()
        {
            bool useCustomTarget = !cbSameAsSource.Checked && !_isConverting;
            lblTargetFolder.Enabled = useCustomTarget;
            txtTargetFolderPath.Enabled = useCustomTarget;
            bSelectTargetFolder.Enabled = useCustomTarget;

            txtTargetFolderPath.Text = cbSameAsSource.Checked
                ? "Same as source folder"
                : (string.IsNullOrWhiteSpace(_targetFolderPath) ? "Not selected" : _targetFolderPath);
        }

        private void SetControlsEnabled(bool enabled)
        {
            bOK.Enabled = enabled;
            bSelectFolder.Enabled = enabled;
            cbSameAsSource.Enabled = enabled;
            cbFolderExtSel.Enabled = enabled;
            cbFolderExtSelTarget.Enabled = enabled;
            cbFileAppend.Enabled = enabled;
            txtAppend.Enabled = enabled;
            cbStripMetadata.Enabled = enabled;
            cbIncludeSubfolders.Enabled = enabled;
            cbBatchResize.Enabled = enabled;
            cbAddCaption.Enabled = enabled;
            UpdateTargetFolderControlsEnabled();
            UpdateResizeControlsEnabled();
            UpdateCaptionControlsEnabled();
        }

        private void cbSameAsSource_CheckedChanged(object sender, EventArgs e)
        {
            UpdateTargetFolderControlsEnabled();
        }

        private void cbBatchResize_CheckedChanged(object sender, EventArgs e)
        {
            UpdateResizeControlsEnabled();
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
            folderBrowserDialog1.Description = "Select Source Folder";
            if (!string.IsNullOrWhiteSpace(Globals.folderPath) && Directory.Exists(Globals.folderPath))
            {
                folderBrowserDialog1.InitialDirectory = Globals.folderPath;
            }

            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog1.SelectedPath))
            {
                txtFolderPath.Text = folderBrowserDialog1.SelectedPath;
                Globals.folderPath = folderBrowserDialog1.SelectedPath;
            }
        }

        private void bSelectTargetFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.Description = "Select Target Folder";
            string startDir = !string.IsNullOrWhiteSpace(_targetFolderPath) && Directory.Exists(_targetFolderPath)
                ? _targetFolderPath
                : Globals.folderPath;
            if (!string.IsNullOrWhiteSpace(startDir) && Directory.Exists(startDir))
            {
                folderBrowserDialog1.InitialDirectory = startDir;
            }

            if (folderBrowserDialog1.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowserDialog1.SelectedPath))
            {
                _targetFolderPath = folderBrowserDialog1.SelectedPath;
                txtTargetFolderPath.Text = _targetFolderPath;
            }
        }

        private static string NormalizeDirPath(string path)
        {
            return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        private async void bOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Globals.folderPath) || txtFolderPath.Text == "Not selected" || !Directory.Exists(Globals.folderPath))
            {
                MessageBox.Show("Please select an existing source folder.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool saveInSourceFolder = cbSameAsSource.Checked;
            string sourceFolder = Globals.folderPath;
            string targetRoot = saveInSourceFolder ? sourceFolder : _targetFolderPath;

            if (!saveInSourceFolder)
            {
                if (string.IsNullOrWhiteSpace(targetRoot) || !Directory.Exists(targetRoot))
                {
                    MessageBox.Show("Please select an existing target folder, or tick 'Save converted images in the same folder as source images'.", "Missing Target Folder", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            if (cbFolderExtSel.SelectedIndex < 0 || cbFolderExtSelTarget.SelectedIndex < 0)
            {
                MessageBox.Show("Please select both source and target formats.", "Missing Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool addCaption = cbAddCaption.Checked;
            bool stripMetadata = cbStripMetadata.Checked;
            bool includeSubfolders = cbIncludeSubfolders.Checked;
            bool batchResize = cbBatchResize.Checked;
            uint maxWidth = (uint)numMaxWidth.Value;
            uint maxHeight = (uint)numMaxHeight.Value;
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

            string normSource = NormalizeDirPath(sourceFolder);
            string normTarget = NormalizeDirPath(targetRoot);
            bool writingIntoSameFolder = saveInSourceFolder || string.Equals(normSource, normTarget, StringComparison.OrdinalIgnoreCase);

            bool couldOverwrite = writingIntoSameFolder &&
                                  string.IsNullOrEmpty(appendText) &&
                                  (sourceSpec.Format == null || sourceSpec.Format == targetSpec.Format);
            if (couldOverwrite)
            {
                var overwriteChoice = MessageBox.Show(
                    "Some existing source files may be overwritten because converted images are being saved into the source folder with no filename suffix. Continue?",
                    "Confirm Overwrite",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
                if (overwriteChoice != DialogResult.Yes)
                    return;
            }

            List<string> files;
            try
            {
                var searchOption = includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                bool targetIsNestedInsideSource = !writingIntoSameFolder &&
                    normTarget.StartsWith(normSource + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase);

                files = Directory.EnumerateFiles(sourceFolder, "*.*", searchOption)
                    .Where(file =>
                    {
                        if (targetIsNestedInsideSource &&
                            NormalizeDirPath(Path.GetDirectoryName(file) ?? string.Empty)
                                .StartsWith(normTarget, StringComparison.OrdinalIgnoreCase))
                        {
                            return false;
                        }
                        return sourceSpec.Extensions.Any(ext => file.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to read source folder: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (files.Count == 0)
            {
                MessageBox.Show($"No {sourceSpec.DisplayName} files found in the selected source folder.", "No Files Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string resizeSummary = batchResize ? $"\nResize: Fit within {maxWidth} × {maxHeight} px" : string.Empty;
            string captionSummary = addCaption ? $"\nCaption: \"{captionText}\" ({captionPosition})" : string.Empty;
            string stripSummary = stripMetadata ? "\nMetadata: Strip EXIF / GPS" : string.Empty;
            string subSummary = includeSubfolders ? " (including subfolders)" : string.Empty;
            string targetSummary = writingIntoSameFolder
                ? "\nTarget folder: Same as source folder"
                : $"\nTarget folder: {targetRoot}";
            string confirmTxt = $"Convert {files.Count} image(s) ({sourceSpec.DisplayName}) to {targetSpec.DisplayName}?\n\nSource folder: {sourceFolder}{subSummary}{targetSummary}{resizeSummary}{captionSummary}{stripSummary}";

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
            int captionOpacity = Globals.watermarkOpacity;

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
                    using var masterCaption = addCaption
                        ? CaptionRenderer.RenderCaption(captionText, captionFontSnapshot, captionColorSnapshot, captionOpacity)
                        : null;

                    int processed = 0;
                    int maxParallel = Globals.GetEffectiveBatchWorkerCount();
                    var parallelOpts = new ParallelOptions
                    {
                        MaxDegreeOfParallelism = maxParallel,
                        CancellationToken = token
                    };

                    try
                    {
                        Parallel.ForEach(
                            files,
                            parallelOpts,
                            () => masterCaption != null ? (MagickImage)masterCaption.Clone() : null,
                            (file, loopState, threadCaption) =>
                            {
                                if (token.IsCancellationRequested)
                                {
                                    loopState.Stop();
                                    return threadCaption;
                                }

                                try
                                {
                                    using var tmpImg = batchResize
                                        ? ImageFormatCatalog.LoadImage(file, maxWidth, maxHeight)
                                        : ImageFormatCatalog.LoadImage(file);

                                    if (threadCaption != null || stripMetadata || batchResize)
                                    {
                                        tmpImg.AutoOrient();
                                    }

                                    if (batchResize && (tmpImg.Width > maxWidth || tmpImg.Height > maxHeight))
                                    {
                                        var fitGeom = new MagickGeometry(maxWidth, maxHeight) { Greater = true };
                                        tmpImg.Resize(fitGeom);
                                    }

                                    if (threadCaption != null)
                                    {
                                        var pos = CaptionRenderer.CalculatePresetPosition(
                                            (int)tmpImg.Width,
                                            (int)tmpImg.Height,
                                            (int)threadCaption.Width,
                                            (int)threadCaption.Height,
                                            captionPosition);
                                        tmpImg.Composite(threadCaption, pos.X, pos.Y, CompositeOperator.Over);
                                    }

                                    if (stripMetadata)
                                    {
                                        tmpImg.Strip();
                                    }

                                    string fileDir = Path.GetDirectoryName(file) ?? sourceFolder;
                                    string outputDir;
                                    if (writingIntoSameFolder)
                                    {
                                        outputDir = fileDir;
                                    }
                                    else
                                    {
                                        string relDir = Path.GetRelativePath(sourceFolder, fileDir);
                                        outputDir = (relDir == "." || string.IsNullOrEmpty(relDir))
                                            ? targetRoot
                                            : Path.Combine(targetRoot, relDir);
                                        Directory.CreateDirectory(outputDir);
                                    }

                                    string baseName = Path.GetFileNameWithoutExtension(file);
                                    string newFile = Path.Combine(outputDir, $"{baseName}{appendText}.{targetSpec.OutputExtension}");

                                    ImageFormatCatalog.WriteImage(tmpImg, newFile, targetSpec.Format.Value, jpegQuality);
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

                                int done = Interlocked.Increment(ref processed);
                                ((IProgress<int>)progress).Report(done);
                                return threadCaption;
                            },
                            threadCaption => threadCaption?.Dispose());
                    }
                    catch (OperationCanceledException)
                    {
                        canceled = true;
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
                    FileName = targetRoot,
                    UseShellExecute = true,
                    Verb = "open"
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to open Explorer for '{targetRoot}': {ex.Message}");
            }

            Close();
        }
    }
}
