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

            _headerFont = ModernTheme.CreateFont(10f, FontStyle.Bold);
            _cellFont = ModernTheme.CreateFont(9.5f, FontStyle.Regular);

            var exifProfile = Globals.myImage?.GetExifProfile();
            bool hasGps = ExifGpsHelper.TryExtractGps(exifProfile, out GpsLocation gpsLocation);

            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = hasGps ? 3 : 2,
                ColumnCount = 1,
                Padding = new Padding(10)
            };

            Button mapButton = null;
            int gridRow = 0;

            if (hasGps)
            {
                tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                gridRow = 1;

                var gpsBanner = new Panel
                {
                    Dock = DockStyle.Fill,
                    Height = 52,
                    Margin = new Padding(0, 0, 0, 10),
                    Padding = new Padding(12, 8, 12, 8),
                    BackColor = ModernTheme.Surface,
                    Tag = "PreserveColors"
                };

                var lblGps = new Label
                {
                    Text = $"GPS Location:  {gpsLocation.FormattedCoordinates}",
                    Font = ModernTheme.CreateFont(9.5f, FontStyle.Bold),
                    ForeColor = ModernTheme.TextPrimary,
                    AutoSize = true,
                    Location = new Point(12, 16),
                    Tag = "PreserveColors"
                };

                mapButton = new Button
                {
                    Text = "Open in Google Maps",
                    Size = new Size(160, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                mapButton.Click += (s, e) => ExifGpsHelper.OpenInGoogleMaps(gpsLocation, this);

                var copyCoordsButton = new Button
                {
                    Text = "Copy Coords",
                    Size = new Size(105, 32),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right
                };
                copyCoordsButton.Click += (s, e) =>
                {
                    Clipboard.SetText(gpsLocation.DecimalPair);
                    copyCoordsButton.Text = "Copied!";
                };

                void PositionGpsButtons()
                {
                    int right = gpsBanner.ClientSize.Width - 10;
                    mapButton.Location = new Point(right - mapButton.Width, 10);
                    copyCoordsButton.Location = new Point(mapButton.Left - copyCoordsButton.Width - 8, 10);
                }

                gpsBanner.Resize += (s, e) => PositionGpsButtons();
                gpsBanner.Controls.AddRange(new Control[] { lblGps, copyCoordsButton, mapButton });
                PositionGpsButtons();

                tableLayout.Controls.Add(gpsBanner, 0, 0);
            }

            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Reuse Designer's dataGridView0 instead of creating a duplicate control
            Controls.Remove(dataGridView0);
            dataGridView0.Visible = true;
            dataGridView0.Dock = DockStyle.Fill;
            dataGridView0.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView0.ColumnHeadersDefaultCellStyle.Font = _headerFont;
            dataGridView0.DefaultCellStyle.Font = _cellFont;
            dataGridView0.RowHeadersVisible = false;
            dataGridView0.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView0.AllowUserToAddRows = false;
            dataGridView0.ReadOnly = true;

            dataGridView0.ColumnCount = 2;
            dataGridView0.Columns[0].Name = "Tag";
            dataGridView0.Columns[1].Name = "Value";

            if (hasGps)
            {
                dataGridView0.Rows.Add("GPS Coordinates (Decimal)", gpsLocation.DecimalPair);
                dataGridView0.Rows.Add("Google Maps Link", gpsLocation.GoogleMapsUrl);
            }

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
                Margin = new Padding(0, 10, 0, 0)
            };
            okButton.Click += button1_Click;
            AcceptButton = okButton;
            CancelButton = okButton;

            tableLayout.Controls.Add(dataGridView0, 0, gridRow);
            tableLayout.Controls.Add(okButton, 0, gridRow + 1);

            Controls.Add(tableLayout);
            // Ensure tableLayout docks below menuStrip1 rather than overlapping it
            tableLayout.BringToFront();

            StartPosition = FormStartPosition.CenterParent;
            if (mapButton != null)
                ModernTheme.Apply(this, okButton, mapButton);
            else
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
