using ImageMagick;

namespace qimc
{
    public class OptimizeExportForm : Form
    {
        private sealed record ExportFormatOption(string Name, MagickFormat Format, string Extension, string Filter, bool SupportsQuality);

        private static readonly ExportFormatOption[] ExportFormats =
        {
            new("JPEG",    MagickFormat.Jpeg, "jpg",  "JPEG Files (*.jpg)|*.jpg", true),
            new("WebP",    MagickFormat.WebP, "webp", "WebP Files (*.webp)|*.webp", true),
            new("AVIF",    MagickFormat.Avif, "avif", "AVIF Files (*.avif)|*.avif", true),
            new("JPEG XL", MagickFormat.Jxl,  "jxl",  "JPEG XL Files (*.jxl)|*.jxl", true),
            new("PNG",     MagickFormat.Png,  "png",  "PNG Files (*.png)|*.png", false)
        };

        private readonly MagickImage _sourceImage;
        private readonly string _originalFilePath;
        private readonly long _originalFileBytes;

        private readonly PictureBox _previewBox;
        private readonly ComboBox _cbFormat;
        private readonly TrackBar _tbQuality;
        private readonly Label _lblQualityVal;
        private readonly CheckBox _chkStripMetadata;
        private readonly Label _lblEstimatedSize;
        private readonly Label _lblOriginalSize;
        private readonly Button _btnSave;
        private readonly System.Windows.Forms.Timer _debounceTimer;

        private CancellationTokenSource _encodeCts;
        private byte[] _lastEncodedBytes;

        public string SavedFilePath { get; private set; }

        public OptimizeExportForm(MagickImage sourceImage, string originalFilePath)
        {
            _sourceImage = sourceImage;
            _originalFilePath = originalFilePath;
            _originalFileBytes = (!string.IsNullOrEmpty(originalFilePath) && File.Exists(originalFilePath))
                ? new FileInfo(originalFilePath).Length
                : 0;

            Text = "Optimize & Export";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(780, 500);

            _previewBox = new CustomPictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(440, 468),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ModernTheme.Canvas,
                BorderStyle = BorderStyle.FixedSingle,
                Image = ImagePerformanceHelpers.CreateDisplayBitmap(sourceImage, 640)
            };

            int rx = 476;

            var lblFormat = new Label
            {
                Text = "Output Format:",
                Location = new Point(rx, 22),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9.5f, FontStyle.Bold)
            };

            _cbFormat = new ComboBox
            {
                Location = new Point(rx, 46),
                Size = new Size(284, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var fmt in ExportFormats)
                _cbFormat.Items.Add(fmt.Name);
            _cbFormat.SelectedIndex = 0;
            _cbFormat.SelectedIndexChanged += (s, e) =>
            {
                bool supportsQ = ExportFormats[_cbFormat.SelectedIndex].SupportsQuality;
                _tbQuality.Enabled = supportsQ;
                _lblQualityVal.Text = supportsQ ? $"{_tbQuality.Value}%" : "Lossless";
                ScheduleEstimate();
            };

            var lblQuality = new Label
            {
                Text = "Quality:",
                Location = new Point(rx, 92),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9.5f, FontStyle.Bold)
            };

            _lblQualityVal = new Label
            {
                Text = $"{Properties.Settings.Default.JpegQuality}%",
                Location = new Point(rx + 210, 92),
                Size = new Size(74, 20),
                TextAlign = ContentAlignment.TopRight,
                Tag = "Muted"
            };

            _tbQuality = new TrackBar
            {
                Location = new Point(rx - 4, 118),
                Size = new Size(292, 42),
                Minimum = 1,
                Maximum = 100,
                Value = (int)Math.Clamp(Properties.Settings.Default.JpegQuality, 1u, 100u),
                TickFrequency = 10
            };
            _tbQuality.ValueChanged += (s, e) =>
            {
                _lblQualityVal.Text = $"{_tbQuality.Value}%";
                ScheduleEstimate();
            };

            _chkStripMetadata = new CheckBox
            {
                Text = "Strip metadata (EXIF / GPS) to reduce size",
                Location = new Point(rx, 174),
                AutoSize = true,
                Checked = false
            };
            _chkStripMetadata.CheckedChanged += (s, e) => ScheduleEstimate();

            // Size summary card
            var gbStats = new GroupBox
            {
                Text = "Estimated Output Size",
                Location = new Point(rx, 218),
                Size = new Size(284, 130)
            };

            _lblOriginalSize = new Label
            {
                Text = _originalFileBytes > 0
                    ? $"Original file: {FormatBytes(_originalFileBytes)}"
                    : $"Dimensions: {sourceImage.Width} × {sourceImage.Height} px",
                Location = new Point(14, 30),
                Size = new Size(256, 22),
                Tag = "Muted"
            };

            _lblEstimatedSize = new Label
            {
                Text = "Calculating...",
                Location = new Point(14, 62),
                Size = new Size(256, 52),
                Font = ModernTheme.CreateFont(11.5f, FontStyle.Bold),
                Tag = "PreserveColors",
                ForeColor = ModernTheme.Accent
            };

            gbStats.Controls.AddRange(new Control[] { _lblOriginalSize, _lblEstimatedSize });

            _btnSave = new Button
            {
                Text = "Save As...",
                Location = new Point(554, 448),
                Size = new Size(106, 36)
            };
            _btnSave.Click += BtnSave_Click;

            var btnCancel = new Button
            {
                Text = "Close",
                Location = new Point(668, 448),
                Size = new Size(92, 36),
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = _btnSave;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                _previewBox, lblFormat, _cbFormat, lblQuality, _lblQualityVal, _tbQuality,
                _chkStripMetadata, gbStats, _btnSave, btnCancel
            });

            _debounceTimer = new System.Windows.Forms.Timer { Interval = 180 };
            _debounceTimer.Tick += (s, e) =>
            {
                _debounceTimer.Stop();
                _ = ComputeEstimateAsync();
            };

            ModernTheme.Apply(this, _btnSave);
            _previewBox.BackColor = ModernTheme.Canvas;
            gbStats.BackColor = ModernTheme.Surface;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _ = ComputeEstimateAsync();
        }

        private void ScheduleEstimate()
        {
            _lblEstimatedSize.Text = "Calculating...";
            var fmt = ExportFormats[_cbFormat.SelectedIndex].Format;
            _debounceTimer.Interval = (fmt == MagickFormat.Avif || fmt == MagickFormat.Jxl) ? 450 : 180;
            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private async Task ComputeEstimateAsync()
        {
            _encodeCts?.Cancel();
            _encodeCts?.Dispose();
            _encodeCts = new CancellationTokenSource();
            var token = _encodeCts.Token;

            var formatOpt = ExportFormats[_cbFormat.SelectedIndex];
            uint quality = (uint)_tbQuality.Value;
            bool strip = _chkStripMetadata.Checked;

            _btnSave.Enabled = false;
            _lblEstimatedSize.Text = "Calculating...";

            try
            {
                using var clone = (MagickImage)_sourceImage.Clone();
                (byte[] bytes, Bitmap previewBmp) result = await Task.Run(() =>
                {
                    token.ThrowIfCancellationRequested();
                    if (strip)
                    {
                        clone.Strip();
                    }
                    clone.Format = formatOpt.Format;
                    if (formatOpt.SupportsQuality)
                    {
                        clone.Quality = quality;
                    }

                    byte[] encoded = clone.ToByteArray();
                    token.ThrowIfCancellationRequested();

                    using var decoded = new MagickImage(encoded);
                    return (encoded, ImagePerformanceHelpers.CreateDisplayBitmap(decoded, 640));
                }, token);

                if (token.IsCancellationRequested || IsDisposed)
                {
                    result.previewBmp?.Dispose();
                    return;
                }

                _lastEncodedBytes = result.bytes;

                var oldImg = _previewBox.Image;
                _previewBox.Image = result.previewBmp;
                oldImg?.Dispose();

                string sizeText = FormatBytes(result.bytes.Length);
                if (_originalFileBytes > 0)
                {
                    double pctDiff = (1.0 - (double)result.bytes.Length / _originalFileBytes) * 100.0;
                    string deltaText = pctDiff >= 0
                        ? $"{pctDiff:F0}% smaller"
                        : $"{Math.Abs(pctDiff):F0}% larger";
                    _lblEstimatedSize.Text = $"{sizeText}\n({deltaText})";
                }
                else
                {
                    _lblEstimatedSize.Text = sizeText;
                }

                _btnSave.Enabled = true;
            }
            catch (OperationCanceledException)
            {
                // Superseded by newer slider change
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    _lblEstimatedSize.Text = $"Error: {ex.Message}";
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (_lastEncodedBytes == null || _lastEncodedBytes.Length == 0)
                return;

            var formatOpt = ExportFormats[_cbFormat.SelectedIndex];
            string suggestedName = !string.IsNullOrEmpty(_originalFilePath)
                ? Path.GetFileNameWithoutExtension(_originalFilePath) + "_optimized." + formatOpt.Extension
                : "optimized_image." + formatOpt.Extension;

            using var dlg = new SaveFileDialog
            {
                Title = "Save Optimized Image",
                Filter = formatOpt.Filter,
                FileName = suggestedName
            };
            if (!string.IsNullOrEmpty(_originalFilePath))
            {
                string dir = Path.GetDirectoryName(_originalFilePath);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    dlg.InitialDirectory = dir;
                }
            }

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                File.WriteAllBytes(dlg.FileName, _lastEncodedBytes);
                SavedFilePath = dlg.FileName;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes >= 1024 * 1024)
                return $"{bytes / (1024.0 * 1024.0):F2} MB";
            if (bytes >= 1024)
                return $"{bytes / 1024.0:F1} KB";
            return $"{bytes} B";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();
            _encodeCts?.Cancel();
            _encodeCts?.Dispose();

            var img = _previewBox.Image;
            _previewBox.Image = null;
            img?.Dispose();

            base.OnFormClosed(e);
        }
    }
}

