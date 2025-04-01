namespace qimc
{
    partial class fMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fMain));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            openFileDialog1 = new OpenFileDialog();
            label1 = new Label();
            panel1 = new Panel();
            label5 = new Label();
            label3 = new Label();
            label4 = new Label();
            label2 = new Label();
            bOpenFolder = new Button();
            bSettings = new Button();
            bOpen = new Button();
            toolTip1 = new ToolTip(components);
            folderBrowserDialog1 = new FolderBrowserDialog();
            imageList1 = new ImageList(components);
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.Window;
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, editToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(650, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "File";
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(103, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(103, 22);
            exitToolStripMenuItem.Text = "Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { settingsToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(125, 22);
            settingsToolStripMenuItem.Text = "Settings...";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { aboutToolStripMenuItem });
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(44, 20);
            helpToolStripMenuItem.Text = "Help";
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(107, 22);
            aboutToolStripMenuItem.Text = "About";
            aboutToolStripMenuItem.Click += aboutToolStripMenuItem_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "*.*";
            openFileDialog1.Filter = "All files|*.*";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Bahnschrift", 18F);
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(170, 161);
            label1.Name = "label1";
            label1.Size = new Size(265, 29);
            label1.TabIndex = 2;
            label1.Text = "Quick Image Converter ";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.WindowFrame;
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(bOpenFolder);
            panel1.Controls.Add(bSettings);
            panel1.Controls.Add(bOpen);
            panel1.Location = new Point(12, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(617, 131);
            panel1.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ControlDarkDark;
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(261, 88);
            label5.Name = "label5";
            label5.Size = new Size(51, 15);
            label5.TabIndex = 12;
            label5.Text = "in folder";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlDarkDark;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(261, 73);
            label3.Name = "label3";
            label3.Size = new Size(90, 15);
            label3.TabIndex = 11;
            label3.Text = "Convert images";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(532, 73);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 8;
            label4.Text = "Settings";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlDarkDark;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(13, 73);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 4;
            label2.Text = "Open Image";
            // 
            // bOpenFolder
            // 
            bOpenFolder.ForeColor = SystemColors.ControlDarkDark;
            bOpenFolder.Image = Properties.Resources.icons8_pictures_folder_40;
            bOpenFolder.Location = new Point(273, 20);
            bOpenFolder.Name = "bOpenFolder";
            bOpenFolder.Size = new Size(50, 50);
            bOpenFolder.TabIndex = 10;
            bOpenFolder.TabStop = false;
            bOpenFolder.UseVisualStyleBackColor = true;
            bOpenFolder.Click += bOpenFolder_Click;
            // 
            // bSettings
            // 
            bSettings.BackgroundImageLayout = ImageLayout.Zoom;
            bSettings.FlatAppearance.BorderColor = Color.Black;
            bSettings.FlatAppearance.BorderSize = 0;
            bSettings.ForeColor = Color.Transparent;
            bSettings.Image = Properties.Resources.icons8_settings_48;
            bSettings.Location = new Point(531, 20);
            bSettings.Name = "bSettings";
            bSettings.Size = new Size(50, 50);
            bSettings.TabIndex = 5;
            bSettings.TabStop = false;
            toolTip1.SetToolTip(bSettings, "Settings");
            bSettings.UseVisualStyleBackColor = true;
            bSettings.Click += bSettings_Click;
            // 
            // bOpen
            // 
            bOpen.BackgroundImageLayout = ImageLayout.Zoom;
            bOpen.FlatAppearance.BorderColor = Color.Black;
            bOpen.FlatAppearance.BorderSize = 0;
            bOpen.ForeColor = Color.Transparent;
            bOpen.Image = Properties.Resources.icons8_edit_image_48;
            bOpen.Location = new Point(24, 20);
            bOpen.Name = "bOpen";
            bOpen.Size = new Size(50, 50);
            bOpen.TabIndex = 4;
            bOpen.TabStop = false;
            toolTip1.SetToolTip(bOpen, "Open Single Image");
            bOpen.UseVisualStyleBackColor = true;
            bOpen.Click += button1_Click;
            // 
            // folderBrowserDialog1
            // 
            folderBrowserDialog1.Description = "Select folder containing images to convert";
            folderBrowserDialog1.UseDescriptionForTitle = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth8Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // fMain
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.ControlDarkDark;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(650, 199);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(panel1);
            ForeColor = SystemColors.WindowFrame;
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "fMain";
            SizeGripStyle = SizeGripStyle.Hide;
            Text = "Quick Image Converter";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Label label1;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private Panel panel1;
        private Button bOpen;
        private ToolTip toolTip1;
        private Button bSettings;
        private Button bOpenFolder;
        private FolderBrowserDialog folderBrowserDialog1;
        private ImageList imageList1;
        private Label label2;
        private Label label4;
        private Label label3;
        private Label label5;
    }
}