namespace qimc
{
    public partial class ImageDisplayFullResolution : Form
    {
        public ImageDisplayFullResolution()
        {
            InitializeComponent();

        }





        private void bFit_Click(object sender, EventArgs e)
        {

            panelPicture.AutoScroll = true;
            pbFullRes.SizeMode = PictureBoxSizeMode.AutoSize;

        }

        private void bFit_Click_1(object sender, EventArgs e)
        {

            panelPicture.AutoScroll = false;
            pbFullRes.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void ImageDisplayFullResolution_Load(object sender, EventArgs e)
        {

        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            panelPicture.AutoScroll = false;
            pbFullRes.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            panelPicture.AutoScroll = true;
            pbFullRes.SizeMode = PictureBoxSizeMode.AutoSize;
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
