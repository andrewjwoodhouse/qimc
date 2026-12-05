using ImageMagick;

namespace qimc
{
    public class CropForm : Form
    {
        private readonly PictureBox pictureBox;
        private readonly Button cropButton;
        private readonly Button resetButton;
        private readonly Button cancelButton;
        private readonly Label selectionInfoLabel;
        private readonly int _sourceWidth;
        private readonly int _sourceHeight;

        private Rectangle cropImageRectangle; // Stored in full-resolution source image coordinates
        private bool isSelecting;
        private Point startImagePoint;

        public CropForm()
        {
            Text = "Crop Image — Drag to select (hold Shift for 1:1 square)";
            WindowState = FormWindowState.Maximized;

            _sourceWidth = (int)(Globals.myImage?.Width ?? 0);
            _sourceHeight = (int)(Globals.myImage?.Height ?? 0);

            var canvasPanel = new Panel
            {
                Dock = DockStyle.Fill,
                Tag = "Canvas",
                BackColor = ModernTheme.Canvas
            };

            // Fast screen-resolution proxy fits the entire large photo cleanly without multi-hundred-MB lag
            pictureBox = new CustomPictureBox
            {
                Image = ImagePerformanceHelpers.CreateDisplayBitmap(Globals.myImage, 1920),
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Cross,
                BackColor = ModernTheme.Canvas
            };

            canvasPanel.Controls.Add(pictureBox);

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

            Controls.Add(canvasPanel);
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

        private RectangleF GetDisplayedImageRect()
        {
            if (_sourceWidth <= 0 || _sourceHeight <= 0 || pictureBox.ClientSize.Width <= 0 || pictureBox.ClientSize.Height <= 0)
                return RectangleF.Empty;

            float scale = Math.Min(
                (float)pictureBox.ClientSize.Width / _sourceWidth,
                (float)pictureBox.ClientSize.Height / _sourceHeight);
            float dispW = _sourceWidth * scale;
            float dispH = _sourceHeight * scale;
            float ox = (pictureBox.ClientSize.Width - dispW) / 2f;
            float oy = (pictureBox.ClientSize.Height - dispH) / 2f;
            return new RectangleF(ox, oy, dispW, dispH);
        }

        private Point MapControlPointToImagePoint(Point ctrlPt)
        {
            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0)
                return Point.Empty;

            int x = (int)Math.Round((ctrlPt.X - dispRect.X) / dispRect.Width * _sourceWidth);
            int y = (int)Math.Round((ctrlPt.Y - dispRect.Y) / dispRect.Height * _sourceHeight);
            return new Point(Math.Clamp(x, 0, _sourceWidth), Math.Clamp(y, 0, _sourceHeight));
        }

        private Rectangle MapImageRectToControlRect(Rectangle imgRect)
        {
            var dispRect = GetDisplayedImageRect();
            if (dispRect.Width <= 0 || dispRect.Height <= 0 || _sourceWidth <= 0 || _sourceHeight <= 0)
                return Rectangle.Empty;

            float sx = dispRect.Width / _sourceWidth;
            float sy = dispRect.Height / _sourceHeight;
            int left = (int)Math.Round(dispRect.X + imgRect.Left * sx);
            int top = (int)Math.Round(dispRect.Y + imgRect.Top * sy);
            int right = (int)Math.Round(dispRect.X + imgRect.Right * sx);
            int bottom = (int)Math.Round(dispRect.Y + imgRect.Bottom * sy);
            return Rectangle.FromLTRB(left, top, right, bottom);
        }

        private void UpdateSelectionInfo()
        {
            selectionInfoLabel.Text = cropImageRectangle.Width > 0 && cropImageRectangle.Height > 0
                ? $"Selection: {cropImageRectangle.Width} × {cropImageRectangle.Height} px  (at X: {cropImageRectangle.X}, Y: {cropImageRectangle.Y})"
                : "Drag on the image to select a crop region (hold Shift for 1:1 square)";
        }

        private void PictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isSelecting = true;
                startImagePoint = MapControlPointToImagePoint(e.Location);
                cropImageRectangle = new Rectangle(startImagePoint, Size.Empty);
                UpdateSelectionInfo();
                pictureBox.Invalidate();
            }
        }

        private void PictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isSelecting)
                return;

            var endPoint = MapControlPointToImagePoint(e.Location);
            int dx = endPoint.X - startImagePoint.X;
            int dy = endPoint.Y - startImagePoint.Y;
            int width = Math.Abs(dx);
            int height = Math.Abs(dy);

            if (ModifierKeys.HasFlag(Keys.Shift))
            {
                int side = Math.Min(width, height);
                width = side;
                height = side;
            }

            int x = dx >= 0 ? startImagePoint.X : startImagePoint.X - width;
            int y = dy >= 0 ? startImagePoint.Y : startImagePoint.Y - height;

            cropImageRectangle = new Rectangle(x, y, width, height);
            UpdateSelectionInfo();
            pictureBox.Invalidate();
        }

        private void PictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isSelecting)
            {
                isSelecting = false;
                bool hasSelection = cropImageRectangle.Width > 0 && cropImageRectangle.Height > 0;
                cropButton.Enabled = hasSelection;
                resetButton.Enabled = hasSelection;
                UpdateSelectionInfo();
            }
        }

        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (cropImageRectangle.Width <= 0 || cropImageRectangle.Height <= 0)
                return;

            var dispRect = Rectangle.Round(GetDisplayedImageRect());
            var ctrlCrop = MapImageRectToControlRect(cropImageRectangle);
            if (ctrlCrop.Width <= 0 || ctrlCrop.Height <= 0)
                return;

            var g = e.Graphics;

            // Dim area outside the crop selection over the displayed image
            using (var dimBrush = new SolidBrush(Color.FromArgb(135, 0, 0, 0)))
            using (var region = new Region(dispRect))
            {
                region.Exclude(ctrlCrop);
                g.FillRegion(dimBrush, region);
            }

            // Rule-of-thirds subtle guide lines inside the crop box
            if (ctrlCrop.Width > 45 && ctrlCrop.Height > 45)
            {
                using var gridPen = new Pen(Color.FromArgb(95, Color.White), 1f);
                int thirdW = ctrlCrop.Width / 3;
                int thirdH = ctrlCrop.Height / 3;
                g.DrawLine(gridPen, ctrlCrop.Left + thirdW, ctrlCrop.Top, ctrlCrop.Left + thirdW, ctrlCrop.Bottom);
                g.DrawLine(gridPen, ctrlCrop.Left + thirdW * 2, ctrlCrop.Top, ctrlCrop.Left + thirdW * 2, ctrlCrop.Bottom);
                g.DrawLine(gridPen, ctrlCrop.Left, ctrlCrop.Top + thirdH, ctrlCrop.Right, ctrlCrop.Top + thirdH);
                g.DrawLine(gridPen, ctrlCrop.Left, ctrlCrop.Top + thirdH * 2, ctrlCrop.Right, ctrlCrop.Top + thirdH * 2);
            }

            // High-contrast crisp accent border
            using (var borderPen = new Pen(ModernTheme.Accent, 2f))
            {
                g.DrawRectangle(borderPen, ctrlCrop);
            }
        }

        private void CropButton_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null || cropImageRectangle.Width <= 0 || cropImageRectangle.Height <= 0)
                return;

            var imageBounds = new Rectangle(0, 0, (int)Globals.myImage.Width, (int)Globals.myImage.Height);
            var cropArea = Rectangle.Intersect(cropImageRectangle, imageBounds);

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
            cropImageRectangle = Rectangle.Empty;
            cropButton.Enabled = false;
            resetButton.Enabled = false;
            UpdateSelectionInfo();
            pictureBox.Invalidate();
        }
    }
}