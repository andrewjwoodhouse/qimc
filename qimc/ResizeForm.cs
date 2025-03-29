using ImageMagick;

namespace qimc
{
    public partial class ResizeForm : Form
    {
        public ResizeForm()
        {
            InitializeComponent();

            // let's get the image dimensions and populate the valWidth and valHeight controls
            uint currImgHeight = Globals.myImage.Height;
            uint currImgWidth = Globals.myImage.Width;
            valHeight.Text = currImgHeight.ToString();
            valWidth.Text = currImgWidth.ToString();

        }

        private void bClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void bDoResize_Click(object sender, EventArgs e)
        {
            string sWidth = valWidth.Text;
            string sHeight = valHeight.Text;
            uint width = Convert.ToUInt32(sWidth);
            uint height = Convert.ToUInt32(sHeight);

            // link to ImageDisplay form to allow us to set the picturebox component
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Resize(width, height);
            ImageDisplay imageDisplay = (ImageDisplay)Application.OpenForms["imageDisplay"];


            imageDisplay.UpdatePictureBox(Globals.myImage.ToBitmap());
            imageDisplay.Refresh();

            Cursor.Current = Cursors.Default;
            MessageBox.Show("Resize done");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sWidth = valWidth.Text;
            string sHeight = valHeight.Text;
            uint width = Convert.ToUInt32(sWidth);
            uint height = Convert.ToUInt32(sHeight);

            var size = new MagickGeometry(width, height);
            size.IgnoreAspectRatio = true;

            // link to ImageDisplay form to allow us to set the picturebox component
            Cursor.Current = Cursors.WaitCursor;
            Globals.myImage.Resize(size);
            ImageDisplay imageDisplay = (ImageDisplay)Application.OpenForms["imageDisplay"];


            imageDisplay.UpdatePictureBox(Globals.myImage.ToBitmap());
            imageDisplay.Refresh();
            Cursor.Current = Cursors.Default;
            MessageBox.Show("Resize done");
        }
    }
}
