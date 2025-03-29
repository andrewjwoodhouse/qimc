using ImageMagick;

namespace qimc
{
    public partial class ImageAdjustments : Form
    {
        public ImageAdjustments()
        {
            InitializeComponent();

        }



        private void button1_Click(object sender, EventArgs e)
        {
            ColorDialog srcColorDlg = new ColorDialog();
            if (srcColorDlg.ShowDialog() == DialogResult.OK)
            {
                Globals.srcColor = srcColorDlg.Color;
                srcColorPreview.BackColor = srcColorDlg.Color;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            ColorDialog tgtColorDlg = new ColorDialog();
            if (tgtColorDlg.ShowDialog() == DialogResult.OK)
            {
                Globals.tgtColor = tgtColorDlg.Color;
                tgtColorPreview.BackColor = tgtColorDlg.Color;
            }
        }


        private void bOK_Click(object sender, EventArgs e)
        {
            int fuzzfactor = (int)fuzzControl.Value;
            ImageDisplay imageDisplay = (ImageDisplay)Application.OpenForms["imageDisplay"];
            imageDisplay.ChangeColor(Globals.myImage, Globals.srcColor, Globals.tgtColor, fuzzfactor);
            imageDisplay.UpdatePictureBox(Globals.myImage.ToBitmap());
            this.Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }



}
