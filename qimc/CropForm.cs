using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ImageMagick; // Add this using directive

namespace qimc
{
    public class CropForm : Form
    {
        private PictureBox pictureBox;
        private Button cropButton;
        private Button resetButton; // Add a field for the Reset button
        private Rectangle cropRectangle;
        private bool isSelecting;
        private Point startPoint;

        private double? aspectRatio = null; // Null means no aspect ratio locking

        public CropForm()
        {
            Text = "Crop Image";
            WindowState = FormWindowState.Maximized; // Maximize the window

            // Create a scrollable panel
            var scrollablePanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true // Enable scrolling
            };

            pictureBox = new PictureBox
            {
                Image = MagickImageToBitmap(Globals.myImage),
                SizeMode = PictureBoxSizeMode.AutoSize // Display the image at actual size
            };

            // Add the PictureBox to the scrollable panel
            scrollablePanel.Controls.Add(pictureBox);

            cropButton = new Button
            {
                Text = "Crop",
                Dock = DockStyle.Bottom,
                Enabled = false
            };
            cropButton.Click += CropButton_Click;

            resetButton = new Button
            {
                Text = "Reset",
                Dock = DockStyle.Bottom,
                Enabled = false // Initially disabled until a selection is made
            };
            resetButton.Click += ResetButton_Click;

            // Add controls to the form
            Controls.Add(scrollablePanel);
            Controls.Add(cropButton);
            Controls.Add(resetButton);

            // Attach event handlers for cropping
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;
        }

        // Helper method to convert MagickImage to Bitmap
        private Bitmap MagickImageToBitmap(MagickImage image)
        {
            using (var ms = new MemoryStream())
            {
                image.Write(ms, MagickFormat.Bmp);
                ms.Position = 0;
                return new Bitmap(ms);
            }
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                startPoint = e.Location;
                cropRectangle = new Rectangle(e.Location, new Size(0, 0));
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (isSelecting)
            {
                var endPoint = e.Location;
                int width = Math.Abs(startPoint.X - endPoint.X);
                int height = Math.Abs(startPoint.Y - endPoint.Y);

                if (aspectRatio.HasValue && ModifierKeys.HasFlag(Keys.Shift))
                {
                    // Lock the aspect ratio
                    if (width > height * aspectRatio.Value)
                    {
                        width = (int)(height * aspectRatio.Value);
                    }
                    else
                    {
                        height = (int)(width / aspectRatio.Value);
                    }
                }

                cropRectangle = new Rectangle(
                    Math.Min(startPoint.X, startPoint.X + width),
                    Math.Min(startPoint.Y, startPoint.Y + height),
                    width,
                    height
                );
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = false;
                cropButton.Enabled = cropRectangle.Width > 0 && cropRectangle.Height > 0;
                resetButton.Enabled = cropRectangle.Width > 0 && cropRectangle.Height > 0; // Enable Reset button
            }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (cropRectangle != Rectangle.Empty)
            {
                using (var pen = new Pen(Color.Red, 2))
                {
                    e.Graphics.DrawRectangle(pen, cropRectangle);
                }
            }
        }

        private void CropButton_Click(object sender, EventArgs e)
        {
            if (cropRectangle.Width > 0 && cropRectangle.Height > 0)
            {
                var image = Globals.myImage;
                var bitmap = MagickImageToBitmap(image);

                // Calculate scale factors
                double scaleX = (double)bitmap.Width / pictureBox.ClientSize.Width;
                double scaleY = (double)bitmap.Height / pictureBox.ClientSize.Height;
                double scale = Math.Min(scaleX, scaleY);

                // Calculate padding
                int offsetX = (int)((pictureBox.ClientSize.Width - (bitmap.Width / scale)) / 2);
                int offsetY = (int)((pictureBox.ClientSize.Height - (bitmap.Height / scale)) / 2);

                // Adjust crop area to actual image coordinates
                var cropArea = new Rectangle(
                    (int)((cropRectangle.X - offsetX) * scale),
                    (int)((cropRectangle.Y - offsetY) * scale),
                    (int)(cropRectangle.Width * scale),
                    (int)(cropRectangle.Height * scale)
                );

                // Ensure crop area is within image bounds
                cropArea.Intersect(new Rectangle(0, 0, bitmap.Width, bitmap.Height));

                // Perform cropping
                using (var croppedBitmap = new Bitmap(cropArea.Width, cropArea.Height))
                {
                    using (var g = Graphics.FromImage(croppedBitmap))
                    {
                        g.DrawImage(bitmap, new Rectangle(0, 0, croppedBitmap.Width, croppedBitmap.Height), cropArea, GraphicsUnit.Pixel);
                    }

                    using (var ms = new MemoryStream())
                    {
                        croppedBitmap.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                        ms.Position = 0;
                        Globals.myImage = new MagickImage(ms);
                        pictureBox.Image = MagickImageToBitmap(Globals.myImage);

                        // Update ImageDisplay if open
                        foreach (Form form in Application.OpenForms)
                        {
                            if (form is ImageDisplay imageDisplayForm)
                            {
                                imageDisplayForm.UpdateImage(Globals.myImage);
                                break;
                            }
                        }
                        cropRectangle = Rectangle.Empty;
                        pictureBox.Invalidate();
                        GC.Collect();
                    }
                }

                this.Close();
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            // Reset logic: clear the selection and enable the crop button
            cropRectangle = Rectangle.Empty;
            isSelecting = false;
            cropButton.Enabled = true;
            pictureBox.Invalidate();
        }
    }
}