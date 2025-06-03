using ByteSizeLib;
using ImageMagick;
using System.Diagnostics;

namespace qimc
{
    public partial class fSettings : Form
    {
        public fSettings()
        {
            InitializeComponent();

            // first load settings from properties to globals
            // and then use globals to draw form

            // temp dir
            string mySettingTmpDir = Properties.Settings.Default.TempDirectory; // get from properties
            Globals.myTempPath = mySettingTmpDir; // set value in globals
            settingTempDir.Text = mySettingTmpDir; // set value on form
            MagickNET.SetTempDirectory(mySettingTmpDir); // initialise value in MagickNet

            // max mem percent
            float myMaxMemPct = Properties.Settings.Default.MaxMemPct;

            Globals.myMaxMemPct = myMaxMemPct;
            settingMaxMem.Text = myMaxMemPct.ToString();
            // get total system memory

            long totalMem = (long)new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;
            //using the ByteSize package from NuGet makes this so much easier!
            var totalMemGiB = ByteSize.FromBytes(totalMem);
            settingTotalMem.Text = totalMemGiB.ToString("GiB");

            float maxAssignedMem = totalMem * myMaxMemPct;
            var maxAssignedMemVal = ByteSize.FromBytes(maxAssignedMem);

            settingMaxMemoryAssigned.Text = maxAssignedMemVal.ToString("GiB");

            comboBoxWatermarkLoc.SelectedIndex = 0;
            watermarkTransparency.Value = Globals.waterMarkTransparency; // set value on form
            tbWatermarkHeight.Text = Globals.waterMarkHeight.ToString(); // set value on form
            tbWatermarkWidth.Text = Globals.waterMarkWidth.ToString(); // set value on form




            //try
            //{
            //    ResourceLimits.Memory = (ulong)maxAssignedMem;

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("Unable to allocate memory. Try reducing Max Memory (%)");
            //}

            // jpeg quality
            uint mySettingJpegQuality = Properties.Settings.Default.JpegQuality; // get from properties
            Globals.JPEGQuality = mySettingJpegQuality; // set value in globals
            settingJpegQuality.Value = mySettingJpegQuality; // set value on form


            // quantize colours
            uint mySettingQuantizeColors = Properties.Settings.Default.QuantizeColours; // get from properties
            Globals.myQuantizeColors = mySettingQuantizeColors; // set value in globals
            numericQuantizeColours.Value = mySettingQuantizeColors;

            // pctskew
            uint mySettingSkewPct = Properties.Settings.Default.SkewPct;
            Globals.mySkewPct = mySettingSkewPct;
            settingSkewPct.Value = mySettingSkewPct;

        }

        private void fSettings_Load(object sender, EventArgs e)
        {
            comboBoxWatermarkLoc.SelectedIndex = 0; // set default to top left            
            this.watermarkTransparency.Value = Globals.waterMarkTransparency;
            this.Refresh();
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            // code here to write settings to properties and globals
            Properties.Settings.Default.TempDirectory = settingTempDir.Text;
            Globals.myTempPath = settingTempDir.Text;


            Properties.Settings.Default.MaxMemPct = (float)Convert.ToDouble(settingMaxMem.Text);
            Globals.myMaxMemPct = (float)Convert.ToDouble(settingMaxMem.Text);

            // code here to write settings to properties and globals            
            Properties.Settings.Default.JpegQuality = ((uint)settingJpegQuality.Value);
            Globals.JPEGQuality = Properties.Settings.Default.JpegQuality;
            Properties.Settings.Default.QuantizeColours = ((uint)numericQuantizeColours.Value);
            Globals.myQuantizeColors = ((uint)numericQuantizeColours.Value);
            Globals.mySkewPct = ((uint)settingSkewPct.Value);
            Properties.Settings.Default.SkewPct = ((uint)settingSkewPct.Value);
            // allocate memory once OK is hit
            long totalMem = (long)new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;
            string userMaxMemPct = settingMaxMem.Text;

            float myMaxMemPct = float.Parse(userMaxMemPct);

            float maxAssignedMem = totalMem * myMaxMemPct;
            var maxAssignedMemVal = ByteSize.FromBytes(maxAssignedMem);
            float memToAllocate = (float)totalMem * ((float)myMaxMemPct);
            Globals.myMaxMemPct = memToAllocate;
            Globals.waterMarkWidth = Convert.ToUInt32(tbWatermarkWidth.Text);
            Globals.waterMarkHeight = Convert.ToUInt32(tbWatermarkHeight.Text);
            Globals.waterMarkTransparency = (int)watermarkTransparency.Value;
            Globals.waterMarkLocation = comboBoxWatermarkLoc.SelectedIndex;

            // write a debug line on how much memory we are allocating
            // convert to GB by dividing by 1024^3
            double debugMemPrint = memToAllocate / (1024.0 * 1024.0 * 1024.0);
            Debug.WriteLine($"Request to allocate: {debugMemPrint.ToString("F2")} GiB of memory");

            try
            {
                ResourceLimits.Memory = (ulong)(memToAllocate);
                Debug.WriteLine($"Successfully allocated: {debugMemPrint.ToString("F2")} GiB of memory");

            }

            catch (Exception ex)
            {
                String errMsg = "Oh no. Something went wrong. Please try again." + ex.Message;
                MessageBox.Show(errMsg);

            }




            Properties.Settings.Default.Save();

            this.Close();


        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void settingMaxMem_TextChanged(object sender, EventArgs e)
        {

            long totalMem = (long)new Microsoft.VisualBasic.Devices.ComputerInfo().TotalPhysicalMemory;
            string userMaxMemPct = settingMaxMem.Text;

            float myMaxMemPct = float.Parse(userMaxMemPct);

            float maxAssignedMem = totalMem * myMaxMemPct;
            var maxAssignedMemVal = ByteSize.FromBytes(maxAssignedMem);


            settingMaxMemoryAssigned.Text = maxAssignedMemVal.ToString("GiB"); // set settingMaxMemoryAssigned text label to the value of maxAssignedMemVal


        }

        private void toolTip2_Popup(object sender, PopupEventArgs e)
        {

        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1.ShowDialog(this);
            string tmpFolder = folderBrowserDialog1.SelectedPath;
            settingTempDir.Text = tmpFolder;

        }

        private void watermarkTransparency_ValueChanged(object sender, EventArgs e)
        {
            Globals.waterMarkTransparency = (int)watermarkTransparency.Value;
        }

        private void comboBoxWatermarkLoc_SelectedIndexChanged(object sender, EventArgs e)
        {
            Globals.waterMarkLocation = comboBoxWatermarkLoc.SelectedIndex;
        }

        private void bCaptionFont_Click(object sender, EventArgs e)
        {
            // fontDialog1.ShowDialog(this);            
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                Globals.waterMarkFont = fontDialog1.Font; // set the font in globals
                bCaptionFont.Text = fontDialog1.Font.Name + " " + fontDialog1.Font.Size.ToString("F1") + "pt"; // update button text to show selected font
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                Globals.captionColor = new MagickColor(colorDialog1.Color.R, colorDialog1.Color.G, colorDialog1.Color.B); // set the color in globals
                bCaptionColor.BackColor = colorDialog1.Color; // update button background to show selected color
            }
        }
    }
}
