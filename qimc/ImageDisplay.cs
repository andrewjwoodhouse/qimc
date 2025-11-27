using ImageMagick;
using ImageMagick.Drawing;
using InfoBox;
using System.Drawing.Imaging;
using System.Drawing.Text;
using Tesseract;

namespace qimc
{
    public partial class ImageDisplay : Form
    {
        private int originalWidth;
        private int originalHeight;
        private int initialWindowWidth;
        private int initialWindowHeight;
        private bool isPanning = false;
        private Point panStartPoint;
        private Point panStartScroll;
        private Point lastPanScreenPoint;
        
        public ImageDisplay()
        {
            InitializeComponent();
            fitToWindowToolStripMenuItem.CheckOnClick = true;

            // Initialize OCR settings
            Globals.ocrDataPath = Properties.Settings.Default.OCRDataPath;
            Globals.OCREnabled = Properties.Settings.Default.OCREnabled;

            // Ensure OCR menu item state matches the settings
            SetOCRMenuItemState(Globals.OCREnabled);

            Globals.myImage.AutoOrient();
            imageDisplayBox.MouseDown += imageDisplayBox_MouseDown;
            imageDisplayBox.MouseEnter += imageDisplayBox_MouseEnter;
            imageDisplayBox.MouseLeave += imageDisplayBox_MouseLeave;
            imageDisplayBox.MouseWheel += ImageDisplayBox_MouseWheelZoom;
            imageDisplayBox.MouseMove += imageDisplayBox_MouseMove;
            imageDisplayBox.MouseUp += imageDisplayBox_MouseUp;
            imageDisplayBox.Focus();
        }

        private void imageDisplayBox_MouseEnter(object sender, EventArgs e)
        {
            if (!fitToWindowToolStripMenuItem.Checked)
                imageDisplayBox.Cursor = Cursors.Cross;
            else
                imageDisplayBox.Cursor = Cursors.Default;
        }

        private void imageDisplayBox_MouseLeave(object sender, EventArgs e)
        {
            imageDisplayBox.Cursor = Cursors.Default;
        }

        private void ResetImageToOriginalSize()
        {
            if (Globals.myImage == null) return;
            var bmp = Globals.myImage.ToBitmap();
            imageDisplayBox.Image = bmp;
            imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;

            int widthDiff = Width - ClientSize.Width;
            int heightDiff = Height - ClientSize.Height;
            Width = bmp.Width + widthDiff;
            Height = bmp.Height + heightDiff;
        }

        private void ImageDisplayBox_MouseWheelZoom(object sender, MouseEventArgs e)
        {
            if (fitToWindowToolStripMenuItem.Checked) return;
            ZoomImage(e.Delta > 0 ? 1.1 : 0.9);
            ((HandledMouseEventArgs)e).Handled = true;
        }

        private void ImageDisplay_Load(object sender, EventArgs e)
        {
            var bmp = Globals.myImage.ToBitmap();
            imageDisplayBox.Image = bmp;
            originalHeight = bmp.Height;
            originalWidth = bmp.Width;

            if (fitToWindowToolStripMenuItem.Checked)
            {
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                SizeGripStyle = SizeGripStyle.Hide;
                WindowState = FormWindowState.Maximized;
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.Anchor = AnchorStyles.None;
            }
            else
            {
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                int widthDiff = Width - ClientSize.Width;
                int heightDiff = Height - ClientSize.Height;
                Width = bmp.Width + widthDiff;
                Height = bmp.Height + heightDiff;
                CenterToScreen();
            }
            // Store the initial window size after first layout
            initialWindowWidth = Width;
            initialWindowHeight = Height;
            SizeGripStyle = SizeGripStyle.Show;
        }

        private void jPEGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Jpeg;
            Globals.myImage.Quality = Properties.Settings.Default.JpegQuality;
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void pNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Png;
            saveFileDialog1.Filter = "PNG Files|*.PNG";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void tIFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Tiff;
            saveFileDialog1.Filter = "TIFF Files|*.TIF";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void gIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Gif;
            saveFileDialog1.Filter = "GIF Files|*.GIF";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void bMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Bmp;
            saveFileDialog1.Filter = "Bitmap Files|*.BMP";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void convertToGreyscaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Grayscale();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void quantizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            var qSettings = new QuantizeSettings { Colors = Globals.myQuantizeColors };
            Globals.myImage.Quantize(qSettings);
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void eXIFDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var myExifData = Globals.myImage.GetExifProfile();
            if (myExifData == null)
            {
                MessageBox.Show("Image does not contain EXIF data");
            }
            else
            {
                new exifViewer().Show();
            }
        }

        private void negateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Negate();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void adaptiveSharpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.AdaptiveSharpen();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void adaptiveBlurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.AdaptiveBlur();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void despeckleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Despeckle();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void embossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Emboss();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void oilPaintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Emboss();
            Globals.myImage.OilPaint();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void solarizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Solarize();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void imageDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var img = Globals.myImage;
            string filePath = Globals.originalFilename;
            string fileSizeStr = "Unknown";
            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
            {
                var fileInfo = new FileInfo(filePath);
                double sizeKB = fileInfo.Length / 1024.0;
                if (sizeKB > 1024)
                    fileSizeStr = $"{sizeKB / 1024.0:F2} MB";
                else
                    fileSizeStr = $"{sizeKB:F2} KB";
            }
            InformationBox.Show($"Width: {img.Width}\nHeight: {img.Height}\nColour Space: {img.ColorSpace}\nFormat: {img.Format}\nFile Size: {fileSizeStr}", InformationBoxSound.None);
        }

        private void gammaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ImageAdjustments().Show();
        }

        private void cMYKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.ColorSpace = ColorSpace.CMYK;
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
            InformationBox.Show("Color space changed to CMYK", InformationBoxSound.None);
        }

        private void sRGBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.ColorSpace = ColorSpace.sRGB;
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
            InformationBox.Show("Color space changed to sRGB", InformationBoxSound.None);
        }

        public void UpdatePictureBox(Image newimage)
        {
            imageDisplayBox.Image = newimage;
            imageDisplayBox.Refresh();
        }

        public MagickImage ChangeColor(MagickImage Image, Color SourceColor, Color TargetColor, int fuzz)
        {
            Cursor.Current = Cursors.WaitCursor;
            Image.ColorFuzz = new Percentage(fuzz);
            Image.Opaque(MagickColor.FromRgb(SourceColor.R, SourceColor.G, SourceColor.B), MagickColor.FromRgb(TargetColor.R, TargetColor.G, TargetColor.B));
            Cursor.Current = Cursors.Default;
            return Image;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.AutoGamma();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void rotate90ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Rotate(90);
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void rotate180ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Rotate(180);
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Globals.myImage = new MagickImage(Globals.originalFilename);
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
        }

        private void autoLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.AutoLevel();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void sepiaToneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.SepiaTone();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void deSkewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Deskew(new Percentage(Globals.mySkewPct));
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void resizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new ResizeForm().ShowDialog();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // No-op or custom painting logic if needed
        }

        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
            FormBorderStyle = FormBorderStyle.Sizable;
            SizeGripStyle = SizeGripStyle.Show;
            zoomInToolStripMenuItem.Enabled = true;
            zoomOutToolStripMenuItem.Enabled = true;
            new ImageAdjustments().Show();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new fSettings().ShowDialog();
        }

        private void wEBPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.WebP;
            saveFileDialog1.Filter = "WebP Files|*.WEBP";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void PBMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Pbm;
            saveFileDialog1.Filter = "PBM Files|*.PBM";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void ZoomImage(double scale)
        {
            if (imageDisplayBox.Image == null) return;
            var originalImage = new Bitmap(imageDisplayBox.Image);
            int newWidth = (int)(originalImage.Width * scale);
            int newHeight = (int)(originalImage.Height * scale);
            var resizedImage = new Bitmap(originalImage, new Size(newWidth, newHeight));
            imageDisplayBox.Image = resizedImage;
            imageDisplayBox.Invalidate();
            imageDisplayBox.Refresh();
        }

        private void pDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Pdf;
            saveFileDialog1.Filter = "PDF Files|*.PDF";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void aVIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = MagickFormat.Avif;
            saveFileDialog1.Filter = "AVIF Files|*.AVIF";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
                finally
                {
                    Cursor.Current = Cursors.Default;
                }
            }
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomImage(1.2);
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomImage(0.8);
        }

        private void resetZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ResetImageToOriginalSize();
        }

        private void fitToWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            Width = 1388;
            Height = 931;
            CenterToScreen();
            if (fitToWindowToolStripMenuItem.Checked)
            {
                // Fit to window: dock, zoom, not resizable
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
                FormBorderStyle = FormBorderStyle.FixedSingle;
                MaximizeBox = false;
                SizeGripStyle = SizeGripStyle.Hide;
                zoomInToolStripMenuItem.Enabled = false;
                zoomOutToolStripMenuItem.Enabled = false;
                resetZoomToolStripMenuItem.Enabled = false;
                imageDisplayBox.Image = Globals.myImage.ToBitmap();
            }
            else
            {
                // User can resize window, canvas does not scale image automatically
                imageDisplayBox.Dock = DockStyle.None;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                FormBorderStyle = FormBorderStyle.Sizable;
                MaximizeBox = true;
                SizeGripStyle = SizeGripStyle.Show;
                zoomInToolStripMenuItem.Enabled = true;
                zoomOutToolStripMenuItem.Enabled = true;
                resetZoomToolStripMenuItem.Enabled = true;
                imageDisplayBox.Image = Globals.myImage.ToBitmap();
            }
        }

        private void imageDisplayBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && !fitToWindowToolStripMenuItem.Checked && imageDisplayBox.SizeMode == PictureBoxSizeMode.AutoSize)
            {
                var container = imageDisplayBox.Parent;
                if (container is ScrollableControl scrollable && (imageDisplayBox.Width > container.Width || imageDisplayBox.Height > container.Height))
                {
                    isPanning = true;
                    panStartPoint = e.Location;
                    panStartScroll = new Point(-scrollable.AutoScrollPosition.X, -scrollable.AutoScrollPosition.Y);
                    lastPanScreenPoint = imageDisplayBox.PointToScreen(e.Location);
                    imageDisplayBox.Cursor = Cursors.Cross;
                }
            }
            else if (e.Button == MouseButtons.Right && imageDisplayBox.Image != null)
            {
                using var bitmap = new Bitmap(imageDisplayBox.Image);
                if (e.X < bitmap.Width && e.Y < bitmap.Height)
                {
                    Color pixelColor = bitmap.GetPixel(e.X, e.Y);
                    if (Application.OpenForms["ImageAdjustments"] is ImageAdjustments imageAdjustments)
                    {
                        imageAdjustments.SetSourceColor(pixelColor);
                    }
                }
            }
        }

        private void imageDisplayBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning && imageDisplayBox.Parent is ScrollableControl scrollable)
            {
                Point currentScreenPoint = imageDisplayBox.PointToScreen(e.Location);
                int dx = currentScreenPoint.X - lastPanScreenPoint.X;
                int dy = currentScreenPoint.Y - lastPanScreenPoint.Y;
                int newScrollX = -scrollable.AutoScrollPosition.X - dx;
                int newScrollY = -scrollable.AutoScrollPosition.Y - dy;
                lastPanScreenPoint = currentScreenPoint;
                // Use BeginInvoke for smoother UI update
                scrollable.BeginInvoke(new Action(() =>
                {
                    scrollable.AutoScrollPosition = new Point(newScrollX, newScrollY);
                }));
            }
        }

        private void imageDisplayBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (isPanning && e.Button == MouseButtons.Left)
            {
                isPanning = false;
                imageDisplayBox.Cursor = Cursors.Default;
            }
        }

        private void watermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var openFileDialog = new OpenFileDialog
            {
                Title = "Select Watermark Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var watermark = new MagickImage(openFileDialog.FileName);
                    if (!watermark.HasAlpha)
                        watermark.Alpha(AlphaOption.Set);

                    var watermarkOverlay = new PictureBox
                    {
                        Image = watermark.ToBitmap(),
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        Size = new Size(150, 150),
                        BackColor = Color.Transparent,
                        Cursor = Cursors.SizeAll,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    // Ensure "Fit to Window" is unchecked
                    if (fitToWindowToolStripMenuItem.Checked)
                    {
                        fitToWindowToolStripMenuItem.Checked = false;
                        // User can resize window, canvas does not scale image automatically
                        imageDisplayBox.Dock = DockStyle.None;
                        imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                        FormBorderStyle = FormBorderStyle.Sizable;
                        MaximizeBox = true;
                        SizeGripStyle = SizeGripStyle.Show;
                        zoomInToolStripMenuItem.Enabled = true;
                        zoomOutToolStripMenuItem.Enabled = true;
                        resetZoomToolStripMenuItem.Enabled = true;
                        imageDisplayBox.Image = Globals.myImage.ToBitmap();
                    }
                    imageDisplayBox.Controls.Add(watermarkOverlay);

                    // Enable dragging for the watermark overlay
                    Point dragStart = Point.Empty;
                    watermarkOverlay.MouseDown += (s, args) =>
                    {
                        if (args.Button == MouseButtons.Left)
                        {
                            dragStart = args.Location;
                        }
                    };
                    watermarkOverlay.MouseMove += (s, args) =>
                    {
                        if (args.Button == MouseButtons.Left)
                        {
                            watermarkOverlay.Left += args.X - dragStart.X;
                            watermarkOverlay.Top += args.Y - dragStart.Y;
                        }
                    };

                    var adjustmentsToolbar = new ToolStrip
                    {
                        Dock = DockStyle.Top,
                        GripStyle = ToolStripGripStyle.Hidden,
                        BackColor = Color.LightGray
                    };

                    // Add Apply Watermark button
                    var applyButton = new ToolStripButton("Apply Watermark")
                    {
                        ForeColor = Color.Black,
                        BackColor = Color.White
                    };
                    applyButton.Click += (s, args) =>
                    {
                        try
                        {
                            var overlayPosition = watermarkOverlay.Location;

                            // Adjust position based on the actual image scaling and offsets
                            var image = imageDisplayBox.Image;
                            if (image != null)
                            {
                                double scaleX = (double)Globals.myImage.Width / imageDisplayBox.ClientSize.Width;
                                double scaleY = (double)Globals.myImage.Height / imageDisplayBox.ClientSize.Height;
                                double scale = Math.Min(scaleX, scaleY);

                                int offsetX = (int)((imageDisplayBox.ClientSize.Width - (Globals.myImage.Width / scale)) / 2);
                                int offsetY = (int)((imageDisplayBox.ClientSize.Height - (Globals.myImage.Height / scale)) / 2);

                                overlayPosition.X = (int)((overlayPosition.X - offsetX) * scale);
                                overlayPosition.Y = (int)((overlayPosition.Y - offsetY) * scale);
                            }

                            using var ms = new MemoryStream();
                            watermark.ToBitmap().Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            ms.Position = 0;
                            using var resizedWatermark = new MagickImage(ms.ToArray());

                            // Resize the watermark to match the displayed size
                            resizedWatermark.Resize(new MagickGeometry(
                                (uint)watermarkOverlay.Width,
                                (uint)watermarkOverlay.Height
                            ));

                            double alphaValue = 1.0 - (Globals.waterMarkTransparency / 100.0);
                            resizedWatermark.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);

                            Globals.myImage.Composite(resizedWatermark, overlayPosition.X, overlayPosition.Y, CompositeOperator.Over);

                            imageDisplayBox.Controls.Remove(watermarkOverlay);
                            Controls.Remove(adjustmentsToolbar);

                            imageDisplayBox.Image = Globals.myImage.ToBitmap();
                            MessageBox.Show("Watermark applied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.None);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error applying watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.None);
                        }
                    };
                    adjustmentsToolbar.Items.Add(applyButton);

                    // Add the toolbar to the form's controls
                    Controls.Add(adjustmentsToolbar);

                    // Ensure the toolbar is brought to the front
                    adjustmentsToolbar.BringToFront();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while applying the watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Helper method to rotate an image
        private Bitmap RotateImage(Bitmap image, float angle)
        {
            var rotatedBitmap = new Bitmap(image.Width, image.Height);
            using (var g = Graphics.FromImage(rotatedBitmap))
            {
                g.TranslateTransform(image.Width / 2, image.Height / 2);
                g.RotateTransform(angle);
                g.TranslateTransform(-image.Width / 2, -image.Height / 2);
                g.DrawImage(image, new Point(0, 0));
            }
            return rotatedBitmap;
        }

        private void textWatermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Ensure "Fit to Window" is unchecked
            if (fitToWindowToolStripMenuItem.Checked)
            {
                fitToWindowToolStripMenuItem.Checked = false;
                // User can resize window, canvas does not scale image automatically
                imageDisplayBox.Dock = DockStyle.None;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                FormBorderStyle = FormBorderStyle.Sizable;
                MaximizeBox = true;
                SizeGripStyle = SizeGripStyle.Show;
                zoomInToolStripMenuItem.Enabled = true;
                zoomOutToolStripMenuItem.Enabled = true;
                resetZoomToolStripMenuItem.Enabled = true;
                imageDisplayBox.Image = Globals.myImage.ToBitmap();
            }

            string watermarkText = Microsoft.VisualBasic.Interaction.InputBox("Enter the watermark text:", "Watermark Text", "Sample Watermark");
            if (string.IsNullOrWhiteSpace(watermarkText)) return;

            // Create a draggable label for the caption
            var captionLabel = new Label
            {
                Text = watermarkText,
                Font = Globals.waterMarkFont, // Use the global font settings
                BackColor = Color.Transparent,
                ForeColor = MagickColorToColor(Globals.captionColor), // Use the default caption color
                AutoSize = true,
                BorderStyle = BorderStyle.FixedSingle,
                Cursor = Cursors.SizeAll
            };

            // Calculate the center of the image
            var image = imageDisplayBox.Image;
            if (image != null)
            {
                int centerX = (imageDisplayBox.ClientSize.Width - captionLabel.Width) / 2;
                int centerY = (imageDisplayBox.ClientSize.Height - captionLabel.Height) / 2;
                captionLabel.Left = centerX;
                captionLabel.Top = centerY;
            }

            // Add the label to the imageDisplayBox
            imageDisplayBox.Controls.Add(captionLabel);

            // Allow the label to be draggable
            Point dragStart = Point.Empty;
            captionLabel.MouseDown += (s, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    dragStart = args.Location;
                }
            };
            captionLabel.MouseMove += (s, args) =>
            {
                if (args.Button == MouseButtons.Left)
                {
                    captionLabel.Left += args.X - dragStart.X;
                    captionLabel.Top += args.Y - dragStart.Y;
                }
            };

            // Add a toolbar for applying the caption
            var toolbar = new ToolStrip
            {
                Dock = DockStyle.Top,
                GripStyle = ToolStripGripStyle.Hidden,
                BackColor = Color.LightGray
            };

            // Add Apply Caption button
            var applyButton = new ToolStripButton("Apply Caption")
            {
                ForeColor = Color.Black,
                BackColor = Color.White
            };
            applyButton.Click += (s, args) =>
            {
                try
                {
                    // Get the position of the caption on the canvas
                    var overlayPosition = captionLabel.Location;

                    // Adjust position if the image is scaled or centered
                    if (imageDisplayBox.SizeMode == PictureBoxSizeMode.Zoom)
                    {
                        var image = imageDisplayBox.Image;
                        if (image != null)
                        {
                            double scaleX = (double)Globals.myImage.Width / imageDisplayBox.ClientSize.Width;
                            double scaleY = (double)Globals.myImage.Height / imageDisplayBox.ClientSize.Height;
                            double scale = Math.Min(scaleX, scaleY);

                            int offsetX = (int)((imageDisplayBox.ClientSize.Width - (Globals.myImage.Width / scale)) / 2);
                            int offsetY = (int)((imageDisplayBox.ClientSize.Height - (Globals.myImage.Height / scale)) / 2);

                            overlayPosition.X = (int)((overlayPosition.X - offsetX) * scale);
                            overlayPosition.Y = (int)((overlayPosition.Y - offsetY) * scale);
                        }
                    }

                    // Create a temporary image for the caption
                    using var captionImage = new MagickImage("xc:none", (uint)captionLabel.Width, (uint)captionLabel.Height);

                    // Draw the caption text onto the temporary image
                    var drawables = new Drawables()
                        .FontPointSize(captionLabel.Font.Size)
                        .Font(captionLabel.Font.Name)
                        .StrokeColor(MagickColor.FromRgb(captionLabel.ForeColor.R, captionLabel.ForeColor.G, captionLabel.ForeColor.B))
                        .FillColor(MagickColor.FromRgb(captionLabel.ForeColor.R, captionLabel.ForeColor.G, captionLabel.ForeColor.B))
                        .TextAlignment(TextAlignment.Left)
                        .Text(0, captionLabel.Font.Height, captionLabel.Text); // Adjust Y to align text properly
                    drawables.Draw(captionImage);

                    // Composite the caption onto the main image
                    Globals.myImage.Composite(captionImage, overlayPosition.X, overlayPosition.Y, CompositeOperator.Over);

                    // Remove the label and toolbar
                    imageDisplayBox.Controls.Remove(captionLabel);
                    Controls.Remove(toolbar);

                    // Refresh the image display
                    imageDisplayBox.Image = Globals.myImage.ToBitmap();
                    MessageBox.Show("Caption applied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error applying caption: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            toolbar.Items.Add(applyButton);

            // Add the toolbar to the form's controls
            Controls.Add(toolbar);

            // Ensure the toolbar is brought to the front
            toolbar.BringToFront();
        }

        private void vignetteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Apply vignette effect
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Vignette();
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;

        }

        private void cartoonifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Apply cartoonify effect (simulate with edge detection + posterize)
            Cursor.Current = Cursors.WaitCursor;
            // Clone the image to avoid destructive changes if needed
            using (var temp = Globals.myImage.Clone())
            {
                // Apply edge detection (e.g., Canny edge)
                temp.CannyEdge();
                // Posterize to reduce color count (cartoon effect)
                temp.Posterize(8);
                // Optionally blend edges with original for a cartoon look
                Globals.myImage.Composite(temp, CompositeOperator.Over);
            }
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            Cursor.Current = Cursors.Default;
        }

        private void cropToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            new CropForm().ShowDialog();
            Cursor.Current = Cursors.Default;

        }

        public void UpdateImage(MagickImage newImage)
        {
            if (imageDisplayBox != null)
            {
                imageDisplayBox.Image = newImage.ToBitmap();
            }
        }

        // Add this method to handle resizing when the window is maximized
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (fitToWindowToolStripMenuItem.Checked && imageDisplayBox != null)
            {
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
            }
        }

        private void oCRToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;

                // Clone the image to avoid modifying the original
                using var ocrImage = Globals.myImage.Clone();

                // Preprocess the image
                ocrImage.Grayscale(); // Convert to grayscale
                ocrImage.Format = MagickFormat.Png; // Ensure compatibility with Tesseract
                ocrImage.Resize(ocrImage.Width * 4, ocrImage.Height * 4); // Upscale for better text clarity
                ocrImage.Deskew(new Percentage(40)); // Deskew the image                
                ocrImage.Sharpen(); // Sharpen the image                
                ocrImage.Despeckle(); // Remove noise
                ocrImage.ContrastStretch(new Percentage(5), new Percentage(95)); // Enhance contrast
                ocrImage.Normalize(); // Normalize brightness and contrast

                // Write the preprocessed image to a memory stream
                using var ms = new MemoryStream();
                ocrImage.Write(ms);
                ms.Position = 0;

                // Initialize Tesseract engine with configuration
                using var engine = new Tesseract.TesseractEngine(Globals.ocrDataPath, "eng", Tesseract.EngineMode.LstmOnly);
                engine.SetVariable("tessedit_char_whitelist", "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ .,&-'/\"()/;"); // Limit recognized characters                                                                                                                                              
                engine.SetVariable("preserve_interword_spaces", "1"); // Preserve spaces between words
                engine.SetVariable("user_defined_dpi", "300"); // Set DPI for better accuracy
                engine.DefaultPageSegMode = Tesseract.PageSegMode.Auto; 
                

                // Perform OCR
                using var img = Tesseract.Pix.LoadFromMemory(ms.ToArray());
                using var page = engine.Process(img);
                string text = page.GetText();

                // Handle empty OCR output
                if (string.IsNullOrWhiteSpace(text))
                {
                    MessageBox.Show("No text was detected in the image.", "OCR Result", MessageBoxButtons.OK, MessageBoxIcon.None);
                    return;
                }

                // Display the OCR results in a new form
                var textForm = new Form
                {
                    Text = "OCR Result",
                    Size = new Size(600, 400),
                    StartPosition = FormStartPosition.CenterParent
                };
                var textBox = new TextBox
                {
                    Multiline = true,
                    ReadOnly = true,
                    Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Both,
                    Text = text,
                    Font = new Font("Consolas", 10),
                    BackColor = Color.White,
                    ForeColor = Color.Black
                };
                textForm.Controls.Add(textBox);
                // add a button to copy text to clipboard
                var copyButton = new Button
                {
                    Text = "Copy to Clipboard",
                    Dock = DockStyle.Bottom,
                    Height = 30
                };
                copyButton.Click += (s, args) =>
                {
                    Clipboard.SetText(textBox.Text);
                    // MessageBox.Show("Text copied to clipboard.", "Copied", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };
                textForm.Controls.Add(copyButton);

                textForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during OCR: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public void SetOCRMenuItemState(bool isEnabled)
        {
            if (oCRToolStripMenuItem != null)
            {
                oCRToolStripMenuItem.Enabled = isEnabled;
            }
        }

        // Add this helper method to convert MagickColor to System.Drawing.Color
        private Color MagickColorToColor(MagickColor magickColor)
        {
            // MagickColor uses ushort for channels, System.Drawing.Color expects byte
            return Color.FromArgb(
                (byte)Math.Min((int)magickColor.A, 255),
                (byte)Math.Min((int)magickColor.R, 255),
                (byte)Math.Min((int)magickColor.G, 255),
                (byte)Math.Min((int)magickColor.B, 255)
            );
        }

        // Helper method to get a contrasting color
        private Color GetContrastingColor(Color backgroundColor)
        {
            // Calculate the luminance of the background color
            double luminance = (0.299 * backgroundColor.R + 0.587 * backgroundColor.G + 0.114 * backgroundColor.B) / 255;

            // Return black for light backgrounds and white for dark backgrounds
            return luminance > 0.5 ? Color.Black : Color.White;
        }
    }
}

