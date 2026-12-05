using ImageMagick;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace qimc
{
    public class BrightnessContrastForm : Form
    {
        private readonly PictureBox _previewBox;
        private readonly HistogramControl _histogramControl;
        private readonly ComboBox _cbChannel;
        private readonly TrackBar _tbBlackPoint;
        private readonly TrackBar _tbMidtones;
        private readonly TrackBar _tbWhitePoint;
        private readonly TrackBar _tbBrightness;
        private readonly TrackBar _tbContrast;
        private readonly TrackBar _tbSaturation;
        private readonly TrackBar _tbHue;
        private readonly TrackBar _tbTemperature;
        private readonly TrackBar _tbTint;

        private readonly Label _lblBlackPointVal;
        private readonly Label _lblMidtonesVal;
        private readonly Label _lblWhitePointVal;
        private readonly Label _lblBrightnessVal;
        private readonly Label _lblContrastVal;
        private readonly Label _lblSaturationVal;
        private readonly Label _lblHueVal;
        private readonly Label _lblTemperatureVal;
        private readonly Label _lblTintVal;

        private readonly CheckBox _chkShowOriginal;
        private readonly System.Windows.Forms.Timer _debounceTimer;

        private MagickImage _previewSource;
        private Bitmap _originalPreviewBitmap;
        private bool _suppressUpdates;

        public int BlackPointValue => _tbBlackPoint.Value;
        public int WhitePointValue => _tbWhitePoint.Value;
        public double GammaValue => SliderToGamma(_tbMidtones.Value);
        public Channels LevelChannels => _cbChannel.SelectedIndex switch
        {
            1 => Channels.Red,
            2 => Channels.Green,
            3 => Channels.Blue,
            _ => Channels.RGB
        };

        public int BrightnessValue => _tbBrightness.Value;
        public int ContrastValue => _tbContrast.Value;
        public int SaturationValue => _tbSaturation.Value;
        public int HueValue => _tbHue.Value;
        public int TemperatureValue => _tbTemperature.Value;
        public int TintValue => _tbTint.Value;

        public bool HasAnyAdjustment =>
            BlackPointValue > 0 ||
            WhitePointValue < 100 ||
            Math.Abs(GammaValue - 1.0) > 0.005 ||
            BrightnessValue != 0 ||
            ContrastValue != 0 ||
            SaturationValue != 100 ||
            HueValue != 100 ||
            TemperatureValue != 0 ||
            TintValue != 0;

        public BrightnessContrastForm(MagickImage sourceImage)
        {
            Text = "Levels, Contrast, Saturation & White Balance";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(940, 680);

            // Lightweight preview source for instant slider feedback
            _previewSource = (MagickImage)sourceImage.Clone();
            const uint maxPreviewDim = 700;
            if (_previewSource.Width > maxPreviewDim || _previewSource.Height > maxPreviewDim)
            {
                _previewSource.Resize(maxPreviewDim, maxPreviewDim);
            }
            _originalPreviewBitmap = _previewSource.ToBitmap();

            // Left column: Preview + Before toggle + Live Histogram
            _previewBox = new CustomPictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(460, 450),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ModernTheme.Canvas,
                BorderStyle = BorderStyle.FixedSingle,
                Image = (Bitmap)_originalPreviewBitmap.Clone()
            };

            _chkShowOriginal = new CheckBox
            {
                Text = "Show Original (Before)",
                Location = new Point(16, 474),
                AutoSize = true
            };
            _chkShowOriginal.CheckedChanged += (s, e) => RenderPreview();

            var lblHistogram = new Label
            {
                Text = "Histogram (RGB & Luminance)",
                Location = new Point(16, 502),
                AutoSize = true,
                Tag = "Muted"
            };

            _histogramControl = new HistogramControl
            {
                Location = new Point(16, 522),
                Size = new Size(460, 140)
            };

            // Right column: Levels card + Tone, Colour & White Balance card
            var gbLevels = new GroupBox
            {
                Text = "Levels",
                Location = new Point(494, 12),
                Size = new Size(430, 226)
            };

            var lblChannel = new Label
            {
                Text = "Channel:",
                Location = new Point(16, 26),
                AutoSize = true
            };
            _cbChannel = new ComboBox
            {
                Location = new Point(82, 22),
                Size = new Size(155, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cbChannel.Items.AddRange(new object[] { "RGB (All)", "Red", "Green", "Blue" });
            _cbChannel.SelectedIndex = 0;
            _cbChannel.SelectedIndexChanged += (s, e) => SchedulePreview();

            var btnAutoLevels = new Button
            {
                Text = "Auto Levels",
                Location = new Point(310, 20),
                Size = new Size(104, 27)
            };
            btnAutoLevels.Click += BtnAutoLevels_Click;

            gbLevels.Controls.AddRange(new Control[] { lblChannel, _cbChannel, btnAutoLevels });

            (_tbBlackPoint, _lblBlackPointVal) = AddCompactSliderRow(gbLevels, "Black Point", 0, 99, 0, 16, 56, 398);
            (_tbMidtones, _lblMidtonesVal) = AddCompactSliderRow(gbLevels, "Midtones (Gamma)", -100, 100, 0, 16, 110, 398);
            (_tbWhitePoint, _lblWhitePointVal) = AddCompactSliderRow(gbLevels, "White Point", 1, 100, 100, 16, 164, 398);

            // Enforce Black Point < White Point
            _tbBlackPoint.ValueChanged += (s, e) =>
            {
                if (_suppressUpdates) return;
                if (_tbBlackPoint.Value >= _tbWhitePoint.Value)
                {
                    _suppressUpdates = true;
                    _tbWhitePoint.Value = Math.Min(100, _tbBlackPoint.Value + 1);
                    _suppressUpdates = false;
                }
                UpdateValueLabels();
                SchedulePreview();
            };
            _tbWhitePoint.ValueChanged += (s, e) =>
            {
                if (_suppressUpdates) return;
                if (_tbWhitePoint.Value <= _tbBlackPoint.Value)
                {
                    _suppressUpdates = true;
                    _tbBlackPoint.Value = Math.Max(0, _tbWhitePoint.Value - 1);
                    _suppressUpdates = false;
                }
                UpdateValueLabels();
                SchedulePreview();
            };

            var gbToneColor = new GroupBox
            {
                Text = "Tone, Colour & White Balance",
                Location = new Point(494, 248),
                Size = new Size(430, 366)
            };

            (_tbBrightness, _lblBrightnessVal) = AddCompactSliderRow(gbToneColor, "Brightness", -100, 100, 0, 16, 26, 398);
            (_tbContrast, _lblContrastVal) = AddCompactSliderRow(gbToneColor, "Contrast", -100, 100, 0, 16, 80, 398);
            (_tbSaturation, _lblSaturationVal) = AddCompactSliderRow(gbToneColor, "Saturation", 0, 200, 100, 16, 134, 398);
            (_tbHue, _lblHueVal) = AddCompactSliderRow(gbToneColor, "Hue Shift", 0, 200, 100, 16, 188, 398);
            (_tbTemperature, _lblTemperatureVal) = AddCompactSliderRow(gbToneColor, "Temperature (Cool ↔ Warm)", -100, 100, 0, 16, 242, 398);
            (_tbTint, _lblTintVal) = AddCompactSliderRow(gbToneColor, "Tint (Green ↔ Magenta)", -100, 100, 0, 16, 296, 398);

            // Action buttons
            var btnReset = new Button
            {
                Text = "Reset All",
                Location = new Point(494, 628),
                Size = new Size(96, 34)
            };
            btnReset.Click += (s, e) =>
            {
                _suppressUpdates = true;
                try
                {
                    _cbChannel.SelectedIndex = 0;
                    _tbBlackPoint.Value = 0;
                    _tbMidtones.Value = 0;
                    _tbWhitePoint.Value = 100;
                    _tbBrightness.Value = 0;
                    _tbContrast.Value = 0;
                    _tbSaturation.Value = 100;
                    _tbHue.Value = 100;
                    _tbTemperature.Value = 0;
                    _tbTint.Value = 0;
                    _chkShowOriginal.Checked = false;
                }
                finally
                {
                    _suppressUpdates = false;
                }
                UpdateValueLabels();
                RenderPreview();
            };

            var btnOK = new Button
            {
                Text = "Apply",
                Location = new Point(734, 628),
                Size = new Size(92, 34),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(832, 628),
                Size = new Size(92, 34),
                DialogResult = DialogResult.Cancel
            };

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                _previewBox, _chkShowOriginal, lblHistogram, _histogramControl,
                gbLevels, gbToneColor,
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
            gbLevels.BackColor = ModernTheme.Surface;
            gbToneColor.BackColor = ModernTheme.Surface;
            foreach (var tb in new[] { _tbBlackPoint, _tbMidtones, _tbWhitePoint, _tbBrightness, _tbContrast, _tbSaturation, _tbHue, _tbTemperature, _tbTint })
            {
                tb.BackColor = ModernTheme.Surface;
            }

            UpdateValueLabels();
            UpdateHistogram(_originalPreviewBitmap);
        }

        private (TrackBar slider, Label valueLabel) AddCompactSliderRow(Control parent, string title, int min, int max, int initial, int x, int y, int width)
        {
            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(x, y),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9f, FontStyle.Bold)
            };

            var lblVal = new Label
            {
                Text = initial.ToString(),
                Location = new Point(x + width - 70, y),
                Size = new Size(70, 18),
                TextAlign = ContentAlignment.TopRight,
                Tag = "Muted"
            };

            var tb = new TrackBar
            {
                Location = new Point(x - 4, y + 18),
                Size = new Size(width + 8, 36),
                Minimum = min,
                Maximum = max,
                Value = initial,
                TickStyle = TickStyle.None,
                SmallChange = 1,
                LargeChange = 10,
                AutoSize = false
            };

            if (title != "Black Point" && title != "White Point")
            {
                tb.ValueChanged += (s, e) =>
                {
                    if (_suppressUpdates) return;
                    UpdateValueLabels();
                    SchedulePreview();
                };
            }

            parent.Controls.Add(lblTitle);
            parent.Controls.Add(lblVal);
            parent.Controls.Add(tb);
            return (tb, lblVal);
        }

        private static double SliderToGamma(int sliderValue)
        {
            if (sliderValue == 0)
                return 1.0;

            return sliderValue < 0
                ? 1.0 + (sliderValue / 100.0) * 0.9   // -100 => 0.10
                : 1.0 + (sliderValue / 100.0) * 3.0;  // +100 => 4.00
        }

        private void SchedulePreview()
        {
            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void BtnAutoLevels_Click(object sender, EventArgs e)
        {
            if (_originalPreviewBitmap == null)
                return;

            // Compute 0.5% and 99.5% clipping points from the original preview luminance histogram
            var (_, _, _, lum) = HistogramControl.ComputeHistogram(_originalPreviewBitmap);
            long total = 0;
            for (int i = 0; i < 256; i++) total += lum[i];
            if (total <= 0)
                return;

            long lowThreshold = (long)(total * 0.005);
            long highThreshold = (long)(total * 0.995);

            int lowBin = 0;
            long accum = 0;
            for (int i = 0; i < 256; i++)
            {
                accum += lum[i];
                if (accum >= lowThreshold)
                {
                    lowBin = i;
                    break;
                }
            }

            int highBin = 255;
            accum = 0;
            for (int i = 0; i < 256; i++)
            {
                accum += lum[i];
                if (accum >= highThreshold)
                {
                    highBin = i;
                    break;
                }
            }

            int blackPct = Math.Clamp((int)Math.Round(lowBin / 255.0 * 100.0), 0, 98);
            int whitePct = Math.Clamp((int)Math.Round(highBin / 255.0 * 100.0), blackPct + 1, 100);

            _suppressUpdates = true;
            try
            {
                _tbBlackPoint.Value = blackPct;
                _tbWhitePoint.Value = whitePct;
                _chkShowOriginal.Checked = false;
            }
            finally
            {
                _suppressUpdates = false;
            }

            UpdateValueLabels();
            RenderPreview();
        }

        private void UpdateValueLabels()
        {
            _lblBlackPointVal.Text = $"{_tbBlackPoint.Value}%";
            _lblMidtonesVal.Text = $"{GammaValue:F2}";
            _lblWhitePointVal.Text = $"{_tbWhitePoint.Value}%";
            _lblBrightnessVal.Text = $"{(_tbBrightness.Value > 0 ? "+" : "")}{_tbBrightness.Value}";
            _lblContrastVal.Text = $"{(_tbContrast.Value > 0 ? "+" : "")}{_tbContrast.Value}";
            _lblSaturationVal.Text = $"{_tbSaturation.Value}%";
            _lblHueVal.Text = $"{_tbHue.Value}%";
            _lblTemperatureVal.Text = $"{(_tbTemperature.Value > 0 ? "+" : "")}{_tbTemperature.Value}";
            _lblTintVal.Text = $"{(_tbTint.Value > 0 ? "+" : "")}{_tbTint.Value}";

            _histogramControl.SetLevelMarkers(_tbBlackPoint.Value, _tbWhitePoint.Value, GammaValue);
        }

        public static void ApplyAdjustments(
            MagickImage image,
            int blackPoint,
            int whitePoint,
            double gamma,
            Channels levelChannels,
            int brightness,
            int contrast,
            int saturation,
            int hue,
            int temperature = 0,
            int tint = 0)
        {
            if (blackPoint > 0 || whitePoint < 100 || Math.Abs(gamma - 1.0) > 0.005)
            {
                image.Level(new Percentage(blackPoint), new Percentage(whitePoint), gamma, levelChannels);
            }

            if (brightness != 0 || contrast != 0)
            {
                image.BrightnessContrast(new Percentage(brightness), new Percentage(contrast));
            }

            if (saturation != 100 || hue != 100)
            {
                image.Modulate(new Percentage(100), new Percentage(saturation), new Percentage(hue));
            }

            if (temperature != 0 || tint != 0)
            {
                double tempFactor = (temperature / 100.0) * 0.25;
                double tintFactor = (tint / 100.0) * 0.20;

                double redMult = Math.Clamp(1.0 + tempFactor + tintFactor * 0.35, 0.5, 1.5);
                double greenMult = Math.Clamp(1.0 - tintFactor, 0.5, 1.5);
                double blueMult = Math.Clamp(1.0 - tempFactor + tintFactor * 0.35, 0.5, 1.5);

                image.Evaluate(Channels.Red, EvaluateOperator.Multiply, redMult);
                image.Evaluate(Channels.Green, EvaluateOperator.Multiply, greenMult);
                image.Evaluate(Channels.Blue, EvaluateOperator.Multiply, blueMult);
            }
        }

        private void RenderPreview()
        {
            if (_previewSource == null)
                return;

            Bitmap newBitmap;
            if (_chkShowOriginal.Checked)
            {
                newBitmap = (Bitmap)_originalPreviewBitmap.Clone();
            }
            else
            {
                using var temp = (MagickImage)_previewSource.Clone();
                ApplyAdjustments(
                    temp,
                    BlackPointValue,
                    WhitePointValue,
                    GammaValue,
                    LevelChannels,
                    BrightnessValue,
                    ContrastValue,
                    SaturationValue,
                    HueValue,
                    TemperatureValue,
                    TintValue);
                newBitmap = temp.ToBitmap();
            }

            var oldImage = _previewBox.Image;
            _previewBox.Image = newBitmap;
            oldImage?.Dispose();

            UpdateHistogram(newBitmap);
        }

        private void UpdateHistogram(Bitmap bmp)
        {
            if (bmp != null)
            {
                _histogramControl.UpdateFromBitmap(bmp);
            }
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

        /// <summary>
        /// Fast, smooth RGB + Luminance histogram display with live Levels markers.
        /// </summary>
        private sealed class HistogramControl : Control
        {
            private int[] _red = new int[256];
            private int[] _green = new int[256];
            private int[] _blue = new int[256];
            private int[] _lum = new int[256];

            private int _blackPoint = 0;
            private int _whitePoint = 100;
            private double _gamma = 1.0;

            public HistogramControl()
            {
                DoubleBuffered = true;
                BackColor = ModernTheme.Canvas;
            }

            public void SetLevelMarkers(int blackPoint, int whitePoint, double gamma)
            {
                _blackPoint = blackPoint;
                _whitePoint = whitePoint;
                _gamma = gamma;
                Invalidate();
            }

            public void UpdateFromBitmap(Bitmap bitmap)
            {
                (_red, _green, _blue, _lum) = ComputeHistogram(bitmap);
                Invalidate();
            }

            public static (int[] r, int[] g, int[] b, int[] lum) ComputeHistogram(Bitmap bitmap)
            {
                int[] r = new int[256];
                int[] g = new int[256];
                int[] b = new int[256];
                int[] lum = new int[256];

                Bitmap working = bitmap;
                bool ownsWorking = false;
                if (bitmap.PixelFormat != PixelFormat.Format32bppArgb && bitmap.PixelFormat != PixelFormat.Format24bppRgb)
                {
                    working = bitmap.Clone(new Rectangle(0, 0, bitmap.Width, bitmap.Height), PixelFormat.Format32bppArgb);
                    ownsWorking = true;
                }

                try
                {
                    int bpp = working.PixelFormat == PixelFormat.Format32bppArgb ? 4 : 3;
                    var rect = new Rectangle(0, 0, working.Width, working.Height);
                    var data = working.LockBits(rect, ImageLockMode.ReadOnly, working.PixelFormat);
                    try
                    {
                        int stride = Math.Abs(data.Stride);
                        byte[] buffer = new byte[stride * working.Height];
                        Marshal.Copy(data.Scan0, buffer, 0, buffer.Length);

                        int widthBytes = working.Width * bpp;
                        for (int y = 0; y < working.Height; y++)
                        {
                            int rowOffset = y * stride;
                            for (int x = 0; x < widthBytes; x += bpp)
                            {
                                byte pb = buffer[rowOffset + x];
                                byte pg = buffer[rowOffset + x + 1];
                                byte pr = buffer[rowOffset + x + 2];
                                r[pr]++;
                                g[pg]++;
                                b[pb]++;
                                lum[(77 * pr + 150 * pg + 29 * pb) >> 8]++;
                            }
                        }
                    }
                    finally
                    {
                        working.UnlockBits(data);
                    }
                }
                finally
                {
                    if (ownsWorking)
                    {
                        working.Dispose();
                    }
                }

                return (r, g, b, lum);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(ModernTheme.Canvas);

                var plotRect = new Rectangle(8, 8, Width - 16, Height - 26);
                if (plotRect.Width <= 10 || plotRect.Height <= 10)
                    return;

                // Subtle vertical grid lines (quarters)
                using (var gridPen = new Pen(Color.FromArgb(40, 255, 255, 255), 1f))
                {
                    for (int i = 1; i <= 3; i++)
                    {
                        int gx = plotRect.Left + (plotRect.Width * i) / 4;
                        g.DrawLine(gridPen, gx, plotRect.Top, gx, plotRect.Bottom);
                    }
                }

                // Scale peak (ignore extreme 0 and 255 clipped spikes if non-edge bins have data)
                int maxVal = 1;
                for (int i = 2; i < 254; i++)
                {
                    if (_red[i] > maxVal) maxVal = _red[i];
                    if (_green[i] > maxVal) maxVal = _green[i];
                    if (_blue[i] > maxVal) maxVal = _blue[i];
                    if (_lum[i] > maxVal) maxVal = _lum[i];
                }
                if (maxVal <= 1)
                {
                    for (int i = 0; i < 256; i++)
                    {
                        if (_lum[i] > maxVal) maxVal = _lum[i];
                    }
                }

                DrawChannelCurve(g, plotRect, _red, maxVal, Color.FromArgb(85, 239, 68, 68), Color.FromArgb(165, 239, 68, 68));
                DrawChannelCurve(g, plotRect, _green, maxVal, Color.FromArgb(85, 34, 197, 94), Color.FromArgb(165, 34, 197, 94));
                DrawChannelCurve(g, plotRect, _blue, maxVal, Color.FromArgb(85, 59, 130, 246), Color.FromArgb(165, 59, 130, 246));
                DrawChannelCurve(g, plotRect, _lum, maxVal, Color.FromArgb(55, 240, 244, 248), Color.FromArgb(190, 240, 244, 248));

                // Draw Black Point, White Point, and Midtone (Gamma) vertical markers
                float blackX = plotRect.Left + (float)(_blackPoint / 100.0 * plotRect.Width);
                float whiteX = plotRect.Left + (float)(_whitePoint / 100.0 * plotRect.Width);
                // Midtone visual position along [blackX, whiteX]
                double midFrac = Math.Clamp(Math.Pow(0.5, _gamma), 0.05, 0.95);
                float midX = blackX + (float)(midFrac * (whiteX - blackX));

                using (var bpPen = new Pen(Color.FromArgb(200, 148, 163, 184), 1.5f) { DashStyle = DashStyle.Dash })
                using (var wpPen = new Pen(Color.FromArgb(220, 255, 255, 255), 1.5f) { DashStyle = DashStyle.Dash })
                using (var midPen = new Pen(ModernTheme.Accent, 1.5f))
                {
                    if (_blackPoint > 0) g.DrawLine(bpPen, blackX, plotRect.Top, blackX, plotRect.Bottom);
                    if (_whitePoint < 100) g.DrawLine(wpPen, whiteX, plotRect.Top, whiteX, plotRect.Bottom);
                    g.DrawLine(midPen, midX, plotRect.Top, midX, plotRect.Bottom);
                }

                // Scale footer labels
                using (var axisFont = ModernTheme.CreateFont(7.5f))
                {
                    TextRenderer.DrawText(g, "Shadows (0)", axisFont, new Point(plotRect.Left, plotRect.Bottom + 3), ModernTheme.TextSecondary);
                    TextRenderer.DrawText(g, "Midtones", axisFont, new Point(plotRect.Left + plotRect.Width / 2 - 22, plotRect.Bottom + 3), ModernTheme.TextSecondary);
                    TextRenderer.DrawText(g, "Highlights (255)", axisFont, new Point(plotRect.Right - 78, plotRect.Bottom + 3), ModernTheme.TextSecondary);
                }

                // Crisp outer border
                using var borderPen = new Pen(ModernTheme.Border, 1f);
                g.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);
            }

            private static void DrawChannelCurve(Graphics g, Rectangle plotRect, int[] bins, int maxVal, Color fillColor, Color strokeColor)
            {
                var points = new PointF[258];
                points[0] = new PointF(plotRect.Left, plotRect.Bottom);
                for (int i = 0; i < 256; i++)
                {
                    float x = plotRect.Left + (i / 255f) * plotRect.Width;
                    float norm = Math.Min(1f, (float)bins[i] / maxVal);
                    float y = plotRect.Bottom - norm * (plotRect.Height - 2);
                    points[i + 1] = new PointF(x, y);
                }
                points[257] = new PointF(plotRect.Right, plotRect.Bottom);

                using var fillBrush = new SolidBrush(fillColor);
                using var strokePen = new Pen(strokeColor, 1f);
                g.FillPolygon(fillBrush, points);
                g.DrawLines(strokePen, points[1..257]);
            }
        }
    }
}
