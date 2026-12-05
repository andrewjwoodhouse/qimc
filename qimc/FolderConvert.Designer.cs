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
            label1 = new Label();
            bOK = new Button();
            label2 = new Label();
            txtFolderPath = new Label();
            cbFileAppend = new CheckBox();
            txtAppend = new TextBox();
            cbStripMetadata = new CheckBox();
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
            gbCaption.SuspendLayout();
            SuspendLayout();
            // 
            // bCancel
            // 
            bCancel.Location = new Point(458, 412);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(75, 26);
            bCancel.TabIndex = 26;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // bSelectFolder
            // 
            bSelectFolder.Image = Properties.Resources.icons8_pictures_folder_40;
            bSelectFolder.Location = new Point(118, 134);
            bSelectFolder.Name = "bSelectFolder";
            bSelectFolder.Size = new Size(50, 50);
            bSelectFolder.TabIndex = 1;
            bSelectFolder.UseVisualStyleBackColor = true;
            bSelectFolder.Click += bSelectFolder_Click;
            // 
            // cbFolderExtSelTarget
            // 
            cbFolderExtSelTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFolderExtSelTarget.Items.AddRange(new object[] { "jpg", "tif", "gif", "bmp" });
            cbFolderExtSelTarget.Location = new Point(118, 84);
            cbFolderExtSelTarget.Name = "cbFolderExtSelTarget";
            cbFolderExtSelTarget.Size = new Size(160, 23);
            cbFolderExtSelTarget.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(28, 87);
            label8.Name = "label8";
            label8.Size = new Size(79, 15);
            label8.TabIndex = 16;
            label8.Text = "Target format";
            // 
            // cbFolderExtSel
            // 
            cbFolderExtSel.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFolderExtSel.Items.AddRange(new object[] { "jpg", "tif", "gif", "bmp" });
            cbFolderExtSel.Location = new Point(118, 28);
            cbFolderExtSel.Name = "cbFolderExtSel";
            cbFolderExtSel.Size = new Size(160, 23);
            cbFolderExtSel.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(28, 31);
            label7.Name = "label7";
            label7.Size = new Size(82, 15);
            label7.TabIndex = 14;
            label7.Text = "Source format";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 152);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 18;
            label1.Text = "Folder";
            // 
            // bOK
            // 
            bOK.Location = new Point(551, 412);
            bOK.Name = "bOK";
            bOK.Size = new Size(75, 26);
            bOK.TabIndex = 27;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 200);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 20;
            label2.Text = "Selected path";
            // 
            // txtFolderPath
            // 
            txtFolderPath.AutoEllipsis = true;
            txtFolderPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFolderPath.Location = new Point(118, 200);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.Size = new Size(508, 18);
            txtFolderPath.TabIndex = 21;
            txtFolderPath.Text = "Not selected";
            // 
            // cbFileAppend
            // 
            cbFileAppend.AutoSize = true;
            cbFileAppend.Location = new Point(346, 30);
            cbFileAppend.Name = "cbFileAppend";
            cbFileAppend.Size = new Size(202, 19);
            cbFileAppend.TabIndex = 22;
            cbFileAppend.Text = "Append converted filename with:";
            cbFileAppend.UseVisualStyleBackColor = true;
            // 
            // txtAppend
            // 
            txtAppend.Location = new Point(346, 55);
            txtAppend.Name = "txtAppend";
            txtAppend.Size = new Size(280, 23);
            txtAppend.TabIndex = 23;
            txtAppend.Text = "_converted";
            // 
            // cbStripMetadata
            // 
            cbStripMetadata.AutoSize = true;
            cbStripMetadata.Location = new Point(346, 92);
            cbStripMetadata.Name = "cbStripMetadata";
            cbStripMetadata.Size = new Size(195, 19);
            cbStripMetadata.TabIndex = 24;
            cbStripMetadata.Text = "Strip metadata (EXIF / GPS)";
            cbStripMetadata.UseVisualStyleBackColor = true;
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(28, 414);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(410, 23);
            progressBar1.TabIndex = 24;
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
            gbCaption.Location = new Point(28, 232);
            gbCaption.Name = "gbCaption";
            gbCaption.Size = new Size(598, 162);
            gbCaption.TabIndex = 25;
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
            ClientSize = new Size(654, 456);
            Controls.Add(gbCaption);
            Controls.Add(progressBar1);
            Controls.Add(cbStripMetadata);
            Controls.Add(txtAppend);
            Controls.Add(cbFileAppend);
            Controls.Add(txtFolderPath);
            Controls.Add(label2);
            Controls.Add(bOK);
            Controls.Add(label1);
            Controls.Add(cbFolderExtSelTarget);
            Controls.Add(label8);
            Controls.Add(cbFolderExtSel);
            Controls.Add(label7);
            Controls.Add(bSelectFolder);
            Controls.Add(bCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FolderConvert";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Convert Images in Folder";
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
        private Label label1;
        private Button bOK;
        private Label label2;
        private Label txtFolderPath;
        private CheckBox cbFileAppend;
        private TextBox txtAppend;
        private CheckBox cbStripMetadata;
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