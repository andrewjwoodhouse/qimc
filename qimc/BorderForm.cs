namespace qimc
{
    public class BorderForm : Form
    {
        private readonly NumericUpDown _numWidth;
        private readonly NumericUpDown _numHeight;
        private readonly CheckBox _chkLinkSides;
        private readonly Button _btnColor;
        private Color _selectedColor = Color.Black;

        public uint BorderWidth => (uint)_numWidth.Value;
        public uint BorderHeight => (uint)_numHeight.Value;
        public Color BorderColor => _selectedColor;

        public BorderForm()
        {
            Text = "Add Border";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(360, 225);

            var lblWidth = new Label
            {
                Text = "Horizontal border (px):",
                Location = new Point(20, 24),
                AutoSize = true
            };
            _numWidth = new NumericUpDown
            {
                Location = new Point(175, 20),
                Size = new Size(150, 23),
                Minimum = 1,
                Maximum = 2000,
                Value = 20
            };

            var lblHeight = new Label
            {
                Text = "Vertical border (px):",
                Location = new Point(20, 62),
                AutoSize = true
            };
            _numHeight = new NumericUpDown
            {
                Location = new Point(175, 58),
                Size = new Size(150, 23),
                Minimum = 1,
                Maximum = 2000,
                Value = 20
            };

            _chkLinkSides = new CheckBox
            {
                Text = "Same width on all sides",
                Location = new Point(175, 90),
                AutoSize = true,
                Checked = true
            };
            _chkLinkSides.CheckedChanged += (s, e) =>
            {
                _numHeight.Enabled = !_chkLinkSides.Checked;
                if (_chkLinkSides.Checked)
                {
                    _numHeight.Value = _numWidth.Value;
                }
            };
            _numWidth.ValueChanged += (s, e) =>
            {
                if (_chkLinkSides.Checked)
                {
                    _numHeight.Value = _numWidth.Value;
                }
            };
            _numHeight.Enabled = false;

            var lblColor = new Label
            {
                Text = "Border colour:",
                Location = new Point(20, 128),
                AutoSize = true
            };
            _btnColor = new Button
            {
                Location = new Point(175, 122),
                Size = new Size(150, 28),
                UseVisualStyleBackColor = false,
                Tag = "ColorSwatch"
            };
            _btnColor.Click += (s, e) =>
            {
                using var colorDialog = new ColorDialog { Color = _selectedColor, FullOpen = true };
                if (colorDialog.ShowDialog(this) == DialogResult.OK)
                {
                    _selectedColor = colorDialog.Color;
                    UpdateColorButton();
                }
            };
            UpdateColorButton();

            var btnOK = new Button
            {
                Text = "Apply",
                Location = new Point(165, 174),
                Size = new Size(76, 30),
                DialogResult = DialogResult.OK,
                UseVisualStyleBackColor = true
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(249, 174),
                Size = new Size(76, 30),
                DialogResult = DialogResult.Cancel,
                UseVisualStyleBackColor = true
            };

            AcceptButton = btnOK;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                lblWidth, _numWidth,
                lblHeight, _numHeight,
                _chkLinkSides,
                lblColor, _btnColor,
                btnOK, btnCancel
            });

            ModernTheme.Apply(this, btnOK);
            UpdateColorButton();
        }

        private void UpdateColorButton()
        {
            _btnColor.BackColor = _selectedColor;
            double lum = (0.299 * _selectedColor.R + 0.587 * _selectedColor.G + 0.114 * _selectedColor.B) / 255.0;
            _btnColor.ForeColor = lum > 0.5 ? Color.Black : Color.White;
            _btnColor.Text = $"#{_selectedColor.R:X2}{_selectedColor.G:X2}{_selectedColor.B:X2}";
        }
    }
}

