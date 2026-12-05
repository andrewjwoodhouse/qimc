using System.Drawing.Text;

namespace qimc
{
    public class CaptionForm : Form
    {
        private readonly TextBox _txtCaption;
        private readonly ComboBox _cbFontFamily;
        private readonly NumericUpDown _numFontSize;
        private readonly CheckBox _chkBold;
        private readonly CheckBox _chkItalic;
        private readonly Button _btnColor;
        private readonly Button _btnFontDialog;
        private readonly Label _lblPreview;
        private readonly Button _btnOK;
        private readonly Button _btnCancel;

        private Color _selectedColor;
        private Font _previewFont;
        private bool _updatingControls;

        public string CaptionText => _txtCaption.Text;
        public Font SelectedFont { get; private set; }
        public Color SelectedColor => _selectedColor;

        public CaptionForm(Font initialFont, Color initialColor, Size? targetImageSize = null, string initialText = "Sample Caption")
        {
            Text = "Add Caption";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 385);

            initialFont ??= new Font("Arial", 8.25f);
            _selectedColor = initialColor.IsEmpty ? Color.Red : initialColor;

            // Caption Text
            var lblText = new Label
            {
                Text = "Caption Text:",
                Location = new Point(16, 18),
                AutoSize = true
            };
            _txtCaption = new TextBox
            {
                Location = new Point(110, 15),
                Size = new Size(410, 23),
                Text = initialText
            };
            _txtCaption.TextChanged += (s, e) => UpdatePreview();

            // Font Family
            var lblFont = new Label
            {
                Text = "Font:",
                Location = new Point(16, 56),
                AutoSize = true
            };
            _cbFontFamily = new ComboBox
            {
                Location = new Point(110, 52),
                Size = new Size(310, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            using (var installedFonts = new InstalledFontCollection())
            {
                foreach (var family in installedFonts.Families.OrderBy(f => f.Name))
                {
                    _cbFontFamily.Items.Add(family.Name);
                }
            }
            int familyIdx = _cbFontFamily.Items.IndexOf(initialFont.FontFamily.Name);
            _cbFontFamily.SelectedIndex = familyIdx >= 0 ? familyIdx : (_cbFontFamily.Items.Count > 0 ? 0 : -1);
            _cbFontFamily.SelectedIndexChanged += (s, e) => UpdatePreview();

            _btnFontDialog = new Button
            {
                Text = "More...",
                Location = new Point(430, 51),
                Size = new Size(90, 25),
                UseVisualStyleBackColor = true
            };
            _btnFontDialog.Click += BtnFontDialog_Click;

            // Font Size & Style
            var lblSize = new Label
            {
                Text = "Font Size (pt):",
                Location = new Point(16, 94),
                AutoSize = true
            };
            _numFontSize = new NumericUpDown
            {
                Location = new Point(110, 91),
                Size = new Size(85, 23),
                Minimum = 1,
                Maximum = 500,
                DecimalPlaces = 2,
                Increment = 1,
                Value = (decimal)Math.Clamp(initialFont.Size, 1f, 500f)
            };
            _numFontSize.ValueChanged += (s, e) => UpdatePreview();

            _chkBold = new CheckBox
            {
                Text = "Bold",
                Location = new Point(215, 93),
                AutoSize = true,
                Checked = initialFont.Bold
            };
            _chkBold.CheckedChanged += (s, e) => UpdatePreview();

            _chkItalic = new CheckBox
            {
                Text = "Italic",
                Location = new Point(280, 93),
                AutoSize = true,
                Checked = initialFont.Italic
            };
            _chkItalic.CheckedChanged += (s, e) => UpdatePreview();

            var lblImageDims = new Label
            {
                Text = targetImageSize.HasValue
                    ? $"Image: {targetImageSize.Value.Width} × {targetImageSize.Value.Height} px"
                    : string.Empty,
                Location = new Point(350, 94),
                AutoSize = true,
                Tag = "Muted"
            };

            // Colour
            var lblColor = new Label
            {
                Text = "Colour:",
                Location = new Point(16, 134),
                AutoSize = true
            };
            _btnColor = new Button
            {
                Location = new Point(110, 128),
                Size = new Size(160, 28),
                UseVisualStyleBackColor = false,
                Tag = "ColorSwatch"
            };
            _btnColor.Click += BtnColor_Click;
            UpdateColorButton();

            // Preview box
            var previewGroup = new GroupBox
            {
                Text = "Text Style Preview",
                Location = new Point(16, 168),
                Size = new Size(504, 118)
            };
            var previewPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = ModernTheme.Canvas,
                Tag = "Canvas"
            };
            _lblPreview = new Label
            {
                AutoSize = true,
                Location = new Point(8, 8),
                BackColor = Color.Transparent,
                Tag = "PreserveColors"
            };
            previewPanel.Controls.Add(_lblPreview);
            previewGroup.Controls.Add(previewPanel);

            // Placement instructions
            var lblHint = new Label
            {
                Text = "Next: click or drag directly on the image to see how the caption looks and choose its exact position before applying.",
                Location = new Point(16, 294),
                Size = new Size(504, 34),
                Font = ModernTheme.CreateFont(8.5f, FontStyle.Italic),
                Tag = "Muted"
            };

            // OK / Cancel
            _btnOK = new Button
            {
                Text = "Place on Image...",
                Location = new Point(292, 338),
                Size = new Size(135, 32),
                UseVisualStyleBackColor = true
            };
            _btnOK.Click += BtnOK_Click;

            _btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(435, 338),
                Size = new Size(85, 32),
                DialogResult = DialogResult.Cancel,
                UseVisualStyleBackColor = true
            };

            AcceptButton = _btnOK;
            CancelButton = _btnCancel;

            Controls.AddRange(new Control[]
            {
                lblText, _txtCaption,
                lblFont, _cbFontFamily, _btnFontDialog,
                lblSize, _numFontSize, _chkBold, _chkItalic, lblImageDims,
                lblColor, _btnColor,
                previewGroup,
                lblHint,
                _btnOK, _btnCancel
            });

            ModernTheme.Apply(this, _btnOK);
            UpdateColorButton();
            UpdatePreview();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            _txtCaption.Focus();
            _txtCaption.SelectAll();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _lblPreview.Font = Font;
            _previewFont?.Dispose();
            _previewFont = null;
            base.OnFormClosed(e);
        }

        private Font BuildSelectedFont()
        {
            string familyName = _cbFontFamily.SelectedItem?.ToString() ?? "Arial";
            float size = (float)_numFontSize.Value;
            FontStyle style = FontStyle.Regular;
            if (_chkBold.Checked) style |= FontStyle.Bold;
            if (_chkItalic.Checked) style |= FontStyle.Italic;

            try
            {
                return new Font(familyName, size, style);
            }
            catch
            {
                try
                {
                    return new Font(familyName, size, FontStyle.Regular);
                }
                catch
                {
                    return new Font("Arial", size, style);
                }
            }
        }

        private void UpdateColorButton()
        {
            _btnColor.BackColor = _selectedColor;
            double luminance = (0.299 * _selectedColor.R + 0.587 * _selectedColor.G + 0.114 * _selectedColor.B) / 255.0;
            _btnColor.ForeColor = luminance > 0.5 ? Color.Black : Color.White;
            _btnColor.Text = $"#{_selectedColor.R:X2}{_selectedColor.G:X2}{_selectedColor.B:X2}";
        }

        private void UpdatePreview()
        {
            if (_updatingControls)
                return;

            var oldFont = _previewFont;
            _previewFont = BuildSelectedFont();
            _lblPreview.Font = _previewFont;
            _lblPreview.ForeColor = _selectedColor;
            _lblPreview.Text = string.IsNullOrEmpty(_txtCaption.Text) ? " " : _txtCaption.Text;
            oldFont?.Dispose();
        }

        private void BtnFontDialog_Click(object sender, EventArgs e)
        {
            using var currentFont = BuildSelectedFont();
            using var fontDialog = new FontDialog { Font = currentFont };
            if (fontDialog.ShowDialog(this) == DialogResult.OK)
            {
                _updatingControls = true;
                try
                {
                    int idx = _cbFontFamily.Items.IndexOf(fontDialog.Font.FontFamily.Name);
                    if (idx >= 0) _cbFontFamily.SelectedIndex = idx;
                    _numFontSize.Value = (decimal)Math.Clamp(fontDialog.Font.Size, (float)_numFontSize.Minimum, (float)_numFontSize.Maximum);
                    _chkBold.Checked = fontDialog.Font.Bold;
                    _chkItalic.Checked = fontDialog.Font.Italic;
                }
                finally
                {
                    _updatingControls = false;
                }
                UpdatePreview();
            }
        }

        private void BtnColor_Click(object sender, EventArgs e)
        {
            using var colorDialog = new ColorDialog { Color = _selectedColor, FullOpen = true };
            if (colorDialog.ShowDialog(this) == DialogResult.OK)
            {
                _selectedColor = colorDialog.Color;
                UpdateColorButton();
                UpdatePreview();
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_txtCaption.Text))
            {
                MessageBox.Show("Please enter caption text.", "Caption Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtCaption.Focus();
                return;
            }

            SelectedFont = BuildSelectedFont();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
