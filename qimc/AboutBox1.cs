using System.Reflection;

namespace qimc
{
    public partial class AboutBox1 : Form
    {
        public AboutBox1()
        {
            InitializeComponent();

            var version = Assembly.GetExecutingAssembly().GetName().Version;
            if (version != null)
            {
                lVerTxt.Text = $"v{version.Major}.{version.Minor}.{Math.Max(0, version.Build)}";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
