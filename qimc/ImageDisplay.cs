using ImageMagick;
using ImageMagick.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace qimc
{
    public partial class ImageDisplay : Form
    {
        private const double MinZoom = 0.1;
        private const double MaxZoom = 10.0;
        private const int MaxZoomBitmapDimension = 16384;
        private const int MaxUndoSteps = 10;
        private const long MaxInMemoryUndoBytes = 256L * 1024 * 1024; // Spill older snapshots to temp MIFF above 256 MB
        private const long MaxPreloadImageBytes = 192L * 1024 * 1024; // Skip preloading for > ~24MP images

        private readonly LinkedList<UndoSnapshot> _undoHistory = new();
        private readonly LinkedList<UndoSnapshot> _redoHistory = new();
        private int _editsFromOriginal;
        private bool _originalEvictedFromUndo;
        private bool _hasUnsavedChanges;
        private bool _hasSavedSinceOpen;

        private bool HasChangesFromOriginal => _originalEvictedFromUndo || _editsFromOriginal > 0;

        // Fast screen-sized display proxy (<= 2560px) + lazy full-res bitmap (only built if zoomed past proxy or blurring)
        private Bitmap _displayBitmap;
        private Bitmap _fullBitmap;
        private int _imageWidth;
        private int _imageHeight;
        private double _zoomFactor = 1.0;
        private bool _isPanning;
        private Point _lastPanScreenPoint;

        // Cached folder sibling list (avoids re-scanning disk on every zoom/edit)
        private string _cachedSiblingDir;
        private List<string> _cachedSiblings = new();

        // Non-blocking busy indicator & background sibling pre-loader
        private bool _isBusy;
        private string _busyMessage;
        private readonly object _preloadLock = new();
        private CancellationTokenSource _preloadCts;
        private string _preloadedPath;
        private MagickImage _preloadedImage;
        private Bitmap _preloadedDisplayBitmap;

        // Active watermark/caption overlay state (only one at a time)
        private Control _activeOverlayControl;
        private ToolStrip _activeOverlayToolbar;
        private MagickImage _activeWatermarkImage;
        private Font _activeOverlayFont;

        // Live WYSIWYG image watermark placement & interactive resize state
        private bool _isWatermarkPreviewActive;
        private Bitmap _watermarkPreviewBitmap;
        private Rectangle _watermarkImageRect;
        private double _watermarkAspectRatio = 1.0;
        private int _watermarkOpacity = 85;
        private bool _isDraggingWatermark;
        private int _watermarkResizeCorner = -1; // 0=TL, 1=TR, 2=BL, 3=BR
        private Point _watermarkDragOffsetImg;
        private Point _watermarkResizeAnchorImg;
        private ToolStripComboBox _watermarkSizeCombo;
        private ToolStripComboBox _watermarkOpacityCombo;
        private ToolStripLabel _watermarkStatusLabel;

        // Live WYSIWYG caption placement state
        private bool _isCaptionPreviewActive;
        private string _captionText;
        private Color _captionColor;
        private MagickImage _captionMagickImage;
        private Bitmap _captionPreviewBitmap;
        private Point _captionImageLocation;
        private bool _isDraggingCaption;
        private Point _captionDragOffsetImg;
        private ToolStripLabel _captionPositionLabel;

        // Live Paintbrush mode state
        private const int MaxPaintStrokeUndos = 15;
        private bool _isPaintModeActive;
        private bool _isPaintingStroke;
        private BrushType _activeBrushType = BrushType.Paintbrush;
        private Color _activeBrushColor = Color.FromArgb(239, 68, 68);
        private int _activeBrushThickness = 20;
        private Bitmap _paintLayerBitmap;
        private Graphics _paintLayerGraphics;
        private Point _lastPaintImagePoint;
        private Point? _paintCursorControlPoint;
        private readonly LinkedList<TiledStrokeSnapshot> _paintStrokeUndoStack = new();
        private TiledStrokeSnapshot _activePaintStrokeSnapshot;
        private ToolStripButton _paintUndoStrokeButton;
        private ToolStripButton _paintColorButton;
        private ToolStripComboBox _paintBrushCombo;
        private ToolStripComboBox _paintSizeCombo;
        private bool _paintHasStrokes;

        // Live Blur / Pixelate Brush mode state
        private bool _isBlurModeActive;
        private bool _isPixelateSubMode;
        private bool _isBlurringStroke;
        private int _activeBlurDiameter = 48;
        private int _activeBlurStrength = 8;
        private int _activeBlurThreshold = 100;
        private int _activePixelateBlockSize = 16;
        private Bitmap _blurWorkingBitmap;
        private Bitmap _blurOverlayBitmap;
        private Point _lastBlurImagePoint;
        private Point? _blurCursorControlPoint;
        private readonly LinkedList<(TiledStrokeSnapshot Working, TiledStrokeSnapshot Overlay)> _blurStrokeUndoStack = new();
        private TiledStrokeSnapshot _activeBlurWorkingSnapshot;
        private TiledStrokeSnapshot _activeBlurOverlaySnapshot;
        private ToolStripButton _blurUndoStrokeButton;
        private ToolStripComboBox _blurSizeCombo;
        private bool _blurHasStrokes;

        // Modern bottom status bar
        private StatusStrip _statusStrip;
        private ToolStripStatusLabel _statusDimsLabel;
        private ToolStripStatusLabel _statusFormatLabel;
        private ToolStripStatusLabel _statusZoomLabel;
        private ToolStripSeparator _statusNavSeparator;
        private ToolStripStatusLabel _statusNavLabel;
        private ToolStripStatusLabel _statusUndoLabel;

        // Brief auto-fading folder navigation cue shown after opening an image
        private System.Windows.Forms.Timer _folderHintTimer;
        private string _folderHintText;
        private float _folderHintOpacity;
        private int _folderHintHoldTicks;

        public Cursor ColorPickerCursor { get; set; }

        public ImageDisplay()
        {
            InitializeComponent();
            KeyPreview = true;
            fitToWindowToolStripMenuItem.CheckOnClick = true;

            InitializeModernStudioChrome();
            SetOCRMenuItemState(Globals.OCREnabled);

            Globals.myImage?.AutoOrient();

            imageDisplayBox.MouseDown += imageDisplayBox_MouseDown;
            imageDisplayBox.MouseEnter += imageDisplayBox_MouseEnter;
            imageDisplayBox.MouseLeave += imageDisplayBox_MouseLeave;
            imageDisplayBox.MouseWheelZoom += ImageDisplayBox_MouseWheelZoom;
            imageDisplayBox.MouseMove += imageDisplayBox_MouseMove;
            imageDisplayBox.MouseUp += imageDisplayBox_MouseUp;
            imageDisplayBox.Paint += imageDisplayBox_Paint;
        }

        private void InitializeModernStudioChrome()
        {
            panel1.Tag = "Canvas";
            panel1.BackColor = ModernTheme.Canvas;
            panel1.BorderStyle = BorderStyle.None;
            imageDisplayBox.BackColor = ModernTheme.Canvas;

            _statusStrip = new StatusStrip
            {
                Dock = DockStyle.Bottom,
                SizingGrip = false
            };

            _statusDimsLabel = new ToolStripStatusLabel { Text = "—", Margin = new Padding(4, 0, 12, 0) };
            _statusFormatLabel = new ToolStripStatusLabel { Text = "—", Margin = new Padding(0, 0, 12, 0) };
            _statusZoomLabel = new ToolStripStatusLabel { Text = "Fit to Window", Margin = new Padding(0, 0, 12, 0) };
            _statusNavSeparator = new ToolStripSeparator { Visible = false };
            _statusNavLabel = new ToolStripStatusLabel
            {
                Text = string.Empty,
                Margin = new Padding(0, 0, 12, 0),
                Visible = false
            };
            _statusUndoLabel = new ToolStripStatusLabel
            {
                Text = "Ctrl+Z to Undo",
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = ModernTheme.TextSecondary,
                Tag = "PreserveColors"
            };

            _statusStrip.Items.AddRange(new ToolStripItem[]
            {
                _statusDimsLabel,
                new ToolStripSeparator(),
                _statusFormatLabel,
                new ToolStripSeparator(),
                _statusZoomLabel,
                _statusNavSeparator,
                _statusNavLabel,
                _statusUndoLabel
            });

            Controls.Add(_statusStrip);
            _statusStrip.SendToBack();
            menuStrip1.SendToBack();
            panel1.BringToFront();

            ModernTheme.Apply(this);
        }

        private void UpdateStatusBar()
        {
            if (_statusStrip == null || IsDisposed)
                return;

            if (Globals.myImage != null)
            {
                _statusDimsLabel.Text = $"{Globals.myImage.Width} × {Globals.myImage.Height} px";
                _statusFormatLabel.Text = $"{Globals.myImage.Format}  •  {Globals.myImage.ColorSpace}  •  16-bit";
            }

            _statusZoomLabel.Text = fitToWindowToolStripMenuItem.Checked
                ? "Fit to Window"
                : $"Zoom: {Math.Round(_zoomFactor * 100)}%";

            if (viewLocationOnMapToolStripMenuItem != null)
            {
                viewLocationOnMapToolStripMenuItem.Enabled = ExifGpsHelper.TryExtractGps(Globals.myImage, out _);
            }

            var siblings = GetCachedSiblingImages();
            if (siblings.Count > 1 && !string.IsNullOrEmpty(Globals.originalFilename))
            {
                string currentFull = Path.GetFullPath(Globals.originalFilename);
                int idx = siblings.FindIndex(f => string.Equals(Path.GetFullPath(f), currentFull, StringComparison.OrdinalIgnoreCase));
                int displayIndex = idx >= 0 ? idx + 1 : 1;
                _statusNavLabel.Text = $"Image {displayIndex} / {siblings.Count}  •  Press ← / → for other images";
                _statusNavSeparator.Visible = true;
                _statusNavLabel.Visible = true;
            }
            else
            {
                _statusNavSeparator.Visible = false;
                _statusNavLabel.Visible = false;
            }

            string historyInfo = (_undoHistory.Count, _redoHistory.Count) switch
            {
                ( > 0, > 0) => $"Undo: {_undoHistory.Count} / Redo: {_redoHistory.Count}",
                ( > 0, 0) => $"Undo: {_undoHistory.Count} (Ctrl+Z)",
                (0, > 0) => $"Redo: {_redoHistory.Count} (Ctrl+Y)",
                _ => string.Empty
            };

            _statusUndoLabel.Text = _hasUnsavedChanges
                ? (string.IsNullOrEmpty(historyInfo) ? "Unsaved changes" : $"Unsaved changes  •  {historyInfo}")
                : (string.IsNullOrEmpty(historyInfo) ? "No unsaved edits" : $"Saved  •  {historyInfo}");
        }

        private bool ConfirmUnsavedChangesBeforeLeaving()
        {
            if (!_hasUnsavedChanges || Globals.myImage == null)
                return true;

            using var prompt = new UnsavedChangesDialog(Globals.originalFilename);
            prompt.ShowDialog(this);

            return prompt.SelectedAction switch
            {
                UnsavedChangesAction.SaveAsNew => SaveAsNewImage(),
                UnsavedChangesAction.OverwriteOriginal => OverwriteOriginalImage(),
                UnsavedChangesAction.DontSave => true,
                _ => false
            };
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                e.Cancel = true;
                return;
            }

            if (!ConfirmUnsavedChangesBeforeLeaving())
            {
                e.Cancel = true;
                return;
            }

            base.OnFormClosing(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            CancelAndClearPreload();
            DismissFolderNavigationHint();
            _folderHintTimer?.Dispose();
            _folderHintTimer = null;

            ClearActiveOverlay();
            ClearUndoHistory();

            var displayed = imageDisplayBox.Image;
            imageDisplayBox.Image = null;
            if (displayed != null && !ReferenceEquals(displayed, _displayBitmap) && !ReferenceEquals(displayed, _fullBitmap))
            {
                displayed.Dispose();
            }

            _displayBitmap?.Dispose();
            _displayBitmap = null;

            _fullBitmap?.Dispose();
            _fullBitmap = null;

            base.OnFormClosed(e);
        }

        private void ClearActiveOverlay()
        {
            DismissFolderNavigationHint();

            if (_activeOverlayControl != null)
            {
                imageDisplayBox.Controls.Remove(_activeOverlayControl);
                if (_activeOverlayControl is PictureBox pb && pb.Image != null)
                {
                    var img = pb.Image;
                    pb.Image = null;
                    img.Dispose();
                }
                _activeOverlayControl.Dispose();
                _activeOverlayControl = null;
            }

            _activeOverlayFont?.Dispose();
            _activeOverlayFont = null;

            if (_activeOverlayToolbar != null)
            {
                Controls.Remove(_activeOverlayToolbar);
                _activeOverlayToolbar.Dispose();
                _activeOverlayToolbar = null;
            }

            _activeWatermarkImage?.Dispose();
            _activeWatermarkImage = null;

            _isWatermarkPreviewActive = false;
            _isDraggingWatermark = false;
            _watermarkResizeCorner = -1;
            _watermarkSizeCombo = null;
            _watermarkOpacityCombo = null;
            _watermarkStatusLabel = null;

            _watermarkPreviewBitmap?.Dispose();
            _watermarkPreviewBitmap = null;

            _isCaptionPreviewActive = false;
            _isDraggingCaption = false;
            _captionText = null;
            _captionPositionLabel = null;

            _captionPreviewBitmap?.Dispose();
            _captionPreviewBitmap = null;

            _captionMagickImage?.Dispose();
            _captionMagickImage = null;

            _isPaintModeActive = false;
            _isPaintingStroke = false;
            _paintHasStrokes = false;
            _paintCursorControlPoint = null;
            _paintUndoStrokeButton = null;
            _paintColorButton = null;
            _paintBrushCombo = null;
            _paintSizeCombo = null;

            _paintLayerGraphics?.Dispose();
            _paintLayerGraphics = null;

            _paintLayerBitmap?.Dispose();
            _paintLayerBitmap = null;

            ClearPaintStrokeHistory();

            _isBlurModeActive = false;
            _isPixelateSubMode = false;
            _isBlurringStroke = false;
            _blurHasStrokes = false;
            _blurCursorControlPoint = null;
            _blurUndoStrokeButton = null;
            _blurSizeCombo = null;

            _blurWorkingBitmap?.Dispose();
            _blurWorkingBitmap = null;

            _blurOverlayBitmap?.Dispose();
            _blurOverlayBitmap = null;

            ClearBlurStrokeHistory();

            if (!IsDisposed && imageDisplayBox != null)
            {
                imageDisplayBox.Invalidate();
            }
        }

        private List<string> GetCachedSiblingImages(bool forceRefresh = false)
        {
            if (string.IsNullOrWhiteSpace(Globals.originalFilename))
            {
                _cachedSiblingDir = null;
                _cachedSiblings = new List<string>();
                return _cachedSiblings;
            }

            string dir = Path.GetDirectoryName(Globals.originalFilename);
            if (forceRefresh || !string.Equals(dir, _cachedSiblingDir, StringComparison.OrdinalIgnoreCase))
            {
                _cachedSiblingDir = dir;
                _cachedSiblings = ImageFormatCatalog.GetSiblingImages(Globals.originalFilename);
            }

            return _cachedSiblings;
        }

        private void SetBusy(bool busy, string message = null)
        {
            _isBusy = busy;
            _busyMessage = busy ? (message ?? "Processing...") : null;
            if (!IsDisposed)
            {
                menuStrip1.Enabled = !busy;
                if (_activeOverlayToolbar != null)
                {
                    _activeOverlayToolbar.Enabled = !busy;
                }
                Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
                imageDisplayBox.Invalidate();
            }
        }

        private Bitmap EnsureFullBitmap()
        {
            if (Globals.myImage == null)
                return null;

            if (_fullBitmap != null)
                return _fullBitmap;

            if (_displayBitmap != null &&
                _displayBitmap.Width == (int)Globals.myImage.Width &&
                _displayBitmap.Height == (int)Globals.myImage.Height)
            {
                return _displayBitmap;
            }

            _fullBitmap = Globals.myImage.ToBitmap();
            return _fullBitmap;
        }

        private void UpdateZoomedCanvasSize()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0 || fitToWindowToolStripMenuItem.Checked)
                return;

            int scaledW = Math.Clamp((int)Math.Round(_imageWidth * _zoomFactor), 1, MaxZoomBitmapDimension);
            int scaledH = Math.Clamp((int)Math.Round(_imageHeight * _zoomFactor), 1, MaxZoomBitmapDimension);
            imageDisplayBox.Size = new Size(scaledW, scaledH);
        }

        private void RefreshFromMagickImage(bool resetZoom = false, Bitmap prebuiltDisplayBitmap = null)
        {
            if (Globals.myImage == null)
                return;

            var oldDisplay = _displayBitmap;
            var oldFull = _fullBitmap;

            _imageWidth = (int)Globals.myImage.Width;
            _imageHeight = (int)Globals.myImage.Height;
            _displayBitmap = prebuiltDisplayBitmap ?? ImagePerformanceHelpers.CreateDisplayBitmap(Globals.myImage);
            _fullBitmap = null;

            if (resetZoom || fitToWindowToolStripMenuItem.Checked)
            {
                _zoomFactor = 1.0;
            }

            if (fitToWindowToolStripMenuItem.Checked)
            {
                imageDisplayBox.Image = _displayBitmap;
            }
            else
            {
                imageDisplayBox.Image = null;
                UpdateZoomedCanvasSize();
            }

            oldFull?.Dispose();
            oldDisplay?.Dispose();
            imageDisplayBox.Invalidate();
            UpdateStatusBar();
        }

        public void PushUndoState()
        {
            if (Globals.myImage == null)
                return;

            ClearRedoHistory();

            _undoHistory.AddLast(new UndoSnapshot((MagickImage)Globals.myImage.Clone()));
            while (_undoHistory.Count > MaxUndoSteps)
            {
                var oldest = _undoHistory.First.Value;
                _undoHistory.RemoveFirst();
                oldest.Dispose();
                _originalEvictedFromUndo = true;
            }

            EnforceUndoMemoryBudget();

            _editsFromOriginal++;
            _hasUnsavedChanges = true;
            UpdateModificationState();
        }

        private void EnforceUndoMemoryBudget()
        {
            long totalInMem = 0;
            foreach (var snap in _undoHistory)
            {
                if (snap.IsInMemory) totalInMem += snap.EstimatedMemoryBytes;
            }
            foreach (var snap in _redoHistory)
            {
                if (snap.IsInMemory) totalInMem += snap.EstimatedMemoryBytes;
            }

            if (totalInMem <= MaxInMemoryUndoBytes)
                return;

            // Spill oldest redo snapshots first, then oldest undo snapshots (keeping the newest undo in RAM when possible)
            for (var node = _redoHistory.First; node != null && totalInMem > MaxInMemoryUndoBytes; node = node.Next)
            {
                if (node.Value.IsInMemory && node.Value.TrySpillToDisk())
                {
                    totalInMem -= node.Value.EstimatedMemoryBytes;
                }
            }

            for (var node = _undoHistory.First; node != null && node != _undoHistory.Last && totalInMem > MaxInMemoryUndoBytes; node = node.Next)
            {
                if (node.Value.IsInMemory && node.Value.TrySpillToDisk())
                {
                    totalInMem -= node.Value.EstimatedMemoryBytes;
                }
            }
        }

        private void ClearRedoHistory()
        {
            foreach (var snap in _redoHistory)
            {
                snap.Dispose();
            }
            _redoHistory.Clear();
        }

        private void ClearUndoHistory()
        {
            foreach (var snap in _undoHistory)
            {
                snap.Dispose();
            }
            _undoHistory.Clear();
            ClearRedoHistory();
            UpdateModificationState();
        }

        private void UpdateModificationState()
        {
            if (!IsDisposed)
            {
                if (undoToolStripMenuItem != null)
                {
                    undoToolStripMenuItem.Enabled = _undoHistory.Count > 0;
                    undoToolStripMenuItem.Text = _undoHistory.Count > 0
                        ? $"Undo ({_undoHistory.Count})"
                        : "Undo";
                }

                if (redoToolStripMenuItem != null)
                {
                    redoToolStripMenuItem.Enabled = _redoHistory.Count > 0;
                    redoToolStripMenuItem.Text = _redoHistory.Count > 0
                        ? $"Redo ({_redoHistory.Count})"
                        : "Redo";
                }

                if (toolStripMenuItem2 != null)
                {
                    toolStripMenuItem2.Enabled = HasChangesFromOriginal &&
                                                 !string.IsNullOrEmpty(Globals.originalFilename) &&
                                                 File.Exists(Globals.originalFilename);
                }

                bool hasSiblings = GetCachedSiblingImages().Count > 1;
                if (prevImageToolStripMenuItem != null)
                    prevImageToolStripMenuItem.Enabled = hasSiblings;
                if (nextImageToolStripMenuItem != null)
                    nextImageToolStripMenuItem.Enabled = hasSiblings;

                string filePart = !string.IsNullOrEmpty(Globals.originalFilename)
                    ? $" - {Path.GetFileName(Globals.originalFilename)}"
                    : " - Clipboard Image";
                Text = $"Image Display{filePart}{(_hasUnsavedChanges ? " *" : string.Empty)}";
            }

            UpdateStatusBar();
        }

        private async void undoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || _undoHistory.Count == 0)
                return;

            ClearActiveOverlay();

            if (Globals.myImage != null)
            {
                _redoHistory.AddLast(new UndoSnapshot((MagickImage)Globals.myImage.Clone()));
                while (_redoHistory.Count > MaxUndoSteps)
                {
                    var oldestRedo = _redoHistory.First.Value;
                    _redoHistory.RemoveFirst();
                    oldestRedo.Dispose();
                }
            }

            var snapshot = _undoHistory.Last.Value;
            _undoHistory.RemoveLast();

            SetBusy(true, "Undoing...");
            try
            {
                var (restored, proxy) = await Task.Run(() =>
                {
                    var img = snapshot.RestoreAndDispose();
                    var bmp = ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    return (img, bmp);
                });

                if (IsDisposed)
                {
                    proxy?.Dispose();
                    restored?.Dispose();
                    return;
                }

                Globals.SetImage(restored);
                EnforceUndoMemoryBudget();

                if (_editsFromOriginal > 0)
                {
                    _editsFromOriginal--;
                }

                _hasUnsavedChanges = HasChangesFromOriginal || _hasSavedSinceOpen;
                RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
                UpdateModificationState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error undoing edit: {ex.Message}", "Undo Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void redoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || _redoHistory.Count == 0)
                return;

            ClearActiveOverlay();

            if (Globals.myImage != null)
            {
                _undoHistory.AddLast(new UndoSnapshot((MagickImage)Globals.myImage.Clone()));
                while (_undoHistory.Count > MaxUndoSteps)
                {
                    var oldestUndo = _undoHistory.First.Value;
                    _undoHistory.RemoveFirst();
                    oldestUndo.Dispose();
                    _originalEvictedFromUndo = true;
                }
            }

            var snapshot = _redoHistory.Last.Value;
            _redoHistory.RemoveLast();

            SetBusy(true, "Redoing...");
            try
            {
                var (restored, proxy) = await Task.Run(() =>
                {
                    var img = snapshot.RestoreAndDispose();
                    var bmp = ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    return (img, bmp);
                });

                if (IsDisposed)
                {
                    proxy?.Dispose();
                    restored?.Dispose();
                    return;
                }

                Globals.SetImage(restored);
                EnforceUndoMemoryBudget();

                _editsFromOriginal++;
                _hasUnsavedChanges = true;
                RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
                UpdateModificationState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error redoing edit: {ex.Message}", "Redo Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private async void ApplyImageOperation(Action<MagickImage> operation, string successMessage = null)
        {
            if (_isBusy || Globals.myImage == null)
                return;

            bool prevUnsaved = _hasUnsavedChanges;
            PushUndoState();
            SetBusy(true, "Processing...");
            try
            {
                var img = Globals.myImage;
                var proxy = await Task.Run(() =>
                {
                    operation(img);
                    return ImagePerformanceHelpers.CreateDisplayBitmap(img);
                });

                if (IsDisposed)
                {
                    proxy?.Dispose();
                    return;
                }

                RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
            }
            catch (Exception ex)
            {
                // Restore previous image state on failure
                if (_undoHistory.Count > 0)
                {
                    var snap = _undoHistory.Last.Value;
                    _undoHistory.RemoveLast();
                    try
                    {
                        Globals.SetImage(snap.RestoreAndDispose());
                    }
                    catch
                    {
                        snap.Dispose();
                    }
                    if (_editsFromOriginal > 0)
                        _editsFromOriginal--;
                    _hasUnsavedChanges = prevUnsaved;
                    RefreshFromMagickImage();
                    UpdateModificationState();
                }
                MessageBox.Show($"Error processing image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                SetBusy(false);
            }

            if (!string.IsNullOrEmpty(successMessage))
            {
                FluentInfoDialog.Show(this, successMessage, "Complete");
            }
        }

        private async void SaveImageAs(MagickFormat format, string filter, bool applyJpegQuality = false)
        {
            if (_isBusy || Globals.myImage == null)
                return;

            saveFileDialog1.Filter = filter;
            saveFileDialog1.FileName = string.Empty;

            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                return;

            await WriteImageToFileAsync(saveFileDialog1.FileName, format, applyJpegQuality);
        }

        private async Task<bool> WriteImageToFileAsync(string filePath, MagickFormat? formatOverride = null, bool applyJpegQuality = false)
        {
            if (Globals.myImage == null || string.IsNullOrWhiteSpace(filePath))
                return false;

            var img = Globals.myImage;
            var previousFormat = img.Format;
            uint quality = Properties.Settings.Default.JpegQuality;
            SetBusy(true, "Saving...");
            try
            {
                await Task.Run(() => WriteMagickImageCore(img, filePath, formatOverride, applyJpegQuality, quality));

                bool overwroteOriginal = !string.IsNullOrEmpty(Globals.originalFilename) &&
                    string.Equals(Path.GetFullPath(filePath), Path.GetFullPath(Globals.originalFilename), StringComparison.OrdinalIgnoreCase);

                if (overwroteOriginal)
                {
                    _editsFromOriginal = 0;
                    _originalEvictedFromUndo = false;
                }

                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = true;
                UpdateModificationState();
                return true;
            }
            catch (Exception ex)
            {
                img.Format = previousFormat;
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static void WriteMagickImageCore(MagickImage img, string filePath, MagickFormat? formatOverride, bool applyJpegQuality, uint jpegQuality)
        {
            bool isIco = formatOverride == MagickFormat.Ico ||
                         filePath.EndsWith(".ico", StringComparison.OrdinalIgnoreCase);

            if (isIco)
            {
                ImageFormatCatalog.WriteMultiSizeIcon(img, filePath);
                return;
            }

            if (formatOverride.HasValue)
            {
                img.Format = formatOverride.Value;
            }

            bool usesQuality = applyJpegQuality ||
                               img.Format == MagickFormat.Jpeg ||
                               img.Format == MagickFormat.Jpg ||
                               img.Format == MagickFormat.WebP ||
                               img.Format == MagickFormat.Avif ||
                               img.Format == MagickFormat.Jxl ||
                               filePath.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                               filePath.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase);
            if (usesQuality)
            {
                img.Quality = jpegQuality;
            }

            img.Write(filePath);
        }

        private bool WriteImageToFile(string filePath, MagickFormat? formatOverride = null, bool applyJpegQuality = false)
        {
            if (Globals.myImage == null || string.IsNullOrWhiteSpace(filePath))
                return false;

            var previousFormat = Globals.myImage.Format;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                WriteMagickImageCore(Globals.myImage, filePath, formatOverride, applyJpegQuality, Properties.Settings.Default.JpegQuality);

                bool overwroteOriginal = !string.IsNullOrEmpty(Globals.originalFilename) &&
                    string.Equals(Path.GetFullPath(filePath), Path.GetFullPath(Globals.originalFilename), StringComparison.OrdinalIgnoreCase);

                if (overwroteOriginal)
                {
                    _editsFromOriginal = 0;
                    _originalEvictedFromUndo = false;
                }

                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = true;
                UpdateModificationState();
                return true;
            }
            catch (Exception ex)
            {
                Globals.myImage.Format = previousFormat;
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private bool SaveAsNewImage()
        {
            if (Globals.myImage == null)
                return false;

            string baseName = !string.IsNullOrEmpty(Globals.originalFilename)
                ? Path.GetFileNameWithoutExtension(Globals.originalFilename) + "_edited"
                : "edited_image";

            int defaultFilterIndex = Globals.myImage.Format switch
            {
                MagickFormat.Png => 2,
                MagickFormat.Tiff or MagickFormat.Tif => 3,
                MagickFormat.Gif => 4,
                MagickFormat.Bmp => 5,
                MagickFormat.WebP => 6,
                MagickFormat.Pbm => 7,
                MagickFormat.Pdf => 8,
                MagickFormat.Avif => 9,
                MagickFormat.Jxl => 10,
                MagickFormat.Tga => 11,
                MagickFormat.Ico => 12,
                _ => 1
            };

            using var dlg = new SaveFileDialog
            {
                Title = "Save Image As",
                Filter = "JPEG Files (*.jpg;*.jpeg)|*.jpg;*.jpeg|PNG Files (*.png)|*.png|TIFF Files (*.tif;*.tiff)|*.tif;*.tiff|GIF Files (*.gif)|*.gif|Bitmap Files (*.bmp)|*.bmp|WebP Files (*.webp)|*.webp|PBM Files (*.pbm)|*.pbm|PDF Files (*.pdf)|*.pdf|AVIF Files (*.avif)|*.avif|JPEG XL Files (*.jxl)|*.jxl|TGA Files (*.tga)|*.tga|Windows Icon (*.ico)|*.ico",
                FilterIndex = defaultFilterIndex,
                FileName = baseName
            };

            if (!string.IsNullOrEmpty(Globals.originalFilename))
            {
                string dir = Path.GetDirectoryName(Globals.originalFilename);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                {
                    dlg.InitialDirectory = dir;
                }
            }

            if (dlg.ShowDialog(this) != DialogResult.OK)
                return false;

            MagickFormat format = dlg.FilterIndex switch
            {
                2 => MagickFormat.Png,
                3 => MagickFormat.Tiff,
                4 => MagickFormat.Gif,
                5 => MagickFormat.Bmp,
                6 => MagickFormat.WebP,
                7 => MagickFormat.Pbm,
                8 => MagickFormat.Pdf,
                9 => MagickFormat.Avif,
                10 => MagickFormat.Jxl,
                11 => MagickFormat.Tga,
                12 => MagickFormat.Ico,
                _ => MagickFormat.Jpeg
            };

            return WriteImageToFile(dlg.FileName, format, applyJpegQuality: format is MagickFormat.Jpeg or MagickFormat.WebP or MagickFormat.Avif or MagickFormat.Jxl);
        }

        private bool OverwriteOriginalImage()
        {
            if (string.IsNullOrWhiteSpace(Globals.originalFilename))
                return SaveAsNewImage();

            return WriteImageToFile(Globals.originalFilename);
        }

        private void SetFitToWindow(bool fit)
        {
            fitToWindowToolStripMenuItem.Checked = fit;

            // Keep the window resizable and maximizable in both modes
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            SizeGripStyle = SizeGripStyle.Show;

            if (fit)
            {
                _zoomFactor = 1.0;
                panel1.AutoScroll = false;
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
                zoomInToolStripMenuItem.Enabled = false;
                zoomOutToolStripMenuItem.Enabled = false;
                resetZoomToolStripMenuItem.Enabled = false;
                imageDisplayBox.Image = _displayBitmap;
            }
            else
            {
                panel1.AutoScroll = true;
                imageDisplayBox.Dock = DockStyle.None;
                imageDisplayBox.Location = new Point(0, 0);
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Normal;
                imageDisplayBox.Image = null;
                zoomInToolStripMenuItem.Enabled = true;
                zoomOutToolStripMenuItem.Enabled = true;
                resetZoomToolStripMenuItem.Enabled = true;
                UpdateZoomedCanvasSize();
                imageDisplayBox.Invalidate();
            }
            UpdateStatusBar();
        }

        private void ImageDisplay_Load(object sender, EventArgs e)
        {
            RefreshFromMagickImage(resetZoom: true);
            SetFitToWindow(fitToWindowToolStripMenuItem.Checked);
            SizeWindowToImage();
            UpdateModificationState();
            ShowFolderNavigationHintIfAvailable();
            StartBackgroundPreloadForCurrentFolder(+1);

            imageDisplayBox.Focus();
        }

        private void ShowFolderNavigationHintIfAvailable()
        {
            var siblings = GetCachedSiblingImages();
            if (siblings.Count <= 1 || string.IsNullOrEmpty(Globals.originalFilename))
                return;

            string currentFull = Path.GetFullPath(Globals.originalFilename);
            int idx = siblings.FindIndex(f => string.Equals(Path.GetFullPath(f), currentFull, StringComparison.OrdinalIgnoreCase));
            int displayIndex = idx >= 0 ? idx + 1 : 1;

            _folderHintText = $"← / →   Press Left or Right arrow to open other images in this folder  ({displayIndex} of {siblings.Count})";
            _folderHintOpacity = 1f;
            _folderHintHoldTicks = 110; // ~4.4s visible before smooth fade-out

            if (_folderHintTimer == null)
            {
                _folderHintTimer = new System.Windows.Forms.Timer { Interval = 40 };
                _folderHintTimer.Tick += (s, args) =>
                {
                    if (_folderHintHoldTicks > 0)
                    {
                        _folderHintHoldTicks--;
                        return;
                    }

                    _folderHintOpacity -= 0.05f;
                    if (_folderHintOpacity <= 0f)
                    {
                        DismissFolderNavigationHint();
                    }
                    else
                    {
                        imageDisplayBox?.Invalidate();
                    }
                };
            }

            _folderHintTimer.Start();
            imageDisplayBox.Invalidate();
        }

        private void DismissFolderNavigationHint()
        {
            _folderHintTimer?.Stop();
            bool hadHint = _folderHintOpacity > 0f;
            _folderHintOpacity = 0f;
            _folderHintText = null;
            if (hadHint && !IsDisposed)
            {
                imageDisplayBox?.Invalidate();
            }
        }

        private void SizeWindowToImage()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0)
                return;

            WindowState = FormWindowState.Normal;
            var workArea = Screen.FromControl(this).WorkingArea;

            int chromeWidth = Width - ClientSize.Width;
            int chromeHeight = (Height - ClientSize.Height) + menuStrip1.Height;

            int maxImageWidth = Math.Max(300, (int)(workArea.Width * 0.85) - chromeWidth);
            int maxImageHeight = Math.Max(200, (int)(workArea.Height * 0.85) - chromeHeight);

            double scale = Math.Min(1.0, Math.Min(
                (double)maxImageWidth / _imageWidth,
                (double)maxImageHeight / _imageHeight));

            int targetImageWidth = (int)Math.Round(_imageWidth * scale);
            int targetImageHeight = (int)Math.Round(_imageHeight * scale);

            Width = Math.Clamp(targetImageWidth + chromeWidth, MinimumSize.Width, workArea.Width);
            Height = Math.Clamp(targetImageHeight + chromeHeight, MinimumSize.Height, workArea.Height);
            CenterToScreen();
        }

        private void ResetImageToOriginalSize()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0)
                return;

            _zoomFactor = 1.0;
            UpdateZoomedCanvasSize();
            SizeWindowToImage();
            imageDisplayBox.Invalidate();
            UpdateStatusBar();
        }

        private void ZoomImage(double factor)
        {
            if (_imageWidth <= 0 || _imageHeight <= 0 || fitToWindowToolStripMenuItem.Checked)
                return;

            double targetZoom = Math.Clamp(_zoomFactor * factor, MinZoom, MaxZoom);
            if (Math.Abs(targetZoom - _zoomFactor) < 0.0001)
                return;

            int newWidth = (int)Math.Round(_imageWidth * targetZoom);
            int newHeight = (int)Math.Round(_imageHeight * targetZoom);
            if (newWidth < 1 || newHeight < 1 || newWidth > MaxZoomBitmapDimension || newHeight > MaxZoomBitmapDimension)
                return;

            _zoomFactor = targetZoom;
            UpdateZoomedCanvasSize();
            imageDisplayBox.Invalidate();
            UpdateStatusBar();
        }

        private void ImageDisplayBox_MouseWheelZoom(object sender, MouseEventArgs e)
        {
            if (fitToWindowToolStripMenuItem.Checked)
                return;

            ZoomImage(e.Delta > 0 ? 1.1 : 0.9);
            if (e is HandledMouseEventArgs handledArgs)
            {
                handledArgs.Handled = true;
            }
        }

        private void imageDisplayBox_MouseEnter(object sender, EventArgs e)
        {
            if (ColorPickerCursor != null)
            {
                imageDisplayBox.Cursor = ColorPickerCursor;
            }
            else if (_isPaintModeActive || _isBlurModeActive || _isCaptionPreviewActive || _isWatermarkPreviewActive || !fitToWindowToolStripMenuItem.Checked)
            {
                imageDisplayBox.Cursor = Cursors.Cross;
            }
            else
            {
                imageDisplayBox.Cursor = Cursors.Default;
            }
        }

        private void imageDisplayBox_MouseLeave(object sender, EventArgs e)
        {
            imageDisplayBox.Cursor = Cursors.Default;
            if (_isPaintModeActive && _paintCursorControlPoint.HasValue)
            {
                _paintCursorControlPoint = null;
                imageDisplayBox.Invalidate();
            }
            if (_isBlurModeActive && _blurCursorControlPoint.HasValue)
            {
                _blurCursorControlPoint = null;
                imageDisplayBox.Invalidate();
            }
        }

        private RectangleF GetDisplayedImageRect()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0 || imageDisplayBox.ClientSize.Width <= 0 || imageDisplayBox.ClientSize.Height <= 0)
                return RectangleF.Empty;

            if (fitToWindowToolStripMenuItem.Checked)
            {
                double scaleX = (double)_imageWidth / imageDisplayBox.ClientSize.Width;
                double scaleY = (double)_imageHeight / imageDisplayBox.ClientSize.Height;
                double scale = Math.Max(scaleX, scaleY);

                float displayedWidth = (float)(_imageWidth / scale);
                float displayedHeight = (float)(_imageHeight / scale);
                float offsetX = (imageDisplayBox.ClientSize.Width - displayedWidth) / 2f;
                float offsetY = (imageDisplayBox.ClientSize.Height - displayedHeight) / 2f;
                return new RectangleF(offsetX, offsetY, displayedWidth, displayedHeight);
            }
            else
            {
                return new RectangleF(0f, 0f, imageDisplayBox.Width, imageDisplayBox.Height);
            }
        }

        private RectangleF GetWatermarkControlRect()
        {
            if (!_isWatermarkPreviewActive || _watermarkPreviewBitmap == null || _imageWidth <= 0)
                return RectangleF.Empty;

            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return RectangleF.Empty;

            float scale = dispRect.Width / _imageWidth;
            return new RectangleF(
                dispRect.X + _watermarkImageRect.X * scale,
                dispRect.Y + _watermarkImageRect.Y * scale,
                _watermarkImageRect.Width * scale,
                _watermarkImageRect.Height * scale);
        }

        private int HitTestWatermarkCorner(Point controlPt)
        {
            var rect = GetWatermarkControlRect();
            if (rect.Width <= 0 || rect.Height <= 0)
                return -1;

            const float hitRadius = 12f;
            PointF[] corners =
            {
                new(rect.Left, rect.Top),
                new(rect.Right, rect.Top),
                new(rect.Left, rect.Bottom),
                new(rect.Right, rect.Bottom)
            };

            for (int i = 0; i < corners.Length; i++)
            {
                float dx = controlPt.X - corners[i].X;
                float dy = controlPt.Y - corners[i].Y;
                if (dx * dx + dy * dy <= hitRadius * hitRadius)
                    return i;
            }
            return -1;
        }

        private RectangleF GetCaptionControlRect()
        {
            if (!_isCaptionPreviewActive || _captionPreviewBitmap == null || _imageWidth <= 0)
                return RectangleF.Empty;

            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return RectangleF.Empty;

            float scale = dispRect.Width / _imageWidth;
            return new RectangleF(
                dispRect.X + _captionImageLocation.X * scale,
                dispRect.Y + _captionImageLocation.Y * scale,
                _captionPreviewBitmap.Width * scale,
                _captionPreviewBitmap.Height * scale);
        }

        private bool TryMapControlPointToImagePoint(Point controlPoint, out Point imagePoint, bool clampToBounds = false)
        {
            imagePoint = Point.Empty;
            if (_imageWidth <= 0 || _imageHeight <= 0)
                return false;

            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return false;

            float scale = dispRect.Width / _imageWidth;
            int x = (int)Math.Floor((controlPoint.X - dispRect.X) / scale);
            int y = (int)Math.Floor((controlPoint.Y - dispRect.Y) / scale);

            if (clampToBounds)
            {
                imagePoint = new Point(
                    Math.Clamp(x, 0, Math.Max(0, _imageWidth - 1)),
                    Math.Clamp(y, 0, Math.Max(0, _imageHeight - 1)));
                return true;
            }

            if (x < 0 || y < 0 || x >= _imageWidth || y >= _imageHeight)
                return false;

            imagePoint = new Point(x, y);
            return true;
        }

        private void InvalidateBrushRegion(Point? prevCursorCtrl, Point currentCursorCtrl, int brushDiameterImgPx, int extraImgMarginPx = 0)
        {
            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || _imageWidth <= 0)
            {
                imageDisplayBox.Invalidate();
                return;
            }

            float scale = dispRect.Width / _imageWidth;
            int pad = Math.Max(14, (int)Math.Ceiling((brushDiameterImgPx * 0.5f + extraImgMarginPx) * scale) + 10);

            int minX = currentCursorCtrl.X;
            int minY = currentCursorCtrl.Y;
            int maxX = currentCursorCtrl.X;
            int maxY = currentCursorCtrl.Y;

            if (prevCursorCtrl.HasValue)
            {
                minX = Math.Min(minX, prevCursorCtrl.Value.X);
                minY = Math.Min(minY, prevCursorCtrl.Value.Y);
                maxX = Math.Max(maxX, prevCursorCtrl.Value.X);
                maxY = Math.Max(maxY, prevCursorCtrl.Value.Y);
            }

            var dirtyCtrlRect = Rectangle.FromLTRB(minX - pad, minY - pad, maxX + pad, maxY + pad);
            dirtyCtrlRect.Intersect(imageDisplayBox.ClientRectangle);
            if (!dirtyCtrlRect.IsEmpty)
            {
                imageDisplayBox.Invalidate(dirtyCtrlRect);
            }
        }

        private void imageDisplayBox_Paint(object sender, PaintEventArgs e)
        {
            // Zero-allocation viewport rendering when in Zoom/Scroll mode (draws only the visible clip rect!)
            if (!fitToWindowToolStripMenuItem.Checked && _imageWidth > 0 && _imageHeight > 0 && _displayBitmap != null)
            {
                double proxyScale = (double)_displayBitmap.Width / _imageWidth;
                Bitmap srcBmp = (_zoomFactor <= proxyScale * 1.15) ? _displayBitmap : (EnsureFullBitmap() ?? _displayBitmap);

                Rectangle clip = e.ClipRectangle;
                var canvasRect = new Rectangle(0, 0, imageDisplayBox.Width, imageDisplayBox.Height);
                clip.Intersect(canvasRect);

                if (clip.Width > 0 && clip.Height > 0 && canvasRect.Width > 0 && canvasRect.Height > 0)
                {
                    float sx = (float)srcBmp.Width / canvasRect.Width;
                    float sy = (float)srcBmp.Height / canvasRect.Height;
                    var srcRect = new RectangleF(clip.X * sx, clip.Y * sy, clip.Width * sx, clip.Height * sy);

                    var gZoom = e.Graphics;
                    gZoom.InterpolationMode = _zoomFactor >= 4.0
                        ? InterpolationMode.NearestNeighbor
                        : InterpolationMode.HighQualityBilinear;
                    gZoom.PixelOffsetMode = PixelOffsetMode.Half;
                    gZoom.DrawImage(srcBmp, clip, srcRect, GraphicsUnit.Pixel);
                }
            }

            if (_isBlurModeActive && _blurOverlayBitmap != null && _imageWidth > 0)
            {
                var dispRect = GetDisplayedImageRect();
                if (dispRect.Width > 0 && dispRect.Height > 0)
                {
                    var gBlur = e.Graphics;
                    gBlur.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    gBlur.PixelOffsetMode = PixelOffsetMode.Half;

                    // Draw only the visible clipped slice of the overlay bitmap for snappy brush response on 50MP images
                    RectangleF clip = e.ClipRectangle;
                    clip.Intersect(dispRect);
                    if (clip.Width > 0 && clip.Height > 0)
                    {
                        float ox = (clip.X - dispRect.X) * (_blurOverlayBitmap.Width / dispRect.Width);
                        float oy = (clip.Y - dispRect.Y) * (_blurOverlayBitmap.Height / dispRect.Height);
                        float ow = clip.Width * (_blurOverlayBitmap.Width / dispRect.Width);
                        float oh = clip.Height * (_blurOverlayBitmap.Height / dispRect.Height);
                        gBlur.DrawImage(_blurOverlayBitmap, clip, new RectangleF(ox, oy, ow, oh), GraphicsUnit.Pixel);
                    }

                    if (_blurCursorControlPoint.HasValue)
                    {
                        float scale = dispRect.Width / _imageWidth;
                        float displayDiameter = Math.Max(6f, _activeBlurDiameter * scale);
                        float r = displayDiameter / 2f;
                        var cursorPt = _blurCursorControlPoint.Value;
                        var ringRect = new RectangleF(cursorPt.X - r, cursorPt.Y - r, displayDiameter, displayDiameter);

                        gBlur.SmoothingMode = SmoothingMode.AntiAlias;
                        using var outerPen = new Pen(Color.FromArgb(210, ModernTheme.Accent), 1.6f);
                        using var innerPen = new Pen(Color.FromArgb(200, Color.White), 1f) { DashStyle = DashStyle.Dash };
                        gBlur.DrawEllipse(outerPen, ringRect);
                        gBlur.DrawEllipse(innerPen, ringRect);
                    }
                }
                DrawBusyOverlay(e.Graphics);
                return;
            }

            if (_isPaintModeActive && _paintLayerBitmap != null && _imageWidth > 0)
            {
                var dispRect = GetDisplayedImageRect();
                if (dispRect.Width > 0 && dispRect.Height > 0)
                {
                    var gPaint = e.Graphics;
                    gPaint.InterpolationMode = InterpolationMode.HighQualityBilinear;
                    gPaint.PixelOffsetMode = PixelOffsetMode.Half;

                    RectangleF clip = e.ClipRectangle;
                    clip.Intersect(dispRect);
                    if (clip.Width > 0 && clip.Height > 0)
                    {
                        float ox = (clip.X - dispRect.X) * (_paintLayerBitmap.Width / dispRect.Width);
                        float oy = (clip.Y - dispRect.Y) * (_paintLayerBitmap.Height / dispRect.Height);
                        float ow = clip.Width * (_paintLayerBitmap.Width / dispRect.Width);
                        float oh = clip.Height * (_paintLayerBitmap.Height / dispRect.Height);
                        gPaint.DrawImage(_paintLayerBitmap, clip, new RectangleF(ox, oy, ow, oh), GraphicsUnit.Pixel);
                    }

                    // Draw live scaled circular brush size indicator at cursor
                    if (_paintCursorControlPoint.HasValue)
                    {
                        float scale = dispRect.Width / _imageWidth;
                        float displayDiameter = Math.Max(4f, _activeBrushThickness * scale);
                        float r = displayDiameter / 2f;
                        var cursorPt = _paintCursorControlPoint.Value;
                        var ringRect = new RectangleF(cursorPt.X - r, cursorPt.Y - r, displayDiameter, displayDiameter);

                        gPaint.SmoothingMode = SmoothingMode.AntiAlias;
                        using var outerPen = new Pen(Color.FromArgb(200, Color.White), 1.5f);
                        using var innerPen = new Pen(Color.FromArgb(200, Color.Black), 1f) { DashStyle = DashStyle.Dash };
                        gPaint.DrawEllipse(outerPen, ringRect);
                        gPaint.DrawEllipse(innerPen, ringRect);
                    }
                }
                DrawBusyOverlay(e.Graphics);
                return;
            }

            if (_isWatermarkPreviewActive && _watermarkPreviewBitmap != null && _imageWidth > 0)
            {
                var wmRect = GetWatermarkControlRect();
                if (wmRect.Width > 0 && wmRect.Height > 0)
                {
                    var gWm = e.Graphics;
                    gWm.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    gWm.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    gWm.CompositingQuality = CompositingQuality.HighQuality;

                    // Draw live WYSIWYG watermark with exact opacity
                    float alpha = Math.Clamp(_watermarkOpacity / 100f, 0.05f, 1f);
                    var cm = new ColorMatrix { Matrix33 = alpha };
                    using (var ia = new ImageAttributes())
                    {
                        ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                        var destPoints = new[]
                        {
                            new PointF(wmRect.Left, wmRect.Top),
                            new PointF(wmRect.Right, wmRect.Top),
                            new PointF(wmRect.Left, wmRect.Bottom)
                        };
                        gWm.DrawImage(
                            _watermarkPreviewBitmap,
                            destPoints,
                            new RectangleF(0, 0, _watermarkPreviewBitmap.Width, _watermarkPreviewBitmap.Height),
                            GraphicsUnit.Pixel,
                            ia);
                    }

                    // High-contrast two-tone dashed guide box so placement is unmistakable on light or dark photos
                    var wmOutline = Rectangle.Round(wmRect);
                    using (var whitePen = new Pen(Color.FromArgb(230, Color.White), 1.5f))
                    {
                        gWm.DrawRectangle(whitePen, wmOutline);
                    }
                    using (var blackDashPen = new Pen(Color.FromArgb(230, Color.Black), 1.5f) { DashStyle = DashStyle.Dash })
                    {
                        gWm.DrawRectangle(blackDashPen, wmOutline);
                    }

                    // Prominent draggable corner resize handles
                    const int wmHandleSize = 10;
                    const int wmHalf = wmHandleSize / 2;
                    var wmCorners = new[]
                    {
                        new Rectangle(wmOutline.Left - wmHalf, wmOutline.Top - wmHalf, wmHandleSize, wmHandleSize),
                        new Rectangle(wmOutline.Right - wmHalf, wmOutline.Top - wmHalf, wmHandleSize, wmHandleSize),
                        new Rectangle(wmOutline.Left - wmHalf, wmOutline.Bottom - wmHalf, wmHandleSize, wmHandleSize),
                        new Rectangle(wmOutline.Right - wmHalf, wmOutline.Bottom - wmHalf, wmHandleSize, wmHandleSize)
                    };
                    using var handleBorder = new Pen(ModernTheme.Accent, 2f);
                    foreach (var corner in wmCorners)
                    {
                        gWm.FillRectangle(Brushes.White, corner);
                        gWm.DrawRectangle(handleBorder, corner);
                    }
                }
                DrawBusyOverlay(e.Graphics);
                return;
            }

            if (!_isCaptionPreviewActive || _captionPreviewBitmap == null || _imageWidth <= 0)
            {
                DrawFolderNavigationHint(e.Graphics);
                DrawBusyOverlay(e.Graphics);
                return;
            }

            var targetRect = GetCaptionControlRect();
            if (targetRect.Width <= 0 || targetRect.Height <= 0)
                return;

            var g = e.Graphics;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;

            // Render the exact Magick.NET caption bitmap (WYSIWYG font, size, colour, and transparency)
            g.DrawImage(_captionPreviewBitmap, targetRect);

            // Draw a high-contrast two-tone dashed guide box so placement is unmistakable on light or dark images
            var outlineRect = Rectangle.Round(targetRect);
            using (var whitePen = new Pen(Color.FromArgb(220, Color.White), 1.5f))
            {
                g.DrawRectangle(whitePen, outlineRect);
            }
            using (var blackDashPen = new Pen(Color.FromArgb(220, Color.Black), 1.5f) { DashStyle = DashStyle.Dash })
            {
                g.DrawRectangle(blackDashPen, outlineRect);
            }

            // Corner handle markers to indicate draggability
            const int handleSize = 6;
            const int half = handleSize / 2;
            var corners = new[]
            {
                new Rectangle(outlineRect.Left - half, outlineRect.Top - half, handleSize, handleSize),
                new Rectangle(outlineRect.Right - half, outlineRect.Top - half, handleSize, handleSize),
                new Rectangle(outlineRect.Left - half, outlineRect.Bottom - half, handleSize, handleSize),
                new Rectangle(outlineRect.Right - half, outlineRect.Bottom - half, handleSize, handleSize)
            };
            foreach (var corner in corners)
            {
                g.FillRectangle(Brushes.White, corner);
                g.DrawRectangle(Pens.Black, corner);
            }
        }

        private void DrawFolderNavigationHint(Graphics g)
        {
            if (_folderHintOpacity <= 0.01f || string.IsNullOrEmpty(_folderHintText))
                return;

            // Anchor pill cleanly inside the currently visible portion of the canvas
            int viewLeft = imageDisplayBox.Dock == DockStyle.Fill ? 0 : -panel1.AutoScrollPosition.X;
            int viewTop = imageDisplayBox.Dock == DockStyle.Fill ? 0 : -panel1.AutoScrollPosition.Y;
            int viewWidth = imageDisplayBox.Dock == DockStyle.Fill ? imageDisplayBox.ClientSize.Width : panel1.ClientSize.Width;
            int viewHeight = imageDisplayBox.Dock == DockStyle.Fill ? imageDisplayBox.ClientSize.Height : panel1.ClientSize.Height;

            if (viewWidth < 220 || viewHeight < 80)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using var font = ModernTheme.CreateFont(9.5f, FontStyle.Regular);
            var textSize = g.MeasureString(_folderHintText, font);
            float padX = 18f;
            float padY = 9f;
            float pillW = Math.Min(viewWidth - 24f, textSize.Width + padX * 2f);
            float pillH = textSize.Height + padY * 2f;
            float pillX = viewLeft + (viewWidth - pillW) / 2f;
            float pillY = viewTop + viewHeight - pillH - 22f;

            var pillRect = new RectangleF(pillX, pillY, pillW, pillH);
            float radius = pillH / 2f;

            using var path = new GraphicsPath();
            path.AddArc(pillRect.X, pillRect.Y, radius * 2f, radius * 2f, 180, 90);
            path.AddArc(pillRect.Right - radius * 2f, pillRect.Y, radius * 2f, radius * 2f, 270, 90);
            path.AddArc(pillRect.Right - radius * 2f, pillRect.Bottom - radius * 2f, radius * 2f, radius * 2f, 0, 90);
            path.AddArc(pillRect.X, pillRect.Bottom - radius * 2f, radius * 2f, radius * 2f, 90, 90);
            path.CloseFigure();

            int bgAlpha = Math.Clamp((int)Math.Round(225 * _folderHintOpacity), 0, 255);
            int borderAlpha = Math.Clamp((int)Math.Round(190 * _folderHintOpacity), 0, 255);
            int textAlpha = Math.Clamp((int)Math.Round(255 * _folderHintOpacity), 0, 255);

            using var bgBrush = new SolidBrush(Color.FromArgb(bgAlpha, 20, 24, 32));
            using var borderPen = new Pen(Color.FromArgb(borderAlpha, ModernTheme.Accent), 1.25f);
            using var textBrush = new SolidBrush(Color.FromArgb(textAlpha, ModernTheme.TextPrimary));
            using var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };

            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);
            g.DrawString(_folderHintText, font, textBrush, pillRect, sf);
        }

        private void DrawBusyOverlay(Graphics g)
        {
            if (!_isBusy || string.IsNullOrEmpty(_busyMessage))
                return;

            int viewLeft = imageDisplayBox.Dock == DockStyle.Fill ? 0 : -panel1.AutoScrollPosition.X;
            int viewTop = imageDisplayBox.Dock == DockStyle.Fill ? 0 : -panel1.AutoScrollPosition.Y;
            int viewWidth = imageDisplayBox.Dock == DockStyle.Fill ? imageDisplayBox.ClientSize.Width : panel1.ClientSize.Width;
            int viewHeight = imageDisplayBox.Dock == DockStyle.Fill ? imageDisplayBox.ClientSize.Height : panel1.ClientSize.Height;

            if (viewWidth < 120 || viewHeight < 60)
                return;

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            using var font = ModernTheme.CreateFont(10.5f, FontStyle.Bold);
            var textSize = g.MeasureString(_busyMessage, font);
            float pillW = Math.Max(150f, textSize.Width + 44f);
            float pillH = textSize.Height + 22f;
            var pillRect = new RectangleF(
                viewLeft + (viewWidth - pillW) / 2f,
                viewTop + (viewHeight - pillH) / 2f,
                pillW,
                pillH);

            float radius = pillH / 2f;
            using var path = new GraphicsPath();
            path.AddArc(pillRect.X, pillRect.Y, radius * 2f, radius * 2f, 180, 90);
            path.AddArc(pillRect.Right - radius * 2f, pillRect.Y, radius * 2f, radius * 2f, 270, 90);
            path.AddArc(pillRect.Right - radius * 2f, pillRect.Bottom - radius * 2f, radius * 2f, radius * 2f, 0, 90);
            path.AddArc(pillRect.X, pillRect.Bottom - radius * 2f, radius * 2f, radius * 2f, 90, 90);
            path.CloseFigure();

            using var bgBrush = new SolidBrush(Color.FromArgb(230, 18, 22, 30));
            using var borderPen = new Pen(ModernTheme.Accent, 1.5f);
            using var textBrush = new SolidBrush(ModernTheme.TextPrimary);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            g.FillPath(bgBrush, path);
            g.DrawPath(borderPen, path);
            g.DrawString(_busyMessage, font, textBrush, pillRect, sf);
        }

        private void ClampCaptionLocation()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0 || _captionPreviewBitmap == null)
                return;

            int maxX = Math.Max(0, _imageWidth - _captionPreviewBitmap.Width);
            int maxY = Math.Max(0, _imageHeight - _captionPreviewBitmap.Height);
            _captionImageLocation = new Point(
                Math.Clamp(_captionImageLocation.X, 0, maxX),
                Math.Clamp(_captionImageLocation.Y, 0, maxY));
            UpdateCaptionPositionLabel();
        }

        private void UpdateCaptionPositionLabel()
        {
            if (_captionPositionLabel != null)
            {
                _captionPositionLabel.Text = $"Click or drag caption on image to position  (X: {_captionImageLocation.X}, Y: {_captionImageLocation.Y})";
            }
        }

        private void imageDisplayBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (_isBusy)
                return;

            if (_isBlurModeActive && _blurWorkingBitmap != null && _blurOverlayBitmap != null)
            {
                ActiveControl = null;
                if (e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        BeginBlurStrokeSnapshot();
                        CaptureBlurTilesForSegment(imgPt, imgPt);
                        _isBlurringStroke = true;
                        _lastBlurImagePoint = imgPt;
                        _blurHasStrokes = true;
                        if (_isPixelateSubMode)
                        {
                            BlurBrushEngine.ApplyPixelateStroke(
                                _blurWorkingBitmap,
                                _blurOverlayBitmap,
                                imgPt,
                                imgPt,
                                _activeBlurDiameter,
                                _activePixelateBlockSize);
                        }
                        else
                        {
                            BlurBrushEngine.ApplyBlurStroke(
                                _blurWorkingBitmap,
                                _blurOverlayBitmap,
                                imgPt,
                                imgPt,
                                _activeBlurDiameter,
                                _activeBlurStrength,
                                _activeBlurThreshold);
                        }
                        InvalidateBrushRegion(_blurCursorControlPoint, e.Location, _activeBlurDiameter, _isPixelateSubMode ? _activePixelateBlockSize : _activeBlurStrength);
                    }
                }
                return;
            }

            if (_isPaintModeActive && _paintLayerBitmap != null && _paintLayerGraphics != null)
            {
                ActiveControl = null;
                if (e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        BeginPaintStrokeSnapshot();
                        CapturePaintTilesForSegment(imgPt, imgPt);
                        _isPaintingStroke = true;
                        _lastPaintImagePoint = imgPt;
                        _paintHasStrokes = true;
                        PaintBrushEngine.DrawStrokeSegment(_paintLayerGraphics, imgPt, imgPt, _activeBrushType, _activeBrushColor, _activeBrushThickness);
                        InvalidateBrushRegion(_paintCursorControlPoint, e.Location, _activeBrushThickness, 8);
                    }
                }
                else if (e.Button == MouseButtons.Right && Globals.myImage != null)
                {
                    // Quick eyedropper: right-click picks brush colour directly from Q16 image
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt))
                    {
                        SetActiveBrushColor(ImagePerformanceHelpers.SamplePixelColor(Globals.myImage, imgPt.X, imgPt.Y));
                    }
                }
                return;
            }

            if (_isWatermarkPreviewActive && e.Button == MouseButtons.Left && _watermarkPreviewBitmap != null)
            {
                ActiveControl = null;
                int hitCorner = HitTestWatermarkCorner(e.Location);
                if (hitCorner >= 0)
                {
                    _watermarkResizeCorner = hitCorner;
                    // Anchor the opposite corner in image coordinates while dragging
                    _watermarkResizeAnchorImg = hitCorner switch
                    {
                        0 => new Point(_watermarkImageRect.Right, _watermarkImageRect.Bottom),
                        1 => new Point(_watermarkImageRect.Left, _watermarkImageRect.Bottom),
                        2 => new Point(_watermarkImageRect.Right, _watermarkImageRect.Top),
                        _ => new Point(_watermarkImageRect.Left, _watermarkImageRect.Top)
                    };
                    return;
                }

                if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                {
                    if (_watermarkImageRect.Contains(imgPt))
                    {
                        _watermarkDragOffsetImg = new Point(imgPt.X - _watermarkImageRect.X, imgPt.Y - _watermarkImageRect.Y);
                    }
                    else
                    {
                        // Clicking anywhere on the photo moves the watermark center there immediately
                        _watermarkImageRect = new Rectangle(
                            imgPt.X - (_watermarkImageRect.Width / 2),
                            imgPt.Y - (_watermarkImageRect.Height / 2),
                            _watermarkImageRect.Width,
                            _watermarkImageRect.Height);
                        ClampWatermarkRect();
                        _watermarkDragOffsetImg = new Point(_watermarkImageRect.Width / 2, _watermarkImageRect.Height / 2);
                        imageDisplayBox.Invalidate();
                    }

                    _isDraggingWatermark = true;
                    imageDisplayBox.Cursor = Cursors.SizeAll;
                }
                return;
            }

            if (_isCaptionPreviewActive && e.Button == MouseButtons.Left && _captionPreviewBitmap != null)
            {
                if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                {
                    var captionImgRect = new Rectangle(
                        _captionImageLocation.X,
                        _captionImageLocation.Y,
                        _captionPreviewBitmap.Width,
                        _captionPreviewBitmap.Height);

                    if (captionImgRect.Contains(imgPt))
                    {
                        _captionDragOffsetImg = new Point(imgPt.X - _captionImageLocation.X, imgPt.Y - _captionImageLocation.Y);
                    }
                    else
                    {
                        // Clicking anywhere on the image immediately moves the caption center there
                        _captionImageLocation = new Point(
                            imgPt.X - (_captionPreviewBitmap.Width / 2),
                            imgPt.Y - (_captionPreviewBitmap.Height / 2));
                        ClampCaptionLocation();
                        _captionDragOffsetImg = new Point(_captionPreviewBitmap.Width / 2, _captionPreviewBitmap.Height / 2);
                        imageDisplayBox.Invalidate();
                    }

                    _isDraggingCaption = true;
                    imageDisplayBox.Cursor = Cursors.SizeAll;
                }
                return;
            }

            if (e.Button == MouseButtons.Left && !fitToWindowToolStripMenuItem.Checked)
            {
                var container = imageDisplayBox.Parent;
                if (container is ScrollableControl && (imageDisplayBox.Width > container.Width || imageDisplayBox.Height > container.Height))
                {
                    _isPanning = true;
                    _lastPanScreenPoint = imageDisplayBox.PointToScreen(e.Location);
                    imageDisplayBox.Cursor = Cursors.Hand;
                }
            }
            else if (e.Button == MouseButtons.Right && Globals.myImage != null)
            {
                if (TryMapControlPointToImagePoint(e.Location, out Point imgPt))
                {
                    Color pixelColor = ImagePerformanceHelpers.SamplePixelColor(Globals.myImage, imgPt.X, imgPt.Y);
                    if (Application.OpenForms["ImageAdjustments"] is ImageAdjustments imageAdjustments)
                    {
                        imageAdjustments.SetPickedColor(pixelColor, ModifierKeys.HasFlag(Keys.Shift));
                    }
                }
            }
        }

        private void imageDisplayBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isBusy)
                return;

            if (_isBlurModeActive && _blurWorkingBitmap != null && _blurOverlayBitmap != null)
            {
                var prevCursor = _blurCursorControlPoint;
                _blurCursorControlPoint = e.Location;
                if (_isBlurringStroke && e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        CaptureBlurTilesForSegment(_lastBlurImagePoint, imgPt);
                        if (_isPixelateSubMode)
                        {
                            BlurBrushEngine.ApplyPixelateStroke(
                                _blurWorkingBitmap,
                                _blurOverlayBitmap,
                                _lastBlurImagePoint,
                                imgPt,
                                _activeBlurDiameter,
                                _activePixelateBlockSize);
                        }
                        else
                        {
                            BlurBrushEngine.ApplyBlurStroke(
                                _blurWorkingBitmap,
                                _blurOverlayBitmap,
                                _lastBlurImagePoint,
                                imgPt,
                                _activeBlurDiameter,
                                _activeBlurStrength,
                                _activeBlurThreshold);
                        }
                        _lastBlurImagePoint = imgPt;
                    }
                }
                InvalidateBrushRegion(prevCursor, e.Location, _activeBlurDiameter, _isPixelateSubMode ? _activePixelateBlockSize : _activeBlurStrength);
                return;
            }

            if (_isPaintModeActive && _paintLayerBitmap != null && _paintLayerGraphics != null)
            {
                var prevCursor = _paintCursorControlPoint;
                _paintCursorControlPoint = e.Location;
                if (_isPaintingStroke && e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        CapturePaintTilesForSegment(_lastPaintImagePoint, imgPt);
                        PaintBrushEngine.DrawStrokeSegment(_paintLayerGraphics, _lastPaintImagePoint, imgPt, _activeBrushType, _activeBrushColor, _activeBrushThickness);
                        _lastPaintImagePoint = imgPt;
                    }
                }
                InvalidateBrushRegion(prevCursor, e.Location, _activeBrushThickness, 8);
                return;
            }

            if (_isWatermarkPreviewActive && _watermarkPreviewBitmap != null)
            {
                if (_watermarkResizeCorner >= 0 && e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        int rawW = Math.Abs(imgPt.X - _watermarkResizeAnchorImg.X);
                        int rawH = Math.Abs(imgPt.Y - _watermarkResizeAnchorImg.Y);

                        // Preserve natural watermark aspect ratio using dominant drag axis
                        int newW = Math.Max(16, (int)Math.Round(Math.Max(rawW, rawH * _watermarkAspectRatio)));
                        newW = Math.Clamp(newW, 16, Math.Max(16, _imageWidth));
                        int newH = Math.Max(16, (int)Math.Round(newW / _watermarkAspectRatio));
                        if (newH > _imageHeight)
                        {
                            newH = Math.Max(16, _imageHeight);
                            newW = Math.Max(16, (int)Math.Round(newH * _watermarkAspectRatio));
                        }

                        int newX = (_watermarkResizeCorner is 0 or 2)
                            ? _watermarkResizeAnchorImg.X - newW
                            : _watermarkResizeAnchorImg.X;
                        int newY = (_watermarkResizeCorner is 0 or 1)
                            ? _watermarkResizeAnchorImg.Y - newH
                            : _watermarkResizeAnchorImg.Y;

                        _watermarkImageRect = new Rectangle(newX, newY, newW, newH);
                        ClampWatermarkRect();
                        SyncWatermarkToolbarReadout();
                        imageDisplayBox.Invalidate();
                    }
                }
                else if (_isDraggingWatermark && e.Button == MouseButtons.Left)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        _watermarkImageRect = new Rectangle(
                            imgPt.X - _watermarkDragOffsetImg.X,
                            imgPt.Y - _watermarkDragOffsetImg.Y,
                            _watermarkImageRect.Width,
                            _watermarkImageRect.Height);
                        ClampWatermarkRect();
                        UpdateWatermarkStatusLabel();
                        imageDisplayBox.Invalidate();
                    }
                }
                else
                {
                    int corner = HitTestWatermarkCorner(e.Location);
                    if (corner is 0 or 3)
                        imageDisplayBox.Cursor = Cursors.SizeNWSE;
                    else if (corner is 1 or 2)
                        imageDisplayBox.Cursor = Cursors.SizeNESW;
                    else
                    {
                        var wmCtrlRect = GetWatermarkControlRect();
                        imageDisplayBox.Cursor = wmCtrlRect.Contains(e.Location) ? Cursors.SizeAll : Cursors.Cross;
                    }
                }
                return;
            }

            if (_isCaptionPreviewActive && _captionPreviewBitmap != null)
            {
                if (_isDraggingCaption)
                {
                    if (TryMapControlPointToImagePoint(e.Location, out Point imgPt, clampToBounds: true))
                    {
                        _captionImageLocation = new Point(
                            imgPt.X - _captionDragOffsetImg.X,
                            imgPt.Y - _captionDragOffsetImg.Y);
                        ClampCaptionLocation();
                        imageDisplayBox.Invalidate();
                    }
                }
                else
                {
                    var captionCtrlRect = GetCaptionControlRect();
                    imageDisplayBox.Cursor = captionCtrlRect.Contains(e.Location) ? Cursors.SizeAll : Cursors.Cross;
                }
                return;
            }

            if (_isPanning && imageDisplayBox.Parent is ScrollableControl scrollable)
            {
                Point currentScreenPoint = imageDisplayBox.PointToScreen(e.Location);
                int dx = currentScreenPoint.X - _lastPanScreenPoint.X;
                int dy = currentScreenPoint.Y - _lastPanScreenPoint.Y;
                int newScrollX = -scrollable.AutoScrollPosition.X - dx;
                int newScrollY = -scrollable.AutoScrollPosition.Y - dy;
                _lastPanScreenPoint = currentScreenPoint;

                scrollable.AutoScrollPosition = new Point(newScrollX, newScrollY);
            }
        }

        private void imageDisplayBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isBlurringStroke && e.Button == MouseButtons.Left)
            {
                _isBlurringStroke = false;
                CommitBlurStrokeSnapshot();
                return;
            }

            if (_isPaintingStroke && e.Button == MouseButtons.Left)
            {
                _isPaintingStroke = false;
                CommitPaintStrokeSnapshot();
                return;
            }

            if ((_isDraggingWatermark || _watermarkResizeCorner >= 0) && e.Button == MouseButtons.Left)
            {
                _isDraggingWatermark = false;
                _watermarkResizeCorner = -1;
                var wmCtrlRect = GetWatermarkControlRect();
                imageDisplayBox.Cursor = wmCtrlRect.Contains(e.Location) ? Cursors.SizeAll : Cursors.Cross;
                return;
            }

            if (_isDraggingCaption && e.Button == MouseButtons.Left)
            {
                _isDraggingCaption = false;
                var captionCtrlRect = GetCaptionControlRect();
                imageDisplayBox.Cursor = captionCtrlRect.Contains(e.Location) ? Cursors.SizeAll : Cursors.Cross;
                return;
            }

            if (_isPanning && e.Button == MouseButtons.Left)
            {
                _isPanning = false;
                imageDisplayBox.Cursor = ColorPickerCursor ?? Cursors.Cross;
            }
        }

        // File / Save As handlers
        private void closeToolStripMenuItem_Click(object sender, EventArgs e) => Close();
        private void jPEGToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Jpeg, "JPEG Files|*.jpg;*.jpeg", applyJpegQuality: true);
        private void pNGToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Png, "PNG Files|*.png");
        private void tIFFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Tiff, "TIFF Files|*.tif;*.tiff");
        private void gIFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Gif, "GIF Files|*.gif");
        private void bMPToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Bmp, "Bitmap Files|*.bmp");
        private void wEBPToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.WebP, "WebP Files|*.webp");
        private void PBMToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Pbm, "PBM Files|*.pbm");
        private void pDFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Pdf, "PDF Files|*.pdf");
        private void aVIFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Avif, "AVIF Files|*.avif", applyJpegQuality: true);
        private void jXLToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Jxl, "JPEG XL Files|*.jxl", applyJpegQuality: true);
        private void tGAToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Tga, "TGA Files|*.tga");
        private void iCOToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Ico, "Windows Icon Files|*.ico");

        private void optimizeExportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new OptimizeExportForm(Globals.myImage, Globals.originalFilename);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                bool overwroteOriginal = !string.IsNullOrEmpty(Globals.originalFilename) &&
                    !string.IsNullOrEmpty(dlg.SavedFilePath) &&
                    string.Equals(Path.GetFullPath(dlg.SavedFilePath), Path.GetFullPath(Globals.originalFilename), StringComparison.OrdinalIgnoreCase);

                if (overwroteOriginal)
                {
                    _editsFromOriginal = 0;
                    _originalEvictedFromUndo = false;
                }

                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = true;
                UpdateModificationState();
            }
        }

        private void copyImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            try
            {
                Cursor.Current = Cursors.WaitCursor;
                ImageFormatCatalog.CopyMagickImageToClipboard(Globals.myImage);
                if (_statusUndoLabel != null)
                {
                    _statusUndoLabel.Text = "Copied image to clipboard";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not copy image to clipboard: {ex.Message}", "Clipboard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void pasteImageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!ImageFormatCatalog.TryGetMagickImageFromClipboard(out var pasted))
            {
                MessageBox.Show("No image was found on the clipboard.", "Paste Image", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ConfirmUnsavedChangesBeforeLeaving())
            {
                pasted.Dispose();
                return;
            }

            ClearActiveOverlay();
            _editsFromOriginal = 0;
            _originalEvictedFromUndo = false;
            _hasUnsavedChanges = false;
            _hasSavedSinceOpen = false;
            ClearUndoHistory();

            Globals.originalFilename = null;
            Globals.SetImage(pasted);
            RefreshFromMagickImage(resetZoom: true);
            SizeWindowToImage();
            UpdateModificationState();
        }

        private void straightenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new StraightenForm(Globals.myImage);
            if (dlg.ShowDialog(this) == DialogResult.OK && Math.Abs(dlg.AngleDegrees) >= 0.01)
            {
                double angle = dlg.AngleDegrees;
                bool autoCrop = dlg.AutoCrop;
                Color bgColor = dlg.BackgroundFillColor;
                ApplyImageOperation(img => StraightenForm.ApplyStraighten(img, angle, autoCrop, bgColor));
            }
        }

        private void makeTransparentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new TransparentColorForm(Globals.myImage);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                Color selected = dlg.SelectedColor;
                double fuzz = dlg.FuzzPercent;
                ApplyImageOperation(img => TransparentColorForm.ApplyTransparency(img, selected, fuzz));
            }
        }

        private void prevImageToolStripMenuItem_Click(object sender, EventArgs e) => NavigateFolderImage(-1);
        private void nextImageToolStripMenuItem_Click(object sender, EventArgs e) => NavigateFolderImage(1);

        private void CancelAndClearPreload()
        {
            CancellationTokenSource oldCts;
            MagickImage oldImg;
            Bitmap oldBmp;
            lock (_preloadLock)
            {
                oldCts = _preloadCts;
                _preloadCts = null;
                oldImg = _preloadedImage;
                _preloadedImage = null;
                oldBmp = _preloadedDisplayBitmap;
                _preloadedDisplayBitmap = null;
                _preloadedPath = null;
            }
            try { oldCts?.Cancel(); } catch { }
            oldCts?.Dispose();
            oldImg?.Dispose();
            oldBmp?.Dispose();
        }

        private bool TryTakePreloaded(string targetPath, out MagickImage image, out Bitmap displayBitmap)
        {
            lock (_preloadLock)
            {
                if (_preloadedImage != null && _preloadedDisplayBitmap != null &&
                    !string.IsNullOrEmpty(_preloadedPath) &&
                    string.Equals(Path.GetFullPath(_preloadedPath), Path.GetFullPath(targetPath), StringComparison.OrdinalIgnoreCase))
                {
                    image = _preloadedImage;
                    displayBitmap = _preloadedDisplayBitmap;
                    _preloadedImage = null;
                    _preloadedDisplayBitmap = null;
                    _preloadedPath = null;
                    return true;
                }
            }
            image = null;
            displayBitmap = null;
            return false;
        }

        private void StartBackgroundPreloadForCurrentFolder(int direction)
        {
            CancelAndClearPreload();

            if (IsDisposed || string.IsNullOrEmpty(Globals.originalFilename))
                return;

            // Avoid extra memory pressure when browsing giant >24MP photos
            if (ImagePerformanceHelpers.EstimatePixelMemoryBytes(Globals.myImage) > MaxPreloadImageBytes)
                return;

            var siblings = GetCachedSiblingImages();
            if (siblings.Count <= 1)
                return;

            string currentFull = Path.GetFullPath(Globals.originalFilename);
            int idx = siblings.FindIndex(f => string.Equals(Path.GetFullPath(f), currentFull, StringComparison.OrdinalIgnoreCase));
            if (idx < 0)
                idx = 0;

            int nextIdx = (idx + (direction >= 0 ? 1 : -1) + siblings.Count) % siblings.Count;
            string preloadPath = siblings[nextIdx];

            var cts = new CancellationTokenSource();
            lock (_preloadLock)
            {
                _preloadCts = cts;
            }
            var token = cts.Token;

            _ = Task.Run(() =>
            {
                MagickImage img = null;
                Bitmap proxy = null;
                try
                {
                    token.ThrowIfCancellationRequested();
                    img = ImageFormatCatalog.LoadImage(preloadPath);
                    token.ThrowIfCancellationRequested();
                    if (ImagePerformanceHelpers.EstimatePixelMemoryBytes(img) > MaxPreloadImageBytes)
                    {
                        img.Dispose();
                        return;
                    }
                    img.AutoOrient();
                    token.ThrowIfCancellationRequested();
                    proxy = ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    token.ThrowIfCancellationRequested();

                    lock (_preloadLock)
                    {
                        if (token.IsCancellationRequested || !ReferenceEquals(_preloadCts, cts))
                        {
                            proxy.Dispose();
                            img.Dispose();
                            return;
                        }
                        _preloadedImage?.Dispose();
                        _preloadedDisplayBitmap?.Dispose();
                        _preloadedPath = preloadPath;
                        _preloadedImage = img;
                        _preloadedDisplayBitmap = proxy;
                        img = null;
                        proxy = null;
                    }
                }
                catch
                {
                    proxy?.Dispose();
                    img?.Dispose();
                }
            }, token);
        }

        private async void NavigateFolderImage(int delta)
        {
            if (_isBusy)
                return;

            DismissFolderNavigationHint();

            var siblings = GetCachedSiblingImages();
            if (siblings.Count <= 1 || string.IsNullOrEmpty(Globals.originalFilename))
                return;

            string currentFull = Path.GetFullPath(Globals.originalFilename);
            int currentIdx = siblings.FindIndex(f => string.Equals(Path.GetFullPath(f), currentFull, StringComparison.OrdinalIgnoreCase));
            if (currentIdx < 0)
                currentIdx = 0;

            int targetIdx = (currentIdx + delta + siblings.Count) % siblings.Count;
            string nextPath = siblings[targetIdx];

            if (!ConfirmUnsavedChangesBeforeLeaving())
                return;

            if (TryTakePreloaded(nextPath, out var preloadedImg, out var preloadedBmp))
            {
                ClearActiveOverlay();
                _editsFromOriginal = 0;
                _originalEvictedFromUndo = false;
                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = false;
                ClearUndoHistory();

                Globals.originalFilename = nextPath;
                Globals.SetImage(preloadedImg);
                RefreshFromMagickImage(resetZoom: true, prebuiltDisplayBitmap: preloadedBmp);
                UpdateModificationState();
                StartBackgroundPreloadForCurrentFolder(delta);
                return;
            }

            CancelAndClearPreload();
            SetBusy(true, $"Loading {Path.GetFileName(nextPath)}...");
            try
            {
                var (loaded, proxy) = await Task.Run(() =>
                {
                    var img = ImageFormatCatalog.LoadImage(nextPath);
                    img.AutoOrient();
                    var bmp = ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    return (img, bmp);
                });

                if (IsDisposed)
                {
                    proxy?.Dispose();
                    loaded?.Dispose();
                    return;
                }

                ClearActiveOverlay();
                _editsFromOriginal = 0;
                _originalEvictedFromUndo = false;
                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = false;
                ClearUndoHistory();

                Globals.originalFilename = nextPath;
                Globals.SetImage(loaded);
                RefreshFromMagickImage(resetZoom: true, prebuiltDisplayBitmap: proxy);
                UpdateModificationState();
                StartBackgroundPreloadForCurrentFolder(delta);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening image '{Path.GetFileName(nextPath)}': {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        // Image processing handlers
        private void convertToGreyscaleToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Grayscale());
        private void quantizeToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Quantize(new QuantizeSettings { Colors = Globals.myQuantizeColors }));
        private void negateToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Negate());
        private void adaptiveSharpenToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AdaptiveSharpen());
        private void adaptiveBlurToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AdaptiveBlur());
        private void enhanceToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Enhance());
        private void despeckleToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Despeckle());
        private void embossToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Emboss());
        private void oilPaintToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.OilPaint());
        private void charcoalToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Charcoal());
        private void solarizeToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Solarize());
        private void toolStripMenuItem1_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AutoGamma());
        private void rotate90ToolStripMenuItem1_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Rotate(90));
        private void rotate270ToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Rotate(-90));
        private void rotate180ToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Rotate(180));
        private void flipHorizontalToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Flop());
        private void flipVerticalToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Flip());
        private void autoLevelToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AutoLevel());
        private void sepiaToneToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.SepiaTone());
        private void deSkewToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Deskew(new Percentage(Globals.mySkewPct)));
        private void vignetteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new VignetteForm(Globals.myImage);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.ResultSettings.Intensity > 0)
            {
                var settings = dlg.ResultSettings;
                ApplyImageOperation(img => VignetteForm.ApplyVignette(img, settings));
            }
        }
        private void cMYKToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.ColorSpace = ColorSpace.CMYK, "Color space changed to CMYK");
        private void sRGBToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.ColorSpace = ColorSpace.sRGB, "Color space changed to sRGB");

        private void brightnessContrastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new BrightnessContrastForm(Globals.myImage);
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.HasAnyAdjustment)
            {
                int bp = dlg.BlackPointValue;
                int wp = dlg.WhitePointValue;
                double gamma = dlg.GammaValue;
                var channels = dlg.LevelChannels;
                int b = dlg.BrightnessValue;
                int c = dlg.ContrastValue;
                int s = dlg.SaturationValue;
                int h = dlg.HueValue;
                int temp = dlg.TemperatureValue;
                int tint = dlg.TintValue;

                ApplyImageOperation(img => BrightnessContrastForm.ApplyAdjustments(img, bp, wp, gamma, channels, b, c, s, h, temp, tint));
            }
        }

        private void autoTrimToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyImageOperation(img =>
            {
                var prevFuzz = img.ColorFuzz;
                try
                {
                    img.ColorFuzz = new Percentage(5);
                    img.Trim();
                    img.ResetPage();
                }
                finally
                {
                    img.ColorFuzz = prevFuzz;
                }
            });
        }

        private void addBorderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var dlg = new BorderForm();
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                uint bw = dlg.BorderWidth;
                uint bh = dlg.BorderHeight;
                var borderColor = Globals.ColorToMagickColor(dlg.BorderColor);
                ApplyImageOperation(img =>
                {
                    img.BorderColor = borderColor;
                    img.Border(bw, bh);
                });
            }
        }

        private void stripMetadataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            var confirm = MessageBox.Show(
                "Remove all embedded metadata (EXIF, GPS location, camera info, IPTC/XMP) from this image?",
                "Strip Metadata",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            ApplyImageOperation(img => img.Strip(), "All embedded metadata has been stripped.");
        }

        private void cartoonifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApplyImageOperation(img =>
            {
                using var edges = img.Clone();
                edges.CannyEdge();
                edges.Negate(); // Black outlines on white background

                img.Posterize(8);
                img.Composite(edges, CompositeOperator.Multiply);
            });
        }

        private async void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (_isBusy)
                return;

            if (string.IsNullOrEmpty(Globals.originalFilename) || !File.Exists(Globals.originalFilename))
            {
                MessageBox.Show("Original image file could not be found.", "Revert Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string path = Globals.originalFilename;
            SetBusy(true, "Reverting...");
            try
            {
                var (reloaded, proxy) = await Task.Run(() =>
                {
                    var img = ImageFormatCatalog.LoadImage(path);
                    img.AutoOrient();
                    var bmp = ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    return (img, bmp);
                });

                if (IsDisposed)
                {
                    proxy?.Dispose();
                    reloaded?.Dispose();
                    return;
                }

                ClearActiveOverlay();
                _editsFromOriginal = 0;
                _originalEvictedFromUndo = false;
                _hasUnsavedChanges = false;
                _hasSavedSinceOpen = false;
                ClearUndoHistory();
                Globals.SetImage(reloaded);
                RefreshFromMagickImage(resetZoom: true, prebuiltDisplayBitmap: proxy);
                UpdateModificationState();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reloading original image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetBusy(false);
            }
        }

        private void eXIFDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var myExifData = Globals.myImage?.GetExifProfile();
            if (myExifData == null)
            {
                MessageBox.Show("Image does not contain EXIF data");
            }
            else
            {
                new exifViewer().Show();
            }
        }

        private void viewLocationOnMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (ExifGpsHelper.TryExtractGps(Globals.myImage, out var gps))
            {
                ExifGpsHelper.OpenInGoogleMaps(gps, this);
            }
            else
            {
                MessageBox.Show("This image does not contain GPS coordinates in its EXIF metadata.", "No GPS Data", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        internal MemoryDiagnosticsSnapshot GetMemoryDiagnosticsSnapshot()
        {
            long currentBytes = ImagePerformanceHelpers.EstimatePixelMemoryBytes(Globals.myImage);
            string summary = Globals.myImage != null
                ? $"{Globals.myImage.Width} × {Globals.myImage.Height} px • Q16"
                : string.Empty;

            int undoInRam = 0;
            int undoSpilled = 0;
            long undoRamBytes = 0;
            foreach (var snap in _undoHistory)
            {
                if (snap.IsInMemory)
                {
                    undoInRam++;
                    undoRamBytes += snap.EstimatedMemoryBytes;
                }
                else
                {
                    undoSpilled++;
                }
            }

            bool hasPreload;
            lock (_preloadLock)
            {
                hasPreload = _preloadedImage != null;
            }

            return new MemoryDiagnosticsSnapshot(
                summary,
                currentBytes,
                undoInRam,
                undoRamBytes,
                undoSpilled,
                _redoHistory.Count,
                hasPreload,
                _fullBitmap != null);
        }

        private void memoryUsageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Application.OpenForms["MemoryUsageForm"] is MemoryUsageForm existing)
            {
                existing.RefreshStats();
                existing.BringToFront();
                return;
            }

            var dlg = new MemoryUsageForm(GetMemoryDiagnosticsSnapshot);
            dlg.Show(this);
        }

        private void imageDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var img = Globals.myImage;
            if (img == null)
                return;

            string filePath = Globals.originalFilename;
            string fileSizeStr = "Unknown";
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                var fileInfo = new FileInfo(filePath);
                double sizeKB = fileInfo.Length / 1024.0;
                fileSizeStr = sizeKB > 1024
                    ? $"{sizeKB / 1024.0:F2} MB"
                    : $"{sizeKB:F2} KB";
            }

            string gpsLine = ExifGpsHelper.TryExtractGps(img, out var gps)
                ? $"\nGPS Location: {gps.FormattedCoordinates}"
                : string.Empty;

            FluentInfoDialog.Show(
                this,
                $"Width: {img.Width} px\nHeight: {img.Height} px\nColour Space: {img.ColorSpace}\nFormat: {img.Format}\nFile Size: {fileSizeStr}{gpsLine}",
                "Image Info");
        }

        public void UpdatePictureBox(Image newImage)
        {
            // When called by legacy callers passing a fresh bitmap from Globals.myImage, refresh cleanly
            newImage?.Dispose();
            RefreshFromMagickImage();
        }

        public void UpdateImage(MagickImage newImage)
        {
            if (newImage != null)
            {
                Globals.SetImage(newImage);
                RefreshFromMagickImage();
            }
        }

        public MagickImage ChangeColor(MagickImage image, Color sourceColor, Color targetColor, double fuzz)
        {
            if (image == null)
                return null;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                image.ColorFuzz = new Percentage(fuzz);
                image.Opaque(
                    MagickColor.FromRgb(sourceColor.R, sourceColor.G, sourceColor.B),
                    MagickColor.FromRgb(targetColor.R, targetColor.G, targetColor.B));
                return image;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        private void resizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || Globals.myImage == null)
                return;

            using var resizeForm = new ResizeForm(Globals.myImage);
            if (resizeForm.ShowDialog(this) == DialogResult.OK && resizeForm.HasSizeChanged)
            {
                uint targetW = resizeForm.TargetWidth;
                uint targetH = resizeForm.TargetHeight;
                var filter = resizeForm.ResampleFilter;
                ApplyImageOperation(img => ResizeForm.ApplyResize(img, targetW, targetH, filter));
            }
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {            

            if (Application.OpenForms["ImageAdjustments"] is ImageAdjustments existing)
            {
                existing.BringToFront();
            }
            else
            {
                new ImageAdjustments().Show(this);
            }
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var settings = new fSettings();
            settings.ShowDialog(this);
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e) => ZoomImage(1.2);
        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e) => ZoomImage(0.8);
        private void resetZoomToolStripMenuItem_Click(object sender, EventArgs e) => ResetImageToOriginalSize();

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (_isPaintModeActive)
            {
                if (e.KeyChar == '[')
                {
                    AdjustBrushThickness(-Math.Max(1, _activeBrushThickness / 5));
                    e.Handled = true;
                    return;
                }
                if (e.KeyChar == ']')
                {
                    AdjustBrushThickness(Math.Max(1, _activeBrushThickness / 5));
                    e.Handled = true;
                    return;
                }
            }
            else if (_isBlurModeActive)
            {
                if (e.KeyChar == '[')
                {
                    AdjustBlurDiameter(-Math.Max(2, _activeBlurDiameter / 5));
                    e.Handled = true;
                    return;
                }
                if (e.KeyChar == ']')
                {
                    AdjustBlurDiameter(Math.Max(2, _activeBlurDiameter / 5));
                    e.Handled = true;
                    return;
                }
            }

            else if (_isWatermarkPreviewActive)
            {
                if (e.KeyChar == '[')
                {
                    ScaleWatermarkByPercent(-5);
                    e.Handled = true;
                    return;
                }
                if (e.KeyChar == ']')
                {
                    ScaleWatermarkByPercent(+5);
                    e.Handled = true;
                    return;
                }
            }

            base.OnKeyPress(e);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (_isPaintModeActive)
            {
                if (keyData == (Keys.Control | Keys.Z) && _paintStrokeUndoStack.Count > 0)
                {
                    UndoLastPaintStroke();
                    return true;
                }
            }
            else if (_isBlurModeActive)
            {
                if (keyData == (Keys.Control | Keys.Z) && _blurStrokeUndoStack.Count > 0)
                {
                    UndoLastBlurStroke();
                    return true;
                }
            }

            if (!_isPaintModeActive && !_isBlurModeActive && !_isCaptionPreviewActive && !_isWatermarkPreviewActive && _activeOverlayControl == null
                && ActiveControl is not TextBoxBase and not ComboBox)
            {
                if (keyData == Keys.Left)
                {
                    NavigateFolderImage(-1);
                    return true;
                }
                if (keyData == Keys.Right)
                {
                    NavigateFolderImage(1);
                    return true;
                }
            }

            if (!fitToWindowToolStripMenuItem.Checked)
            {
                if (keyData == (Keys.Control | Keys.Add))
                {
                    ZoomImage(1.2);
                    return true;
                }
                if (keyData == (Keys.Control | Keys.Subtract))
                {
                    ZoomImage(0.8);
                    return true;
                }
                if (keyData == (Keys.Control | Keys.NumPad0))
                {
                    ResetImageToOriginalSize();
                    return true;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void fitToWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SetFitToWindow(fitToWindowToolStripMenuItem.Checked);
        }

        private static void EnableDragging(Control control)
        {
            Point dragStart = Point.Empty;
            control.MouseDown += (s, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    dragStart = args.Location;
                }
            };
            control.MouseMove += (s, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    control.Left += args.X - dragStart.X;
                    control.Top += args.Y - dragStart.Y;
                }
            };
        }

        private void ClearPaintStrokeHistory()
        {
            _activePaintStrokeSnapshot?.Dispose();
            _activePaintStrokeSnapshot = null;

            foreach (var snap in _paintStrokeUndoStack)
            {
                snap.Dispose();
            }
            _paintStrokeUndoStack.Clear();
            UpdatePaintUndoButton();
        }

        private void BeginPaintStrokeSnapshot()
        {
            _activePaintStrokeSnapshot?.Dispose();
            _activePaintStrokeSnapshot = new TiledStrokeSnapshot();
        }

        private void CapturePaintTilesForSegment(Point from, Point to)
        {
            if (_activePaintStrokeSnapshot == null || _paintLayerBitmap == null)
                return;

            int pad = Math.Max(8, _activeBrushThickness + 8);
            int left = Math.Min(from.X, to.X) - pad;
            int top = Math.Min(from.Y, to.Y) - pad;
            int right = Math.Max(from.X, to.X) + pad;
            int bottom = Math.Max(from.Y, to.Y) + pad;
            _activePaintStrokeSnapshot.CaptureRegion(_paintLayerBitmap, Rectangle.FromLTRB(left, top, right, bottom));
        }

        private void CommitPaintStrokeSnapshot()
        {
            if (_activePaintStrokeSnapshot == null)
                return;

            if (_activePaintStrokeSnapshot.HasCapturedTiles)
            {
                _paintStrokeUndoStack.AddLast(_activePaintStrokeSnapshot);
                while (_paintStrokeUndoStack.Count > MaxPaintStrokeUndos)
                {
                    var oldest = _paintStrokeUndoStack.First.Value;
                    _paintStrokeUndoStack.RemoveFirst();
                    oldest.Dispose();
                }
            }
            else
            {
                _activePaintStrokeSnapshot.Dispose();
            }
            _activePaintStrokeSnapshot = null;
            UpdatePaintUndoButton();
        }

        private void UndoLastPaintStroke()
        {
            if (_paintStrokeUndoStack.Count == 0 || !_isPaintModeActive || _paintLayerBitmap == null)
                return;

            using var snapshot = _paintStrokeUndoStack.Last.Value;
            _paintStrokeUndoStack.RemoveLast();

            snapshot.RestoreTo(_paintLayerBitmap);
            _paintHasStrokes = _paintStrokeUndoStack.Count > 0;

            UpdatePaintUndoButton();
            imageDisplayBox.Invalidate();
        }

        private void UpdatePaintUndoButton()
        {
            if (_paintUndoStrokeButton != null && !IsDisposed)
            {
                _paintUndoStrokeButton.Enabled = _paintStrokeUndoStack.Count > 0;
            }
        }

        private void SetActiveBrushColor(Color color)
        {
            _activeBrushColor = color;
            if (_paintColorButton != null)
            {
                _paintColorButton.BackColor = color;
                _paintColorButton.ForeColor = ModernTheme.GetContrastingTextColor(color);
            }
            _paintBrushCombo?.ComboBox?.Invalidate();
            _paintSizeCombo?.ComboBox?.Invalidate();
        }

        private void AdjustBrushThickness(int delta)
        {
            _activeBrushThickness = Math.Clamp(_activeBrushThickness + delta, 1, 300);
            if (_paintSizeCombo != null)
            {
                _paintSizeCombo.Text = _activeBrushThickness.ToString();
            }
            imageDisplayBox.Invalidate();
        }

        private void paintbrushToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || Globals.myImage == null || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            ClearActiveOverlay();

            _paintLayerBitmap = new Bitmap(_imageWidth, _imageHeight, PixelFormat.Format32bppArgb);
            _paintLayerGraphics = Graphics.FromImage(_paintLayerBitmap);
            _paintLayerGraphics.Clear(Color.Transparent);
            _isPaintModeActive = true;
            _paintHasStrokes = false;
            imageDisplayBox.Cursor = Cursors.Cross;

            var toolbar = new ToolStrip
            {
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden
            };

            var applyFont = new Font(Font, FontStyle.Bold);
            toolbar.Disposed += (s, args) => applyFont.Dispose();

            var applyButton = new ToolStripButton("Apply Painting")
            {
                Tag = "Primary",
                ForeColor = Color.White,
                Font = applyFont
            };

            _paintBrushCombo = new ToolStripComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                AutoSize = false,
                Width = 152,
                DropDownWidth = 195,
                DropDownHeight = 110,
                IntegralHeight = false,
                ToolTipText = "Select brush type"
            };
            _paintBrushCombo.Items.AddRange(new object[] { "Paintbrush", "Airbrush", "Watercolor" });
            _paintBrushCombo.SelectedIndex = (int)_activeBrushType;
            _paintBrushCombo.ComboBox.DrawMode = DrawMode.OwnerDrawVariable;
            _paintBrushCombo.ComboBox.MeasureItem += (s, args) =>
            {
                args.ItemHeight = 30;
            };
            _paintBrushCombo.ComboBox.DrawItem += (s, args) =>
            {
                if (args.Index < 0)
                    return;

                var g = args.Graphics;
                bool isSelected = (args.State & DrawItemState.Selected) == DrawItemState.Selected;
                bool isEditBox = (args.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;

                Color bg = isEditBox
                    ? ModernTheme.InputBackground
                    : (isSelected ? ModernTheme.AccentSubtle : ModernTheme.SurfaceElevated);

                using (var bgBrush = new SolidBrush(bg))
                {
                    g.FillRectangle(bgBrush, args.Bounds);
                }

                var brushType = args.Index switch
                {
                    1 => BrushType.Airbrush,
                    2 => BrushType.Watercolor,
                    _ => BrushType.Paintbrush
                };

                int previewWidth = isEditBox ? 44 : 68;
                var previewRect = new Rectangle(args.Bounds.X + 4, args.Bounds.Y + 2, previewWidth, args.Bounds.Height - 4);
                PaintBrushEngine.DrawBrushPreview(g, previewRect, brushType, _activeBrushColor);

                string label = _paintBrushCombo.Items[args.Index]?.ToString() ?? string.Empty;
                var textRect = new Rectangle(previewRect.Right + 6, args.Bounds.Y, args.Bounds.Width - previewWidth - 12, args.Bounds.Height);
                TextRenderer.DrawText(g, label, args.Font, textRect, ModernTheme.TextPrimary, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
            };
            _paintBrushCombo.SelectedIndexChanged += (s, args) =>
            {
                _activeBrushType = _paintBrushCombo.SelectedIndex switch
                {
                    1 => BrushType.Airbrush,
                    2 => BrushType.Watercolor,
                    _ => BrushType.Paintbrush
                };
            };

            _paintSizeCombo = new ToolStripComboBox
            {
                AutoSize = false,
                Width = 74,
                DropDownWidth = 140,
                DropDownHeight = 365,
                IntegralHeight = false,
                MaxDropDownItems = 12,
                ToolTipText = "Brush thickness in pixels (1 - 300). Press [ or ] to resize"
            };
            _paintSizeCombo.Items.AddRange(new object[] { "2", "4", "8", "12", "20", "32", "48", "64", "96", "128", "200" });
            _paintSizeCombo.Text = _activeBrushThickness.ToString();
            _paintSizeCombo.ComboBox.DrawMode = DrawMode.OwnerDrawVariable;
            _paintSizeCombo.ComboBox.MeasureItem += (s, args) =>
            {
                if (args.Index >= 0 && int.TryParse(_paintSizeCombo.Items[args.Index]?.ToString(), out int sz))
                {
                    int diam = PaintBrushEngine.GetSizePreviewDiameter(sz);
                    args.ItemHeight = Math.Max(24, diam + 8);
                }
                else
                {
                    args.ItemHeight = 24;
                }
            };
            _paintSizeCombo.ComboBox.DrawItem += (s, args) =>
            {
                if (args.Index < 0)
                    return;

                var g = args.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool isSelected = (args.State & DrawItemState.Selected) == DrawItemState.Selected;

                Color bg = isSelected ? ModernTheme.AccentSubtle : ModernTheme.SurfaceElevated;
                using (var bgBrush = new SolidBrush(bg))
                {
                    g.FillRectangle(bgBrush, args.Bounds);
                }

                string rawText = _paintSizeCombo.Items[args.Index]?.ToString() ?? string.Empty;
                if (int.TryParse(rawText, out int sizePx))
                {
                    int diam = PaintBrushEngine.GetSizePreviewDiameter(sizePx);
                    int swatchColWidth = 50;
                    float cx = args.Bounds.X + swatchColWidth / 2f;
                    float cy = args.Bounds.Y + args.Bounds.Height / 2f;
                    var dotRect = new RectangleF(cx - diam / 2f, cy - diam / 2f, diam, diam);

                    using (var fillBrush = new SolidBrush(_activeBrushColor))
                    {
                        g.FillEllipse(fillBrush, dotRect);
                    }

                    // Subtle contrast ring so dark brush colours remain clearly visible
                    double lum = (0.299 * _activeBrushColor.R + 0.587 * _activeBrushColor.G + 0.114 * _activeBrushColor.B) / 255.0;
                    if (lum < 0.25)
                    {
                        using var ringPen = new Pen(Color.FromArgb(170, 220, 226, 235), 1f);
                        g.DrawEllipse(ringPen, dotRect);
                    }

                    var textRect = new Rectangle(args.Bounds.X + swatchColWidth + 4, args.Bounds.Y, args.Bounds.Width - swatchColWidth - 8, args.Bounds.Height);
                    TextRenderer.DrawText(g, $"{sizePx} px", args.Font, textRect, ModernTheme.TextPrimary, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            };

            void ApplyBrushSizeFromCombo()
            {
                if (int.TryParse(_paintSizeCombo.Text.Trim(), out int parsed) && parsed >= 1 && parsed <= 300)
                {
                    _activeBrushThickness = parsed;
                    imageDisplayBox.Invalidate();
                }
                else
                {
                    _paintSizeCombo.Text = _activeBrushThickness.ToString();
                }
            }
            _paintSizeCombo.SelectedIndexChanged += (s, args) => ApplyBrushSizeFromCombo();
            _paintSizeCombo.LostFocus += (s, args) => ApplyBrushSizeFromCombo();
            _paintSizeCombo.KeyDown += (s, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    ApplyBrushSizeFromCombo();
                    args.SuppressKeyPress = true;
                }
            };

            _paintColorButton = new ToolStripButton("Colour")
            {
                Tag = "PreserveColors",
                BackColor = _activeBrushColor,
                ForeColor = ModernTheme.GetContrastingTextColor(_activeBrushColor),
                ToolTipText = "Choose brush colour (or right-click image to pick colour)"
            };
            _paintColorButton.Click += (s, args) =>
            {
                using var colorDialog = new ColorDialog { Color = _activeBrushColor, FullOpen = true };
                if (colorDialog.ShowDialog(this) == DialogResult.OK)
                {
                    SetActiveBrushColor(colorDialog.Color);
                }
            };

            _paintUndoStrokeButton = new ToolStripButton("Undo Stroke")
            {
                Enabled = false,
                ToolTipText = "Undo last brush stroke (Ctrl+Z)"
            };
            _paintUndoStrokeButton.Click += (s, args) => UndoLastPaintStroke();

            var clearButton = new ToolStripButton("Clear")
            {
                ToolTipText = "Clear all painted strokes"
            };
            clearButton.Click += (s, args) =>
            {
                if (_paintLayerGraphics == null || _paintLayerBitmap == null)
                    return;

                BeginPaintStrokeSnapshot();
                _activePaintStrokeSnapshot.CaptureRegion(_paintLayerBitmap, new Rectangle(0, 0, _paintLayerBitmap.Width, _paintLayerBitmap.Height));
                CommitPaintStrokeSnapshot();
                _paintLayerGraphics.Clear(Color.Transparent);
                _paintHasStrokes = false;
                imageDisplayBox.Invalidate();
            };

            var cancelButton = new ToolStripButton("Cancel");
            cancelButton.Click += (s, args) => ClearActiveOverlay();

            applyButton.Click += async (s, args) =>
            {
                if (_isBusy)
                    return;

                if (!_paintHasStrokes || _paintLayerBitmap == null)
                {
                    ClearActiveOverlay();
                    return;
                }

                SetBusy(true, "Applying painting...");
                try
                {
                    using var ms = new MemoryStream();
                    _paintLayerBitmap.Save(ms, ImageFormat.Png);
                    byte[] overlayPng = ms.ToArray();

                    PushUndoState();
                    var img = Globals.myImage;
                    var proxy = await Task.Run(() =>
                    {
                        using var paintOverlay = new MagickImage(overlayPng);
                        img.Composite(paintOverlay, CompositeOperator.Over);
                        return ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    });

                    if (IsDisposed)
                    {
                        proxy?.Dispose();
                        return;
                    }

                    ClearActiveOverlay();
                    RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error applying painting: {ex.Message}", "Paint Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false);
                }
            };

            var hintLabel = new ToolStripLabel("Drag to paint  •  Right-click picks colour  •  Press [ or ] to resize")
            {
                Alignment = ToolStripItemAlignment.Right,
                ForeColor = ModernTheme.TextSecondary,
                Tag = "PreserveColors"
            };

            var decreaseSizeButton = new ToolStripButton("−")
            {
                ToolTipText = "Decrease brush size (press [ key)"
            };
            decreaseSizeButton.Click += (s, args) => AdjustBrushThickness(-Math.Max(1, _activeBrushThickness / 5));

            var increaseSizeButton = new ToolStripButton("+")
            {
                ToolTipText = "Increase brush size (press ] key)"
            };
            increaseSizeButton.Click += (s, args) => AdjustBrushThickness(Math.Max(1, _activeBrushThickness / 5));

            toolbar.Items.Add(applyButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripLabel("Brush:"));
            toolbar.Items.Add(_paintBrushCombo);
            toolbar.Items.Add(new ToolStripLabel("Size (px):"));
            toolbar.Items.Add(decreaseSizeButton);
            toolbar.Items.Add(_paintSizeCombo);
            toolbar.Items.Add(increaseSizeButton);
            toolbar.Items.Add(_paintColorButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(_paintUndoStrokeButton);
            toolbar.Items.Add(clearButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(cancelButton);
            toolbar.Items.Add(hintLabel);

            _activeOverlayToolbar = toolbar;
            AttachOverlayToolbar(toolbar);
            imageDisplayBox.Invalidate();
        }

        private void ClearBlurStrokeHistory()
        {
            _activeBlurWorkingSnapshot?.Dispose();
            _activeBlurWorkingSnapshot = null;
            _activeBlurOverlaySnapshot?.Dispose();
            _activeBlurOverlaySnapshot = null;

            foreach (var entry in _blurStrokeUndoStack)
            {
                entry.Working.Dispose();
                entry.Overlay.Dispose();
            }
            _blurStrokeUndoStack.Clear();
            UpdateBlurUndoButton();
        }

        private void BeginBlurStrokeSnapshot()
        {
            _activeBlurWorkingSnapshot?.Dispose();
            _activeBlurOverlaySnapshot?.Dispose();
            _activeBlurWorkingSnapshot = new TiledStrokeSnapshot();
            _activeBlurOverlaySnapshot = new TiledStrokeSnapshot();
        }

        private void CaptureBlurTilesForSegment(Point from, Point to)
        {
            if (_activeBlurWorkingSnapshot == null || _activeBlurOverlaySnapshot == null || _blurWorkingBitmap == null || _blurOverlayBitmap == null)
                return;

            int pad = (_activeBlurDiameter / 2) + Math.Max(_activeBlurStrength, _activePixelateBlockSize) + 12;
            int left = Math.Min(from.X, to.X) - pad;
            int top = Math.Min(from.Y, to.Y) - pad;
            int right = Math.Max(from.X, to.X) + pad;
            int bottom = Math.Max(from.Y, to.Y) + pad;
            var rect = Rectangle.FromLTRB(left, top, right, bottom);

            if (!_isPixelateSubMode)
            {
                _activeBlurWorkingSnapshot.CaptureRegion(_blurWorkingBitmap, rect);
            }
            _activeBlurOverlaySnapshot.CaptureRegion(_blurOverlayBitmap, rect);
        }

        private void CommitBlurStrokeSnapshot()
        {
            if (_activeBlurWorkingSnapshot == null || _activeBlurOverlaySnapshot == null)
                return;

            if (_activeBlurOverlaySnapshot.HasCapturedTiles || _activeBlurWorkingSnapshot.HasCapturedTiles)
            {
                _blurStrokeUndoStack.AddLast((_activeBlurWorkingSnapshot, _activeBlurOverlaySnapshot));
                while (_blurStrokeUndoStack.Count > MaxPaintStrokeUndos)
                {
                    var oldest = _blurStrokeUndoStack.First.Value;
                    _blurStrokeUndoStack.RemoveFirst();
                    oldest.Working.Dispose();
                    oldest.Overlay.Dispose();
                }
            }
            else
            {
                _activeBlurWorkingSnapshot.Dispose();
                _activeBlurOverlaySnapshot.Dispose();
            }

            _activeBlurWorkingSnapshot = null;
            _activeBlurOverlaySnapshot = null;
            UpdateBlurUndoButton();
        }

        private void UndoLastBlurStroke()
        {
            if (_blurStrokeUndoStack.Count == 0 || !_isBlurModeActive || _blurWorkingBitmap == null || _blurOverlayBitmap == null)
                return;

            var previous = _blurStrokeUndoStack.Last.Value;
            _blurStrokeUndoStack.RemoveLast();

            previous.Working.RestoreTo(_blurWorkingBitmap);
            previous.Overlay.RestoreTo(_blurOverlayBitmap);
            previous.Working.Dispose();
            previous.Overlay.Dispose();

            _blurHasStrokes = _blurStrokeUndoStack.Count > 0;

            UpdateBlurUndoButton();
            imageDisplayBox.Invalidate();
        }

        private void UpdateBlurUndoButton()
        {
            if (_blurUndoStrokeButton != null && !IsDisposed)
            {
                _blurUndoStrokeButton.Enabled = _blurStrokeUndoStack.Count > 0;
            }
        }

        private void AdjustBlurDiameter(int delta)
        {
            _activeBlurDiameter = Math.Clamp(_activeBlurDiameter + delta, 4, 300);
            if (_blurSizeCombo != null)
            {
                _blurSizeCombo.Text = _activeBlurDiameter.ToString();
            }
            imageDisplayBox.Invalidate();
        }

        private void blurBrushToolStripMenuItem_Click(object sender, EventArgs e) => StartBlurOrPixelateMode(pixelateMode: false);

        private void pixelateBrushToolStripMenuItem_Click(object sender, EventArgs e) => StartBlurOrPixelateMode(pixelateMode: true);

        private void StartBlurOrPixelateMode(bool pixelateMode)
        {
            if (_isBusy || Globals.myImage == null || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            ClearActiveOverlay();

            // Working bitmap starts as 32bpp copy of the current image; overlay stores only brushed pixels
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                var fullSource = EnsureFullBitmap();
                _blurWorkingBitmap = new Bitmap(_imageWidth, _imageHeight, PixelFormat.Format32bppArgb);
                using (var gInit = Graphics.FromImage(_blurWorkingBitmap))
                {
                    gInit.DrawImage(fullSource, 0, 0, _imageWidth, _imageHeight);
                }

                _blurOverlayBitmap = new Bitmap(_imageWidth, _imageHeight, PixelFormat.Format32bppArgb);
                using (var gOver = Graphics.FromImage(_blurOverlayBitmap))
                {
                    gOver.Clear(Color.Transparent);
                }
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            _isBlurModeActive = true;
            _isPixelateSubMode = pixelateMode;
            _blurHasStrokes = false;
            imageDisplayBox.Cursor = Cursors.Cross;

            var toolbar = new ToolStrip
            {
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden
            };

            var applyFont = new Font(Font, FontStyle.Bold);
            toolbar.Disposed += (s, args) => applyFont.Dispose();

            var applyButton = new ToolStripButton(pixelateMode ? "Apply Pixelate" : "Apply Blur")
            {
                Tag = "Primary",
                ForeColor = Color.White,
                Font = applyFont
            };

            _blurSizeCombo = new ToolStripComboBox
            {
                AutoSize = false,
                Width = 74,
                DropDownWidth = 140,
                DropDownHeight = 365,
                IntegralHeight = false,
                MaxDropDownItems = 12,
                ToolTipText = (pixelateMode ? "Pixelate" : "Blur") + " brush diameter in pixels (4 - 300). Press [ or ] to resize"
            };
            _blurSizeCombo.Items.AddRange(new object[] { "8", "12", "20", "32", "48", "64", "96", "128", "200" });
            _blurSizeCombo.Text = _activeBlurDiameter.ToString();
            _blurSizeCombo.ComboBox.DrawMode = DrawMode.OwnerDrawVariable;
            _blurSizeCombo.ComboBox.MeasureItem += (s, args) =>
            {
                if (args.Index >= 0 && int.TryParse(_blurSizeCombo.Items[args.Index]?.ToString(), out int sz))
                {
                    int diam = PaintBrushEngine.GetSizePreviewDiameter(sz);
                    args.ItemHeight = Math.Max(24, diam + 8);
                }
                else
                {
                    args.ItemHeight = 24;
                }
            };
            _blurSizeCombo.ComboBox.DrawItem += (s, args) =>
            {
                if (args.Index < 0)
                    return;

                var g = args.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                bool isSelected = (args.State & DrawItemState.Selected) == DrawItemState.Selected;

                Color bg = isSelected ? ModernTheme.AccentSubtle : ModernTheme.SurfaceElevated;
                using (var bgBrush = new SolidBrush(bg))
                {
                    g.FillRectangle(bgBrush, args.Bounds);
                }

                string rawText = _blurSizeCombo.Items[args.Index]?.ToString() ?? string.Empty;
                if (int.TryParse(rawText, out int sizePx))
                {
                    int diam = PaintBrushEngine.GetSizePreviewDiameter(sizePx);
                    int swatchColWidth = 50;
                    float cx = args.Bounds.X + swatchColWidth / 2f;
                    float cy = args.Bounds.Y + args.Bounds.Height / 2f;
                    var dotRect = new RectangleF(cx - diam / 2f, cy - diam / 2f, diam, diam);

                    if (pixelateMode)
                    {
                        using var clipPath = new GraphicsPath();
                        clipPath.AddEllipse(dotRect);
                        var state = g.Save();
                        g.SetClip(clipPath);
                        float cell = Math.Max(3f, diam / 4f);
                        int cols = Math.Max(1, (int)Math.Ceiling(diam / cell));
                        using var lightBrush = new SolidBrush(ModernTheme.Accent);
                        using var darkBrush = new SolidBrush(Color.FromArgb(140, 30, 80, 140));
                        for (int r = 0; r < cols; r++)
                        {
                            for (int c = 0; c < cols; c++)
                            {
                                g.FillRectangle(((r + c) % 2 == 0) ? lightBrush : darkBrush,
                                    dotRect.X + c * cell, dotRect.Y + r * cell, cell, cell);
                            }
                        }
                        g.Restore(state);
                    }
                    else
                    {
                        using var path = new GraphicsPath();
                        path.AddEllipse(dotRect);
                        using var pgb = new PathGradientBrush(path)
                        {
                            CenterPoint = new PointF(cx, cy),
                            CenterColor = Color.FromArgb(220, ModernTheme.Accent),
                            SurroundColors = new[] { Color.FromArgb(30, ModernTheme.Accent) }
                        };
                        g.FillPath(pgb, path);
                    }

                    using (var ringPen = new Pen(Color.FromArgb(170, Color.White), 1f))
                    {
                        g.DrawEllipse(ringPen, dotRect);
                    }

                    var textRect = new Rectangle(args.Bounds.X + swatchColWidth + 4, args.Bounds.Y, args.Bounds.Width - swatchColWidth - 8, args.Bounds.Height);
                    TextRenderer.DrawText(g, $"{sizePx} px", args.Font, textRect, ModernTheme.TextPrimary, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                }
            };

            void ApplyBlurSizeFromCombo()
            {
                if (int.TryParse(_blurSizeCombo.Text.Trim(), out int parsed) && parsed >= 4 && parsed <= 300)
                {
                    _activeBlurDiameter = parsed;
                    imageDisplayBox.Invalidate();
                }
                else
                {
                    _blurSizeCombo.Text = _activeBlurDiameter.ToString();
                }
            }
            _blurSizeCombo.SelectedIndexChanged += (s, args) => ApplyBlurSizeFromCombo();
            _blurSizeCombo.LostFocus += (s, args) => ApplyBlurSizeFromCombo();
            _blurSizeCombo.KeyDown += (s, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    ApplyBlurSizeFromCombo();
                    args.SuppressKeyPress = true;
                }
            };

            var decreaseBlurSizeBtn = new ToolStripButton("−")
            {
                ToolTipText = "Decrease brush size (press [ key)"
            };
            decreaseBlurSizeBtn.Click += (s, args) => AdjustBlurDiameter(-Math.Max(2, _activeBlurDiameter / 5));

            var increaseBlurSizeBtn = new ToolStripButton("+")
            {
                ToolTipText = "Increase brush size (press ] key)"
            };
            increaseBlurSizeBtn.Click += (s, args) => AdjustBlurDiameter(Math.Max(2, _activeBlurDiameter / 5));

            _blurUndoStrokeButton = new ToolStripButton("Undo Stroke")
            {
                Enabled = false,
                ToolTipText = "Undo last stroke (Ctrl+Z)"
            };
            _blurUndoStrokeButton.Click += (s, args) => UndoLastBlurStroke();

            var clearButton = new ToolStripButton("Clear")
            {
                ToolTipText = pixelateMode ? "Clear all pixelate strokes" : "Clear all blur strokes"
            };
            clearButton.Click += (s, args) =>
            {
                if (_blurWorkingBitmap == null || _blurOverlayBitmap == null)
                    return;

                BeginBlurStrokeSnapshot();
                var fullRect = new Rectangle(0, 0, _blurWorkingBitmap.Width, _blurWorkingBitmap.Height);
                if (!pixelateMode)
                {
                    _activeBlurWorkingSnapshot.CaptureRegion(_blurWorkingBitmap, fullRect);
                }
                _activeBlurOverlaySnapshot.CaptureRegion(_blurOverlayBitmap, fullRect);
                CommitBlurStrokeSnapshot();

                if (!pixelateMode)
                {
                    var fullSource = EnsureFullBitmap();
                    using var gW = Graphics.FromImage(_blurWorkingBitmap);
                    gW.DrawImage(fullSource, 0, 0, _imageWidth, _imageHeight);
                }
                using (var gO = Graphics.FromImage(_blurOverlayBitmap))
                {
                    gO.Clear(Color.Transparent);
                }
                _blurHasStrokes = false;
                imageDisplayBox.Invalidate();
            };

            var cancelButton = new ToolStripButton("Cancel");
            cancelButton.Click += (s, args) => ClearActiveOverlay();

            applyButton.Click += async (s, args) =>
            {
                if (_isBusy)
                    return;

                if (!_blurHasStrokes || _blurOverlayBitmap == null)
                {
                    ClearActiveOverlay();
                    return;
                }

                SetBusy(true, pixelateMode ? "Applying pixelation..." : "Applying blur...");
                try
                {
                    using var ms = new MemoryStream();
                    _blurOverlayBitmap.Save(ms, ImageFormat.Png);
                    byte[] overlayPng = ms.ToArray();

                    PushUndoState();
                    var img = Globals.myImage;
                    var proxy = await Task.Run(() =>
                    {
                        using var overlay = new MagickImage(overlayPng);
                        img.Composite(overlay, CompositeOperator.Over);
                        return ImagePerformanceHelpers.CreateDisplayBitmap(img);
                    });

                    if (IsDisposed)
                    {
                        proxy?.Dispose();
                        return;
                    }

                    ClearActiveOverlay();
                    RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error applying {(pixelateMode ? "pixelation" : "blur")}: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    SetBusy(false);
                }
            };

            var hintLabel = new ToolStripLabel(pixelateMode
                ? "Drag to pixelate  •  Press [ or ] to resize"
                : "Drag to blur pixels  •  Press [ or ] to resize")
            {
                Alignment = ToolStripItemAlignment.Right,
                ForeColor = ModernTheme.TextSecondary,
                Tag = "PreserveColors"
            };

            toolbar.Items.Add(applyButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripLabel("Size (px):"));
            toolbar.Items.Add(decreaseBlurSizeBtn);
            toolbar.Items.Add(_blurSizeCombo);
            toolbar.Items.Add(increaseBlurSizeBtn);

            if (pixelateMode)
            {
                var blockSizeCombo = new ToolStripComboBox
                {
                    AutoSize = false,
                    Width = 58,
                    ToolTipText = "Mosaic block size in pixels (4 = fine, 64 = chunky)"
                };
                blockSizeCombo.Items.AddRange(new object[] { "4", "8", "12", "16", "24", "32", "48", "64" });
                blockSizeCombo.Text = _activePixelateBlockSize.ToString();

                void ApplyBlockSizeFromCombo()
                {
                    if (int.TryParse(blockSizeCombo.Text.Trim(), out int parsed) && parsed >= 4 && parsed <= 80)
                        _activePixelateBlockSize = parsed;
                    else
                        blockSizeCombo.Text = _activePixelateBlockSize.ToString();
                }
                blockSizeCombo.SelectedIndexChanged += (s, args) => ApplyBlockSizeFromCombo();
                blockSizeCombo.LostFocus += (s, args) => ApplyBlockSizeFromCombo();
                blockSizeCombo.KeyDown += (s, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        ApplyBlockSizeFromCombo();
                        args.SuppressKeyPress = true;
                    }
                };

                toolbar.Items.Add(new ToolStripLabel("Block Size (px):"));
                toolbar.Items.Add(blockSizeCombo);
            }
            else
            {
                var strengthCombo = new ToolStripComboBox
                {
                    AutoSize = false,
                    Width = 54,
                    ToolTipText = "Blur intensity (1 = subtle, 25 = very strong)"
                };
                strengthCombo.Items.AddRange(new object[] { "2", "4", "6", "8", "12", "16", "20", "25" });
                strengthCombo.Text = _activeBlurStrength.ToString();

                void ApplyBlurStrengthFromCombo()
                {
                    if (int.TryParse(strengthCombo.Text.Trim(), out int parsed) && parsed >= 1 && parsed <= 25)
                        _activeBlurStrength = parsed;
                    else
                        strengthCombo.Text = _activeBlurStrength.ToString();
                }
                strengthCombo.SelectedIndexChanged += (s, args) => ApplyBlurStrengthFromCombo();
                strengthCombo.LostFocus += (s, args) => ApplyBlurStrengthFromCombo();
                strengthCombo.KeyDown += (s, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        ApplyBlurStrengthFromCombo();
                        args.SuppressKeyPress = true;
                    }
                };

                var thresholdCombo = new ToolStripComboBox
                {
                    AutoSize = false,
                    Width = 60,
                    ToolTipText = "Edge-preserving threshold % (100% blurs all pixels uniformly; lower values preserve sharp edges)"
                };
                thresholdCombo.Items.AddRange(new object[] { "5", "10", "15", "20", "30", "50", "75", "100" });
                thresholdCombo.Text = _activeBlurThreshold.ToString();

                void ApplyBlurThresholdFromCombo()
                {
                    if (int.TryParse(thresholdCombo.Text.Trim().TrimEnd('%'), out int parsed) && parsed >= 1 && parsed <= 100)
                        _activeBlurThreshold = parsed;
                    else
                        thresholdCombo.Text = _activeBlurThreshold.ToString();
                }
                thresholdCombo.SelectedIndexChanged += (s, args) => ApplyBlurThresholdFromCombo();
                thresholdCombo.LostFocus += (s, args) => ApplyBlurThresholdFromCombo();
                thresholdCombo.KeyDown += (s, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        ApplyBlurThresholdFromCombo();
                        args.SuppressKeyPress = true;
                    }
                };

                toolbar.Items.Add(new ToolStripLabel("Strength:"));
                toolbar.Items.Add(strengthCombo);
                toolbar.Items.Add(new ToolStripLabel("Threshold (%):"));
                toolbar.Items.Add(thresholdCombo);
            }

            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(_blurUndoStrokeButton);
            toolbar.Items.Add(clearButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(cancelButton);
            toolbar.Items.Add(hintLabel);

            _activeOverlayToolbar = toolbar;
            AttachOverlayToolbar(toolbar);
            imageDisplayBox.Invalidate();
        }

        private void ClampWatermarkRect()
        {
            if (_imageWidth <= 0 || _imageHeight <= 0)
                return;

            int w = Math.Clamp(_watermarkImageRect.Width, 16, Math.Max(16, _imageWidth));
            int h = Math.Clamp(_watermarkImageRect.Height, 16, Math.Max(16, _imageHeight));
            int maxX = Math.Max(0, _imageWidth - w);
            int maxY = Math.Max(0, _imageHeight - h);
            _watermarkImageRect = new Rectangle(
                Math.Clamp(_watermarkImageRect.X, 0, maxX),
                Math.Clamp(_watermarkImageRect.Y, 0, maxY),
                w,
                h);
        }

        private void UpdateWatermarkStatusLabel()
        {
            if (_watermarkStatusLabel != null)
            {
                _watermarkStatusLabel.Text = $"Drag to move  •  Drag corners to resize  •  {_watermarkImageRect.Width} × {_watermarkImageRect.Height} px";
            }
        }

        private void SyncWatermarkToolbarReadout()
        {
            if (_watermarkSizeCombo != null && _imageWidth > 0)
            {
                int pct = Math.Clamp((int)Math.Round((double)_watermarkImageRect.Width / _imageWidth * 100.0), 1, 100);
                _watermarkSizeCombo.Text = $"{pct}%";
            }
            UpdateWatermarkStatusLabel();
        }

        private void SetWatermarkSizePercent(int percentOfImageWidth)
        {
            if (!_isWatermarkPreviewActive || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            int pct = Math.Clamp(percentOfImageWidth, 3, 100);
            int centerX = _watermarkImageRect.X + _watermarkImageRect.Width / 2;
            int centerY = _watermarkImageRect.Y + _watermarkImageRect.Height / 2;

            int newW = Math.Clamp((int)Math.Round(_imageWidth * (pct / 100.0)), 16, _imageWidth);
            int newH = Math.Max(16, (int)Math.Round(newW / _watermarkAspectRatio));
            if (newH > _imageHeight)
            {
                newH = _imageHeight;
                newW = Math.Max(16, (int)Math.Round(newH * _watermarkAspectRatio));
            }

            _watermarkImageRect = new Rectangle(centerX - newW / 2, centerY - newH / 2, newW, newH);
            ClampWatermarkRect();
            SyncWatermarkToolbarReadout();
            imageDisplayBox.Invalidate();
        }

        private void ScaleWatermarkByPercent(int deltaPercent)
        {
            if (!_isWatermarkPreviewActive || _imageWidth <= 0)
                return;

            int currentPct = (int)Math.Round((double)_watermarkImageRect.Width / _imageWidth * 100.0);
            SetWatermarkSizePercent(currentPct + deltaPercent);
        }

        private void ApplyWatermarkPositionPreset(string preset)
        {
            if (!_isWatermarkPreviewActive || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            var pos = CaptionRenderer.CalculatePresetPosition(
                _imageWidth,
                _imageHeight,
                _watermarkImageRect.Width,
                _watermarkImageRect.Height,
                preset);

            _watermarkImageRect = new Rectangle(pos.X, pos.Y, _watermarkImageRect.Width, _watermarkImageRect.Height);
            ClampWatermarkRect();
            UpdateWatermarkStatusLabel();
            imageDisplayBox.Invalidate();
        }

        private bool LoadWatermarkFileIntoState(string filePath, bool centerInViewport)
        {
            var watermark = ImageFormatCatalog.LoadImage(filePath);
            if (!watermark.HasAlpha)
            {
                watermark.Alpha(AlphaOption.Set);
            }

            var previewBmp = ImagePerformanceHelpers.CreateDisplayBitmap(watermark, 1024);

            _activeWatermarkImage?.Dispose();
            _watermarkPreviewBitmap?.Dispose();

            _activeWatermarkImage = watermark;
            _watermarkPreviewBitmap = previewBmp;
            _watermarkAspectRatio = (double)watermark.Width / Math.Max(1u, watermark.Height);

            // Pick a clearly visible default size (25% of image width) preserving natural logo aspect ratio
            int initW = Math.Clamp((int)Math.Round(_imageWidth * 0.25), Math.Min(64, _imageWidth), _imageWidth);
            int initH = Math.Max(16, (int)Math.Round(initW / _watermarkAspectRatio));
            if (initH > (int)Math.Round(_imageHeight * 0.6))
            {
                initH = Math.Max(16, (int)Math.Round(_imageHeight * 0.6));
                initW = Math.Clamp((int)Math.Round(initH * _watermarkAspectRatio), 16, _imageWidth);
            }

            int posX;
            int posY;
            if (centerInViewport && !fitToWindowToolStripMenuItem.Checked)
            {
                int visCenterX = (int)Math.Round((-panel1.AutoScrollPosition.X + panel1.ClientSize.Width / 2.0) / _zoomFactor);
                int visCenterY = (int)Math.Round((-panel1.AutoScrollPosition.Y + panel1.ClientSize.Height / 2.0) / _zoomFactor);
                posX = visCenterX - initW / 2;
                posY = visCenterY - initH / 2;
            }
            else
            {
                posX = (_imageWidth - initW) / 2;
                posY = (_imageHeight - initH) / 2;
            }

            _watermarkImageRect = new Rectangle(posX, posY, initW, initH);
            ClampWatermarkRect();
            return true;
        }

        private void watermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || Globals.myImage == null || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select Watermark Image",
                Filter = ImageFormatCatalog.OpenFileDialogFilter,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            ClearActiveOverlay();

            try
            {
                LoadWatermarkFileIntoState(openFileDialog.FileName, centerInViewport: true);

                // Default opacity directly from the user's Settings preference
                _watermarkOpacity = Math.Clamp(Globals.watermarkOpacity, 5, 100);
                _isWatermarkPreviewActive = true;

                var toolbar = new ToolStrip
                {
                    Dock = DockStyle.Top,
                    GripStyle = ToolStripGripStyle.Hidden
                };

                var applyFont = new Font(Font, FontStyle.Bold);
                toolbar.Disposed += (s, args) => applyFont.Dispose();

                var applyButton = new ToolStripButton("Apply Watermark")
                {
                    Tag = "Primary",
                    ForeColor = Color.White,
                    Font = applyFont
                };

                var posCombo = new ToolStripComboBox
                {
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    AutoSize = false,
                    Width = 108,
                    ToolTipText = "Snap watermark to preset position"
                };
                posCombo.Items.AddRange(CaptionRenderer.PositionPresets);
                posCombo.SelectedIndex = 0;
                posCombo.SelectedIndexChanged += (s, args) =>
                {
                    if (posCombo.SelectedItem is string preset)
                        ApplyWatermarkPositionPreset(preset);
                };

                var decSizeBtn = new ToolStripButton("−")
                {
                    ToolTipText = "Decrease watermark size (press [ key)"
                };
                decSizeBtn.Click += (s, args) => ScaleWatermarkByPercent(-5);

                _watermarkSizeCombo = new ToolStripComboBox
                {
                    AutoSize = false,
                    Width = 62,
                    ToolTipText = "Watermark width as % of image width (3% - 100%). Press [ or ] or drag corners to resize"
                };
                _watermarkSizeCombo.Items.AddRange(new object[] { "5%", "10%", "15%", "20%", "25%", "35%", "50%", "75%", "100%" });

                void ApplySizeCombo()
                {
                    if (int.TryParse(_watermarkSizeCombo.Text.Trim().TrimEnd('%'), out int parsed) && parsed >= 3 && parsed <= 100)
                        SetWatermarkSizePercent(parsed);
                    else
                        SyncWatermarkToolbarReadout();
                }
                _watermarkSizeCombo.SelectedIndexChanged += (s, args) => ApplySizeCombo();
                _watermarkSizeCombo.LostFocus += (s, args) => ApplySizeCombo();
                _watermarkSizeCombo.KeyDown += (s, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        ApplySizeCombo();
                        args.SuppressKeyPress = true;
                    }
                };

                var incSizeBtn = new ToolStripButton("+")
                {
                    ToolTipText = "Increase watermark size (press ] key)"
                };
                incSizeBtn.Click += (s, args) => ScaleWatermarkByPercent(+5);

                _watermarkOpacityCombo = new ToolStripComboBox
                {
                    AutoSize = false,
                    Width = 62,
                    ToolTipText = "Watermark visibility / opacity (10% = faint, 100% = fully solid)"
                };
                _watermarkOpacityCombo.Items.AddRange(new object[] { "15%", "25%", "40%", "50%", "65%", "75%", "85%", "100%" });
                _watermarkOpacityCombo.Text = $"{_watermarkOpacity}%";

                void ApplyOpacityCombo()
                {
                    if (int.TryParse(_watermarkOpacityCombo.Text.Trim().TrimEnd('%'), out int parsed) && parsed >= 5 && parsed <= 100)
                    {
                        _watermarkOpacity = parsed;
                        _watermarkOpacityCombo.Text = $"{_watermarkOpacity}%";
                        imageDisplayBox.Invalidate();
                    }
                    else
                    {
                        _watermarkOpacityCombo.Text = $"{_watermarkOpacity}%";
                    }
                }
                _watermarkOpacityCombo.SelectedIndexChanged += (s, args) => ApplyOpacityCombo();
                _watermarkOpacityCombo.LostFocus += (s, args) => ApplyOpacityCombo();
                _watermarkOpacityCombo.KeyDown += (s, args) =>
                {
                    if (args.KeyCode == Keys.Enter)
                    {
                        ApplyOpacityCombo();
                        args.SuppressKeyPress = true;
                    }
                };

                var changeImageBtn = new ToolStripButton("Change Image...")
                {
                    ToolTipText = "Choose a different watermark image"
                };
                changeImageBtn.Click += (s, args) =>
                {
                    using var dlg = new OpenFileDialog
                    {
                        Title = "Select Watermark Image",
                        Filter = ImageFormatCatalog.OpenFileDialogFilter,
                        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
                    };
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        try
                        {
                            LoadWatermarkFileIntoState(dlg.FileName, centerInViewport: true);
                            SyncWatermarkToolbarReadout();
                            imageDisplayBox.Invalidate();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Could not load watermark image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                };

                var cancelButton = new ToolStripButton("Cancel");
                cancelButton.Click += (s, args) => ClearActiveOverlay();

                _watermarkStatusLabel = new ToolStripLabel
                {
                    Alignment = ToolStripItemAlignment.Right,
                    ForeColor = ModernTheme.TextSecondary,
                    Tag = "PreserveColors"
                };

                applyButton.Click += async (s, args) =>
                {
                    if (_isBusy || _activeWatermarkImage == null || Globals.myImage == null)
                        return;

                    Rectangle targetRect = _watermarkImageRect;
                    double alphaFactor = Math.Clamp(_watermarkOpacity / 100.0, 0.05, 1.0);

                    SetBusy(true, "Applying watermark...");
                    try
                    {
                        PushUndoState();
                        var img = Globals.myImage;
                        var wmSource = (MagickImage)_activeWatermarkImage.Clone();
                        var proxy = await Task.Run(() =>
                        {
                            using (wmSource)
                            {
                                wmSource.Resize(new MagickGeometry((uint)targetRect.Width, (uint)targetRect.Height) { IgnoreAspectRatio = true });
                                if (alphaFactor < 0.999)
                                {
                                    wmSource.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaFactor);
                                }
                                img.Composite(wmSource, targetRect.X, targetRect.Y, CompositeOperator.Over);
                                return ImagePerformanceHelpers.CreateDisplayBitmap(img);
                            }
                        });

                        if (IsDisposed)
                        {
                            proxy?.Dispose();
                            return;
                        }

                        ClearActiveOverlay();
                        RefreshFromMagickImage(prebuiltDisplayBitmap: proxy);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error applying watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        SetBusy(false);
                    }
                };

                toolbar.Items.Add(applyButton);
                toolbar.Items.Add(new ToolStripSeparator());
                toolbar.Items.Add(new ToolStripLabel("Position:"));
                toolbar.Items.Add(posCombo);
                toolbar.Items.Add(new ToolStripLabel("Size:"));
                toolbar.Items.Add(decSizeBtn);
                toolbar.Items.Add(_watermarkSizeCombo);
                toolbar.Items.Add(incSizeBtn);
                toolbar.Items.Add(new ToolStripLabel("Opacity:"));
                toolbar.Items.Add(_watermarkOpacityCombo);
                toolbar.Items.Add(changeImageBtn);
                toolbar.Items.Add(new ToolStripSeparator());
                toolbar.Items.Add(cancelButton);
                toolbar.Items.Add(_watermarkStatusLabel);

                _activeOverlayToolbar = toolbar;
                AttachOverlayToolbar(toolbar);
                SyncWatermarkToolbarReadout();
                imageDisplayBox.Invalidate();
            }
            catch (Exception ex)
            {
                ClearActiveOverlay();
                MessageBox.Show($"An error occurred while loading the watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AttachOverlayToolbar(ToolStrip toolbar)
        {
            ModernTheme.StyleToolStrip(toolbar);
            Controls.Add(toolbar);
            // Dock order in WinForms is back-to-front: menuStrip1 (top) -> toolbar (below menu) -> _statusStrip (bottom) -> panel1 (fill)
            toolbar.SendToBack();
            menuStrip1.SendToBack();
            _statusStrip?.SendToBack();
            panel1.BringToFront();
        }

        private void RebuildCaptionPreview(bool centerInViewport = false)
        {
            if (!_isCaptionPreviewActive || _activeOverlayFont == null || string.IsNullOrEmpty(_captionText) || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            var oldMagick = _captionMagickImage;
            var oldBitmap = _captionPreviewBitmap;

            _captionMagickImage = CaptionRenderer.RenderCaption(_captionText, _activeOverlayFont, _captionColor, Globals.watermarkOpacity);
            _captionPreviewBitmap = _captionMagickImage.ToBitmap();

            oldBitmap?.Dispose();
            oldMagick?.Dispose();

            if (centerInViewport)
            {
                if (fitToWindowToolStripMenuItem.Checked)
                {
                    _captionImageLocation = new Point(
                        (_imageWidth - _captionPreviewBitmap.Width) / 2,
                        (_imageHeight - _captionPreviewBitmap.Height) / 2);
                }
                else
                {
                    int visibleCenterX = (int)Math.Round((-panel1.AutoScrollPosition.X + panel1.ClientSize.Width / 2.0) / _zoomFactor);
                    int visibleCenterY = (int)Math.Round((-panel1.AutoScrollPosition.Y + panel1.ClientSize.Height / 2.0) / _zoomFactor);
                    _captionImageLocation = new Point(
                        visibleCenterX - (_captionPreviewBitmap.Width / 2),
                        visibleCenterY - (_captionPreviewBitmap.Height / 2));
                }
            }

            ClampCaptionLocation();
            imageDisplayBox.Invalidate();
        }

        private void ApplyCaptionPositionPreset(string preset)
        {
            if (!_isCaptionPreviewActive || _imageWidth <= 0 || _imageHeight <= 0 || _captionPreviewBitmap == null)
                return;

            _captionImageLocation = CaptionRenderer.CalculatePresetPosition(
                _imageWidth,
                _imageHeight,
                _captionPreviewBitmap.Width,
                _captionPreviewBitmap.Height,
                preset);

            UpdateCaptionPositionLabel();
            imageDisplayBox.Invalidate();
        }

        private void textWatermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isBusy || Globals.myImage == null || _imageWidth <= 0 || _imageHeight <= 0)
                return;

            ClearActiveOverlay();

            // Default font and colour come from Settings (bCaptionFont / bCaptionColor) without mutating them on override
            var settings = Properties.Settings.Default;
            Font defaultFont = settings.WatermarkFont ?? Globals.waterMarkFont ?? new Font("Arial", 8.25f);
            Color defaultColor = !settings.CaptionColor.IsEmpty
                ? settings.CaptionColor
                : Globals.MagickColorToColor(Globals.captionColor);

            var imgSize = new Size((int)Globals.myImage.Width, (int)Globals.myImage.Height);
            using var captionDialog = new CaptionForm(defaultFont, defaultColor, imgSize);
            if (captionDialog.ShowDialog(this) != DialogResult.OK)
                return;

            _captionText = captionDialog.CaptionText;
            _activeOverlayFont = captionDialog.SelectedFont;
            _captionColor = captionDialog.SelectedColor;
            _isCaptionPreviewActive = true;

            var toolbar = new ToolStrip
            {
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden
            };

            var applyFont = new Font(Font, FontStyle.Bold);
            toolbar.Disposed += (s, args) => applyFont.Dispose();

            var applyButton = new ToolStripButton("Apply Caption")
            {
                Tag = "Primary",
                ForeColor = Color.White,
                Font = applyFont
            };

            var posCombo = new ToolStripComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                AutoSize = false,
                Width = 105,
                ToolTipText = "Snap caption to preset position"
            };
            posCombo.Items.AddRange(CaptionRenderer.PositionPresets);
            posCombo.SelectedIndex = 0;

            var editTextButton = new ToolStripButton("Edit Text...");

            var fontButton = new ToolStripButton($"Font: {_activeOverlayFont.Name}");

            var sizeCombo = new ToolStripComboBox
            {
                AutoSize = false,
                Width = 65,
                ToolTipText = "Font Size (pt)"
            };
            sizeCombo.Items.AddRange(new object[] { "12", "16", "20", "24", "32", "40", "48", "64", "72", "96", "120", "160", "200" });
            sizeCombo.Text = _activeOverlayFont.Size.ToString("0.#");

            var colorButton = new ToolStripButton("Colour")
            {
                Tag = "PreserveColors",
                BackColor = _captionColor,
                ForeColor = ModernTheme.GetContrastingTextColor(_captionColor)
            };

            var cancelButton = new ToolStripButton("Cancel");

            _captionPositionLabel = new ToolStripLabel
            {
                Alignment = ToolStripItemAlignment.Right,
                ForeColor = ModernTheme.TextSecondary,
                Tag = "PreserveColors"
            };

            void UpdateColorButtonAppearance()
            {
                colorButton.BackColor = _captionColor;
                double lum = (0.299 * _captionColor.R + 0.587 * _captionColor.G + 0.114 * _captionColor.B) / 255.0;
                colorButton.ForeColor = lum > 0.5 ? Color.Black : Color.White;
            }

            void UpdateCaptionFont(Font newFont)
            {
                var oldFont = _activeOverlayFont;
                _activeOverlayFont = newFont;
                fontButton.Text = $"Font: {_activeOverlayFont.Name}";
                sizeCombo.Text = _activeOverlayFont.Size.ToString("0.#");
                oldFont?.Dispose();
                RebuildCaptionPreview();
            }

            posCombo.SelectedIndexChanged += (s, args) =>
            {
                if (posCombo.SelectedItem is string preset)
                {
                    ApplyCaptionPositionPreset(preset);
                }
            };

            editTextButton.Click += (s, args) =>
            {
                using var editDlg = new CaptionForm(_activeOverlayFont, _captionColor, imgSize, _captionText);
                if (editDlg.ShowDialog(this) == DialogResult.OK)
                {
                    _captionText = editDlg.CaptionText;
                    _captionColor = editDlg.SelectedColor;
                    UpdateColorButtonAppearance();
                    UpdateCaptionFont(editDlg.SelectedFont);
                }
            };

            fontButton.Click += (s, args) =>
            {
                using var fontDialog = new FontDialog { Font = _activeOverlayFont };
                if (fontDialog.ShowDialog(this) == DialogResult.OK)
                {
                    UpdateCaptionFont((Font)fontDialog.Font.Clone());
                }
            };

            void ApplySizeFromCombo()
            {
                if (float.TryParse(sizeCombo.Text.Trim(), out float newSize) && newSize >= 1f && newSize <= 500f)
                {
                    if (Math.Abs(newSize - _activeOverlayFont.Size) > 0.05f)
                    {
                        UpdateCaptionFont(new Font(_activeOverlayFont.FontFamily, newSize, _activeOverlayFont.Style));
                    }
                }
            }
            sizeCombo.SelectedIndexChanged += (s, args) => ApplySizeFromCombo();
            sizeCombo.LostFocus += (s, args) => ApplySizeFromCombo();
            sizeCombo.KeyDown += (s, args) =>
            {
                if (args.KeyCode == Keys.Enter)
                {
                    ApplySizeFromCombo();
                    args.SuppressKeyPress = true;
                }
            };

            colorButton.Click += (s, args) =>
            {
                using var colorDialog = new ColorDialog { Color = _captionColor, FullOpen = true };
                if (colorDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _captionColor = colorDialog.Color;
                    UpdateColorButtonAppearance();
                    RebuildCaptionPreview();
                }
            };

            applyButton.Click += (s, args) =>
            {
                try
                {
                    if (_captionMagickImage == null)
                    {
                        RebuildCaptionPreview();
                    }

                    PushUndoState();
                    Globals.myImage.Composite(_captionMagickImage, _captionImageLocation.X, _captionImageLocation.Y, CompositeOperator.Over);

                    ClearActiveOverlay();
                    RefreshFromMagickImage();
                    MessageBox.Show("Caption applied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error applying caption: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            cancelButton.Click += (s, args) => ClearActiveOverlay();

            toolbar.Items.Add(applyButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(new ToolStripLabel("Position:"));
            toolbar.Items.Add(posCombo);
            toolbar.Items.Add(editTextButton);
            toolbar.Items.Add(fontButton);
            toolbar.Items.Add(new ToolStripLabel("Size:"));
            toolbar.Items.Add(sizeCombo);
            toolbar.Items.Add(colorButton);
            toolbar.Items.Add(new ToolStripSeparator());
            toolbar.Items.Add(cancelButton);
            toolbar.Items.Add(_captionPositionLabel);

            _activeOverlayToolbar = toolbar;
            AttachOverlayToolbar(toolbar);

            // Render the exact Magick.NET caption preview centered in the visible view
            RebuildCaptionPreview(centerInViewport: true);
        }

        private void cropToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var cropForm = new CropForm();
            cropForm.ShowDialog(this);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (fitToWindowToolStripMenuItem.Checked && imageDisplayBox != null)
            {
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
            }

            if (_isCaptionPreviewActive || _isWatermarkPreviewActive)
            {
                imageDisplayBox?.Invalidate();
            }
        }

        private async void oCRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            string ocrDataPath = Globals.ocrDataPath;
            string ocrLang = string.IsNullOrWhiteSpace(Globals.ocrLang) ? "eng" : Globals.ocrLang;

            if (string.IsNullOrWhiteSpace(ocrDataPath) || !Directory.Exists(ocrDataPath))
            {
                MessageBox.Show("Tesseract OCR training data path is not configured or does not exist. Please check Settings.", "OCR Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string trainedDataFile = Path.Combine(ocrDataPath, $"{ocrLang}.traineddata");
            if (!File.Exists(trainedDataFile))
            {
                MessageBox.Show($"Missing Tesseract training data file:\n{trainedDataFile}", "OCR Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            oCRToolStripMenuItem.Enabled = false;
            Cursor = Cursors.WaitCursor;

            try
            {
                using var ocrImage = Globals.myImage.Clone();

                string text = await Task.Run(() =>
                {
                    ocrImage.Grayscale();
                    ocrImage.Format = MagickFormat.Png;

                    // Upscale small images for better OCR clarity while capping max size to avoid excessive memory usage
                    const uint maxOcrDimension = 4000;
                    uint longestEdge = Math.Max(ocrImage.Width, ocrImage.Height);
                    if (longestEdge > 0 && longestEdge < maxOcrDimension)
                    {
                        double scale = Math.Min(4.0, (double)maxOcrDimension / longestEdge);
                        if (scale > 1.05)
                        {
                            ocrImage.Resize(
                                (uint)Math.Round(ocrImage.Width * scale),
                                (uint)Math.Round(ocrImage.Height * scale));
                        }
                    }

                    ocrImage.Deskew(new Percentage(40));
                    ocrImage.Sharpen();
                    ocrImage.Despeckle();
                    ocrImage.ContrastStretch(new Percentage(5), new Percentage(95));
                    ocrImage.Normalize();

                    byte[] imageBytes = ocrImage.ToByteArray(MagickFormat.Png);

                    using var engine = new Tesseract.TesseractEngine(ocrDataPath, ocrLang, Tesseract.EngineMode.LstmOnly);
                    engine.SetVariable("tessedit_char_whitelist", "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ .,&-'/\"()/;");
                    engine.SetVariable("preserve_interword_spaces", "1");
                    engine.SetVariable("user_defined_dpi", "300");
                    engine.DefaultPageSegMode = Tesseract.PageSegMode.Auto;

                    using var img = Tesseract.Pix.LoadFromMemory(imageBytes);
                    using var page = engine.Process(img);
                    return page.GetText();
                });

                if (string.IsNullOrWhiteSpace(text))
                {
                    MessageBox.Show("No text was detected in the image.", "OCR Result", MessageBoxButtons.OK, MessageBoxIcon.None);
                    return;
                }

                using var textForm = new Form
                {
                    Text = "OCR Result",
                    Size = new Size(640, 440),
                    StartPosition = FormStartPosition.CenterParent,
                    Padding = new Padding(12)
                };
                using var font = new Font("Consolas", 10);
                var textBox = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Both,
                    Text = text,
                    Font = font
                };
                var copyButton = new Button
                {
                    Text = "Copy to Clipboard",
                    Dock = DockStyle.Bottom,
                    Height = 36
                };
                copyButton.Click += (s, args) =>
                {
                    if (!string.IsNullOrEmpty(textBox.Text))
                    {
                        Clipboard.SetText(textBox.Text);
                    }
                };

                textForm.Controls.Add(textBox);
                textForm.Controls.Add(copyButton);
                ModernTheme.Apply(textForm, copyButton);
                textForm.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during OCR: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                oCRToolStripMenuItem.Enabled = Globals.OCREnabled;
            }
        }

        public void SetOCRMenuItemState(bool isEnabled)
        {
            if (oCRToolStripMenuItem != null)
            {
                oCRToolStripMenuItem.Enabled = isEnabled;
            }
        }
    }
}
