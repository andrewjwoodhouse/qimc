namespace qimc
{
    public partial class ImageAdjustments : Form
    {
        private Cursor _colorPickerCursor;

        public ImageAdjustments()
        {
            InitializeComponent();
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            label1.Tag = "Muted";
            ModernTheme.Apply(this, bOK);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using var srcColorDlg = new ColorDialog { Color = Globals.srcColor };
            if (srcColorDlg.ShowDialog(this) == DialogResult.OK)
            {
                SetSourceColor(srcColorDlg.Color);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using var tgtColorDlg = new ColorDialog { Color = Globals.tgtColor };
            if (tgtColorDlg.ShowDialog(this) == DialogResult.OK)
            {
                SetTargetColor(tgtColorDlg.Color);
            }
        }

        private void srcColorPreview_Click(object sender, EventArgs e)
        {
            rbPickSource.Checked = true;
        }

        private void tgtColorPreview_Click(object sender, EventArgs e)
        {
            rbPickTarget.Checked = true;
        }

        private void EyedropperMode_CheckedChanged(object sender, EventArgs e)
        {
            UpdatePreviewBorders();
        }

        private void UpdatePreviewBorders()
        {
            srcColorPreview.BorderStyle = rbPickSource.Checked ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
            tgtColorPreview.BorderStyle = rbPickTarget.Checked ? BorderStyle.Fixed3D : BorderStyle.FixedSingle;
        }

        private void bOK_Click(object sender, EventArgs e)
        {
            if (Globals.myImage == null)
            {
                MessageBox.Show("No image is currently loaded.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double fuzzFactor = (double)fuzzControl.Value;
            if (Application.OpenForms["ImageDisplay"] is ImageDisplay imageDisplay)
            {
                try
                {
                    imageDisplay.PushUndoState();
                    imageDisplay.ChangeColor(Globals.myImage, Globals.srcColor, Globals.tgtColor, fuzzFactor);
                    imageDisplay.UpdateImage(Globals.myImage);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error replacing colour: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            Close();
        }

        private void bCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        public void SetSourceColor(Color color)
        {
            Globals.srcColor = color;
            srcColorPreview.BackColor = color;
        }

        public void SetTargetColor(Color color)
        {
            Globals.tgtColor = color;
            tgtColorPreview.BackColor = color;
        }

        public void SetPickedColor(Color color, bool forceTarget = false)
        {
            if (forceTarget || rbPickTarget.Checked)
            {
                SetTargetColor(color);
            }
            else
            {
                SetSourceColor(color);
            }
        }

        private void ImageAdjustments_Load(object sender, EventArgs e)
        {
            srcColorPreview.BackColor = Globals.srcColor;
            tgtColorPreview.BackColor = Globals.tgtColor;
            UpdatePreviewBorders();

            if (Application.OpenForms["ImageDisplay"] is ImageDisplay imageDisplay)
            {
                using var stream = new MemoryStream(Properties.Resources.icons8_color_selector_48);
                _colorPickerCursor = new Cursor(stream);
                imageDisplay.ColorPickerCursor = _colorPickerCursor;
                imageDisplay.Cursor = _colorPickerCursor;
                imageDisplay.imageDisplayBox.Cursor = _colorPickerCursor;
            }
        }

        private void ImageAdjustments_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Application.OpenForms["ImageDisplay"] is ImageDisplay imageDisplay)
            {
                imageDisplay.ColorPickerCursor = null;
                imageDisplay.Cursor = Cursors.Default;
                imageDisplay.imageDisplayBox.Cursor = Cursors.Default;
            }

            _colorPickerCursor?.Dispose();
            _colorPickerCursor = null;
        }
    }
}
