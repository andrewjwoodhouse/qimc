using ImageMagick;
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
            // open a file
            DialogResult fileOpen = openFileDialog1.ShowDialog();
            

            if (fileOpen == DialogResult.OK)
            {
                String fileNameToOpen = openFileDialog1.FileName;
                Globals.originalFilename = fileNameToOpen; // so that we can reload it in the event of needing to revert to it
                Cursor = Cursors.WaitCursor;
                Globals.myImage = new MagickImage(fileNameToOpen); // read image specified in filename into myImage (defined in globals)

                // Disable the Open button after loading an image
                bOpen.Enabled = false;
            }
            else
            {
                return;
            }

            // now we need to display the image
            ImageDisplay myImageDisplay = new ImageDisplay();
            myImageDisplay.FormClosed += (s, args) => { bOpen.Enabled = true; };
            myImageDisplay.Show(); 

            try
            {
                myImageDisplay.imageDisplayBox.Image = Globals.myImage.ToBitmap();
                Cursor = Cursors.Default;

                myImageDisplay.Show();

            }
            catch { MessageBox.Show("Error loading image file. Likely format unsupported."); }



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


    }
}