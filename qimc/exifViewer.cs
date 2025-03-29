using ImageMagick;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace qimc
{
    public partial class exifViewer : Form
    {
        public exifViewer()
        {
            InitializeComponent();
            dataGridView0 = new DataGridView { Dock = DockStyle.Fill };
            this.Controls.Add(dataGridView0);
            dataGridView0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView0.ColumnCount = 2;
            dataGridView0.Columns[0].Name = "Tag";
            //dataGridView0.Columns[1].Name = "DataType";
            dataGridView0.Columns[1].Name = "Value";
            
            var exifProfile = Globals.myImage.GetExifProfile();
            foreach (var value in exifProfile.Values)
            {
                //Debug.WriteLine("id: {0} type: ({1}): value:{2}", value.Tag, value.DataType, value.ToString());
                string[] row = new string[] {value.Tag.ToString(),value.ToString()};
                dataGridView0.Rows.Add(row);
                

            }            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
