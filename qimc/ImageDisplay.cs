using ImageMagick;
using ImageMagick.Drawing;
using InfoBox;
using System.Drawing.Drawing2D;

namespace qimc
{
    public partial class ImageDisplay : Form
    {
        private const double MinZoom = 0.1;
        private const double MaxZoom = 10.0;
        private const int MaxZoomBitmapDimension = 16384;

        private Bitmap _baseBitmap;
        private double _zoomFactor = 1.0;
        private bool _isPanning;
        private Point _lastPanScreenPoint;

        // Active watermark/caption overlay state (only one at a time)
        private Control _activeOverlayControl;
        private ToolStrip _activeOverlayToolbar;
        private MagickImage _activeWatermarkImage;
        private Font _activeOverlayFont;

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

        public Cursor ColorPickerCursor { get; set; }

        public ImageDisplay()
        {
            InitializeComponent();
            fitToWindowToolStripMenuItem.CheckOnClick = true;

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

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearActiveOverlay();

            var displayed = imageDisplayBox.Image;
            imageDisplayBox.Image = null;
            if (displayed != null && !ReferenceEquals(displayed, _baseBitmap))
            {
                displayed.Dispose();
            }

            _baseBitmap?.Dispose();
            _baseBitmap = null;

            base.OnFormClosed(e);
        }

        private void ClearActiveOverlay()
        {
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

            _isCaptionPreviewActive = false;
            _isDraggingCaption = false;
            _captionText = null;
            _captionPositionLabel = null;

            _captionPreviewBitmap?.Dispose();
            _captionPreviewBitmap = null;

            _captionMagickImage?.Dispose();
            _captionMagickImage = null;

            if (!IsDisposed && imageDisplayBox != null)
            {
                imageDisplayBox.Invalidate();
            }
        }

        private void SetPictureBoxImage(Image newImage)
        {
            var oldImage = imageDisplayBox.Image;
            imageDisplayBox.Image = newImage;

            if (oldImage != null && !ReferenceEquals(oldImage, newImage) && !ReferenceEquals(oldImage, _baseBitmap))
            {
                oldImage.Dispose();
            }
        }

        private void RefreshFromMagickImage(bool resetZoom = false)
        {
            if (Globals.myImage == null)
                return;

            var oldBase = _baseBitmap;
            var oldDisplayed = imageDisplayBox.Image;

            _baseBitmap = Globals.myImage.ToBitmap();

            if (resetZoom || fitToWindowToolStripMenuItem.Checked || Math.Abs(_zoomFactor - 1.0) < 0.001)
            {
                _zoomFactor = 1.0;
                imageDisplayBox.Image = _baseBitmap;
            }
            else
            {
                imageDisplayBox.Image = CreateScaledBitmap(_baseBitmap, _zoomFactor);
            }

            if (oldDisplayed != null && !ReferenceEquals(oldDisplayed, oldBase) && !ReferenceEquals(oldDisplayed, imageDisplayBox.Image))
            {
                oldDisplayed.Dispose();
            }
            oldBase?.Dispose();
            imageDisplayBox.Refresh();
        }

        private static Bitmap CreateScaledBitmap(Bitmap source, double zoom)
        {
            int newWidth = Math.Clamp((int)Math.Round(source.Width * zoom), 1, MaxZoomBitmapDimension);
            int newHeight = Math.Clamp((int)Math.Round(source.Height * zoom), 1, MaxZoomBitmapDimension);

            var scaled = new Bitmap(newWidth, newHeight);
            using (var g = Graphics.FromImage(scaled))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.DrawImage(source, new Rectangle(0, 0, newWidth, newHeight));
            }
            return scaled;
        }

        private void ApplyImageOperation(Action<MagickImage> operation, string successMessage = null)
        {
            if (Globals.myImage == null)
                return;

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                operation(Globals.myImage);
                RefreshFromMagickImage();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error processing image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            if (!string.IsNullOrEmpty(successMessage))
            {
                InformationBox.Show(successMessage, InformationBoxSound.None);
            }
        }

        private void SaveImageAs(MagickFormat format, string filter, bool applyJpegQuality = false)
        {
            if (Globals.myImage == null)
                return;

            saveFileDialog1.Filter = filter;
            saveFileDialog1.FileName = string.Empty;

            if (saveFileDialog1.ShowDialog(this) != DialogResult.OK)
                return;

            var previousFormat = Globals.myImage.Format;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                Globals.myImage.Format = format;
                if (applyJpegQuality)
                {
                    Globals.myImage.Quality = Properties.Settings.Default.JpegQuality;
                }
                Globals.myImage.Write(saveFileDialog1.FileName);
            }
            catch (Exception ex)
            {
                Globals.myImage.Format = previousFormat;
                MessageBox.Show($"Error saving file: {ex.Message}", "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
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
                if (_baseBitmap != null)
                {
                    SetPictureBoxImage(_baseBitmap);
                }
            }
            else
            {
                panel1.AutoScroll = true;
                imageDisplayBox.Dock = DockStyle.None;
                imageDisplayBox.Location = new Point(0, 0);
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                zoomInToolStripMenuItem.Enabled = true;
                zoomOutToolStripMenuItem.Enabled = true;
                resetZoomToolStripMenuItem.Enabled = true;
                if (_baseBitmap != null)
                {
                    SetPictureBoxImage(Math.Abs(_zoomFactor - 1.0) < 0.001
                        ? _baseBitmap
                        : CreateScaledBitmap(_baseBitmap, _zoomFactor));
                }
            }
        }

        private void ImageDisplay_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Globals.originalFilename))
            {
                Text = $"Image Display - {Path.GetFileName(Globals.originalFilename)}";
            }

            RefreshFromMagickImage(resetZoom: true);
            SetFitToWindow(fitToWindowToolStripMenuItem.Checked);
            SizeWindowToImage();

            imageDisplayBox.Focus();
        }

        private void SizeWindowToImage()
        {
            if (_baseBitmap == null)
                return;

            WindowState = FormWindowState.Normal;
            var workArea = Screen.FromControl(this).WorkingArea;

            int chromeWidth = Width - ClientSize.Width;
            int chromeHeight = (Height - ClientSize.Height) + menuStrip1.Height;

            int maxImageWidth = Math.Max(300, (int)(workArea.Width * 0.85) - chromeWidth);
            int maxImageHeight = Math.Max(200, (int)(workArea.Height * 0.85) - chromeHeight);

            double scale = Math.Min(1.0, Math.Min(
                (double)maxImageWidth / _baseBitmap.Width,
                (double)maxImageHeight / _baseBitmap.Height));

            int targetImageWidth = (int)Math.Round(_baseBitmap.Width * scale);
            int targetImageHeight = (int)Math.Round(_baseBitmap.Height * scale);

            Width = Math.Clamp(targetImageWidth + chromeWidth, MinimumSize.Width, workArea.Width);
            Height = Math.Clamp(targetImageHeight + chromeHeight, MinimumSize.Height, workArea.Height);
            CenterToScreen();
        }

        private void ResetImageToOriginalSize()
        {
            if (_baseBitmap == null)
                return;

            _zoomFactor = 1.0;
            SetPictureBoxImage(_baseBitmap);
            imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
            SizeWindowToImage();
        }

        private void ZoomImage(double factor)
        {
            if (_baseBitmap == null || fitToWindowToolStripMenuItem.Checked)
                return;

            double targetZoom = Math.Clamp(_zoomFactor * factor, MinZoom, MaxZoom);
            if (Math.Abs(targetZoom - _zoomFactor) < 0.0001)
                return;

            int newWidth = (int)Math.Round(_baseBitmap.Width * targetZoom);
            int newHeight = (int)Math.Round(_baseBitmap.Height * targetZoom);
            if (newWidth < 1 || newHeight < 1 || newWidth > MaxZoomBitmapDimension || newHeight > MaxZoomBitmapDimension)
                return;

            _zoomFactor = targetZoom;

            if (Math.Abs(_zoomFactor - 1.0) < 0.001)
            {
                SetPictureBoxImage(_baseBitmap);
            }
            else
            {
                SetPictureBoxImage(CreateScaledBitmap(_baseBitmap, _zoomFactor));
            }
            imageDisplayBox.Refresh();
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
            else if (_isCaptionPreviewActive)
            {
                imageDisplayBox.Cursor = Cursors.Cross;
            }
            else if (!fitToWindowToolStripMenuItem.Checked)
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
        }

        private RectangleF GetDisplayedImageRect()
        {
            if (_baseBitmap == null || imageDisplayBox.ClientSize.Width <= 0 || imageDisplayBox.ClientSize.Height <= 0)
                return RectangleF.Empty;

            if (imageDisplayBox.SizeMode == PictureBoxSizeMode.Zoom)
            {
                double scaleX = (double)_baseBitmap.Width / imageDisplayBox.ClientSize.Width;
                double scaleY = (double)_baseBitmap.Height / imageDisplayBox.ClientSize.Height;
                double scale = Math.Max(scaleX, scaleY);

                float displayedWidth = (float)(_baseBitmap.Width / scale);
                float displayedHeight = (float)(_baseBitmap.Height / scale);
                float offsetX = (imageDisplayBox.ClientSize.Width - displayedWidth) / 2f;
                float offsetY = (imageDisplayBox.ClientSize.Height - displayedHeight) / 2f;
                return new RectangleF(offsetX, offsetY, displayedWidth, displayedHeight);
            }
            else
            {
                return new RectangleF(0f, 0f, (float)(_baseBitmap.Width * _zoomFactor), (float)(_baseBitmap.Height * _zoomFactor));
            }
        }

        private RectangleF GetCaptionControlRect()
        {
            if (!_isCaptionPreviewActive || _captionPreviewBitmap == null || _baseBitmap == null)
                return RectangleF.Empty;

            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return RectangleF.Empty;

            float scale = dispRect.Width / _baseBitmap.Width;
            return new RectangleF(
                dispRect.X + _captionImageLocation.X * scale,
                dispRect.Y + _captionImageLocation.Y * scale,
                _captionPreviewBitmap.Width * scale,
                _captionPreviewBitmap.Height * scale);
        }

        private bool TryMapControlPointToImagePoint(Point controlPoint, out Point imagePoint, bool clampToBounds = false)
        {
            imagePoint = Point.Empty;
            if (_baseBitmap == null)
                return false;

            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return false;

            float scale = dispRect.Width / _baseBitmap.Width;
            int x = (int)Math.Floor((controlPoint.X - dispRect.X) / scale);
            int y = (int)Math.Floor((controlPoint.Y - dispRect.Y) / scale);

            if (clampToBounds)
            {
                imagePoint = new Point(
                    Math.Clamp(x, 0, Math.Max(0, _baseBitmap.Width - 1)),
                    Math.Clamp(y, 0, Math.Max(0, _baseBitmap.Height - 1)));
                return true;
            }

            if (x < 0 || y < 0 || x >= _baseBitmap.Width || y >= _baseBitmap.Height)
                return false;

            imagePoint = new Point(x, y);
            return true;
        }

        private void imageDisplayBox_Paint(object sender, PaintEventArgs e)
        {
            if (!_isCaptionPreviewActive || _captionPreviewBitmap == null || _baseBitmap == null)
                return;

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

        private void ClampCaptionLocation()
        {
            if (_baseBitmap == null || _captionPreviewBitmap == null)
                return;

            int maxX = Math.Max(0, _baseBitmap.Width - _captionPreviewBitmap.Width);
            int maxY = Math.Max(0, _baseBitmap.Height - _captionPreviewBitmap.Height);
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

            if (e.Button == MouseButtons.Left && !fitToWindowToolStripMenuItem.Checked && imageDisplayBox.SizeMode == PictureBoxSizeMode.AutoSize)
            {
                var container = imageDisplayBox.Parent;
                if (container is ScrollableControl && (imageDisplayBox.Width > container.Width || imageDisplayBox.Height > container.Height))
                {
                    _isPanning = true;
                    _lastPanScreenPoint = imageDisplayBox.PointToScreen(e.Location);
                    imageDisplayBox.Cursor = Cursors.Hand;
                }
            }
            else if (e.Button == MouseButtons.Right && _baseBitmap != null)
            {
                if (TryMapControlPointToImagePoint(e.Location, out Point imgPt))
                {
                    Color pixelColor = _baseBitmap.GetPixel(imgPt.X, imgPt.Y);
                    if (Application.OpenForms["ImageAdjustments"] is ImageAdjustments imageAdjustments)
                    {
                        imageAdjustments.SetPickedColor(pixelColor, ModifierKeys.HasFlag(Keys.Shift));
                    }
                }
            }
        }

        private void imageDisplayBox_MouseMove(object sender, MouseEventArgs e)
        {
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

        // Save As handlers
        private void jPEGToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Jpeg, "JPEG Files|*.jpg;*.jpeg", applyJpegQuality: true);
        private void pNGToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Png, "PNG Files|*.png");
        private void tIFFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Tiff, "TIFF Files|*.tif;*.tiff");
        private void gIFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Gif, "GIF Files|*.gif");
        private void bMPToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Bmp, "Bitmap Files|*.bmp");
        private void wEBPToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.WebP, "WebP Files|*.webp");
        private void PBMToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Pbm, "PBM Files|*.pbm");
        private void pDFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Pdf, "PDF Files|*.pdf");
        private void aVIFToolStripMenuItem_Click(object sender, EventArgs e) => SaveImageAs(MagickFormat.Avif, "AVIF Files|*.avif");

        // Image processing handlers
        private void convertToGreyscaleToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Grayscale());
        private void quantizeToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Quantize(new QuantizeSettings { Colors = Globals.myQuantizeColors }));
        private void negateToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Negate());
        private void adaptiveSharpenToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AdaptiveSharpen());
        private void adaptiveBlurToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AdaptiveBlur());
        private void despeckleToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Despeckle());
        private void embossToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Emboss());
        private void oilPaintToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.OilPaint());
        private void solarizeToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Solarize());
        private void toolStripMenuItem1_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AutoGamma());
        private void rotate90ToolStripMenuItem1_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Rotate(90));
        private void rotate180ToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Rotate(180));
        private void autoLevelToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.AutoLevel());
        private void sepiaToneToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.SepiaTone());
        private void deSkewToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Deskew(new Percentage(Globals.mySkewPct)));
        private void vignetteToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.Vignette());
        private void cMYKToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.ColorSpace = ColorSpace.CMYK, "Color space changed to CMYK");
        private void sRGBToolStripMenuItem_Click(object sender, EventArgs e) => ApplyImageOperation(img => img.ColorSpace = ColorSpace.sRGB, "Color space changed to sRGB");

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

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Globals.originalFilename) || !File.Exists(Globals.originalFilename))
            {
                MessageBox.Show("Original image file could not be found.", "Revert Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                var reloaded = new MagickImage(Globals.originalFilename);
                reloaded.AutoOrient();
                Globals.SetImage(reloaded);
                RefreshFromMagickImage(resetZoom: true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reloading original image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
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

            InformationBox.Show(
                $"Width: {img.Width}\nHeight: {img.Height}\nColour Space: {img.ColorSpace}\nFormat: {img.Format}\nFile Size: {fileSizeStr}",
                InformationBoxSound.None);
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
            using var resizeForm = new ResizeForm();
            resizeForm.ShowDialog(this);
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fitToWindowToolStripMenuItem.Checked)
            {
                SetFitToWindow(false);
            }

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

        private void watermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
                return;

            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select Watermark Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.webp;*.tif;*.tiff|All Files|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (openFileDialog.ShowDialog(this) != DialogResult.OK)
                return;

            ClearActiveOverlay();

            try
            {
                var watermark = new MagickImage(openFileDialog.FileName);
                if (!watermark.HasAlpha)
                {
                    watermark.Alpha(AlphaOption.Set);
                }

                _activeWatermarkImage = watermark;

                if (fitToWindowToolStripMenuItem.Checked)
                {
                    SetFitToWindow(false);
                }

                int overlayWidth = (int)Math.Clamp(Globals.waterMarkWidth * _zoomFactor, 16, Math.Max(16, imageDisplayBox.ClientSize.Width));
                int overlayHeight = (int)Math.Clamp(Globals.waterMarkHeight * _zoomFactor, 16, Math.Max(16, imageDisplayBox.ClientSize.Height));

                var watermarkOverlay = new PictureBox
                {
                    Image = watermark.ToBitmap(),
                    SizeMode = PictureBoxSizeMode.StretchImage,
                    Size = new Size(overlayWidth, overlayHeight),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.SizeAll,
                    BorderStyle = BorderStyle.FixedSingle
                };

                imageDisplayBox.Controls.Add(watermarkOverlay);
                watermarkOverlay.Left = Math.Max(0, (imageDisplayBox.ClientSize.Width - watermarkOverlay.Width) / 2);
                watermarkOverlay.Top = Math.Max(0, (imageDisplayBox.ClientSize.Height - watermarkOverlay.Height) / 2);
                EnableDragging(watermarkOverlay);

                var adjustmentsToolbar = new ToolStrip
                {
                    Dock = DockStyle.Top,
                    GripStyle = ToolStripGripStyle.Hidden,
                    BackColor = Color.LightGray
                };

                var applyButton = new ToolStripButton("Apply Watermark")
                {
                    ForeColor = Color.Black,
                    BackColor = Color.White
                };
                var cancelButton = new ToolStripButton("Cancel")
                {
                    ForeColor = Color.Black,
                    BackColor = Color.White
                };

                applyButton.Click += (s, args) =>
                {
                    try
                    {
                        if (!TryMapControlPointToImagePoint(watermarkOverlay.Location, out Point imagePos))
                        {
                            imagePos = new Point(
                                (int)Math.Round(watermarkOverlay.Left / _zoomFactor),
                                (int)Math.Round(watermarkOverlay.Top / _zoomFactor));
                        }

                        uint targetWidth = (uint)Math.Max(1, Math.Round(watermarkOverlay.Width / _zoomFactor));
                        uint targetHeight = (uint)Math.Max(1, Math.Round(watermarkOverlay.Height / _zoomFactor));

                        using var resizedWatermark = _activeWatermarkImage.Clone();
                        resizedWatermark.Resize(new MagickGeometry(targetWidth, targetHeight) { IgnoreAspectRatio = true });

                        double alphaValue = Math.Clamp(1.0 - (Globals.waterMarkTransparency / 100.0), 0.0, 1.0);
                        resizedWatermark.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);

                        Globals.myImage.Composite(resizedWatermark, imagePos.X, imagePos.Y, CompositeOperator.Over);

                        ClearActiveOverlay();
                        RefreshFromMagickImage();
                        MessageBox.Show("Watermark applied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.None);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error applying watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                cancelButton.Click += (s, args) => ClearActiveOverlay();

                adjustmentsToolbar.Items.Add(applyButton);
                adjustmentsToolbar.Items.Add(new ToolStripSeparator());
                adjustmentsToolbar.Items.Add(cancelButton);

                _activeOverlayControl = watermarkOverlay;
                _activeOverlayToolbar = adjustmentsToolbar;

                AttachOverlayToolbar(adjustmentsToolbar);
            }
            catch (Exception ex)
            {
                ClearActiveOverlay();
                MessageBox.Show($"An error occurred while loading the watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AttachOverlayToolbar(ToolStrip toolbar)
        {
            Controls.Add(toolbar);
            // Dock order in WinForms is back-to-front: menuStrip1 (top) -> toolbar (below menu) -> panel1 (fill)
            toolbar.SendToBack();
            menuStrip1.SendToBack();
            panel1.BringToFront();
        }

        private static MagickImage RenderCaptionMagickImage(string text, Font font, Color color, int transparency)
        {
            var fontStyle = font.Italic ? FontStyleType.Italic : FontStyleType.Normal;
            var fontWeight = font.Bold ? FontWeight.Bold : FontWeight.Normal;
            var magickColor = Globals.ColorToMagickColor(color);

            var metricsDrawables = new Drawables()
                .Density(96)
                .Font(font.FontFamily.Name, fontStyle, fontWeight, FontStretch.Normal)
                .FontPointSize(font.Size);
            var metrics = metricsDrawables.FontTypeMetrics(text);

            const int pad = 6;
            uint canvasWidth = (uint)Math.Max(16, (metrics != null ? Math.Ceiling(metrics.TextWidth) : font.Size * text.Length) + pad * 2);
            double measuredHeight = metrics != null
                ? Math.Max(metrics.TextHeight, metrics.Ascent + Math.Abs(metrics.Descent))
                : font.Height;
            uint canvasHeight = (uint)Math.Max(16, Math.Ceiling(measuredHeight) + pad * 2);
            double baselineY = (metrics != null && metrics.Ascent > 0 ? metrics.Ascent : font.Height * 0.8) + pad;

            var captionImage = new MagickImage(MagickColors.Transparent, canvasWidth, canvasHeight);
            captionImage.Density = new Density(96);

            var drawables = new Drawables()
                .Density(96)
                .Font(font.FontFamily.Name, fontStyle, fontWeight, FontStretch.Normal)
                .FontPointSize(font.Size)
                .StrokeColor(MagickColors.None)
                .FillColor(magickColor)
                .TextAlignment(TextAlignment.Left)
                .Text(pad, baselineY, text);
            drawables.Draw(captionImage);

            double alphaValue = Math.Clamp(1.0 - (transparency / 100.0), 0.0, 1.0);
            if (alphaValue < 1.0)
            {
                captionImage.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);
            }

            return captionImage;
        }

        private void RebuildCaptionPreview(bool centerInViewport = false)
        {
            if (!_isCaptionPreviewActive || _activeOverlayFont == null || string.IsNullOrEmpty(_captionText) || _baseBitmap == null)
                return;

            var oldMagick = _captionMagickImage;
            var oldBitmap = _captionPreviewBitmap;

            _captionMagickImage = RenderCaptionMagickImage(_captionText, _activeOverlayFont, _captionColor, Globals.waterMarkTransparency);
            _captionPreviewBitmap = _captionMagickImage.ToBitmap();

            oldBitmap?.Dispose();
            oldMagick?.Dispose();

            if (centerInViewport)
            {
                if (fitToWindowToolStripMenuItem.Checked)
                {
                    _captionImageLocation = new Point(
                        (_baseBitmap.Width - _captionPreviewBitmap.Width) / 2,
                        (_baseBitmap.Height - _captionPreviewBitmap.Height) / 2);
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
            if (!_isCaptionPreviewActive || _baseBitmap == null || _captionPreviewBitmap == null)
                return;

            int imgW = _baseBitmap.Width;
            int imgH = _baseBitmap.Height;
            int capW = _captionPreviewBitmap.Width;
            int capH = _captionPreviewBitmap.Height;
            int margin = Math.Max(12, Math.Min(imgW, imgH) / 30);

            _captionImageLocation = preset switch
            {
                "Top Left" => new Point(margin, margin),
                "Top Center" => new Point((imgW - capW) / 2, margin),
                "Top Right" => new Point(imgW - capW - margin, margin),
                "Bottom Left" => new Point(margin, imgH - capH - margin),
                "Bottom Center" => new Point((imgW - capW) / 2, imgH - capH - margin),
                "Bottom Right" => new Point(imgW - capW - margin, imgH - capH - margin),
                _ => new Point((imgW - capW) / 2, (imgH - capH) / 2)
            };

            ClampCaptionLocation();
            imageDisplayBox.Invalidate();
        }

        private void textWatermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null || _baseBitmap == null)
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
                GripStyle = ToolStripGripStyle.Hidden,
                BackColor = Color.LightGray
            };

            var applyFont = new Font(Font, FontStyle.Bold);
            toolbar.Disposed += (s, args) => applyFont.Dispose();

            var applyButton = new ToolStripButton("Apply Caption")
            {
                ForeColor = Color.White,
                BackColor = Color.FromArgb(0, 120, 215),
                Font = applyFont
            };

            var posCombo = new ToolStripComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                AutoSize = false,
                Width = 105,
                ToolTipText = "Snap caption to preset position"
            };
            posCombo.Items.AddRange(new object[]
            {
                "Center", "Top Left", "Top Center", "Top Right",
                "Bottom Left", "Bottom Center", "Bottom Right"
            });
            posCombo.SelectedIndex = 0;

            var editTextButton = new ToolStripButton("Edit Text...")
            {
                ForeColor = Color.Black,
                BackColor = Color.White
            };

            var fontButton = new ToolStripButton($"Font: {_activeOverlayFont.Name}")
            {
                ForeColor = Color.Black,
                BackColor = Color.White
            };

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
                BackColor = _captionColor,
                ForeColor = (0.299 * _captionColor.R + 0.587 * _captionColor.G + 0.114 * _captionColor.B) / 255.0 > 0.5
                    ? Color.Black
                    : Color.White
            };

            var cancelButton = new ToolStripButton("Cancel")
            {
                ForeColor = Color.Black,
                BackColor = Color.White
            };

            _captionPositionLabel = new ToolStripLabel
            {
                Alignment = ToolStripItemAlignment.Right,
                ForeColor = Color.FromArgb(40, 40, 40)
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

            if (_isCaptionPreviewActive)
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
                    Size = new Size(600, 400),
                    StartPosition = FormStartPosition.CenterParent
                };
                using var font = new Font("Consolas", 10);
                var textBox = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Both,
                    Text = text,
                    Font = font,
                    BackColor = Color.White,
                    ForeColor = Color.Black
                };
                var copyButton = new Button
                {
                    Text = "Copy to Clipboard",
                    Dock = DockStyle.Bottom,
                    Height = 30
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
