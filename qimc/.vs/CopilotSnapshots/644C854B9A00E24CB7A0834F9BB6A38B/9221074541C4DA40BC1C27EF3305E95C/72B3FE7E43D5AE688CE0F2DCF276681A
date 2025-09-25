using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public partial class FolderConvert : Form
    {
        public FolderConvert()
        {
            InitializeComponent();

            // combobox code - from format:
            cbFolderExtSel.Items.Clear();
            cbFolderExtSel.Items.Add("Jpeg");
            cbFolderExtSel.Items.Add("Gif");
            cbFolderExtSel.Items.Add("Bmp");
            cbFolderExtSel.Items.Add("Tif");
            cbFolderExtSel.Items.Add("Png");
            cbFolderExtSel.Items.Add("Psd");
            cbFolderExtSel.Items.Add("Heic");
            cbFolderExtSel.Items.Add("Heif");
            cbFolderExtSel.Items.Add("WebP");
            cbFolderExtSel.Items.Add("Pcx");
            cbFolderExtSel.SelectedIndex = 0;

            // combobox code - to format:
            cbFolderExtSelTarget.Items.Clear();
            cbFolderExtSelTarget.Items.Add("JPEG");
            cbFolderExtSelTarget.Items.Add("GIF");
            cbFolderExtSelTarget.Items.Add("BMP");
            cbFolderExtSelTarget.Items.Add("TIF");
            cbFolderExtSelTarget.Items.Add("PNG");
            cbFolderExtSelTarget.Items.Add("PSD");
            cbFolderExtSelTarget.Items.Add("WEBP");
            cbFolderExtSelTarget.Items.Add("PCX");
            cbFolderExtSelTarget.SelectedIndex = 1;



        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bSelectFolder_Click(object sender, EventArgs e)
        {
            DialogResult fOpenResult = folderBrowserDialog1.ShowDialog();
            if (fOpenResult == DialogResult.OK)
            {
                txtFolderPath.Text = folderBrowserDialog1.SelectedPath.ToString();
                Globals.folderPath = folderBrowserDialog1.SelectedPath.ToString();
            }
            else
            {
                return;
            }
        }



        private void bOK_Click(object sender, EventArgs e)
        {

            if (txtFolderPath.Text == "Not selected")
            {
                MessageBox.Show("Please select folder and format");
                return;
            }


            string folderFileExt = cbFolderExtSel.SelectedItem.ToString(); // source format
            Globals.folderConvExt = folderFileExt;

            string folderFileExtTgt = cbFolderExtSelTarget.SelectedItem.ToString(); // target format
            Globals.folderConvExtTarget = folderFileExtTgt;
            string imgFormat = string.Empty;
            string fileToWrite = string.Empty;
            string newFile = string.Empty;

            string[] extensions = { ".jpeg", ".jpg", ".JPEG", ".JPG", ".TIF", ".TIFF", ".tif", ".tiff", ".BMP", ".bmp", ".PNG", ".png", ".HEIC", ".heic", ".heif", ".HEIF", ".webp", ".WEBP", ".WebP", ".PSD", ".psd", ".PCX", ".pcx" };
            var files = Directory.EnumerateFiles(Globals.folderPath)
                                 .Where(file => extensions.Any(x => file.EndsWith(x, StringComparison.OrdinalIgnoreCase)))
                                 .ToList();


            string confirmTxt = "Convert all " + Globals.folderConvExt + " images to " + Globals.folderConvExtTarget + " images in folder: " + Globals.folderPath + "?";
            DialogResult userConfirmChoice = MessageBox.Show(confirmTxt, "Confirm", MessageBoxButtons.YesNo);
            switch (userConfirmChoice)
            {
                case DialogResult.Yes:

                    // this code will look at each file in the directory and extract the image file type
                    // it doesn't rely on the file extension - this is a good thing

                    foreach (string file in files)
                    {
                        Cursor = Cursors.WaitCursor;
                        // get file format
                        MagickImage tmpImg = new MagickImage(file);
                        imgFormat = tmpImg.Format.ToString();
                        // we only want to convert images of the specified format - that is where imgFormat = Globals.folderConvExt                        

                        if (imgFormat == Globals.folderConvExt)
                        {
                            tmpImg.Format = (MagickFormat)Enum.Parse(typeof(MagickFormat), Globals.folderConvExtTarget, true);
                            if (cbFileAppend.Checked == true)
                            {
                                newFile = file + txtAppend.Text + "." + Globals.folderConvExtTarget;
                                Debug.WriteLine("new filename: ", newFile);
                            }
                            else
                            {
                                newFile = file + "." + Globals.folderConvExtTarget;
                                Debug.WriteLine("new filename: ", newFile);
                            }
                            tmpImg.Write(newFile);
                        }
                    }
                    // end user choice dialog switch switch
                    break;
                case DialogResult.No:
                    this.Close();
                    break;
            }
            Cursor = Cursors.Default;
            MessageBox.Show("Image conversion done.");
            // open explorer window into Globals.folderPath so user can see....
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = Globals.folderPath,
                UseShellExecute = true,
                Verb = "open"
            });

            this.Close();

        }



    }

}


