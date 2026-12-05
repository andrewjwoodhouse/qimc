using ImageMagick;
using System.Drawing.Drawing2D;

namespace qimc
{
    public class CropForm : Form
    {
        private readonly PictureBox pictureBox;
        private readonly Button cropButton;
        private readonly Button resetButton;
        private readonly Button cancelButton;
        private readonly Label selectionInfoLabel;
        private Rectangle cropRectangle;
        private bool isSelecting;
        private Point startPoint;

        public CropForm()
        {
            Text = "Crop Image — Drag to select (hold Shift for 1:1 square)";
            WindowState = FormWindowState.Maximized;

            var scrollablePanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Tag = "Canvas",
                BackColor = ModernTheme.Canvas
            };

            pictureBox = new CustomPictureBox
            {
                Image = Globals.myImage?.ToBitmap(),
                SizeMode = PictureBoxSizeMode.AutoSize,
                Cursor = Cursors.Cross,
                BackColor = ModernTheme.Canvas
            };

            scrollablePanel.Controls.Add(pictureBox);

            // Modern bottom action bar
            var actionBar = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                Padding = new Padding(16, 10, 16, 10),
                BackColor = ModernTheme.Surface,
                Tag = "PreserveColors"
            };

            selectionInfoLabel = new Label
            {
                Text = "Drag on the image to select a crop region (hold Shift for 1:1 square)",
                AutoSize = true,
                Location = new Point(16, 18),
                Tag = "Muted"
            };

            cropButton = new Button
            {
                Text = "Apply Crop",
                Size = new Size(110, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = false
            };
            cropButton.Click += CropButton_Click;

            resetButton = new Button
            {
                Text = "Reset",
                Size = new Size(84, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Enabled = false
            };
            resetButton.Click += ResetButton_Click;

            cancelButton = new Button
            {
                Text = "Cancel",
                Size = new Size(84, 34),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                DialogResult = DialogResult.Cancel
            };

            void PositionActionButtons()
            {
                int right = actionBar.ClientSize.Width - 16;
                cropButton.Location = new Point(right - cropButton.Width, 11);
                resetButton.Location = new Point(cropButton.Left - resetButton.Width - 10, 11);
                cancelButton.Location = new Point(resetButton.Left - cancelButton.Width - 10, 11);
            }

            actionBar.Resize += (s, e) => PositionActionButtons();
            actionBar.Controls.AddRange(new Control[] { selectionInfoLabel, cancelButton, resetButton, cropButton });
            PositionActionButtons();

            Controls.Add(scrollablePanel);
            Controls.Add(actionBar);

            CancelButton = cancelButton;

            pictureBox.MouseDown += PictureBox_MouseDown;
            pictureBox.MouseMove += PictureBox_MouseMove;
            pictureBox.MouseUp += PictureBox_MouseUp;
            pictureBox.Paint += PictureBox_Paint;

            ModernTheme.Apply(this, cropButton);
            actionBar.BackColor = ModernTheme.Surface;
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

        private void UpdateSelectionInfo()
        {
            selectionInfoLabel.Text = cropRectangle.Width > 0 && cropRectangle.Height > 0
                ? $"Selection: {cropRectangle.Width} × {cropRectangle.Height} px  (at X: {cropRectangle.X}, Y: {cropRectangle.Y})"
                : "Drag on the image to select a crop region (hold Shift for 1:1 square)";
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                startPoint = ClampToPictureBox(e.Location);
                cropRectangle = new Rectangle(startPoint, Size.Empty);
                UpdateSelectionInfo();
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
            UpdateSelectionInfo();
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
                UpdateSelectionInfo();
            }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (cropRectangle.Width <= 0 || cropRectangle.Height <= 0)
                return;

            var g = e.Graphics;

            // Dim area outside the crop selection (modern photo editor overlay)
            using (var dimBrush = new SolidBrush(Color.FromArgb(125, 0, 0, 0)))
            using (var region = new Region(pictureBox.ClientRectangle))
            {
                region.Exclude(cropRectangle);
                g.FillRegion(dimBrush, region);
            }

            // Rule-of-thirds subtle guide lines inside the crop box
            if (cropRectangle.Width > 45 && cropRectangle.Height > 45)
            {
                using var gridPen = new Pen(Color.FromArgb(90, Color.White), 1f);
                int thirdW = cropRectangle.Width / 3;
                int thirdH = cropRectangle.Height / 3;
                g.DrawLine(gridPen, cropRectangle.Left + thirdW, cropRectangle.Top, cropRectangle.Left + thirdW, cropRectangle.Bottom);
                g.DrawLine(gridPen, cropRectangle.Left + thirdW * 2, cropRectangle.Top, cropRectangle.Left + thirdW * 2, cropRectangle.Bottom);
                g.DrawLine(gridPen, cropRectangle.Left, cropRectangle.Top + thirdH, cropRectangle.Right, cropRectangle.Top + thirdH);
                g.DrawLine(gridPen, cropRectangle.Left, cropRectangle.Top + thirdH * 2, cropRectangle.Right, cropRectangle.Top + thirdH * 2);
            }

            // High-contrast crisp accent border
            using (var borderPen = new Pen(ModernTheme.Accent, 2f))
            {
                g.DrawRectangle(borderPen, cropRectangle);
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
                foreach (Form form in Application.OpenForms)
                {
                    if (form is ImageDisplay imageDisplayForm)
                    {
                        imageDisplayForm.PushUndoState();
                        break;
                    }
                }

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
            UpdateSelectionInfo();
            pictureBox.Invalidate();
        }
    }
}