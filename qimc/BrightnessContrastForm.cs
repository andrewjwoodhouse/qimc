using ImageMagick;

namespace qimc
{
    public class BrightnessContrastForm : Form
    {
        private readonly PictureBox _previewBox;
        private readonly TrackBar _tbBrightness;
        private readonly TrackBar _tbContrast;
        private readonly TrackBar _tbSaturation;
        private readonly TrackBar _tbHue;
        private readonly Label _lblBrightnessVal;
        private readonly Label _lblContrastVal;
        private readonly Label _lblSaturationVal;
        private readonly Label _lblHueVal;
        private readonly CheckBox _chkShowOriginal;
        private readonly System.Windows.Forms.Timer _debounceTimer;

        private MagickImage _previewSource;
        private Bitmap _originalPreviewBitmap;

        public int BrightnessValue => _tbBrightness.Value;
        public int ContrastValue => _tbContrast.Value;
        public int SaturationValue => _tbSaturation.Value;
        public int HueValue => _tbHue.Value;

        public BrightnessContrastForm(MagickImage sourceImage)
        {
            Text = "Brightness / Contrast / Saturation / Hue";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 470);

            // Build a lightweight scaled preview source for instant slider feedback
            _previewSource = (MagickImage)sourceImage.Clone();
            const uint maxPreviewDim = 700;
            if (_previewSource.Width > maxPreviewDim || _previewSource.Height > maxPreviewDim)
            {
                _previewSource.Resize(maxPreviewDim, maxPreviewDim);
            }
            _originalPreviewBitmap = _previewSource.ToBitmap();

            _previewBox = new PictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(380, 380),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(30, 30, 30),
                BorderStyle = BorderStyle.FixedSingle,
                Image = (Bitmap)_originalPreviewBitmap.Clone()
            };

            _chkShowOriginal = new CheckBox
            {
                Text = "Show Original (Before)",
                Location = new Point(16, 406),
                AutoSize = true
            };
            _chkShowOriginal.CheckedChanged += (s, e) => RenderPreview();

            int ctrlX = 414;
            int y = 20;

            (_tbBrightness, _lblBrightnessVal) = AddSliderRow("Brightness", -100, 100, 0, ctrlX, y);
            y += 88;
            (_tbContrast, _lblContrastVal) = AddSliderRow("Contrast", -100, 100, 0, ctrlX, y);
            y += 88;
            (_tbSaturation, _lblSaturationVal) = AddSliderRow("Saturation (%)", 0, 200, 100, ctrlX, y);
            y += 88;
            (_tbHue, _lblHueVal) = AddSliderRow("Hue Shift (%)", 0, 200, 100, ctrlX, y);

            var btnReset = new Button
            {
                Text = "Reset",
                Location = new Point(414, 418),
                Size = new Size(85, 32),
                UseVisualStyleBackColor = true
            };
            btnReset.Click += (s, e) =>
            {
                _tbBrightness.Value = 0;
                _tbContrast.Value = 0;
                _tbSaturation.Value = 100;
                _tbHue.Value = 100;
                _chkShowOriginal.Checked = false;
                UpdateValueLabels();
                RenderPreview();
            };

            var btnOK = new Button
            {
                Text = "Apply",
                Location = new Point(564, 418),
                Size = new Size(85, 32),
                DialogResult = DialogResult.OK,
                UseVisualStyleBackColor = true
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(658, 418),
                Size = new Size(85, 32),
                DialogResult = DialogResult.Cancel,
                UseVisualStyleBackColor = true
            };

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            Controls.Add(_previewBox);
            Controls.Add(_chkShowOriginal);
            Controls.Add(btnReset);
            Controls.Add(btnOK);
            Controls.Add(btnCancel);

            _debounceTimer = new System.Windows.Forms.Timer { Interval = 60 };
            _debounceTimer.Tick += (s, e) =>
            {
                _debounceTimer.Stop();
                RenderPreview();
            };

            ModernTheme.Apply(this, btnOK);
            _previewBox.BackColor = ModernTheme.Canvas;
            UpdateValueLabels();
        }

        private (TrackBar slider, Label valueLabel) AddSliderRow(string title, int min, int max, int initial, int x, int y)
        {
            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold)
            };

            var lblVal = new Label
            {
                Text = initial.ToString(),
                Location = new Point(x + 270, y),
                Size = new Size(58, 20),
                TextAlign = ContentAlignment.TopRight
            };

            var tb = new TrackBar
            {
                Location = new Point(x, y + 22),
                Size = new Size(328, 45),
                Minimum = min,
                Maximum = max,
                Value = initial,
                TickFrequency = (max - min) / 10,
                SmallChange = 1,
                LargeChange = 10
            };
            tb.ValueChanged += (s, e) =>
            {
                UpdateValueLabels();
                _debounceTimer.Stop();
                _debounceTimer.Start();
            };

            Controls.Add(lblTitle);
            Controls.Add(lblVal);
            Controls.Add(tb);
            return (tb, lblVal);
        }

        private void UpdateValueLabels()
        {
            _lblBrightnessVal.Text = $"{(_tbBrightness.Value > 0 ? "+" : "")}{_tbBrightness.Value}";
            _lblContrastVal.Text = $"{(_tbContrast.Value > 0 ? "+" : "")}{_tbContrast.Value}";
            _lblSaturationVal.Text = $"{_tbSaturation.Value}%";
            _lblHueVal.Text = $"{_tbHue.Value}%";
        }

        public static void ApplyAdjustments(MagickImage image, int brightness, int contrast, int saturation, int hue)
        {
            if (brightness != 0 || contrast != 0)
            {
                image.BrightnessContrast(new Percentage(brightness), new Percentage(contrast));
            }

            if (saturation != 100 || hue != 100)
            {
                image.Modulate(new Percentage(100), new Percentage(saturation), new Percentage(hue));
            }
        }

        private void RenderPreview()
        {
            if (_previewSource == null)
                return;

            var oldImage = _previewBox.Image;
            if (_chkShowOriginal.Checked)
            {
                _previewBox.Image = (Bitmap)_originalPreviewBitmap.Clone();
            }
            else
            {
                using var temp = (MagickImage)_previewSource.Clone();
                ApplyAdjustments(temp, BrightnessValue, ContrastValue, SaturationValue, HueValue);
                _previewBox.Image = temp.ToBitmap();
            }
            oldImage?.Dispose();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();

            var img = _previewBox.Image;
            _previewBox.Image = null;
            img?.Dispose();

            _originalPreviewBitmap?.Dispose();
            _originalPreviewBitmap = null;

            _previewSource?.Dispose();
            _previewSource = null;

            base.OnFormClosed(e);
        }
    }
}

