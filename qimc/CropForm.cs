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
        private Rectangle cropRectangle;
        private bool isSelecting;
        private Point startPoint;

        public CropForm()
        {
            Text = "Crop Image";
            WindowState = FormWindowState.Maximized; // Maximize the window

            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill, // Make the PictureBox fill the entire window
                Image = MagickImageToBitmap(Globals.myImage),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;

            cropButton = new Button
            {
                Text = "Crop",
                Dock = DockStyle.Bottom,
                Enabled = false
            };
            cropButton.Click += CropButton_Click;

            Controls.Add(pictureBox);
            Controls.Add(cropButton);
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
                cropRectangle = new Rectangle(
                    Math.Min(startPoint.X, endPoint.X),
                    Math.Min(startPoint.Y, endPoint.Y),
                    Math.Abs(startPoint.X - endPoint.X),
                    Math.Abs(startPoint.Y - endPoint.Y)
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
                var scaleX = (float)bitmap.Width / pictureBox.ClientSize.Width;
                var scaleY = (float)bitmap.Height / pictureBox.ClientSize.Height;

                var cropArea = new Rectangle(
                    (int)(cropRectangle.X * scaleX),
                    (int)(cropRectangle.Y * scaleY),
                    (int)(cropRectangle.Width * scaleX),
                    (int)(cropRectangle.Height * scaleY)
                );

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

                        // replace the image in form ImageDisplay if it's open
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

                //MessageBox.Show("Image cropped successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.None);
                //cropButton.Enabled = false;
                // close this window
                this.Close();

            }
        }
    }
}