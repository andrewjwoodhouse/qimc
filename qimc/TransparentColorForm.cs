using ImageMagick;

namespace qimc
{
    public class TransparentColorForm : Form
    {
        private readonly PictureBox _previewBox;
        private readonly Button _btnColor;
        private readonly TrackBar _tbFuzz;
        private readonly Label _lblFuzzVal;
        private readonly CheckBox _chkShowOriginal;
        private readonly System.Windows.Forms.Timer _debounceTimer;

        private MagickImage _previewSource;
        private Bitmap _originalPreviewBitmap;
        private Bitmap _checkerboard;
        private Color _selectedColor = Color.White;

        public Color SelectedColor => _selectedColor;
        public double FuzzPercent => _tbFuzz.Value;

        public TransparentColorForm(MagickImage sourceImage)
        {
            Text = "Make Colour Transparent";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 510);

            _previewSource = (MagickImage)sourceImage.Clone();
            const uint maxDim = 600;
            if (_previewSource.Width > maxDim || _previewSource.Height > maxDim)
            {
                _previewSource.Resize(maxDim, maxDim);
            }
            _originalPreviewBitmap = _previewSource.ToBitmap();
            _checkerboard = CreateCheckerboardBitmap(16);

            // Default colour to the top-left corner pixel (commonly the background colour)
            if (_originalPreviewBitmap.Width > 0 && _originalPreviewBitmap.Height > 0)
            {
                _selectedColor = _originalPreviewBitmap.GetPixel(0, 0);
            }

            _previewBox = new CustomPictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(440, 410),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackgroundImage = _checkerboard,
                BackgroundImageLayout = ImageLayout.Tile,
                Cursor = Cursors.Cross
            };
            _previewBox.MouseClick += PreviewBox_MouseClick;

            _chkShowOriginal = new CheckBox
            {
                Text = "Show Original (Before)",
                Location = new Point(16, 438),
                AutoSize = true
            };
            _chkShowOriginal.CheckedChanged += (s, e) => RenderPreview();

            var lblTip = new Label
            {
                Text = "Tip: Click directly on the preview image to pick the background colour to remove.",
                Location = new Point(16, 468),
                AutoSize = true,
                Tag = "Muted"
            };

            int rx = 476;
            var lblColor = new Label
            {
                Text = "Colour to make transparent:",
                Location = new Point(rx, 24),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9.5f, FontStyle.Bold)
            };

            _btnColor = new Button
            {
                Location = new Point(rx, 50),
                Size = new Size(264, 42),
                Tag = "ColorSwatch"
            };
            _btnColor.Click += (s, e) =>
            {
                using var dlg = new ColorDialog { Color = _selectedColor, FullOpen = true };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _selectedColor = dlg.Color;
                    UpdateColorButton();
                    RenderPreview();
                }
            };

            var lblFuzz = new Label
            {
                Text = "Tolerance / Fuzziness (%):",
                Location = new Point(rx, 118),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9.5f, FontStyle.Bold)
            };

            _lblFuzzVal = new Label
            {
                Text = "10%",
                Location = new Point(rx + 210, 118),
                Size = new Size(54, 20),
                TextAlign = ContentAlignment.TopRight,
                Tag = "Muted"
            };

            _tbFuzz = new TrackBar
            {
                Location = new Point(rx - 4, 144),
                Size = new Size(272, 42),
                Minimum = 0,
                Maximum = 50,
                Value = 10,
                TickFrequency = 5
            };
            _tbFuzz.ValueChanged += (s, e) =>
            {
                _lblFuzzVal.Text = $"{_tbFuzz.Value}%";
                _debounceTimer.Stop();
                _debounceTimer.Start();
            };

            var lblNote = new Label
            {
                Text = "Save as PNG, WebP, AVIF, JXL, or ICO to preserve transparency (JPEG does not support transparency).",
                Location = new Point(rx, 205),
                Size = new Size(264, 65),
                Tag = "Muted"
            };

            var btnOK = new Button
            {
                Text = "Apply",
                Location = new Point(556, 456),
                Size = new Size(88, 34),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(652, 456),
                Size = new Size(88, 34),
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                _previewBox, _chkShowOriginal, lblTip,
                lblColor, _btnColor, lblFuzz, _lblFuzzVal, _tbFuzz, lblNote,
                btnOK, btnCancel
            });

            _debounceTimer = new System.Windows.Forms.Timer { Interval = 55 };
            _debounceTimer.Tick += (s, e) =>
            {
                _debounceTimer.Stop();
                RenderPreview();
            };

            ModernTheme.Apply(this, btnOK);
            UpdateColorButton();
            RenderPreview();
        }

        private static Bitmap CreateCheckerboardBitmap(int cellSize)
        {
            var bmp = new Bitmap(cellSize * 2, cellSize * 2);
            using var g = Graphics.FromImage(bmp);
            using var light = new SolidBrush(Color.FromArgb(72, 76, 86));
            using var dark = new SolidBrush(Color.FromArgb(46, 50, 58));
            g.FillRectangle(light, 0, 0, cellSize * 2, cellSize * 2);
            g.FillRectangle(dark, 0, 0, cellSize, cellSize);
            g.FillRectangle(dark, cellSize, cellSize, cellSize, cellSize);
            return bmp;
        }

        private void PreviewBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (_originalPreviewBitmap == null)
                return;

            double scaleX = (double)_originalPreviewBitmap.Width / _previewBox.ClientSize.Width;
            double scaleY = (double)_originalPreviewBitmap.Height / _previewBox.ClientSize.Height;
            double scale = Math.Max(scaleX, scaleY);

            double dispW = _originalPreviewBitmap.Width / scale;
            double dispH = _originalPreviewBitmap.Height / scale;
            double offsetX = (_previewBox.ClientSize.Width - dispW) / 2.0;
            double offsetY = (_previewBox.ClientSize.Height - dispH) / 2.0;

            int imgX = (int)Math.Floor((e.X - offsetX) * scale);
            int imgY = (int)Math.Floor((e.Y - offsetY) * scale);

            if (imgX >= 0 && imgY >= 0 && imgX < _originalPreviewBitmap.Width && imgY < _originalPreviewBitmap.Height)
            {
                _selectedColor = _originalPreviewBitmap.GetPixel(imgX, imgY);
                UpdateColorButton();
                _chkShowOriginal.Checked = false;
                RenderPreview();
            }
        }

        private void UpdateColorButton()
        {
            _btnColor.BackColor = _selectedColor;
            _btnColor.ForeColor = ModernTheme.GetContrastingTextColor(_selectedColor);
            _btnColor.Text = $"#{_selectedColor.R:X2}{_selectedColor.G:X2}{_selectedColor.B:X2}";
        }

        public static void ApplyTransparency(MagickImage image, Color color, double fuzzPercent)
        {
            if (!image.HasAlpha)
            {
                image.Alpha(AlphaOption.Set);
            }

            var prevFuzz = image.ColorFuzz;
            try
            {
                image.ColorFuzz = new Percentage(fuzzPercent);
                image.Transparent(MagickColor.FromRgb(color.R, color.G, color.B));
            }
            finally
            {
                image.ColorFuzz = prevFuzz;
            }
        }

        private void RenderPreview()
        {
            if (_previewSource == null)
                return;

            Bitmap bmp;
            if (_chkShowOriginal.Checked)
            {
                bmp = (Bitmap)_originalPreviewBitmap.Clone();
            }
            else
            {
                using var temp = (MagickImage)_previewSource.Clone();
                ApplyTransparency(temp, _selectedColor, FuzzPercent);
                bmp = temp.ToBitmap();
            }

            var old = _previewBox.Image;
            _previewBox.Image = bmp;
            old?.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();

            var img = _previewBox.Image;
            _previewBox.Image = null;
            img?.Dispose();

            _previewBox.BackgroundImage = null;
            _checkerboard?.Dispose();
            _checkerboard = null;

            _originalPreviewBitmap?.Dispose();
            _originalPreviewBitmap = null;

            _previewSource?.Dispose();
            _previewSource = null;

            base.OnFormClosed(e);
        }
    }
}

