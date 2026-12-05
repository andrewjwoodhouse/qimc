using System.Windows.Forms;

namespace qimc
{
    public class CustomPictureBox : PictureBox
    {
        public event MouseEventHandler MouseWheelZoom;

        public CustomPictureBox()
        {
            DoubleBuffered = true;
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            MouseWheelZoom?.Invoke(this, e);
        }
    }
}