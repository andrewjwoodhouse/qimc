using ImageMagick;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace qimc
{
    public readonly record struct VignetteSettings(
        int Intensity,
        int Midpoint,
        int Feather,
        int Roundness,
        Color VignetteColor,
        float CenterX,
        float CenterY);

    public class VignetteForm : Form
    {
        private sealed record VignettePreset(
            string Name,
            int Intensity,
            int Midpoint,
            int Feather,
            int Roundness,
            Color Color);

        private static readonly VignettePreset[] Presets =
        {
            new("Classic Portrait",    55, 52, 62,   0, Color.Black),
            new("Subtle Lens",         30, 68, 75,   0, Color.Black),
            new("Dramatic Spotlight",  88, 38, 48,  25, Color.Black),
            new("Soft White Glow",     65, 58, 70,   0, Color.White),
            new("Retro Warm Frame",    70, 55, 50, -65, Color.FromArgb(38, 23, 10)),
            new("Crisp Oval Border",   95, 60,  8,   0, Color.Black)
        };

        private readonly PictureBox _previewBox;
        private readonly ComboBox _cbPreset;
        private readonly TrackBar _tbIntensity;
        private readonly TrackBar _tbMidpoint;
        private readonly TrackBar _tbFeather;
        private readonly TrackBar _tbRoundness;
        private readonly Label _lblIntensityVal;
        private readonly Label _lblMidpointVal;
        private readonly Label _lblFeatherVal;
        private readonly Label _lblRoundnessVal;
        private readonly Button _btnColor;
        private readonly CheckBox _chkShowOriginal;
        private readonly CheckBox _chkShowCenter;
        private readonly Label _lblCenterCoord;

        private Bitmap _previewBaseBitmap;
        private byte[] _previewBaseBytes;
        private int _previewStride;
        private Color _vignetteColor = Color.Black;
        private float _centerX = 0.5f;
        private float _centerY = 0.5f;
        private bool _isDraggingCenter;
        private bool _updatingControls;

        public VignetteSettings ResultSettings => new(
            _tbIntensity.Value,
            _tbMidpoint.Value,
            _tbFeather.Value,
            _tbRoundness.Value,
            _vignetteColor,
            _centerX,
            _centerY);

        public VignetteForm(MagickImage sourceImage)
        {
            Text = "Vignette";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(800, 540);

            // Build a fast 32bpp preview source once (max 520px on longest edge)
            using (var previewClone = (MagickImage)sourceImage.Clone())
            {
                const uint maxDim = 520;
                if (previewClone.Width > maxDim || previewClone.Height > maxDim)
                {
                    previewClone.Resize(maxDim, maxDim);
                }
                using var rawBmp = previewClone.ToBitmap();
                _previewBaseBitmap = new Bitmap(rawBmp.Width, rawBmp.Height, PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(_previewBaseBitmap))
                {
                    g.DrawImage(rawBmp, 0, 0, rawBmp.Width, rawBmp.Height);
                }
            }
            CachePreviewBasePixels();

            _previewBox = new CustomPictureBox
            {
                Location = new Point(16, 16),
                Size = new Size(460, 444),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = ModernTheme.Canvas,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.Cross
            };
            _previewBox.Paint += PreviewBox_Paint;
            _previewBox.MouseDown += PreviewBox_MouseDown;
            _previewBox.MouseMove += PreviewBox_MouseMove;
            _previewBox.MouseUp += (s, e) => _isDraggingCenter = false;

            _chkShowOriginal = new CheckBox
            {
                Text = "Show Original (Before)",
                Location = new Point(16, 472),
                AutoSize = true
            };
            _chkShowOriginal.CheckedChanged += (s, e) => RenderPreview();

            _chkShowCenter = new CheckBox
            {
                Text = "Show Focal Point",
                Location = new Point(185, 472),
                AutoSize = true,
                Checked = true
            };
            _chkShowCenter.CheckedChanged += (s, e) => _previewBox.Invalidate();

            var btnResetCenter = new Button
            {
                Text = "Reset Center",
                Location = new Point(366, 467),
                Size = new Size(110, 28)
            };
            btnResetCenter.Click += (s, e) =>
            {
                _centerX = 0.5f;
                _centerY = 0.5f;
                UpdateCenterLabel();
                RenderPreview();
            };

            _lblCenterCoord = new Label
            {
                Text = "Tip: Click or drag on the preview to move the vignette center (50%, 50%).",
                Location = new Point(16, 504),
                AutoSize = true,
                Tag = "Muted"
            };

            // Right-hand control column
            int rx = 496;
            int colW = 286;
            int y = 18;

            var lblPreset = new Label
            {
                Text = "Preset:",
                Location = new Point(rx, y),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9f, FontStyle.Bold)
            };
            y += 22;

            _cbPreset = new ComboBox
            {
                Location = new Point(rx, y),
                Size = new Size(colW, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _cbPreset.Items.Add("Custom");
            foreach (var p in Presets)
            {
                _cbPreset.Items.Add(p.Name);
            }
            _cbPreset.SelectedIndex = 1; // Classic Portrait
            _cbPreset.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingControls || _cbPreset.SelectedIndex <= 0)
                    return;

                ApplyPreset(Presets[_cbPreset.SelectedIndex - 1]);
            };
            y += 38;

            // Intensity slider
            (_tbIntensity, _lblIntensityVal) = CreateSliderRow(
                "Intensity:", "55%", rx, ref y, colW, 0, 100, 55, 10,
                val => $"{val}%");

            // Midpoint slider
            (_tbMidpoint, _lblMidpointVal) = CreateSliderRow(
                "Midpoint (Size):", "52%", rx, ref y, colW, 0, 100, 52, 10,
                val => $"{val}%");

            // Feather slider
            (_tbFeather, _lblFeatherVal) = CreateSliderRow(
                "Feather (Softness):", "62%", rx, ref y, colW, 0, 100, 62, 10,
                val => $"{val}%");

            // Roundness slider
            (_tbRoundness, _lblRoundnessVal) = CreateSliderRow(
                "Roundness:", "0 (Oval)", rx, ref y, colW, -100, 100, 0, 25,
                FormatRoundness);

            y += 4;
            var lblColor = new Label
            {
                Text = "Vignette Colour:",
                Location = new Point(rx, y),
                AutoSize = true,
                Font = ModernTheme.CreateFont(9f, FontStyle.Bold)
            };
            y += 22;

            _btnColor = new Button
            {
                Location = new Point(rx, y),
                Size = new Size(colW, 32),
                Tag = "ColorSwatch"
            };
            _btnColor.Click += (s, e) =>
            {
                using var dlg = new ColorDialog { Color = _vignetteColor, FullOpen = true };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    SetVignetteColor(dlg.Color, markCustom: true);
                }
            };
            y += 38;

            int chipW = (colW - 12) / 3;
            var btnBlack = new Button { Text = "Black", Location = new Point(rx, y), Size = new Size(chipW, 26) };
            var btnWhite = new Button { Text = "White", Location = new Point(rx + chipW + 6, y), Size = new Size(chipW, 26) };
            var btnSepia = new Button { Text = "Sepia", Location = new Point(rx + (chipW + 6) * 2, y), Size = new Size(chipW, 26) };

            btnBlack.Click += (s, e) => SetVignetteColor(Color.Black, markCustom: true);
            btnWhite.Click += (s, e) => SetVignetteColor(Color.White, markCustom: true);
            btnSepia.Click += (s, e) => SetVignetteColor(Color.FromArgb(38, 23, 10), markCustom: true);

            // Bottom action buttons
            int btnY = 488;
            var btnReset = new Button
            {
                Text = "Reset",
                Location = new Point(rx, btnY),
                Size = new Size(84, 34)
            };
            btnReset.Click += (s, e) =>
            {
                _centerX = 0.5f;
                _centerY = 0.5f;
                UpdateCenterLabel();
                _updatingControls = true;
                _cbPreset.SelectedIndex = 1;
                _updatingControls = false;
                ApplyPreset(Presets[0]);
            };

            var btnApply = new Button
            {
                Text = "Apply",
                Location = new Point(rx + 94, btnY),
                Size = new Size(96, 34),
                DialogResult = DialogResult.OK
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(rx + 198, btnY),
                Size = new Size(88, 34),
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[]
            {
                _previewBox, _chkShowOriginal, _chkShowCenter, btnResetCenter, _lblCenterCoord,
                lblPreset, _cbPreset,
                lblColor, _btnColor, btnBlack, btnWhite, btnSepia,
                btnReset, btnApply, btnCancel
            });

            AcceptButton = btnApply;
            CancelButton = btnCancel;

            ModernTheme.Apply(this, btnApply);
            UpdateColorSwatch();
            RenderPreview();
        }

        private (TrackBar slider, Label valLabel) CreateSliderRow(
            string title,
            string initialText,
            int x,
            ref int y,
            int width,
            int min,
            int max,
            int initialValue,
            int tickFreq,
            Func<int, string> formatter)
        {
            var lbl = new Label
            {
                Text = title,
                Location = new Point(x, y),
                AutoSize = true
            };

            var valLbl = new Label
            {
                Text = initialText,
                Location = new Point(x + width - 110, y),
                Size = new Size(110, 18),
                TextAlign = ContentAlignment.TopRight,
                Tag = "Muted"
            };

            var tb = new TrackBar
            {
                Location = new Point(x - 4, y + 18),
                Size = new Size(width + 8, 34),
                Minimum = min,
                Maximum = max,
                Value = initialValue,
                TickFrequency = tickFreq,
                AutoSize = false
            };

            tb.ValueChanged += (s, e) =>
            {
                valLbl.Text = formatter(tb.Value);
                if (!_updatingControls)
                {
                    MarkCustomPreset();
                    RenderPreview();
                }
            };

            Controls.Add(lbl);
            Controls.Add(valLbl);
            Controls.Add(tb);

            y += 58;
            return (tb, valLbl);
        }

        private static string FormatRoundness(int val)
        {
            if (val == 0) return "0 (Oval)";
            if (val < 0) return $"{val} (Rect)";
            return $"+{val} (Circle)";
        }

        private void ApplyPreset(VignettePreset preset)
        {
            _updatingControls = true;
            _tbIntensity.Value = preset.Intensity;
            _tbMidpoint.Value = preset.Midpoint;
            _tbFeather.Value = preset.Feather;
            _tbRoundness.Value = preset.Roundness;
            _lblIntensityVal.Text = $"{preset.Intensity}%";
            _lblMidpointVal.Text = $"{preset.Midpoint}%";
            _lblFeatherVal.Text = $"{preset.Feather}%";
            _lblRoundnessVal.Text = FormatRoundness(preset.Roundness);
            _vignetteColor = preset.Color;
            _updatingControls = false;

            UpdateColorSwatch();
            RenderPreview();
        }

        private void MarkCustomPreset()
        {
            if (_cbPreset.SelectedIndex != 0)
            {
                _updatingControls = true;
                _cbPreset.SelectedIndex = 0;
                _updatingControls = false;
            }
        }

        private void SetVignetteColor(Color color, bool markCustom)
        {
            _vignetteColor = color;
            UpdateColorSwatch();
            if (markCustom)
                MarkCustomPreset();
            RenderPreview();
        }

        private void UpdateColorSwatch()
        {
            _btnColor.BackColor = _vignetteColor;
            _btnColor.ForeColor = ModernTheme.GetContrastingTextColor(_vignetteColor);
            _btnColor.Text = $"#{_vignetteColor.R:X2}{_vignetteColor.G:X2}{_vignetteColor.B:X2}  (Click to change)";
        }

        private void UpdateCenterLabel()
        {
            int px = (int)Math.Round(_centerX * 100);
            int py = (int)Math.Round(_centerY * 100);
            _lblCenterCoord.Text = $"Tip: Click or drag on the preview to move the vignette center ({px}%, {py}%).";
        }

        private void CachePreviewBasePixels()
        {
            var rect = new Rectangle(0, 0, _previewBaseBitmap.Width, _previewBaseBitmap.Height);
            var data = _previewBaseBitmap.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            try
            {
                _previewStride = data.Stride;
                _previewBaseBytes = new byte[data.Stride * _previewBaseBitmap.Height];
                Marshal.Copy(data.Scan0, _previewBaseBytes, 0, _previewBaseBytes.Length);
            }
            finally
            {
                _previewBaseBitmap.UnlockBits(data);
            }
        }

        private RectangleF GetPreviewImageRect()
        {
            if (_previewBaseBitmap == null || _previewBox.ClientSize.Width <= 0 || _previewBox.ClientSize.Height <= 0)
                return RectangleF.Empty;

            float scale = Math.Min(
                (float)_previewBox.ClientSize.Width / _previewBaseBitmap.Width,
                (float)_previewBox.ClientSize.Height / _previewBaseBitmap.Height);
            float dispW = _previewBaseBitmap.Width * scale;
            float dispH = _previewBaseBitmap.Height * scale;
            float ox = (_previewBox.ClientSize.Width - dispW) / 2f;
            float oy = (_previewBox.ClientSize.Height - dispH) / 2f;
            return new RectangleF(ox, oy, dispW, dispH);
        }

        private void UpdateCenterFromMouse(Point pt)
        {
            var rect = GetPreviewImageRect();
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            _centerX = Math.Clamp((pt.X - rect.X) / rect.Width, 0f, 1f);
            _centerY = Math.Clamp((pt.Y - rect.Y) / rect.Height, 0f, 1f);
            UpdateCenterLabel();
            RenderPreview();
        }

        private void PreviewBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
                return;

            _isDraggingCenter = true;
            UpdateCenterFromMouse(e.Location);
        }

        private void PreviewBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDraggingCenter && e.Button == MouseButtons.Left)
            {
                UpdateCenterFromMouse(e.Location);
            }
        }

        private void PreviewBox_Paint(object sender, PaintEventArgs e)
        {
            if (!_chkShowCenter.Checked || _chkShowOriginal.Checked)
                return;

            var rect = GetPreviewImageRect();
            if (rect.Width <= 0 || rect.Height <= 0)
                return;

            float cx = rect.X + _centerX * rect.Width;
            float cy = rect.Y + _centerY * rect.Height;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var darkPen = new Pen(Color.FromArgb(190, Color.Black), 2.5f);
            using var lightPen = new Pen(Color.FromArgb(230, Color.White), 1.2f);
            using var accentPen = new Pen(Color.FromArgb(220, ModernTheme.Accent), 1.4f);

            const float arm = 10f;
            const float ringR = 14f;

            g.DrawEllipse(darkPen, cx - ringR, cy - ringR, ringR * 2f, ringR * 2f);
            g.DrawEllipse(accentPen, cx - ringR, cy - ringR, ringR * 2f, ringR * 2f);

            g.DrawLine(darkPen, cx - arm, cy, cx + arm, cy);
            g.DrawLine(darkPen, cx, cy - arm, cx, cy + arm);
            g.DrawLine(lightPen, cx - arm, cy, cx + arm, cy);
            g.DrawLine(lightPen, cx, cy - arm, cx, cy + arm);
        }

        private void RenderPreview()
        {
            if (_previewBaseBitmap == null || _previewBaseBytes == null)
                return;

            int w = _previewBaseBitmap.Width;
            int h = _previewBaseBitmap.Height;
            var result = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            var rect = new Rectangle(0, 0, w, h);
            var data = result.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            try
            {
                byte[] output = new byte[_previewBaseBytes.Length];
                if (_chkShowOriginal.Checked || _tbIntensity.Value <= 0)
                {
                    Buffer.BlockCopy(_previewBaseBytes, 0, output, 0, output.Length);
                }
                else
                {
                    var s = ResultSettings;
                    RenderVignetteOntoBuffer(_previewBaseBytes, output, w, h, _previewStride, s);
                }
                Marshal.Copy(output, 0, data.Scan0, output.Length);
            }
            finally
            {
                result.UnlockBits(data);
            }

            var old = _previewBox.Image;
            _previewBox.Image = result;
            old?.Dispose();
            _previewBox.Invalidate();
        }

        /// <summary>
        /// Evaluates the normalized smooth vignette alpha (0..1) for a pixel at (x, y).
        /// </summary>
        private static float EvaluateVignetteAlpha(
            float x,
            float y,
            float invHalfW,
            float invHalfH,
            float invIsoHalf,
            float centerPxX,
            float centerPxY,
            float roundnessNorm,
            float superExp,
            float invSuperExp,
            float innerDist,
            float invFeatherRange,
            float maxAlpha)
        {
            float dx = (x - centerPxX) * invHalfW;
            float dy = (y - centerPxY) * invHalfH;

            float d;
            if (roundnessNorm < 0f)
            {
                float adx = MathF.Abs(dx);
                float ady = MathF.Abs(dy);
                d = MathF.Pow(MathF.Pow(adx, superExp) + MathF.Pow(ady, superExp), invSuperExp);
            }
            else if (roundnessNorm > 0f)
            {
                float cdx = (x - centerPxX) * invIsoHalf;
                float cdy = (y - centerPxY) * invIsoHalf;
                float bx = dx + (cdx - dx) * roundnessNorm;
                float by = dy + (cdy - dy) * roundnessNorm;
                d = MathF.Sqrt(bx * bx + by * by);
            }
            else
            {
                d = MathF.Sqrt(dx * dx + dy * dy);
            }

            float u = Math.Clamp((d - innerDist) * invFeatherRange, 0f, 1f);
            // Quintic smootherstep for C2-continuous optical falloff (eliminates banding/edges)
            float smooth = u * u * u * (u * (u * 6f - 15f) + 10f);
            return smooth * maxAlpha;
        }

        private static void RenderVignetteOntoBuffer(
            byte[] src,
            byte[] dst,
            int width,
            int height,
            int stride,
            VignetteSettings settings)
        {
            float maxAlpha = Math.Clamp(settings.Intensity / 100f, 0f, 1f);
            float midDist = 0.20f + (Math.Clamp(settings.Midpoint, 0, 100) / 100f) * 1.15f;
            float halfFeather = 0.02f + (Math.Clamp(settings.Feather, 0, 100) / 100f) * 0.85f;
            float innerDist = MathF.Max(0f, midDist - halfFeather);
            float outerDist = midDist + halfFeather;
            float invFeatherRange = 1f / MathF.Max(0.0001f, outerDist - innerDist);

            float roundnessNorm = Math.Clamp(settings.Roundness / 100f, -1f, 1f);
            float superExp = roundnessNorm < 0f ? 2f + (-roundnessNorm) * 6f : 2f;
            float invSuperExp = 1f / superExp;

            float invHalfW = 2f / MathF.Max(1f, width);
            float invHalfH = 2f / MathF.Max(1f, height);
            float invIsoHalf = 2f / MathF.Max(1f, MathF.Sqrt((float)width * height));
            float centerPxX = settings.CenterX * width;
            float centerPxY = settings.CenterY * height;

            float vB = settings.VignetteColor.B;
            float vG = settings.VignetteColor.G;
            float vR = settings.VignetteColor.R;

            Parallel.For(0, height, y =>
            {
                int row = y * stride;
                for (int x = 0; x < width; x++)
                {
                    float a = EvaluateVignetteAlpha(
                        x, y, invHalfW, invHalfH, invIsoHalf,
                        centerPxX, centerPxY, roundnessNorm, superExp, invSuperExp,
                        innerDist, invFeatherRange, maxAlpha);

                    int idx = row + x * 4;
                    if (a <= 0.0005f)
                    {
                        dst[idx] = src[idx];
                        dst[idx + 1] = src[idx + 1];
                        dst[idx + 2] = src[idx + 2];
                        dst[idx + 3] = src[idx + 3];
                    }
                    else
                    {
                        float invA = 1f - a;
                        dst[idx] = (byte)Math.Clamp((int)MathF.Round(src[idx] * invA + vB * a), 0, 255);
                        dst[idx + 1] = (byte)Math.Clamp((int)MathF.Round(src[idx + 1] * invA + vG * a), 0, 255);
                        dst[idx + 2] = (byte)Math.Clamp((int)MathF.Round(src[idx + 2] * invA + vR * a), 0, 255);
                        dst[idx + 3] = src[idx + 3];
                    }
                }
            });
        }

        /// <summary>
        /// Applies the configured photographic vignette to a full-resolution Q16 MagickImage
        /// by generating a smooth RGBA vignette overlay mask and compositing it in 16-bit precision.
        /// </summary>
        public static void ApplyVignette(MagickImage image, VignetteSettings settings)
        {
            if (image == null || settings.Intensity <= 0)
                return;

            // Low-frequency radial gradients resize smoothly with zero visible loss in Q16;
            // use higher mask resolution when feathering is very sharp.
            uint maxMaskDim = settings.Feather < 15 ? 2048u : 1024u;
            uint imgW = image.Width;
            uint imgH = image.Height;

            int maskW = (int)imgW;
            int maskH = (int)imgH;
            if (imgW > maxMaskDim || imgH > maxMaskDim)
            {
                double scale = Math.Min((double)maxMaskDim / imgW, (double)maxMaskDim / imgH);
                maskW = Math.Max(1, (int)Math.Round(imgW * scale));
                maskH = Math.Max(1, (int)Math.Round(imgH * scale));
            }

            float maxAlpha = Math.Clamp(settings.Intensity / 100f, 0f, 1f);
            float midDist = 0.20f + (Math.Clamp(settings.Midpoint, 0, 100) / 100f) * 1.15f;
            float halfFeather = 0.02f + (Math.Clamp(settings.Feather, 0, 100) / 100f) * 0.85f;
            float innerDist = MathF.Max(0f, midDist - halfFeather);
            float outerDist = midDist + halfFeather;
            float invFeatherRange = 1f / MathF.Max(0.0001f, outerDist - innerDist);

            float roundnessNorm = Math.Clamp(settings.Roundness / 100f, -1f, 1f);
            float superExp = roundnessNorm < 0f ? 2f + (-roundnessNorm) * 6f : 2f;
            float invSuperExp = 1f / superExp;

            float invHalfW = 2f / MathF.Max(1f, maskW);
            float invHalfH = 2f / MathF.Max(1f, maskH);
            float invIsoHalf = 2f / MathF.Max(1f, MathF.Sqrt((float)maskW * maskH));
            float centerPxX = settings.CenterX * maskW;
            float centerPxY = settings.CenterY * maskH;

            ushort vR = (ushort)(settings.VignetteColor.R * 257);
            ushort vG = (ushort)(settings.VignetteColor.G * 257);
            ushort vB = (ushort)(settings.VignetteColor.B * 257);

            // Build raw 16-bit RGBA pixels directly for Magick.NET Q16 (zero 8-bit gradient banding)
            ushort[] rgba = new ushort[maskW * maskH * 4];
            Parallel.For(0, maskH, y =>
            {
                int row = y * maskW * 4;
                for (int x = 0; x < maskW; x++)
                {
                    float a = EvaluateVignetteAlpha(
                        x, y, invHalfW, invHalfH, invIsoHalf,
                        centerPxX, centerPxY, roundnessNorm, superExp, invSuperExp,
                        innerDist, invFeatherRange, maxAlpha);

                    int idx = row + x * 4;
                    rgba[idx] = vR;
                    rgba[idx + 1] = vG;
                    rgba[idx + 2] = vB;
                    rgba[idx + 3] = (ushort)Math.Clamp((int)MathF.Round(a * 65535f), 0, 65535);
                }
            });

            var readSettings = new PixelReadSettings((uint)maskW, (uint)maskH, StorageType.Quantum, PixelMapping.RGBA);
            using var overlay = new MagickImage();
            overlay.ReadPixels(rgba, readSettings);

            if ((uint)maskW != imgW || (uint)maskH != imgH)
            {
                overlay.Resize(new MagickGeometry(imgW, imgH) { IgnoreAspectRatio = true });
            }

            image.Composite(overlay, CompositeOperator.Over);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            var img = _previewBox.Image;
            _previewBox.Image = null;
            img?.Dispose();

            _previewBaseBitmap?.Dispose();
            _previewBaseBitmap = null;
            _previewBaseBytes = null;

            base.OnFormClosed(e);
        }
    }
}
