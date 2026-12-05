namespace qimc
{
    partial class FolderConvert
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            folderBrowserDialog1 = new FolderBrowserDialog();
            bCancel = new Button();
            bSelectFolder = new Button();
            cbFolderExtSelTarget = new ComboBox();
            label8 = new Label();
            cbFolderExtSel = new ComboBox();
            label7 = new Label();
            gbFolders = new GroupBox();
            lblSourceFolder = new Label();
            txtFolderPath = new Label();
            cbSameAsSource = new CheckBox();
            lblTargetFolder = new Label();
            txtTargetFolderPath = new Label();
            bSelectTargetFolder = new Button();
            bOK = new Button();
            cbFileAppend = new CheckBox();
            txtAppend = new TextBox();
            cbStripMetadata = new CheckBox();
            cbIncludeSubfolders = new CheckBox();
            gbBatchResize = new GroupBox();
            cbBatchResize = new CheckBox();
            lblMaxWidth = new Label();
            numMaxWidth = new NumericUpDown();
            lblMaxHeight = new Label();
            numMaxHeight = new NumericUpDown();
            progressBar1 = new ProgressBar();
            gbCaption = new GroupBox();
            cbAddCaption = new CheckBox();
            lblCaptionText = new Label();
            txtCaptionText = new TextBox();
            lblCaptionPosition = new Label();
            cbCaptionPosition = new ComboBox();
            lblCaptionStyle = new Label();
            bCaptionFont = new Button();
            bCaptionColor = new Button();
            gbFolders.SuspendLayout();
            gbBatchResize.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxHeight).BeginInit();
            gbCaption.SuspendLayout();
            SuspendLayout();
            // 
            // bCancel
            // 
            bCancel.Location = new Point(458, 554);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(75, 28);
            bCancel.TabIndex = 28;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // bOK
            // 
            bOK.Location = new Point(551, 554);
            bOK.Name = "bOK";
            bOK.Size = new Size(75, 28);
            bOK.TabIndex = 29;
            bOK.Text = "Convert";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(28, 25);
            label7.Name = "label7";
            label7.Size = new Size(82, 15);
            label7.TabIndex = 0;
            label7.Text = "Source format";
            // 
            // cbFolderExtSel
            // 
            cbFolderExtSel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFolderExtSel.Location = new Point(118, 22);
            cbFolderExtSel.Name = "cbFolderExtSel";
            cbFolderExtSel.Size = new Size(195, 23);
            cbFolderExtSel.TabIndex = 1;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(28, 65);
            label8.Name = "label8";
            label8.Size = new Size(79, 15);
            label8.TabIndex = 2;
            label8.Text = "Target format";
            // 
            // cbFolderExtSelTarget
            // 
            cbFolderExtSelTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFolderExtSelTarget.Location = new Point(118, 62);
            cbFolderExtSelTarget.Name = "cbFolderExtSelTarget";
            cbFolderExtSelTarget.Size = new Size(195, 23);
            cbFolderExtSelTarget.TabIndex = 3;
            // 
            // cbFileAppend
            // 
            cbFileAppend.AutoSize = true;
            cbFileAppend.Location = new Point(346, 24);
            cbFileAppend.Name = "cbFileAppend";
            cbFileAppend.Size = new Size(202, 19);
            cbFileAppend.TabIndex = 4;
            cbFileAppend.Text = "Append converted filename with:";
            cbFileAppend.UseVisualStyleBackColor = true;
            // 
            // txtAppend
            // 
            txtAppend.Location = new Point(346, 48);
            txtAppend.Name = "txtAppend";
            txtAppend.Size = new Size(280, 23);
            txtAppend.TabIndex = 5;
            txtAppend.Text = "_converted";
            // 
            // cbStripMetadata
            // 
            cbStripMetadata.AutoSize = true;
            cbStripMetadata.Location = new Point(346, 80);
            cbStripMetadata.Name = "cbStripMetadata";
            cbStripMetadata.Size = new Size(195, 19);
            cbStripMetadata.TabIndex = 6;
            cbStripMetadata.Text = "Strip metadata (EXIF / GPS)";
            cbStripMetadata.UseVisualStyleBackColor = true;
            // 
            // cbIncludeSubfolders
            // 
            cbIncludeSubfolders.AutoSize = true;
            cbIncludeSubfolders.Location = new Point(346, 105);
            cbIncludeSubfolders.Name = "cbIncludeSubfolders";
            cbIncludeSubfolders.Size = new Size(155, 19);
            cbIncludeSubfolders.TabIndex = 7;
            cbIncludeSubfolders.Text = "Include subfolders";
            cbIncludeSubfolders.UseVisualStyleBackColor = true;
            // 
            // gbFolders
            // 
            gbFolders.Controls.Add(bSelectTargetFolder);
            gbFolders.Controls.Add(txtTargetFolderPath);
            gbFolders.Controls.Add(lblTargetFolder);
            gbFolders.Controls.Add(cbSameAsSource);
            gbFolders.Controls.Add(bSelectFolder);
            gbFolders.Controls.Add(txtFolderPath);
            gbFolders.Controls.Add(lblSourceFolder);
            gbFolders.Location = new Point(28, 134);
            gbFolders.Name = "gbFolders";
            gbFolders.Size = new Size(598, 134);
            gbFolders.TabIndex = 8;
            gbFolders.TabStop = false;
            gbFolders.Text = "Folders";
            // 
            // lblSourceFolder
            // 
            lblSourceFolder.AutoSize = true;
            lblSourceFolder.Location = new Point(16, 29);
            lblSourceFolder.Name = "lblSourceFolder";
            lblSourceFolder.Size = new Size(80, 15);
            lblSourceFolder.TabIndex = 0;
            lblSourceFolder.Text = "Source folder:";
            // 
            // txtFolderPath
            // 
            txtFolderPath.AutoEllipsis = true;
            txtFolderPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFolderPath.Location = new Point(112, 29);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.Size = new Size(378, 18);
            txtFolderPath.TabIndex = 1;
            txtFolderPath.Text = "Not selected";
            // 
            // bSelectFolder
            // 
            bSelectFolder.Location = new Point(498, 23);
            bSelectFolder.Name = "bSelectFolder";
            bSelectFolder.Size = new Size(84, 28);
            bSelectFolder.TabIndex = 2;
            bSelectFolder.Text = "Browse...";
            bSelectFolder.UseVisualStyleBackColor = true;
            bSelectFolder.Click += bSelectFolder_Click;
            // 
            // cbSameAsSource
            // 
            cbSameAsSource.AutoSize = true;
            cbSameAsSource.Checked = true;
            cbSameAsSource.CheckState = CheckState.Checked;
            cbSameAsSource.Location = new Point(16, 62);
            cbSameAsSource.Name = "cbSameAsSource";
            cbSameAsSource.Size = new Size(330, 19);
            cbSameAsSource.TabIndex = 3;
            cbSameAsSource.Text = "Save converted images in the same folder as source images";
            cbSameAsSource.UseVisualStyleBackColor = true;
            cbSameAsSource.CheckedChanged += cbSameAsSource_CheckedChanged;
            // 
            // lblTargetFolder
            // 
            lblTargetFolder.AutoSize = true;
            lblTargetFolder.Enabled = false;
            lblTargetFolder.Location = new Point(16, 96);
            lblTargetFolder.Name = "lblTargetFolder";
            lblTargetFolder.Size = new Size(78, 15);
            lblTargetFolder.TabIndex = 4;
            lblTargetFolder.Text = "Target folder:";
            // 
            // txtTargetFolderPath
            // 
            txtTargetFolderPath.AutoEllipsis = true;
            txtTargetFolderPath.Enabled = false;
            txtTargetFolderPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTargetFolderPath.Location = new Point(112, 96);
            txtTargetFolderPath.Name = "txtTargetFolderPath";
            txtTargetFolderPath.Size = new Size(378, 18);
            txtTargetFolderPath.TabIndex = 5;
            txtTargetFolderPath.Text = "Same as source folder";
            // 
            // bSelectTargetFolder
            // 
            bSelectTargetFolder.Enabled = false;
            bSelectTargetFolder.Location = new Point(498, 90);
            bSelectTargetFolder.Name = "bSelectTargetFolder";
            bSelectTargetFolder.Size = new Size(84, 28);
            bSelectTargetFolder.TabIndex = 6;
            bSelectTargetFolder.Text = "Browse...";
            bSelectTargetFolder.UseVisualStyleBackColor = true;
            bSelectTargetFolder.Click += bSelectTargetFolder_Click;
            // 
            // gbBatchResize
            // 
            gbBatchResize.Controls.Add(numMaxHeight);
            gbBatchResize.Controls.Add(lblMaxHeight);
            gbBatchResize.Controls.Add(numMaxWidth);
            gbBatchResize.Controls.Add(lblMaxWidth);
            gbBatchResize.Controls.Add(cbBatchResize);
            gbBatchResize.Location = new Point(28, 280);
            gbBatchResize.Name = "gbBatchResize";
            gbBatchResize.Size = new Size(598, 84);
            gbBatchResize.TabIndex = 26;
            gbBatchResize.TabStop = false;
            gbBatchResize.Text = "Batch Resize (Optional)";
            // 
            // cbBatchResize
            // 
            cbBatchResize.AutoSize = true;
            cbBatchResize.Location = new Point(16, 22);
            cbBatchResize.Name = "cbBatchResize";
            cbBatchResize.Size = new Size(340, 19);
            cbBatchResize.TabIndex = 0;
            cbBatchResize.Text = "Shrink larger images to fit max dimensions (keeps aspect ratio)";
            cbBatchResize.UseVisualStyleBackColor = true;
            cbBatchResize.CheckedChanged += cbBatchResize_CheckedChanged;
            // 
            // lblMaxWidth
            // 
            lblMaxWidth.AutoSize = true;
            lblMaxWidth.Enabled = false;
            lblMaxWidth.Location = new Point(16, 51);
            lblMaxWidth.Name = "lblMaxWidth";
            lblMaxWidth.Size = new Size(88, 15);
            lblMaxWidth.TabIndex = 1;
            lblMaxWidth.Text = "Max width (px):";
            // 
            // numMaxWidth
            // 
            numMaxWidth.Enabled = false;
            numMaxWidth.Location = new Point(112, 48);
            numMaxWidth.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            numMaxWidth.Minimum = new decimal(new int[] { 16, 0, 0, 0 });
            numMaxWidth.Name = "numMaxWidth";
            numMaxWidth.Size = new Size(100, 23);
            numMaxWidth.TabIndex = 2;
            numMaxWidth.Value = new decimal(new int[] { 1920, 0, 0, 0 });
            // 
            // lblMaxHeight
            // 
            lblMaxHeight.AutoSize = true;
            lblMaxHeight.Enabled = false;
            lblMaxHeight.Location = new Point(242, 51);
            lblMaxHeight.Name = "lblMaxHeight";
            lblMaxHeight.Size = new Size(92, 15);
            lblMaxHeight.TabIndex = 3;
            lblMaxHeight.Text = "Max height (px):";
            // 
            // numMaxHeight
            // 
            numMaxHeight.Enabled = false;
            numMaxHeight.Location = new Point(342, 48);
            numMaxHeight.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            numMaxHeight.Minimum = new decimal(new int[] { 16, 0, 0, 0 });
            numMaxHeight.Name = "numMaxHeight";
            numMaxHeight.Size = new Size(100, 23);
            numMaxHeight.TabIndex = 4;
            numMaxHeight.Value = new decimal(new int[] { 1080, 0, 0, 0 });
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(28, 556);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(410, 23);
            progressBar1.TabIndex = 27;
            progressBar1.Visible = false;
            // 
            // gbCaption
            // 
            gbCaption.Controls.Add(bCaptionColor);
            gbCaption.Controls.Add(bCaptionFont);
            gbCaption.Controls.Add(lblCaptionStyle);
            gbCaption.Controls.Add(cbCaptionPosition);
            gbCaption.Controls.Add(lblCaptionPosition);
            gbCaption.Controls.Add(txtCaptionText);
            gbCaption.Controls.Add(lblCaptionText);
            gbCaption.Controls.Add(cbAddCaption);
            gbCaption.Location = new Point(28, 376);
            gbCaption.Name = "gbCaption";
            gbCaption.Size = new Size(598, 162);
            gbCaption.TabIndex = 27;
            gbCaption.TabStop = false;
            gbCaption.Text = "Caption Options";
            // 
            // cbAddCaption
            // 
            cbAddCaption.AutoSize = true;
            cbAddCaption.Location = new Point(16, 24);
            cbAddCaption.Name = "cbAddCaption";
            cbAddCaption.Size = new Size(256, 19);
            cbAddCaption.TabIndex = 0;
            cbAddCaption.Text = "Add text caption to all converted images";
            cbAddCaption.UseVisualStyleBackColor = true;
            cbAddCaption.CheckedChanged += cbAddCaption_CheckedChanged;
            // 
            // lblCaptionText
            // 
            lblCaptionText.AutoSize = true;
            lblCaptionText.Enabled = false;
            lblCaptionText.Location = new Point(16, 57);
            lblCaptionText.Name = "lblCaptionText";
            lblCaptionText.Size = new Size(76, 15);
            lblCaptionText.TabIndex = 1;
            lblCaptionText.Text = "Caption text:";
            // 
            // txtCaptionText
            // 
            txtCaptionText.Enabled = false;
            txtCaptionText.Location = new Point(108, 54);
            txtCaptionText.Name = "txtCaptionText";
            txtCaptionText.Size = new Size(470, 23);
            txtCaptionText.TabIndex = 2;
            // 
            // lblCaptionPosition
            // 
            lblCaptionPosition.AutoSize = true;
            lblCaptionPosition.Enabled = false;
            lblCaptionPosition.Location = new Point(16, 91);
            lblCaptionPosition.Name = "lblCaptionPosition";
            lblCaptionPosition.Size = new Size(53, 15);
            lblCaptionPosition.TabIndex = 3;
            lblCaptionPosition.Text = "Position:";
            // 
            // cbCaptionPosition
            // 
            cbCaptionPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCaptionPosition.Enabled = false;
            cbCaptionPosition.Location = new Point(108, 88);
            cbCaptionPosition.Name = "cbCaptionPosition";
            cbCaptionPosition.Size = new Size(165, 23);
            cbCaptionPosition.TabIndex = 4;
            // 
            // lblCaptionStyle
            // 
            lblCaptionStyle.AutoSize = true;
            lblCaptionStyle.Enabled = false;
            lblCaptionStyle.Location = new Point(16, 126);
            lblCaptionStyle.Name = "lblCaptionStyle";
            lblCaptionStyle.Size = new Size(78, 15);
            lblCaptionStyle.TabIndex = 5;
            lblCaptionStyle.Text = "Font / Colour:";
            // 
            // bCaptionFont
            // 
            bCaptionFont.Enabled = false;
            bCaptionFont.Location = new Point(108, 120);
            bCaptionFont.Name = "bCaptionFont";
            bCaptionFont.Size = new Size(250, 28);
            bCaptionFont.TabIndex = 6;
            bCaptionFont.Text = "Font...";
            bCaptionFont.UseVisualStyleBackColor = true;
            bCaptionFont.Click += bCaptionFont_Click;
            // 
            // bCaptionColor
            // 
            bCaptionColor.Enabled = false;
            bCaptionColor.Location = new Point(372, 120);
            bCaptionColor.Name = "bCaptionColor";
            bCaptionColor.Size = new Size(130, 28);
            bCaptionColor.TabIndex = 7;
            bCaptionColor.Text = "Colour";
            bCaptionColor.UseVisualStyleBackColor = false;
            bCaptionColor.Click += bCaptionColor_Click;
            // 
            // FolderConvert
            // 
            AcceptButton = bOK;
            CancelButton = bCancel;
            ClientSize = new Size(654, 598);
            Controls.Add(gbCaption);
            Controls.Add(gbBatchResize);
            Controls.Add(gbFolders);
            Controls.Add(progressBar1);
            Controls.Add(cbIncludeSubfolders);
            Controls.Add(cbStripMetadata);
            Controls.Add(txtAppend);
            Controls.Add(cbFileAppend);
            Controls.Add(bOK);
            Controls.Add(cbFolderExtSelTarget);
            Controls.Add(label8);
            Controls.Add(cbFolderExtSel);
            Controls.Add(label7);
            Controls.Add(bCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FolderConvert";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Convert Images in Folder";
            gbFolders.ResumeLayout(false);
            gbFolders.PerformLayout();
            gbBatchResize.ResumeLayout(false);
            gbBatchResize.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxHeight).EndInit();
            gbCaption.ResumeLayout(false);
            gbCaption.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FolderBrowserDialog folderBrowserDialog1;
        private Button bCancel;
        private Button bSelectFolder;
        private ComboBox cbFolderExtSelTarget;
        private Label label8;
        private ComboBox cbFolderExtSel;
        private Label label7;
        private GroupBox gbFolders;
        private Label lblSourceFolder;
        private Label txtFolderPath;
        private CheckBox cbSameAsSource;
        private Label lblTargetFolder;
        private Label txtTargetFolderPath;
        private Button bSelectTargetFolder;
        private Button bOK;
        private CheckBox cbFileAppend;
        private TextBox txtAppend;
        private CheckBox cbStripMetadata;
        private CheckBox cbIncludeSubfolders;
        private GroupBox gbBatchResize;
        private CheckBox cbBatchResize;
        private Label lblMaxWidth;
        private NumericUpDown numMaxWidth;
        private Label lblMaxHeight;
        private NumericUpDown numMaxHeight;
        private ProgressBar progressBar1;
        private GroupBox gbCaption;
        private CheckBox cbAddCaption;
        private Label lblCaptionText;
        private TextBox txtCaptionText;
        private Label lblCaptionPosition;
        private ComboBox cbCaptionPosition;
        private Label lblCaptionStyle;
        private Button bCaptionFont;
        private Button bCaptionColor;
    }
}