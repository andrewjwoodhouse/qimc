using ImageMagick;

namespace qimc
{
    public partial class fMain : Form
    {
        private const string SupportedImageFilter =
            "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.heic;*.heif;*.tga;*.avif)|" +
            "*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.heic;*.heif;*.tga;*.avif|" +
            "All Files (*.*)|*.*";

        public fMain()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenImageFile();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenImageFile();
        }

        private void OpenImageFile()
        {
            openFileDialog1.Filter = SupportedImageFilter;
            openFileDialog1.Title = "Open Image File";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.CheckFileExists = true;
            openFileDialog1.FileName = string.Empty;

            if (string.IsNullOrEmpty(openFileDialog1.InitialDirectory))
            {
                openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures);
            }

            if (openFileDialog1.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            string fileNameToOpen = openFileDialog1.FileName;
            MagickImage loadedImage = null;

            Cursor = Cursors.WaitCursor;
            try
            {
                loadedImage = new MagickImage(fileNameToOpen);
            }
            catch (Exception ex)
            {
                loadedImage?.Dispose();
                MessageBox.Show($"Error loading image file:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            Globals.originalFilename = fileNameToOpen;
            Globals.SetImage(loadedImage);

            bOpen.Enabled = false;
            openToolStripMenuItem.Enabled = false;

            var myImageDisplay = new ImageDisplay();
            myImageDisplay.FormClosed += (s, args) =>
            {
                bOpen.Enabled = true;
                openToolStripMenuItem.Enabled = true;
                Globals.SetImage(null);
            };
            myImageDisplay.Show();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using var about = new AboutBox1();
            about.ShowDialog(this);
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowSettingsDialog();
        }

        private void bSettings_Click(object sender, EventArgs e)
        {
            ShowSettingsDialog();
        }

        private void ShowSettingsDialog()
        {
            using var settingsForm = new fSettings();
            settingsForm.ShowDialog(this);
        }

        private void bOpenFolder_Click(object sender, EventArgs e)
        {
            using var folderConvert = new FolderConvert();
            folderConvert.ShowDialog(this);
        }
    }
}
