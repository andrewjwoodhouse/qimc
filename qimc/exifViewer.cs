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
                    string displayValue;
                    var raw = value.GetValue();
                    if (raw is ushort[] shorts)
                    {
                        displayValue = string.Join(", ", shorts);
                    }
                    else if (raw is uint[] uints)
                    {
                        displayValue = string.Join(", ", uints);
                    }
                    else if (raw is byte[] bytes)
                    {
                        // Show as hex string (first 32 bytes for preview)
                        displayValue = BitConverter.ToString(bytes.Take(32).ToArray()) +
                            (bytes.Length > 32 ? $" ... ({bytes.Length} bytes)" : "");
                    }
                    else if (raw is int[] ints)
                    {
                        displayValue = string.Join(", ", ints);
                    }
                    else if (raw is short[] sshorts)
                    {
                        displayValue = string.Join(", ", sshorts);
                    }
                    else if (raw is long[] longs)
                    {
                        displayValue = string.Join(", ", longs);
                    }
                    else if (raw is double[] doubles)
                    {
                        displayValue = string.Join(", ", doubles);
                    }
                    else if (raw is float[] floats)
                    {
                        displayValue = string.Join(", ", floats);
                    }
                    else if (raw is ImageMagick.Rational[] rationals)
                    {
                        displayValue = string.Join(", ", rationals.Select(r => $"{r.Numerator}/{r.Denominator}"));
                    }
                    else
                    {
                        displayValue = value.ToString();
                    }
                    string[] row = new string[] { value.Tag.ToString(), displayValue };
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

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Export EXIF data to CSV
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Save EXIF Data"
            };
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                if (dataGridView0.Rows.Count > 0)
                {
                    using (var writer = new System.IO.StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("Tag,Value");
                        foreach (DataGridViewRow row in dataGridView0.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                string tag = row.Cells[0].Value?.ToString()?.Replace("\"", "\"\"") ?? "";
                                string value = row.Cells[1].Value?.ToString()?.Replace("\"", "\"\"") ?? "";
                                writer.WriteLine($"\"{tag}\",\"{value}\"");
                            }
                        }
                    }
                    MessageBox.Show("EXIF data exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No EXIF data found to export.", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
