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

            lVerTxt.Tag = "PreserveColors";
            lVerTxt.ForeColor = ModernTheme.Accent;
            label4.Tag = "Muted";
            label5.Tag = "Muted";
            ModernTheme.Apply(this, button1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
