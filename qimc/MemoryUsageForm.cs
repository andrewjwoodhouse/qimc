using ImageMagick;
using System.Diagnostics;
using System.Drawing.Drawing2D;

namespace qimc
{
    public readonly record struct MemoryDiagnosticsSnapshot(
        string ImageSummary,
        long CurrentImageBytes,
        int UndoInMemoryCount,
        long UndoInMemoryBytes,
        int UndoSpilledCount,
        int RedoCount,
        bool HasPreloadedNext,
        bool HasFullBitmap);

    /// <summary>
    /// Live modeless Fluent Dark Studio memory monitor for Quick Image Converter.
    /// Shows real-time Working Set, Private Memory, Managed vs Native split, ImageMagick Max Memory limit,
    /// and active Q16 image / Undo-Redo cache breakdown.
    /// </summary>
    public class MemoryUsageForm : Form
    {
        private readonly Func<MemoryDiagnosticsSnapshot> _snapshotProvider;
        private readonly ulong _totalSystemRamBytes;

        private readonly Font _tinyHeaderFont;
        private readonly Font _heroValueFont;
        private readonly Font _cardValueFont;
        private readonly Font _subFont;

        private readonly Label _lblHeroRam;
        private readonly Label _lblHeroSub;
        private readonly Label _lblGaugeCaption;
        private readonly Panel _gaugePanel;

        private readonly Label _lblImageVal;
        private readonly Label _lblImageSub;
        private readonly Label _lblUndoVal;
        private readonly Label _lblUndoSub;
        private readonly Label _lblSplitVal;
        private readonly Label _lblSplitSub;
        private readonly Label _lblLimitVal;
        private readonly Label _lblLimitSub;

        private readonly System.Windows.Forms.Timer _refreshTimer;
        private double _gaugeFillFraction;

        public MemoryUsageForm(Func<MemoryDiagnosticsSnapshot> snapshotProvider)
        {
            _snapshotProvider = snapshotProvider;
            _totalSystemRamBytes = Globals.GetTotalPhysicalMemory();

            Name = "MemoryUsageForm";
            Text = "Application Memory Usage";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 412);

            _tinyHeaderFont = ModernTheme.CreateFont(7.75f, FontStyle.Bold);
            _heroValueFont = ModernTheme.CreateFont(19f, FontStyle.Bold);
            _cardValueFont = ModernTheme.CreateFont(11.5f, FontStyle.Bold);
            _subFont = ModernTheme.CreateFont(8.5f, FontStyle.Regular);

            int pad = 16;
            int contentW = ClientSize.Width - pad * 2;
            int y = 14;

            // 1. Hero Card: Total App RAM + Live Visual Gauge Bar
            var heroCard = CreateRoundedCard(new Rectangle(pad, y, contentW, 124), accentLeft: true);

            var lblHeroTitle = new Label
            {
                Text = "PROCESS MEMORY (WORKING SET)",
                Font = _tinyHeaderFont,
                ForeColor = ModernTheme.Accent,
                Location = new Point(16, 12),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _lblHeroRam = new Label
            {
                Text = "—",
                Font = _heroValueFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(14, 28),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _lblHeroSub = new Label
            {
                Text = "—",
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(16, 65),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            _gaugePanel = new Panel
            {
                Location = new Point(16, 88),
                Size = new Size(contentW - 32, 10),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };
            _gaugePanel.Paint += GaugePanel_Paint;

            _lblGaugeCaption = new Label
            {
                Text = string.Empty,
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(16, 102),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            heroCard.Controls.AddRange(new Control[]
            {
                lblHeroTitle, _lblHeroRam, _lblHeroSub, _gaugePanel, _lblGaugeCaption
            });
            Controls.Add(heroCard);
            y += 136;

            // 2. 2×2 Breakdown Metric Cards
            int colGap = 10;
            int rowGap = 10;
            int cardW = (contentW - colGap) / 2;
            int cardH = 92;

            var (cImg, lblImgVal, lblImgSub) = CreateMetricCard(
                new Rectangle(pad, y, cardW, cardH), "ACTIVE Q16 IMAGE");
            _lblImageVal = lblImgVal;
            _lblImageSub = lblImgSub;

            var (cUndo, lblUndoVal, lblUndoSub) = CreateMetricCard(
                new Rectangle(pad + cardW + colGap, y, cardW, cardH), "UNDO / REDO HISTORY");
            _lblUndoVal = lblUndoVal;
            _lblUndoSub = lblUndoSub;

            y += cardH + rowGap;

            var (cSplit, lblSplitVal, lblSplitSub) = CreateMetricCard(
                new Rectangle(pad, y, cardW, cardH), ".NET MANAGED / NATIVE");
            _lblSplitVal = lblSplitVal;
            _lblSplitSub = lblSplitSub;

            var (cLimit, lblLimitVal, lblLimitSub) = CreateMetricCard(
                new Rectangle(pad + cardW + colGap, y, cardW, cardH), "IMAGEMAGICK MEMORY LIMIT");
            _lblLimitVal = lblLimitVal;
            _lblLimitSub = lblLimitSub;

            Controls.AddRange(new Control[] { cImg, cUndo, cSplit, cLimit });
            y += cardH + 16;

            // 3. Footer Action Bar
            var btnGc = new Button
            {
                Text = "Free Unused Memory",
                Location = new Point(pad, y),
                Size = new Size(156, 34)
            };
            btnGc.Click += (s, e) =>
            {
                Cursor = Cursors.WaitCursor;
                try
                {
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
                    GC.WaitForPendingFinalizers();
                    GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
                RefreshStats();
            };

            var lblAutoNote = new Label
            {
                Text = "Auto-refreshes every 1s",
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(pad + 168, y + 9),
                AutoSize = true,
                Tag = "PreserveColors"
            };

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(ClientSize.Width - pad - 92, y),
                Size = new Size(92, 34),
                DialogResult = DialogResult.OK
            };
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[] { btnGc, lblAutoNote, btnClose });
            AcceptButton = btnClose;
            CancelButton = btnClose;

            ModernTheme.Apply(this, btnClose);

            _refreshTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _refreshTimer.Tick += (s, e) => RefreshStats();
            _refreshTimer.Start();

            RefreshStats();
        }

        private (Panel card, Label valLabel, Label subLabel) CreateMetricCard(Rectangle bounds, string title)
        {
            var card = CreateRoundedCard(bounds);

            var lblTitle = new Label
            {
                Text = title,
                Font = _tinyHeaderFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(14, 12),
                AutoSize = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblVal = new Label
            {
                Text = "—",
                Font = _cardValueFont,
                ForeColor = ModernTheme.TextPrimary,
                Location = new Point(13, 31),
                Size = new Size(bounds.Width - 26, 24),
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            var lblSub = new Label
            {
                Text = string.Empty,
                Font = _subFont,
                ForeColor = ModernTheme.TextSecondary,
                Location = new Point(14, 57),
                Size = new Size(bounds.Width - 26, 28),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblVal, lblSub });
            return (card, lblVal, lblSub);
        }

        private void GaugePanel_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var bounds = new Rectangle(0, 0, _gaugePanel.Width - 1, _gaugePanel.Height - 1);
            if (bounds.Width <= 4 || bounds.Height <= 2)
                return;

            int radius = bounds.Height / 2;
            using (var trackPath = ModernTheme.CreateRoundedRectanglePath(bounds, radius))
            using (var trackBrush = new SolidBrush(ModernTheme.InputBackground))
            {
                g.FillPath(trackBrush, trackPath);
            }

            int fillW = (int)Math.Round(bounds.Width * Math.Clamp(_gaugeFillFraction, 0.0, 1.0));
            if (fillW > 2)
            {
                var fillRect = new Rectangle(0, 0, Math.Max(bounds.Height, fillW), bounds.Height);
                Color fillColor = _gaugeFillFraction >= 0.85
                    ? Color.FromArgb(239, 68, 68)    // High usage: coral red
                    : (_gaugeFillFraction >= 0.65
                        ? Color.FromArgb(245, 185, 72) // Medium-high: amber
                        : ModernTheme.Accent);         // Normal: Fluent accent blue

                using var fillPath = ModernTheme.CreateRoundedRectanglePath(fillRect, radius);
                using var fillBrush = new SolidBrush(fillColor);
                g.FillPath(fillBrush, fillPath);
            }
        }

        public void RefreshStats()
        {
            if (IsDisposed)
                return;

            using var proc = Process.GetCurrentProcess();
            proc.Refresh();

            long workingSet = proc.WorkingSet64;
            long privateBytes = proc.PrivateMemorySize64;
            long peakWorkingSet = proc.PeakWorkingSet64;
            long managedBytes = GC.GetTotalMemory(false);
            long nativeBytes = Math.Max(0L, privateBytes - managedBytes);

            ulong magickLimit = ResourceLimits.Memory;
            double sysPct = _totalSystemRamBytes > 0 ? (workingSet / (double)_totalSystemRamBytes) * 100.0 : 0.0;
            double limitPct = magickLimit > 0 ? (workingSet / (double)magickLimit) * 100.0 : 0.0;
            _gaugeFillFraction = magickLimit > 0 ? Math.Clamp(workingSet / (double)magickLimit, 0.0, 1.0) : 0.0;

            _lblHeroRam.Text = FormatBytes(workingSet);
            _lblHeroSub.Text = $"Private: {FormatBytes(privateBytes)}   •   Peak: {FormatBytes(peakWorkingSet)}   •   {sysPct:F1}% of System RAM";
            _lblGaugeCaption.Text = $"{limitPct:F0}% of configured {FormatBytes((long)magickLimit)} limit  (System RAM: {FormatBytes((long)_totalSystemRamBytes)})";
            _gaugePanel.Invalidate();

            var snap = _snapshotProvider != null ? _snapshotProvider() : default;

            _lblImageVal.Text = snap.CurrentImageBytes > 0 ? FormatBytes(snap.CurrentImageBytes) : "No image";
            string extras = snap.HasFullBitmap ? " • Full zoom cache active" : " • Screen proxy active";
            _lblImageSub.Text = string.IsNullOrEmpty(snap.ImageSummary) ? "—" : $"{snap.ImageSummary}{extras}";

            int totalUndo = snap.UndoInMemoryCount + snap.UndoSpilledCount;
            _lblUndoVal.Text = totalUndo == 0
                ? "Empty (0 steps)"
                : $"{FormatBytes(snap.UndoInMemoryBytes)} in RAM";
            string preloadTag = snap.HasPreloadedNext ? " • Next preloaded" : string.Empty;
            _lblUndoSub.Text = $"Undo: {snap.UndoInMemoryCount} RAM, {snap.UndoSpilledCount} disk  •  Redo: {snap.RedoCount}{preloadTag}";

            _lblSplitVal.Text = $"{FormatBytes(managedBytes)}  /  {FormatBytes(nativeBytes)}";
            _lblSplitSub.Text = "C# managed heap vs ImageMagick & GDI+";

            _lblLimitVal.Text = FormatBytes((long)magickLimit);
            _lblLimitSub.Text = $"{Math.Round(Globals.myMaxMemPct * 100)}% of {FormatBytes((long)_totalSystemRamBytes)} (adjustable in Settings)";
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes < 0) bytes = 0;
            if (bytes >= 1024L * 1024 * 1024)
                return $"{bytes / (1024.0 * 1024.0 * 1024.0):F2} GB";
            if (bytes >= 1024L * 1024)
                return $"{bytes / (1024.0 * 1024.0):F1} MB";
            if (bytes >= 1024L)
                return $"{bytes / 1024.0:F0} KB";
            return $"{bytes} B";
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
                    g.FillRectangle(brush, 0, 10, 3, Math.Max(4, panel.Height - 20));
                }
            };
            ModernTheme.ApplyRoundedRegion(panel, 8);
            return panel;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _refreshTimer?.Stop();
            _refreshTimer?.Dispose();
            _tinyHeaderFont?.Dispose();
            _heroValueFont?.Dispose();
            _cardValueFont?.Dispose();
            _subFont?.Dispose();
            base.OnFormClosed(e);
        }
    }
}

