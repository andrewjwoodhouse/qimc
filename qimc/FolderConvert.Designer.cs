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
            progressBar1 = new ProgressBar();
            SuspendLayout();
            // 
            // bCancel
            // 
            bCancel.Location = new Point(444, 283);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(75, 23);
            bCancel.TabIndex = 0;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // bSelectFolder
            // 
            bSelectFolder.Image = Properties.Resources.icons8_pictures_folder_40;
            bSelectFolder.Location = new Point(118, 142);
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
            cbFolderExtSelTarget.Location = new Point(118, 89);
            cbFolderExtSelTarget.Name = "cbFolderExtSelTarget";
            cbFolderExtSelTarget.Size = new Size(160, 23);
            cbFolderExtSelTarget.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(28, 92);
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
            label1.Location = new Point(38, 160);
            label1.Name = "label1";
            label1.Size = new Size(40, 15);
            label1.TabIndex = 18;
            label1.Text = "Folder";
            // 
            // bOK
            // 
            bOK.Location = new Point(553, 283);
            bOK.Name = "bOK";
            bOK.Size = new Size(75, 23);
            bOK.TabIndex = 19;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 223);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 20;
            label2.Text = "Selected path";
            // 
            // txtFolderPath
            // 
            txtFolderPath.AutoSize = true;
            txtFolderPath.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFolderPath.Location = new Point(205, 223);
            txtFolderPath.Name = "txtFolderPath";
            txtFolderPath.Size = new Size(78, 15);
            txtFolderPath.TabIndex = 21;
            txtFolderPath.Text = "Not selected";
            // 
            // cbFileAppend
            // 
            cbFileAppend.AutoSize = true;
            cbFileAppend.Location = new Point(346, 32);
            cbFileAppend.Name = "cbFileAppend";
            cbFileAppend.Size = new Size(202, 19);
            cbFileAppend.TabIndex = 22;
            cbFileAppend.Text = "Append converted filename with:";
            cbFileAppend.UseVisualStyleBackColor = true;
            // 
            // txtAppend
            // 
            txtAppend.Location = new Point(346, 57);
            txtAppend.Name = "txtAppend";
            txtAppend.Size = new Size(241, 23);
            txtAppend.TabIndex = 23;
            txtAppend.Text = "_converted";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(38, 273);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(296, 23);
            progressBar1.TabIndex = 24;
            progressBar1.Visible = false;
            // 
            // FolderConvert
            // 
            ClientSize = new Size(644, 322);
            Controls.Add(progressBar1);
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
            Name = "FolderConvert";
            Text = "Convert Images in Folder";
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
        private ProgressBar progressBar1;
    }
}