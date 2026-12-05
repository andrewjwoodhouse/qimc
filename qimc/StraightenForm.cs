using ImageMagick;

namespace qimc
{
    public class StraightenForm : Form
    {
        private readonly PictureBox _previewBox;
        private readonly TrackBar _tbAngle;
        private readonly NumericUpDown _numAngle;
        private readonly CheckBox _chkAutoCrop;
        private readonly CheckBox _chkShowGrid;
        private readonly Button _btnBgColor;
        private readonly System.Windows.Forms.Timer _debounceTimer;

        private MagickImage _previewSource;
        private Color _bgColor = Color.Black;
        private bool _syncing;

        public double AngleDegrees => (double)_numAngle.Value;
        public bool AutoCrop => _chkAutoCrop.Checked;
        public Color BackgroundFillColor => _bgColor;

        public StraightenForm(MagickImage sourceImage)
        {
            Text = "Straighten / Fine Rotate";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(720, 560);

            _previewSource = (MagickImage)sourceImage.Clone();
            const uint maxDim = 640;
            if (_previewSource.Width > maxDim || _previewSource.Height > maxDim)
            {
                _previewSource.Resize(maxDim, maxDim);
            }

            _previewBox = new CustomPictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(688, 380),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ModernTheme.Canvas,
                BorderStyle = BorderStyle.FixedSingle,
                Image = _previewSource.ToBitmap()
            };
            _previewBox.Paint += PreviewBox_Paint;

            var lblAngle = new Label
            {
                Text = "Rotation Angle (°):",
                Location = new Point(16, 412),
                AutoSize = true
            };

            _tbAngle = new TrackBar
            {
                Location = new Point(135, 405),
                Size = new Size(465, 38),
                Minimum = -450, // -45.0° in tenths
                Maximum = 450,  // +45.0° in tenths
                Value = 0,
                TickFrequency = 50,
                SmallChange = 1,
                LargeChange = 10
            };
            _tbAngle.ValueChanged += (s, e) =>
            {
                if (_syncing) return;
                _syncing = true;
                _numAngle.Value = (decimal)(_tbAngle.Value / 10.0);
                _syncing = false;
                SchedulePreview();
            };

            _numAngle = new NumericUpDown
            {
                Location = new Point(612, 410),
                Size = new Size(92, 24),
                Minimum = -45,
                Maximum = 45,
                DecimalPlaces = 1,
                Increment = 0.5m,
                Value = 0
            };
            _numAngle.ValueChanged += (s, e) =>
            {
                if (_syncing) return;
                _syncing = true;
                _tbAngle.Value = (int)Math.Round((double)_numAngle.Value * 10.0);
                _syncing = false;
                SchedulePreview();
            };

            _chkAutoCrop = new CheckBox
            {
                Text = "Auto-crop corners (removes empty triangles)",
                Location = new Point(16, 456),
                AutoSize = true,
                Checked = true
            };
            _chkAutoCrop.CheckedChanged += (s, e) =>
            {
                _btnBgColor.Enabled = !_chkAutoCrop.Checked;
                RenderPreview();
            };

            _chkShowGrid = new CheckBox
            {
                Text = "Show alignment grid",
                Location = new Point(310, 456),
                AutoSize = true,
                Checked = true
            };
            _chkShowGrid.CheckedChanged += (s, e) => _previewBox.Invalidate();

            var lblBg = new Label
            {
                Text = "Fill colour:",
                Location = new Point(490, 458),
                AutoSize = true
            };
            _btnBgColor = new Button
            {
                Location = new Point(564, 452),
                Size = new Size(140, 28),
                Enabled = false,
                Tag = "ColorSwatch"
            };
            _btnBgColor.Click += (s, e) =>
            {
                using var dlg = new ColorDialog { Color = _bgColor, FullOpen = true };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _bgColor = dlg.Color;
                    UpdateBgButton();
                    RenderPreview();
                }
            };
            UpdateBgButton();

            var btnReset = new Button
            {
                Text = "Reset",
                Location = new Point(16, 504),
                Size = new Size(88, 34)
            };
            btnReset.Click += (s, e) =>
            {
                _numAngle.Value = 0;
                _chkAutoCrop.Checked = true;
                RenderPreview();
            };

            var btnOK = new Button
            {
                Text = "Apply",
                Location = new Point(516, 504),
                Size = new Size(90, 34),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(614, 504),
                Size = new Size(90, 34),
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                _previewBox, lblAngle, _tbAngle, _numAngle,
                _chkAutoCrop, _chkShowGrid, lblBg, _btnBgColor,
                btnReset, btnOK, btnCancel
            });

            _debounceTimer = new System.Windows.Forms.Timer { Interval = 55 };
            _debounceTimer.Tick += (s, e) =>
            {
                _debounceTimer.Stop();
                RenderPreview();
            };

            ModernTheme.Apply(this, btnOK);
            _previewBox.BackColor = ModernTheme.Canvas;
            UpdateBgButton();
        }

        private void UpdateBgButton()
        {
            _btnBgColor.BackColor = _bgColor;
            _btnBgColor.ForeColor = ModernTheme.GetContrastingTextColor(_bgColor);
            _btnBgColor.Text = $"#{_bgColor.R:X2}{_bgColor.G:X2}{_bgColor.B:X2}";
        }

        private void PreviewBox_Paint(object sender, PaintEventArgs e)
        {
            if (!_chkShowGrid.Checked)
                return;

            var g = e.Graphics;
            int w = _previewBox.ClientSize.Width;
            int h = _previewBox.ClientSize.Height;

            using var gridPen = new Pen(Color.FromArgb(95, Color.White), 1f);
            using var centerPen = new Pen(Color.FromArgb(140, ModernTheme.Accent), 1.2f);

            const int divisions = 8;
            for (int i = 1; i < divisions; i++)
            {
                int x = w * i / divisions;
                int y = h * i / divisions;
                var pen = i == divisions / 2 ? centerPen : gridPen;
                g.DrawLine(pen, x, 0, x, h);
                g.DrawLine(pen, 0, y, w, y);
            }
        }

        private void SchedulePreview()
        {
            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void RenderPreview()
        {
            if (_previewSource == null)
                return;

            using var temp = (MagickImage)_previewSource.Clone();
            ApplyStraighten(temp, AngleDegrees, AutoCrop, BackgroundFillColor);

            var old = _previewBox.Image;
            _previewBox.Image = temp.ToBitmap();
            old?.Dispose();
        }

        public static void ApplyStraighten(MagickImage image, double angleDegrees, bool autoCrop, Color bgColor)
        {
            if (Math.Abs(angleDegrees) < 0.01)
                return;

            uint origW = image.Width;
            uint origH = image.Height;

            image.BackgroundColor = Globals.ColorToMagickColor(bgColor);
            image.Rotate(angleDegrees);
            image.ResetPage();

            if (autoCrop)
            {
                var (cropW, cropH) = CalculateLargestInscribedRect(origW, origH, angleDegrees);
                cropW = Math.Clamp(cropW, 1u, image.Width);
                cropH = Math.Clamp(cropH, 1u, image.Height);

                int offsetX = (int)((image.Width - cropW) / 2);
                int offsetY = (int)((image.Height - cropH) / 2);
                image.Crop(new MagickGeometry(offsetX, offsetY, cropW, cropH));
                image.ResetPage();
            }
        }

        private static (uint width, uint height) CalculateLargestInscribedRect(uint w, uint h, double angleDegrees)
        {
            double a = Math.Abs(angleDegrees) * Math.PI / 180.0;
            if (a < 1e-6)
                return (w, h);

            double sinA = Math.Sin(a);
            double cosA = Math.Cos(a);
            bool widthIsLonger = w >= h;
            double sideLong = widthIsLonger ? w : h;
            double sideShort = widthIsLonger ? h : w;

            double wr, hr;
            if (sideShort <= 2.0 * sinA * cosA * sideLong)
            {
                double x = 0.5 * sideShort;
                if (widthIsLonger)
                {
                    wr = x / sinA;
                    hr = x / cosA;
                }
                else
                {
                    wr = x / cosA;
                    hr = x / sinA;
                }
            }
            else
            {
                double cos2A = cosA * cosA - sinA * sinA;
                wr = (w * cosA - h * sinA) / cos2A;
                hr = (h * cosA - w * sinA) / cos2A;
            }

            return ((uint)Math.Max(1, Math.Floor(wr)), (uint)Math.Max(1, Math.Floor(hr)));
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _debounceTimer?.Stop();
            _debounceTimer?.Dispose();

            var img = _previewBox.Image;
            _previewBox.Image = null;
            img?.Dispose();

            _previewSource?.Dispose();
            _previewSource = null;

            base.OnFormClosed(e);
        }
    }
}

