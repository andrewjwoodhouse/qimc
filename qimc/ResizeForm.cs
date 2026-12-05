using ImageMagick;
using System.Drawing.Drawing2D;

namespace qimc
{
    public partial class ResizeForm : Form
    {
        private sealed record FilterOption(string DisplayName, FilterType Filter);

        private static readonly FilterOption[] FilterOptions =
        {
            new("Lanczos (Sharp — Recommended)", FilterType.Lanczos),
            new("Catrom / Bicubic (Balanced)", FilterType.Catrom),
            new("Mitchell (Smooth — Good for Upscaling)", FilterType.Mitchell),
            new("Point / Nearest Neighbor (Crisp Pixel Art)", FilterType.Point)
        };

        private const int MaxPixelDimension = 32000;
        private const decimal MaxPercent = 1000m;

        private readonly uint _origWidth;
        private readonly uint _origHeight;
        private readonly double _aspectRatio;

        private readonly Font _tinyHeaderFont;
        private readonly Font _dimsFont;
        private readonly Font _subFont;
        private readonly Font _arrowFont;
        private readonly Font _inputFont;

        private readonly RadioButton _rbPixels;
        private readonly RadioButton _rbPercent;
        private readonly NumericUpDown _numWidth;
        private readonly NumericUpDown _numHeight;
        private readonly Label _lblWidthUnit;
        private readonly Label _lblHeightUnit;
        private readonly CheckBox _chkLockAspect;
        private readonly Label _lblAspectHint;
        private readonly ComboBox _cbFilter;
        private readonly Label _lblNewDims;
        private readonly Label _lblNewDetails;
        private readonly Button _btnApply;

        private uint _targetWidth;
        private uint _targetHeight;
        private bool _syncing;

        public uint TargetWidth => _targetWidth;
        public uint TargetHeight => _targetHeight;
        public FilterType ResampleFilter => FilterOptions[Math.Max(0, _cbFilter.SelectedIndex)].Filter;
        public bool HasSizeChanged => _targetWidth != _origWidth || _targetHeight != _origHeight;

        public ResizeForm() : this(Globals.myImage) { }

        public ResizeForm(MagickImage sourceImage)
        {
            InitializeComponent();

            _origWidth = Math.Max(1u, sourceImage?.Width ?? 1920u);
            _origHeight = Math.Max(1u, sourceImage?.Height ?? 1080u);
            _aspectRatio = (double)_origWidth / _origHeight;
            _targetWidth = _origWidth;
            _targetHeight = _origHeight;

            _tinyHeaderFont = ModernTheme.CreateFont(7.75f, FontStyle.Bold);
            _dimsFont = ModernTheme.CreateFont(11.5f, FontStyle.Bold);
            _subFont = ModernTheme.CreateFont(8.5f, FontStyle.Regular);
            _arrowFont = ModernTheme.CreateFont(15f, FontStyle.Bold);
            _inputFont = ModernTheme.CreateFont(10.5f, FontStyle.Bold);

            int pad = 16;
            int contentW = ClientSize.Width - pad * 2;
            int y = 14;

            // 1. Before -> After Summary Card
            var summaryCard = CreateRoundedCard(new Rectangle(pad, y, contentW, 82), accentLeft: true);

            var lblOrigTitle = new Label
            {
                Text = "ORIGINAL",
                Font = _tinyHeaderFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(16, 10),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblOrigDims = new Label
            {
                Text = $"{_origWidth} × {_origHeight} px",
                Font = _dimsFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(15, 27),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            double origMp = (_origWidth * (double)_origHeight) / 1_000_000.0;
            var lblOrigMeta = new Label
            {
                Text = $"{origMp:F2} MP  •  {FormatAspectRatio(_origWidth, _origHeight)}",
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(16, 53),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblArrow = new Label
            {
                Text = "→",
                Font = _arrowFont,
                ForeColor = ModernTheme.Accent,
                Location = new Point(226, 26),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblNewTitle = new Label
            {
                Text = "NEW SIZE",
                Font = _tinyHeaderFont,
                ForeColor = ModernTheme.Accent,
                Location = new Point(268, 10),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _lblNewDims = new Label
            {
                Text = $"{_targetWidth} × {_targetHeight} px",
                Font = _dimsFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(267, 27),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _lblNewDetails = new Label
            {
                Text = "No change (100%)",
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(268, 53),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            summaryCard.Controls.AddRange(new Control[]
            {
                lblOrigTitle, lblOrigDims, lblOrigMeta, lblArrow, lblNewTitle, _lblNewDims, _lblNewDetails
            });
            Controls.Add(summaryCard);
            y += 94;

            // 2. Quick Presets Strip
            var lblPresets = new Label
            {
                Text = "Quick Presets:",
                Location = new Point(pad, y),
                AutoSize = true,
                Tag = "Muted"
            };
            Controls.Add(lblPresets);
            y += 22;

            var presets = new (string Text, string Tip, Action Apply)[]
            {
                ("25%",     "Scale to 25% of original dimensions",           () => ApplyPercentPreset(25)),
                ("50%",     "Scale to 50% of original dimensions",           () => ApplyPercentPreset(50)),
                ("75%",     "Scale to 75% of original dimensions",           () => ApplyPercentPreset(75)),
                ("1280 px", "Fit longest edge to 1280 px (HD / Web)",        () => ApplyLongestEdgePreset(1280)),
                ("1920 px", "Fit longest edge to 1920 px (Full HD)",         () => ApplyLongestEdgePreset(1920)),
                ("3840 px", "Fit longest edge to 3840 px (4K UHD)",          () => ApplyLongestEdgePreset(3840))
            };

            int gap = 6;
            int btnW = (contentW - gap * (presets.Length - 1)) / presets.Length;
            for (int i = 0; i < presets.Length; i++)
            {
                var preset = presets[i];
                var btn = new Button
                {
                    Text = preset.Text,
                    Location = new Point(pad + i * (btnW + gap), y),
                    Size = new Size(btnW, 30)
                };
                toolTip1.SetToolTip(btn, preset.Tip);
                btn.Click += (s, e) => preset.Apply();
                Controls.Add(btn);
            }
            y += 42;

            // 3. Dimensions Card (Units + Linked Width/Height + Lock Aspect Ratio)
            var dimsCard = CreateRoundedCard(new Rectangle(pad, y, contentW, 128));

            var lblUnits = new Label
            {
                Text = "Units:",
                Location = new Point(16, 14),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            _rbPixels = new RadioButton
            {
                Text = "Pixels (px)",
                Location = new Point(74, 12),
                AutoSize = true,
                Checked = true,
                BackColor = Color.Transparent
            };
            _rbPercent = new RadioButton
            {
                Text = "Percentage (%)",
                Location = new Point(178, 12),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            _rbPixels.CheckedChanged += UnitsChanged;

            var lblW = new Label
            {
                Text = "Width",
                Location = new Point(16, 46),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            _numWidth = new NumericUpDown
            {
                Location = new Point(16, 65),
                Size = new Size(170, 28),
                Font = _inputFont,
                Minimum = 1,
                Maximum = MaxPixelDimension,
                Value = Math.Clamp(_origWidth, 1u, (uint)MaxPixelDimension)
            };
            _numWidth.ValueChanged += NumWidth_ValueChanged;

            _lblWidthUnit = new Label
            {
                Text = "px",
                Location = new Point(192, 70),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            var lblTimes = new Label
            {
                Text = "×",
                Font = _dimsFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(230, 66),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblH = new Label
            {
                Text = "Height",
                Location = new Point(264, 46),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            _numHeight = new NumericUpDown
            {
                Location = new Point(264, 65),
                Size = new Size(170, 28),
                Font = _inputFont,
                Minimum = 1,
                Maximum = MaxPixelDimension,
                Value = Math.Clamp(_origHeight, 1u, (uint)MaxPixelDimension)
            };
            _numHeight.ValueChanged += NumHeight_ValueChanged;

            _lblHeightUnit = new Label
            {
                Text = "px",
                Location = new Point(440, 70),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            _chkLockAspect = new CheckBox
            {
                Text = "Lock aspect ratio",
                Location = new Point(16, 100),
                AutoSize = true,
                Checked = true,
                BackColor = Color.Transparent
            };
            _chkLockAspect.CheckedChanged += (s, e) =>
            {
                if (_chkLockAspect.Checked)
                {
                    // Re-sync height to match width cleanly when re-locking
                    _targetHeight = ComputeLinkedHeight(_targetWidth);
                    SyncInputsFromTarget();
                }
                UpdateSummary();
            };

            _lblAspectHint = new Label
            {
                Text = $"({FormatAspectRatio(_origWidth, _origHeight)} — prevents stretching)",
                Location = new Point(146, 102),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "Muted"
            };

            dimsCard.Controls.AddRange(new Control[]
            {
                lblUnits, _rbPixels, _rbPercent,
                lblW, _numWidth, _lblWidthUnit,
                lblTimes,
                lblH, _numHeight, _lblHeightUnit,
                _chkLockAspect, _lblAspectHint
            });
            Controls.Add(dimsCard);
            y += 140;

            // 4. Resampling Filter Selector
            var lblFilter = new Label
            {
                Text = "Resampling Quality:",
                Location = new Point(pad, y + 4),
                AutoSize = true
            };

            _cbFilter = new ComboBox
            {
                Location = new Point(pad + 132, y),
                Size = new Size(contentW - 132, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var f in FilterOptions)
                _cbFilter.Items.Add(f.DisplayName);
            _cbFilter.SelectedIndex = 0;

            Controls.Add(lblFilter);
            Controls.Add(_cbFilter);
            y += 42;

            // 5. Bottom Action Bar
            var btnReset = new Button
            {
                Text = "Reset",
                Location = new Point(pad, y),
                Size = new Size(88, 34)
            };
            btnReset.Click += (s, e) =>
            {
                _targetWidth = _origWidth;
                _targetHeight = _origHeight;
                _chkLockAspect.Checked = true;
                _cbFilter.SelectedIndex = 0;
                SyncInputsFromTarget();
                UpdateSummary();
            };

            _btnApply = new Button
            {
                Text = "Apply Resize",
                Location = new Point(ClientSize.Width - pad - 92 - 8 - 118, y),
                Size = new Size(118, 34),
                DialogResult = DialogResult.OK,
                Enabled = false
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(ClientSize.Width - pad - 92, y),
                Size = new Size(92, 34),
                DialogResult = DialogResult.Cancel
            };

            Controls.AddRange(new Control[] { btnReset, _btnApply, btnCancel });

            AcceptButton = _btnApply;
            CancelButton = btnCancel;

            ModernTheme.Apply(this, _btnApply);
            UpdateSummary();
        }

        private uint ComputeLinkedHeight(uint width) =>
            (uint)Math.Clamp(Math.Round(width / _aspectRatio), 1, MaxPixelDimension);

        private uint ComputeLinkedWidth(uint height) =>
            (uint)Math.Clamp(Math.Round(height * _aspectRatio), 1, MaxPixelDimension);

        private void ApplyPercentPreset(double percent)
        {
            _targetWidth = (uint)Math.Clamp(Math.Round(_origWidth * (percent / 100.0)), 1, MaxPixelDimension);
            _targetHeight = (uint)Math.Clamp(Math.Round(_origHeight * (percent / 100.0)), 1, MaxPixelDimension);
            SyncInputsFromTarget();
            UpdateSummary();
        }

        private void ApplyLongestEdgePreset(uint maxEdge)
        {
            if (_origWidth >= _origHeight)
            {
                _targetWidth = maxEdge;
                _targetHeight = ComputeLinkedHeight(_targetWidth);
            }
            else
            {
                _targetHeight = maxEdge;
                _targetWidth = ComputeLinkedWidth(_targetHeight);
            }
            SyncInputsFromTarget();
            UpdateSummary();
        }

        private void UnitsChanged(object sender, EventArgs e)
        {
            _syncing = true;
            try
            {
                bool isPx = _rbPixels.Checked;
                _lblWidthUnit.Text = isPx ? "px" : "%";
                _lblHeightUnit.Text = isPx ? "px" : "%";

                _numWidth.DecimalPlaces = isPx ? 0 : 1;
                _numHeight.DecimalPlaces = isPx ? 0 : 1;
                _numWidth.Increment = isPx ? 10 : 5;
                _numHeight.Increment = isPx ? 10 : 5;
                _numWidth.Minimum = isPx ? 1 : 1;
                _numHeight.Minimum = isPx ? 1 : 1;
                _numWidth.Maximum = isPx ? MaxPixelDimension : MaxPercent;
                _numHeight.Maximum = isPx ? MaxPixelDimension : MaxPercent;
            }
            finally
            {
                _syncing = false;
            }

            SyncInputsFromTarget();
        }

        private void SyncInputsFromTarget()
        {
            _syncing = true;
            try
            {
                if (_rbPixels.Checked)
                {
                    _numWidth.Value = Math.Clamp((decimal)_targetWidth, _numWidth.Minimum, _numWidth.Maximum);
                    _numHeight.Value = Math.Clamp((decimal)_targetHeight, _numHeight.Minimum, _numHeight.Maximum);
                }
                else
                {
                    decimal pctW = Math.Round((decimal)_targetWidth / _origWidth * 100m, 1);
                    decimal pctH = Math.Round((decimal)_targetHeight / _origHeight * 100m, 1);
                    _numWidth.Value = Math.Clamp(pctW, _numWidth.Minimum, _numWidth.Maximum);
                    _numHeight.Value = Math.Clamp(pctH, _numHeight.Minimum, _numHeight.Maximum);
                }
            }
            finally
            {
                _syncing = false;
            }
        }

        private void NumWidth_ValueChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            if (_rbPixels.Checked)
            {
                _targetWidth = (uint)Math.Clamp((long)_numWidth.Value, 1, MaxPixelDimension);
                if (_chkLockAspect.Checked)
                {
                    _targetHeight = ComputeLinkedHeight(_targetWidth);
                }
            }
            else
            {
                double pct = (double)_numWidth.Value / 100.0;
                _targetWidth = (uint)Math.Clamp(Math.Round(_origWidth * pct), 1, MaxPixelDimension);
                if (_chkLockAspect.Checked)
                {
                    _targetHeight = (uint)Math.Clamp(Math.Round(_origHeight * pct), 1, MaxPixelDimension);
                }
            }

            if (_chkLockAspect.Checked)
            {
                _syncing = true;
                try
                {
                    _numHeight.Value = _rbPixels.Checked
                        ? Math.Clamp((decimal)_targetHeight, _numHeight.Minimum, _numHeight.Maximum)
                        : Math.Clamp(_numWidth.Value, _numHeight.Minimum, _numHeight.Maximum);
                }
                finally
                {
                    _syncing = false;
                }
            }
            UpdateSummary();
        }

        private void NumHeight_ValueChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            if (_rbPixels.Checked)
            {
                _targetHeight = (uint)Math.Clamp((long)_numHeight.Value, 1, MaxPixelDimension);
                if (_chkLockAspect.Checked)
                {
                    _targetWidth = ComputeLinkedWidth(_targetHeight);
                }
            }
            else
            {
                double pct = (double)_numHeight.Value / 100.0;
                _targetHeight = (uint)Math.Clamp(Math.Round(_origHeight * pct), 1, MaxPixelDimension);
                if (_chkLockAspect.Checked)
                {
                    _targetWidth = (uint)Math.Clamp(Math.Round(_origWidth * pct), 1, MaxPixelDimension);
                }
            }

            if (_chkLockAspect.Checked)
            {
                _syncing = true;
                try
                {
                    _numWidth.Value = _rbPixels.Checked
                        ? Math.Clamp((decimal)_targetWidth, _numWidth.Minimum, _numWidth.Maximum)
                        : Math.Clamp(_numHeight.Value, _numWidth.Minimum, _numWidth.Maximum);
                }
                finally
                {
                    _syncing = false;
                }
            }
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            _lblNewDims.Text = $"{_targetWidth} × {_targetHeight} px";
            _lblAspectHint.Text = _chkLockAspect.Checked
                ? $"({FormatAspectRatio(_origWidth, _origHeight)} — prevents stretching)"
                : "(unlocked — image may stretch)";

            double origPixels = (double)_origWidth * _origHeight;
            double newPixels = (double)_targetWidth * _targetHeight;
            double newMp = newPixels / 1_000_000.0;

            if (!HasSizeChanged)
            {
                _lblNewDetails.Text = $"{newMp:F2} MP  •  No change (100%)";
                _lblNewDetails.ForeColor = ModernTheme.TextSecondary;
            }
            else if (_targetWidth > _origWidth || _targetHeight > _origHeight)
            {
                double scalePct = Math.Sqrt(newPixels / origPixels) * 100.0;
                _lblNewDetails.Text = $"{newMp:F2} MP  •  Upscaling ({scalePct:F0}%) — may soften detail";
                _lblNewDetails.ForeColor = Color.FromArgb(245, 185, 72); // Subtle warm amber cue
            }
            else
            {
                double reductionPct = (1.0 - (newPixels / origPixels)) * 100.0;
                _lblNewDetails.Text = $"{newMp:F2} MP  •  {reductionPct:F0}% fewer pixels";
                _lblNewDetails.ForeColor = Color.FromArgb(74, 222, 128); // Subtle clean green cue
            }

            _btnApply.Enabled = HasSizeChanged;
        }

        private static string FormatAspectRatio(uint w, uint h)
        {
            uint gcd = Gcd(w, h);
            uint rw = w / gcd;
            uint rh = h / gcd;
            if (rw <= 21 && rh <= 21)
                return $"{rw}:{rh}";
            return $"{(double)w / h:F2}:1";
        }

        private static uint Gcd(uint a, uint b)
        {
            while (b != 0)
            {
                uint t = a % b;
                a = b;
                b = t;
            }
            return Math.Max(1u, a);
        }

        private static Panel CreateRoundedCard(Rectangle bounds, bool accentLeft = false)
        {
            var panel = new Panel
            {
                Bounds = bounds,
                BackColor = ModernTheme.Surface,
                Tag = "PreserveColors"
            };
            panel.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
                using var path = ModernTheme.CreateRoundedRectanglePath(rect, 8);
                using var pen = new Pen(ModernTheme.Border, 1f);
                g.DrawPath(pen, path);

                if (accentLeft)
                {
                    using var brush = new SolidBrush(ModernTheme.Accent);
                    g.FillRectangle(brush, 0, 8, 3, Math.Max(4, panel.Height - 16));
                }
            };
            ModernTheme.ApplyRoundedRegion(panel, 8);
            return panel;
        }

        public static void ApplyResize(MagickImage image, uint targetWidth, uint targetHeight, FilterType filter)
        {
            if (image == null || targetWidth == 0 || targetHeight == 0)
                return;

            var prevFilter = image.FilterType;
            try
            {
                image.FilterType = filter;
                // TargetWidth/TargetHeight are already exact aspect-locked (or user-unlocked) pixel dimensions
                var geom = new MagickGeometry(targetWidth, targetHeight) { IgnoreAspectRatio = true };
                image.Resize(geom);
                image.ResetPage();
            }
            finally
            {
                image.FilterType = prevFilter;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _tinyHeaderFont?.Dispose();
            _dimsFont?.Dispose();
            _subFont?.Dispose();
            _arrowFont?.Dispose();
            _inputFont?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
