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

            // Create layout panel
            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
            };
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // DataGridView fills most space
            tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Button row

            // Create and configure DataGridView
            dataGridView0 = new DataGridView { Dock = DockStyle.Fill };

            // Styling for better readability
            dataGridView0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView0.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridView0.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dataGridView0.DefaultCellStyle.BackColor = Color.White;
            dataGridView0.DefaultCellStyle.ForeColor = Color.Black;
            dataGridView0.EnableHeadersVisualStyles = false;
            dataGridView0.ColumnHeadersDefaultCellStyle.BackColor = Color.LightGray;
            dataGridView0.RowHeadersVisible = false;
            dataGridView0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView0.AllowUserToAddRows = false;
            dataGridView0.ReadOnly = true;

            dataGridView0.ColumnCount = 2;
            dataGridView0.Columns[0].Name = "Tag";
            dataGridView0.Columns[1].Name = "Value";

            var exifProfile = Globals.myImage.GetExifProfile();
            if (exifProfile != null)
            {
                foreach (var value in exifProfile.Values)
                {
                    string[] row = new string[] { value.Tag.ToString(), value.ToString() };
                    dataGridView0.Rows.Add(row);
                }
            }

            // Create OK button
            var okButton = new Button { Text = "OK", Dock = DockStyle.Right };
            okButton.Click += button1_Click;

            // Add controls to layout
            tableLayout.Controls.Add(dataGridView0, 0, 0);
            tableLayout.Controls.Add(okButton, 0, 1);

            // Add layout to form
            this.Controls.Add(tableLayout);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
