using ImageMagick;

namespace qimc
{
    public partial class exifViewer : Form
    {
        private readonly Font _headerFont;
        private readonly Font _cellFont;

        public exifViewer()
        {
            InitializeComponent();

            _headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
            _cellFont = new Font("Segoe UI", 10);

            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
            };
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Reuse Designer's dataGridView0 instead of creating a duplicate control
            Controls.Remove(dataGridView0);
            dataGridView0.Visible = true;
            dataGridView0.Dock = DockStyle.Fill;
            dataGridView0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView0.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            dataGridView0.DefaultCellStyle.Font = _cellFont;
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

            var exifProfile = Globals.myImage?.GetExifProfile();
            if (exifProfile != null)
            {
                foreach (var value in exifProfile.Values)
                {
                    string displayValue = FormatExifValue(value);
                    dataGridView0.Rows.Add(value.Tag.ToString(), displayValue);
                }
            }

            var okButton = new Button
            {
                Text = "OK",
                Dock = DockStyle.Right,
                Size = new Size(90, 32),
                Margin = new Padding(8)
            };
            okButton.Click += button1_Click;
            AcceptButton = okButton;
            CancelButton = okButton;

            tableLayout.Padding = new Padding(8, 8, 8, 8);
            tableLayout.Controls.Add(dataGridView0, 0, 0);
            tableLayout.Controls.Add(okButton, 0, 1);

            Controls.Add(tableLayout);
            // Ensure tableLayout docks below menuStrip1 rather than overlapping it
            tableLayout.BringToFront();

            StartPosition = FormStartPosition.CenterParent;
            ModernTheme.Apply(this, okButton);
        }

        private static string FormatExifValue(IExifValue value)
        {
            var raw = value.GetValue();
            return raw switch
            {
                ushort[] shorts => string.Join(", ", shorts),
                uint[] uints => string.Join(", ", uints),
                byte[] bytes => BitConverter.ToString(bytes.Take(32).ToArray()) +
                                (bytes.Length > 32 ? $" ... ({bytes.Length} bytes)" : string.Empty),
                int[] ints => string.Join(", ", ints),
                short[] sshorts => string.Join(", ", sshorts),
                long[] longs => string.Join(", ", longs),
                double[] doubles => string.Join(", ", doubles),
                float[] floats => string.Join(", ", floats),
                Rational[] rationals => string.Join(", ", rationals.Select(r => $"{r.Numerator}/{r.Denominator}")),
                SignedRational[] signedRationals => string.Join(", ", signedRationals.Select(r => $"{r.Numerator}/{r.Denominator}")),
                _ => value.ToString() ?? string.Empty
            };
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _headerFont?.Dispose();
            _cellFont?.Dispose();
            base.OnFormClosed(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void closeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void exportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView0.Rows.Count == 0)
            {
                MessageBox.Show("No EXIF data found to export.", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.None);
                return;
            }

            using var saveFileDialog = new SaveFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Save EXIF Data"
            };

            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    using (var writer = new StreamWriter(saveFileDialog.FileName))
                    {
                        writer.WriteLine("Tag,Value");
                        foreach (DataGridViewRow row in dataGridView0.Rows)
                        {
                            if (!row.IsNewRow)
                            {
                                string tag = row.Cells[0].Value?.ToString()?.Replace("\"", "\"\"") ?? string.Empty;
                                string val = row.Cells[1].Value?.ToString()?.Replace("\"", "\"\"") ?? string.Empty;
                                writer.WriteLine($"\"{tag}\",\"{val}\"");
                            }
                        }
                    }

                    MessageBox.Show("EXIF data exported successfully.", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.None);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to export EXIF data: {ex.Message}", "Export Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
