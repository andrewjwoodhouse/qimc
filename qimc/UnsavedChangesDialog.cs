namespace qimc
{
    public enum UnsavedChangesAction
    {
        Cancel,
        SaveAsNew,
        OverwriteOriginal,
        DontSave
    }

    public class UnsavedChangesDialog : Form
    {
        public UnsavedChangesAction SelectedAction { get; private set; } = UnsavedChangesAction.Cancel;

        public UnsavedChangesDialog(string originalFilePath)
        {
            Text = "Unsaved Changes";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 178);

            string fileName = !string.IsNullOrEmpty(originalFilePath)
                ? Path.GetFileName(originalFilePath)
                : "This image";

            var lblHeader = new Label
            {
                Text = "Save changes before closing?",
                Font = ModernTheme.CreateFont(12.5f, FontStyle.Bold),
                Location = new Point(22, 20),
                AutoSize = true
            };

            var lblBody = new Label
            {
                Text = $"\"{fileName}\" has unsaved modifications. You can save it as a new image file, overwrite the original file, or discard your changes.",
                Location = new Point(22, 52),
                Size = new Size(496, 48),
                Tag = "Muted"
            };

            var btnSaveNew = new Button
            {
                Text = "Save as New...",
                Location = new Point(22, 120),
                Size = new Size(134, 34)
            };
            btnSaveNew.Click += (s, e) =>
            {
                SelectedAction = UnsavedChangesAction.SaveAsNew;
                DialogResult = DialogResult.OK;
                Close();
            };

            bool canOverwrite = !string.IsNullOrWhiteSpace(originalFilePath);
            var btnOverwrite = new Button
            {
                Text = "Overwrite Original",
                Location = new Point(166, 120),
                Size = new Size(138, 34),
                Enabled = canOverwrite
            };
            btnOverwrite.Click += (s, e) =>
            {
                SelectedAction = UnsavedChangesAction.OverwriteOriginal;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnDontSave = new Button
            {
                Text = "Don't Save",
                Location = new Point(314, 120),
                Size = new Size(102, 34)
            };
            btnDontSave.Click += (s, e) =>
            {
                SelectedAction = UnsavedChangesAction.DontSave;
                DialogResult = DialogResult.OK;
                Close();
            };

            var btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(426, 120),
                Size = new Size(92, 34),
                DialogResult = DialogResult.Cancel
            };
            btnCancel.Click += (s, e) =>
            {
                SelectedAction = UnsavedChangesAction.Cancel;
                Close();
            };

            AcceptButton = btnSaveNew;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[]
            {
                lblHeader, lblBody,
                btnSaveNew, btnOverwrite, btnDontSave, btnCancel
            });

            ModernTheme.Apply(this, btnSaveNew);
        }
    }
}

