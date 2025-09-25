using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public partial class FolderConvert : Form
    {
        private System.Threading.CancellationTokenSource _cts;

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
            _cts?.Cancel();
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



        private async void bOK_Click(object sender, EventArgs e)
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

            string[] extensions = { ".jpeg", ".jpg", ".JPEG", ".JPG", ".TIF", ".TIFF", ".tif", ".tiff", ".BMP", ".bmp", ".PNG", ".png", ".HEIC", ".heic", ".heif", ".HEIF", ".webp", ".WEBP", ".WebP", ".PSD", ".psd", ".PCX", ".pcx" };
            var files = Directory.EnumerateFiles(Globals.folderPath)
                                 .Where(file => extensions.Any(x => file.EndsWith(x, StringComparison.OrdinalIgnoreCase)))
                                 .ToList();

            if (files.Count == 0)
            {
                MessageBox.Show("No supported image files found in the selected folder.");
                return;
            }

            string confirmTxt = $"Convert all {Globals.folderConvExt} images to {Globals.folderConvExtTarget} images in folder: {Globals.folderPath}?";
            DialogResult userConfirmChoice = MessageBox.Show(confirmTxt, "Confirm", MessageBoxButtons.YesNo);
            if (userConfirmChoice == DialogResult.No)
            {
                this.Close();
                return;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = files.Count;
            progressBar1.Value = 0;
            progressBar1.Visible = true;

            int successCount = 0, failCount = 0;
            var errors = new List<string>();

            _cts = new System.Threading.CancellationTokenSource();
            var token = _cts.Token;
            var progress = new Progress<int>(value =>
            {
                progressBar1.Value = value;
            });

            Cursor = Cursors.WaitCursor;
            try
            {
                await Task.Run(() =>
                {
                    int processed = 0;
                    foreach (var file in files)
                    {
                        if (token.IsCancellationRequested)
                            break;
                        try
                        {
                            using var tmpImg = new MagickImage(file);
                            var imgFormat = tmpImg.Format.ToString();
                            if (imgFormat.Equals(Globals.folderConvExt, StringComparison.OrdinalIgnoreCase))
                            {
                                tmpImg.Format = (MagickFormat)Enum.Parse(typeof(MagickFormat), Globals.folderConvExtTarget, true);
                                string newFile = file + (cbFileAppend.InvokeRequired ? (string)cbFileAppend.Invoke(new Func<string>(() => cbFileAppend.Checked ? txtAppend.Text : string.Empty)) : (cbFileAppend.Checked ? txtAppend.Text : string.Empty)) + "." + Globals.folderConvExtTarget;
                                tmpImg.Write(newFile);
                                System.Threading.Interlocked.Increment(ref successCount);
                            }
                        }
                        catch (Exception ex)
                        {
                            System.Threading.Interlocked.Increment(ref failCount);
                            lock (errors) { errors.Add($"{file}: {ex.Message}"); }
                        }
                        processed++;
                        ((IProgress<int>)progress).Report(processed);
                    }
                }, token);
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Image conversion canceled.");
                progressBar1.Visible = false;
                Cursor = Cursors.Default;
                this.Close();
                return;
            }
            Cursor = Cursors.Default;
            progressBar1.Visible = false;

            string resultMsg = $"Image conversion done.\nSuccess: {successCount}, Failed: {failCount}";
            if (failCount > 0)
                resultMsg += "\n\nErrors:\n" + string.Join("\n", errors);
            MessageBox.Show(resultMsg);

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


