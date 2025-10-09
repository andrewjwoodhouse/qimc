using ImageMagick;
using System;
using System.Diagnostics;

namespace qimc
{
    public partial class fMain : Form
    {
        public fMain()
        {
            InitializeComponent();
            // get user's temp environment variable and save to globals and settings
            string tempPath = System.IO.Path.GetTempPath();
            Globals.myTempPath = tempPath;
            Properties.Settings.Default.TempDirectory = tempPath;
            Debug.WriteLine(tempPath);

            CheckGhostscriptInstallation();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // open a file
            DialogResult fileOpen = openFileDialog1.ShowDialog();


            if (fileOpen == DialogResult.OK)
            {
                String fileNameToOpen = openFileDialog1.FileName;
                Globals.originalFilename = fileNameToOpen; // so that we can reload it in the event of needing to revert to it



                Globals.myImage = new MagickImage(fileNameToOpen); // read image specified in filename into myImage (defined in globals)


            }
            else
            {
                return;
            }

            // now we need to display the image
            ImageDisplay myImageDisplay = new ImageDisplay();
            try
            {
                myImageDisplay.imageDisplayBox.Image = Globals.myImage.ToBitmap();


                myImageDisplay.ShowDialog();

            }
            catch { MessageBox.Show("Error loading selected image file or EXIF data"); }




        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AboutBox1 about = new AboutBox1();
            about.ShowDialog();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fSettings fSettings = new fSettings();
            fSettings.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Configure the OpenFileDialog to show only supported image file types
            openFileDialog1.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.heic;*.heif;*.tga;*.avif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.heic;*.heif;*.tga;*.avif";
            openFileDialog1.Title = "Open Image File";
            openFileDialog1.FilterIndex = 1; // Ensure the first filter is selected by default
            openFileDialog1.CheckFileExists = true; // Ensure only existing files are selectable
            openFileDialog1.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures); // Set default directory
            openFileDialog1.FileName = "*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tiff;*.tif;*.webp;*.heic;*.heif;*.tga;*.avif"; // Match only supported files initially

            // Open a file
            DialogResult fileOpen = openFileDialog1.ShowDialog();

            if (fileOpen == DialogResult.OK)
            {
                String fileNameToOpen = openFileDialog1.FileName;
                Globals.originalFilename = fileNameToOpen; // so that we can reload it in the event of needing to revert to it
                Cursor = Cursors.WaitCursor;
                Globals.myImage = new MagickImage(fileNameToOpen); // Read image specified in filename into myImage (defined in globals)

                // Disable the Open button after loading an image
                bOpen.Enabled = false;
            }
            else
            {
                return;
            }

            // Now we need to display the image
            ImageDisplay myImageDisplay = new ImageDisplay();
            myImageDisplay.FormClosed += (s, args) => { bOpen.Enabled = true; };
            myImageDisplay.Show();

            try
            {
                myImageDisplay.imageDisplayBox.Image = Globals.myImage.ToBitmap();
                Cursor = Cursors.Default;

                myImageDisplay.Show();
            }
            catch
            {
                MessageBox.Show("Error loading image file. Unsupported format.");
            }
        }

        private void bSettings_Click(object sender, EventArgs e)
        {
            fSettings fSettings = new fSettings();
            fSettings.ShowDialog();
        }

        private void bOpenFolder_Click(object sender, EventArgs e)
        {
            FolderConvert folderConvert = new FolderConvert();
            folderConvert.ShowDialog();
        }

        private void CheckGhostscriptInstallation()
        {
            if (GhostscriptChecker.IsGhostscriptInstalled())
            {
                Console.WriteLine("Ghostscript is installed.");
            }
            else
            {
                Console.WriteLine("Ghostscript is not installed or not in PATH.");
            }
        }
    }

    public static class GhostscriptChecker
    {
        public static bool IsGhostscriptInstalled()
        {
            try
            {
                // Create a process to check for Ghostscript
                Process process = new Process();
                process.StartInfo.FileName = "gswin64c.exe"; // Ghostscript executable
                process.StartInfo.Arguments = "-version"; // Check version
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();

                // If the process exits successfully, Ghostscript is installed
                return process.ExitCode == 0 && !string.IsNullOrEmpty(output);
            }
            catch
            {
                // If an exception occurs, Ghostscript is not installed or not in PATH
                return false;
            }
        }
    }
}