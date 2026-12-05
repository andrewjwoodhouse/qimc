using ImageMagick;

namespace qimc
{
    public partial class ResizeForm : Form
    {
        public ResizeForm()
        {
            InitializeComponent();

            if (Globals.myImage != null)
            {
                valHeight.Text = Globals.myImage.Height.ToString();
                valWidth.Text = Globals.myImage.Width.ToString();
            }

            ModernTheme.Apply(this, bDoResize);
        }

        private void bClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void bDoResize_Click(object sender, EventArgs e)
        {
            PerformResize(ignoreAspectRatio: false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PerformResize(ignoreAspectRatio: true);
        }

        private void PerformResize(bool ignoreAspectRatio)
        {
            if (Globals.myImage == null)
            {
                MessageBox.Show("No image is currently loaded.", "Resize Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!uint.TryParse(valWidth.Text.Trim(), out uint width) || width == 0)
            {
                MessageBox.Show("Please enter a valid positive whole number for Width.", "Invalid Width", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                valWidth.Focus();
                return;
            }

            if (!uint.TryParse(valHeight.Text.Trim(), out uint height) || height == 0)
            {
                MessageBox.Show("Please enter a valid positive whole number for Height.", "Invalid Height", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                valHeight.Focus();
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            try
            {
                if (Application.OpenForms["ImageDisplay"] is ImageDisplay openDisplay)
                {
                    openDisplay.PushUndoState();
                }

                if (ignoreAspectRatio)
                {
                    var size = new MagickGeometry(width, height) { IgnoreAspectRatio = true };
                    Globals.myImage.Resize(size);
                }
                else
                {
                    Globals.myImage.Resize(width, height);
                }

                // Update displayed dimensions to reflect actual resulting size
                valWidth.Text = Globals.myImage.Width.ToString();
                valHeight.Text = Globals.myImage.Height.ToString();

                if (Application.OpenForms["ImageDisplay"] is ImageDisplay imageDisplay)
                {
                    imageDisplay.UpdateImage(Globals.myImage);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error resizing image: {ex.Message}", "Resize Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }

            MessageBox.Show("Resize done.", "Resize Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
