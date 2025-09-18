using ImageMagick;
using ImageMagick.Drawing;
using InfoBox;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace qimc
{
    public partial class ImageDisplay : Form
    {
        private int originalWidth;
        private int originalHeight;

        public ImageDisplay()
        {
            InitializeComponent();
            Globals.myImage.AutoOrient(); // sets image rotation as per EXIF data             
            imageDisplayBox.MouseDown += new MouseEventHandler(this.imageDisplayBox_MouseDown);            
            imageDisplayBox.MouseEnter += (s, e) => imageDisplayBox.Focus();
            imageDisplayBox.MouseWheel += ImageDisplayBox_MouseWheelZoom;
            imageDisplayBox.Focus();
        }


        // Add this method to your ImageDisplay class
        private void ResetImageToOriginalSize()
        {
            if (Globals.myImage != null)
            {
                // Reset the image in the PictureBox to the original size
                imageDisplayBox.Image = Globals.myImage.ToBitmap();
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;

                // Optionally, resize the form to fit the image
                int imgWidth = imageDisplayBox.Image.Width;
                int imgHeight = imageDisplayBox.Image.Height;
                int widthDiff = this.Width - this.ClientSize.Width;
                int heightDiff = this.Height - this.ClientSize.Height;
                this.Width = imgWidth + widthDiff;
                this.Height = imgHeight + heightDiff;
            }
        }

        private void ImageDisplayBox_MouseWheelZoom(object sender, MouseEventArgs e)
        {
            if (!fitToWindowToolStripMenuItem.Checked)
            {
                if (e.Delta > 0)
                    ZoomImage(1.1); // Zoom in
                else if (e.Delta < 0)
                    ZoomImage(0.9); // Zoom out

                // Prevent the mouse wheel event from propagating to parent controls (like scrolling)
                ((HandledMouseEventArgs)e).Handled = true;
            }
        }

        private void ImageDisplay_Load(object sender, EventArgs e)
        {
            // Ensure the image is set correctly when the form loads
            imageDisplayBox.Image = Globals.myImage.ToBitmap();
            originalHeight = Globals.myImage.ToBitmap().Height;
            originalWidth = Globals.myImage.ToBitmap().Width;

            // Set PictureBox to AutoSize so it matches the image exactly
            imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;

            // Resize the form's client area to match the image size
            int imgWidth = imageDisplayBox.Image.Width;
            int imgHeight = imageDisplayBox.Image.Height;

            // Calculate the difference between form size and client size (borders, title bar)
            int widthDiff = this.Width - this.ClientSize.Width;
            int heightDiff = this.Height - this.ClientSize.Height;

            // Set the form size so the image fits exactly, no black borders
            this.Width = imgWidth + widthDiff;
            this.Height = imgHeight + heightDiff;

            // Optionally, center the form on the screen
            this.CenterToScreen();

            // Set Fit to Window as default (if you want to allow toggling)
            fitToWindowToolStripMenuItem.Checked = false;
            this.SizeGripStyle = SizeGripStyle.Show;
        }

        private void jPEGToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Globals.myImage.Format = ImageMagick.MagickFormat.Jpeg;
            Globals.myImage.Quality = Properties.Settings.Default.JpegQuality;
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Cursor.Current = Cursors.WaitCursor;
                    Globals.myImage.Write(Globals.outFile);


                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }

            }
            Cursor.Current = Cursors.Default;

        }

        private void pNGToolStripMenuItem_Click(object sender, EventArgs e)
        {

            Globals.myImage.Format = ImageMagick.MagickFormat.Png;
            saveFileDialog1.Filter = "PNG Files|*.PNG";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }

            }
            Cursor.Current = Cursors.Default;


        }

        private void tIFFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Tiff;
            saveFileDialog1.Filter = "TIFF Files|*.TIF";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;
                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }

            }
            Cursor.Current = Cursors.Default;

        }

        private void gIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Gif;
            saveFileDialog1.Filter = "GIF Files|*.GIF";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }

            }
            Cursor.Current = Cursors.Default;


        }

        private void bMPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Bmp;
            saveFileDialog1.Filter = "Bitmap Files|*.BMP";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }

            }
            Cursor.Current = Cursors.Default;

        }



        private void convertToGreyscaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Grayscale();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void quantizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            QuantizeSettings qSettings = new QuantizeSettings();
            qSettings.Colors = Globals.myQuantizeColors;
            Globals.myImage.Quantize(qSettings);
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }



        private void eXIFDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // extract EXIF Data
            var myExifData = Globals.myImage.GetExifProfile();

            if (myExifData is null)
            {
                MessageBox.Show("Image does not contain EXIF data");
            }
            else
            {
                exifViewer myExif = new exifViewer();
                myExif.Show();
            }

        }

        private void negateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Negate();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;


        }

        private void adaptiveSharpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.AdaptiveSharpen();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void adaptiveBlurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.AdaptiveBlur();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void despeckleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Despeckle();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;


        }

        private void embossToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Emboss();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview

            Cursor.Current = Cursors.Default;

        }

        private void oilPaintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Emboss();
            Globals.myImage.OilPaint();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;


        }

        private void solarizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Solarize();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void imageDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string imgWidth = Globals.myImage.Width.ToString();
            string imgHeight = Globals.myImage.Height.ToString();
            string imgColorSpace = Globals.myImage.ColorSpace.ToString();
            string imgFormat = Globals.myImage.Format.ToString();

            // MessageBox.Show(String.Format("Width:{0}\nHeight:{1}\nColour Space:{2}\nFormat:{3}",imgWidth,imgHeight,imgColorSpace,imgFormat));
            InformationBox.Show(String.Format("Width:{0}\nHeight: {1}\nColour Space: {2}\nFormat: {3}", imgWidth, imgHeight, imgColorSpace, imgFormat));

        }

        private void gammaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // instantiate and show adjustments form
            ImageAdjustments iAform = new ImageAdjustments();
            iAform.Show();
            // get value of our adjustment control
            // Globals.myGammaAdjust = (int)iAform.numericUpDownGammaAdjust.Value;

        }





        private void cMYKToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.ColorSpace = ImageMagick.ColorSpace.CMYK;
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

            InformationBox.Show("Color space changed to CMYK", InformationBoxSound.None);

        }

        private void sRGBToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.ColorSpace = ImageMagick.ColorSpace.sRGB;
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

            InformationBox.Show("Color space changed to sRGB", InformationBoxSound.None);
        }

        // public method to update picturebox image, so we can use in events
        public void UpdatePictureBox(Image newimage)
        {
            //Debug.WriteLine("UpdatePictureBox method called!");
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
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void rotate90ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Rotate(90);
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void rotate180ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.Rotate(180);
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }



        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            Globals.myImage = new MagickImage(Globals.originalFilename);
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap();
        }

        private void autoLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.AutoLevel();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void sepiaToneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;

            Globals.myImage.SepiaTone();
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void deSkewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            // get Skew % from globals
            uint skewPct = Globals.mySkewPct;

            Globals.myImage.Deskew(new Percentage(skewPct));
            this.imageDisplayBox.Image = Globals.myImage.ToBitmap(); // reload preview
            Cursor.Current = Cursors.Default;

        }

        private void resizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ResizeForm rs = new ResizeForm();
            rs.ShowDialog();
        }







        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // reset scrollbars in case the window geometry has changed or the user has scrolled
            // panel1.VerticalScroll.Value = 0;
        }



        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // set zoom to display whole image otherwise color select won't work
            imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.SizeGripStyle = SizeGripStyle.Show;
            fitToWindowToolStripMenuItem.Checked = false;
            // grey out other zoom options as they are not applicable
            zoomInToolStripMenuItem.Enabled = true;
            zoomOutToolStripMenuItem.Enabled = true;


            // instantiate and show adjustments form
            ImageAdjustments iAform = new ImageAdjustments();
            iAform.Show();
            // get value of our adjustment control
            // Globals.myGammaAdjust = (int)iAform.numericUpDownGammaAdjust.Value;
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fSettings fSettings = new fSettings();
            fSettings.ShowDialog();
        }



        private void wEBPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.WebP;
            saveFileDialog1.Filter = "WebP Files|*.WEBP";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
            }
        }

        private void PBMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Pbm;
            saveFileDialog1.Filter = "PBM Files|*.PBM";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
            }
        }

        private void ZoomImage(double scale)
        {
            if (imageDisplayBox.Image != null)
            {
                var originalImage = new Bitmap(imageDisplayBox.Image);
                var newWidth = (int)(originalImage.Width * scale);
                var newHeight = (int)(originalImage.Height * scale);
                var resizedImage = new Bitmap(originalImage, new Size(newWidth, newHeight));
                imageDisplayBox.Image = resizedImage;
                imageDisplayBox.Invalidate();
                imageDisplayBox.Refresh();

            }
        }

        private void pDFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Pdf;

            saveFileDialog1.Filter = "PDF Files|*.PDF";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
            }
        }

        private void aVIFToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Globals.myImage.Format = ImageMagick.MagickFormat.Avif;

            saveFileDialog1.Filter = "AVIF Files|*.AVIF";
            DialogResult saveResult = saveFileDialog1.ShowDialog();
            if (saveResult == DialogResult.OK)
            {
                try
                {
                    Globals.outFile = saveFileDialog1.FileName;
                    Globals.myImage.Write(Globals.outFile);
                    Cursor.Current = Cursors.WaitCursor;

                    // MessageBox.Show("Image saved to " + Globals.outFile, "Save OK");
                }
                catch
                {
                    MessageBox.Show("Error saving file!");
                }
            }
        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomImage(1.2); // Zoom in by 20%
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZoomImage(0.8); // Zoom out by 20%
        }




        private void resetZoomToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ResetImageToOriginalSize();
        }

        private void fitToWindowToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (fitToWindowToolStripMenuItem.Checked)
            {
                imageDisplayBox.SizeMode = PictureBoxSizeMode.AutoSize;
                fitToWindowToolStripMenuItem.Checked = false;
                this.FormBorderStyle = FormBorderStyle.Sizable;
                this.SizeGripStyle = SizeGripStyle.Show;
                // grey out other zoom options as they are not applicable
                zoomInToolStripMenuItem.Enabled = true;
                zoomOutToolStripMenuItem.Enabled = true;
                resetZoomToolStripMenuItem.Enabled = true;
            }
            else
            {
                imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
                fitToWindowToolStripMenuItem.Checked = true;
                this.FormBorderStyle = FormBorderStyle.FixedSingle;
                this.SizeGripStyle = SizeGripStyle.Hide;
                // enable other zoom options 
                zoomInToolStripMenuItem.Enabled = false;
                zoomOutToolStripMenuItem.Enabled = false;
                resetZoomToolStripMenuItem.Enabled = false;

                // Center the imageDisplayBox in its parent panel/container
                imageDisplayBox.Dock = DockStyle.Fill;
                imageDisplayBox.Anchor = AnchorStyles.None;
                imageDisplayBox.Location = new Point(
                    (imageDisplayBox.Parent.ClientSize.Width - imageDisplayBox.Width) / 2,
                    (imageDisplayBox.Parent.ClientSize.Height - imageDisplayBox.Height) / 2
                );
                imageDisplayBox.Refresh();
            }
        }



        private void imageDisplayBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if (imageDisplayBox.Image != null)
                {
                    Bitmap bitmap = new Bitmap(imageDisplayBox.Image);
                    if (e.X < bitmap.Width && e.Y < bitmap.Height)
                    {
                        Color pixelColor = bitmap.GetPixel(e.X, e.Y);

                        // Check if the ImageAdjustments form is open
                        ImageAdjustments imageAdjustments = (ImageAdjustments)Application.OpenForms["ImageAdjustments"];
                        if (imageAdjustments != null)
                        {
                            // Set the source color on the ImageAdjustments form
                            imageAdjustments.SetSourceColor(pixelColor);
                        }
                    }
                }
            }
        }

        private void watermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Create and configure the OpenFileDialog
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Title = "Select Watermark Image";
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);

                // Show the dialog and check if the user selected a file
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Load the selected watermark image
                        string watermarkFilePath = openFileDialog.FileName;
                        using (MagickImage watermark = new MagickImage(watermarkFilePath))
                        {
                            if (!watermark.HasAlpha)
                            {
                                watermark.Alpha(AlphaOption.Set); // Add alpha channel if it doesn't exist
                            }

                            // Set the transparency of the watermark
                            int transparency = Globals.waterMarkTransparency; // Value between 0 (fully transparent) and 100 (fully opaque)
                            double alphaValue = 1.0 - (transparency / 100.0); // Convert to alpha value (0.0 to 1.0)
                            watermark.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);

                            // resize the watermark to a fixed size (200x200)
                            watermark.Resize(new MagickGeometry(Globals.waterMarkWidth, Globals.waterMarkHeight));

                            switch (Globals.waterMarkLocation)
                            {
                                case 0: // Top
                                    Globals.myImage.Composite(watermark, Gravity.North, CompositeOperator.Over);
                                    break;
                                case 1: // Top Left
                                    Globals.myImage.Composite(watermark, Gravity.Northwest, CompositeOperator.Over);
                                    break;
                                case 2: // Top Right
                                    Globals.myImage.Composite(watermark, Gravity.Northeast, CompositeOperator.Over);
                                    break;
                                case 3: // Bottom Left
                                    Globals.myImage.Composite(watermark, Gravity.Southwest, CompositeOperator.Over);
                                    break;
                                case 4: // Bottom Right
                                    Globals.myImage.Composite(watermark, Gravity.Southeast, CompositeOperator.Over);
                                    break;
                                case 5: // Center
                                    Globals.myImage.Composite(watermark, Gravity.Center, CompositeOperator.Over);
                                    break;
                            }


                            // Update the PictureBox to display the new image
                            this.imageDisplayBox.Image = Globals.myImage.ToBitmap();
                            MessageBox.Show("Watermark applied successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"An error occurred while applying the watermark: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        

            private void textWatermarkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Prompt user for text input
            string watermarkText = Microsoft.VisualBasic.Interaction.InputBox("Enter the watermark text:", "Watermark Text", "Sample Watermark");

            if (!string.IsNullOrWhiteSpace(watermarkText))
            {
                var settings = new MagickReadSettings
                {
                    Font = Globals.waterMarkFont.Name, // Use the font name from Globals
                    FontPointsize = Globals.waterMarkFont.Size, // Use the font size from Globals
                    FontWeight = Globals.waterMarkFont.Bold ? FontWeight.Bold : FontWeight.Normal,                    
                    FillColor = Globals.captionColor,  
                    StrokeColor = Globals.captionColor, // Set stroke color to the same as fill color   
                    BackgroundColor = MagickColors.Transparent,                                       
                };
                
                using var caption = new MagickImage($"caption:{watermarkText}", settings);
                if (!caption.HasAlpha)
                {
                    caption.Alpha(AlphaOption.Set); // Add alpha channel if it doesn't exist
                }
                // Set the transparency of the text watermark
                int transparency = Globals.waterMarkTransparency; // Value between 0 (fully transparent) and 100 (fully opaque)
                double alphaValue = 1.0 - (transparency / 100.0); // Convert to alpha value (0.0 to 1.0)
                caption.Evaluate(Channels.Alpha, EvaluateOperator.Multiply, alphaValue);
                // Resize the caption
                caption.Resize(new MagickGeometry(Globals.waterMarkWidth, Globals.waterMarkHeight));
                switch (Globals.waterMarkLocation)
                {
                    case 0: // Top
                        Globals.myImage.Composite(caption, Gravity.North, CompositeOperator.Over);
                        break;
                    case 1: // Top Left
                        Globals.myImage.Composite(caption, Gravity.Northwest, CompositeOperator.Over);
                        break;
                    case 2: // Top Right
                        Globals.myImage.Composite(caption, Gravity.Northeast, CompositeOperator.Over);
                        break;
                    case 3: // Bottom Left
                        Globals.myImage.Composite(caption, Gravity.Southwest, CompositeOperator.Over);
                        break;
                    case 4: // Bottom Right
                        Globals.myImage.Composite(caption, Gravity.Southeast, CompositeOperator.Over);
                        break;
                    case 5: // Center
                        Globals.myImage.Composite(caption, Gravity.Center, CompositeOperator.Over);
                        break;
                }




                // Update the PictureBox to display the new image
                this.imageDisplayBox.Image = Globals.myImage.ToBitmap();



            }
        }



    }


}



   












































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































































