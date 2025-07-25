using System.Windows.Forms;

public class CustomPictureBox : PictureBox
{
    public event MouseEventHandler MouseWheelZoom;

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        base.OnMouseWheel(e);
        MouseWheelZoom?.Invoke(this, e);
    }
}