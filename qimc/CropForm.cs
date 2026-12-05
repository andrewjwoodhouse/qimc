using ImageMagick;

namespace qimc
{
    public class CropForm : Form
    {
        private readonly PictureBox pictureBox;
        private readonly Button cropButton;
        private readonly Button resetButton;
        private Rectangle cropRectangle;
        private bool isSelecting;
        private Point startPoint;

        public CropForm()
        {
            Text = "Crop Image (hold Shift for 1:1 square)";
            WindowState = FormWindowState.Maximized;

            var scrollablePanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true
            };

            pictureBox = new PictureBox
            {
                Image = Globals.myImage?.ToBitmap(),
                SizeMode = PictureBoxSizeMode.AutoSize,
                Cursor = Cursors.Cross
            };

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
                Enabled = false
            };
            resetButton.Click += ResetButton_Click;

            Controls.Add(scrollablePanel);
            Controls.Add(cropButton);
            Controls.Add(resetButton);

            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            var img = pictureBox.Image;
            pictureBox.Image = null;
            img?.Dispose();
            base.OnFormClosed(e);
        }

        private Point ClampToPictureBox(Point pt)
        {
            int maxX = Math.Max(0, pictureBox.ClientSize.Width);
            int maxY = Math.Max(0, pictureBox.ClientSize.Height);
            return new Point(Math.Clamp(pt.X, 0, maxX), Math.Clamp(pt.Y, 0, maxY));
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                startPoint = ClampToPictureBox(e.Location);
                cropRectangle = new Rectangle(startPoint, Size.Empty);
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isSelecting)
                return;

            var endPoint = ClampToPictureBox(e.Location);
            int dx = endPoint.X - startPoint.X;
            int dy = endPoint.Y - startPoint.Y;
            int width = Math.Abs(dx);
            int height = Math.Abs(dy);

            if (ModifierKeys.HasFlag(Keys.Shift))
            {
                int side = Math.Min(width, height);
                width = side;
                height = side;
            }

            int x = dx >= 0 ? startPoint.X : startPoint.X - width;
            int y = dy >= 0 ? startPoint.Y : startPoint.Y - height;

            cropRectangle = new Rectangle(x, y, width, height);
            pictureBox.Invalidate();
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isSelecting)
            {
                isSelecting = false;
                bool hasSelection = cropRectangle.Width > 0 && cropRectangle.Height > 0;
                cropButton.Enabled = hasSelection;
                resetButton.Enabled = hasSelection;
            }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (cropRectangle.Width > 0 && cropRectangle.Height > 0)
            {
                using var pen = new Pen(Color.Red, 2);
                e.Graphics.DrawRectangle(pen, cropRectangle);
            }
        }

        private void CropButton_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null || cropRectangle.Width <= 0 || cropRectangle.Height <= 0)
                return;

            var imageBounds = new Rectangle(0, 0, (int)Globals.myImage.Width, (int)Globals.myImage.Height);
            var cropArea = Rectangle.Intersect(cropRectangle, imageBounds);

            if (cropArea.Width <= 0 || cropArea.Height <= 0)
            {
                MessageBox.Show("Please select a valid region inside the image.", "Invalid Crop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cursor = Cursors.WaitCursor;
            try
            {
                // Crop directly with Magick.NET to preserve 16-bit depth and EXIF/ICC metadata
                Globals.myImage.Crop(new MagickGeometry(cropArea.X, cropArea.Y, (uint)cropArea.Width, (uint)cropArea.Height));
                Globals.myImage.ResetPage();

                foreach (Form form in Application.OpenForms)
                {
                    if (form is ImageDisplay imageDisplayForm)
                    {
                        imageDisplayForm.UpdateImage(Globals.myImage);
                        break;
                    }
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error cropping image: {ex.Message}", "Crop Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ResetButton_Click(object sender, EventArgs e)
        {
            cropRectangle = Rectangle.Empty;
            isSelecting = false;
            cropButton.Enabled = false;
            resetButton.Enabled = false;
            pictureBox.Invalidate();
        }
    }
}