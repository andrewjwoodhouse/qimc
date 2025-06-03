namespace qimc
{
    partial class fSettings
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
            components = new System.ComponentModel.Container();
            bOK = new Button();
            bCancel = new Button();
            label1 = new Label();
            settingTempDir = new TextBox();
            groupBox1 = new GroupBox();
            button1 = new Button();
            settingMaxMemoryAssigned = new Label();
            label5 = new Label();
            settingTotalMem = new Label();
            label4 = new Label();
            label3 = new Label();
            settingMaxMem = new TextBox();
            label2 = new Label();
            folderBrowserDialog1 = new FolderBrowserDialog();
            toolTip1 = new ToolTip(components);
            settingSkewPct = new NumericUpDown();
            numericQuantizeColours = new NumericUpDown();
            settingJpegQuality = new NumericUpDown();
            label6 = new Label();
            comboBox1 = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            comboBoxWatermarkLoc = new ComboBox();
            label13 = new Label();
            watermarkTransparency = new NumericUpDown();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            tbWatermarkWidth = new TextBox();
            tbWatermarkHeight = new TextBox();
            fontDialog1 = new FontDialog();
            bCaptionFont = new Button();
            label18 = new Label();
            colorDialog1 = new ColorDialog();
            bCaptionColor = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)settingSkewPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantizeColours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)settingJpegQuality).BeginInit();
            ((System.ComponentModel.ISupportInitialize)watermarkTransparency).BeginInit();
            SuspendLayout();
            // 
            // bOK
            // 
            bOK.Location = new Point(874, 661);
            bOK.Name = "bOK";
            bOK.Size = new Size(85, 36);
            bOK.TabIndex = 0;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // bCancel
            // 
            bCancel.Location = new Point(754, 661);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(84, 36);
            bCancel.TabIndex = 1;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 50);
            label1.Name = "label1";
            label1.Size = new Size(88, 15);
            label1.TabIndex = 2;
            label1.Text = "Temp Directory";
            // 
            // settingTempDir
            // 
            settingTempDir.BorderStyle = BorderStyle.None;
            settingTempDir.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            settingTempDir.Location = new Point(166, 50);
            settingTempDir.MaxLength = 255;
            settingTempDir.Name = "settingTempDir";
            settingTempDir.Size = new Size(406, 16);
            settingTempDir.TabIndex = 5;
            toolTip1.SetToolTip(settingTempDir, "Temporary Directory. Autopopulated. Change with caution!");
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(settingMaxMemoryAssigned);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(settingTotalMem);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(settingMaxMem);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(settingTempDir);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(755, 198);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            groupBox1.Text = "Quick Image Converter System Settings";
            // 
            // button1
            // 
            button1.Location = new Point(601, 50);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 13;
            button1.Text = "Select";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // settingMaxMemoryAssigned
            // 
            settingMaxMemoryAssigned.AutoSize = true;
            settingMaxMemoryAssigned.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            settingMaxMemoryAssigned.Location = new Point(578, 128);
            settingMaxMemoryAssigned.Name = "settingMaxMemoryAssigned";
            settingMaxMemoryAssigned.Size = new Size(131, 15);
            settingMaxMemoryAssigned.TabIndex = 12;
            settingMaxMemoryAssigned.Text = "Max Memory assigned";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(445, 128);
            label5.Name = "label5";
            label5.Size = new Size(126, 15);
            label5.TabIndex = 11;
            label5.Text = "Max Memory assigned";
            // 
            // settingTotalMem
            // 
            settingTotalMem.AutoSize = true;
            settingTotalMem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            settingTotalMem.Location = new Point(166, 93);
            settingTotalMem.Name = "settingTotalMem";
            settingTotalMem.Size = new Size(81, 15);
            settingTotalMem.TabIndex = 10;
            settingTotalMem.Text = "Not Available";
            toolTip1.SetToolTip(settingTotalMem, "Installed system RAM");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 93);
            label4.Name = "label4";
            label4.Size = new Size(122, 15);
            label4.TabIndex = 9;
            label4.Text = "System Memory (GiB)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(17, 143);
            label3.Name = "label3";
            label3.Size = new Size(64, 15);
            label3.TabIndex = 8;
            label3.Text = "0.25 = 25%";
            // 
            // settingMaxMem
            // 
            settingMaxMem.BorderStyle = BorderStyle.None;
            settingMaxMem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            settingMaxMem.Location = new Point(166, 128);
            settingMaxMem.MaxLength = 4;
            settingMaxMem.Name = "settingMaxMem";
            settingMaxMem.Size = new Size(231, 16);
            settingMaxMem.TabIndex = 7;
            toolTip1.SetToolTip(settingMaxMem, "% system memory to use. Do not change unless you really need to!");
            settingMaxMem.TextChanged += settingMaxMem_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 128);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 6;
            label2.Text = "Max Memory";
            // 
            // folderBrowserDialog1
            // 
            folderBrowserDialog1.Description = "Select Export Path";
            // 
            // toolTip1
            // 
            toolTip1.Popup += toolTip1_Popup;
            // 
            // settingSkewPct
            // 
            settingSkewPct.Location = new Point(139, 403);
            settingSkewPct.Name = "settingSkewPct";
            settingSkewPct.Size = new Size(120, 23);
            settingSkewPct.TabIndex = 26;
            toolTip1.SetToolTip(settingSkewPct, "Skew %");
            settingSkewPct.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // numericQuantizeColours
            // 
            numericQuantizeColours.Location = new Point(139, 321);
            numericQuantizeColours.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            numericQuantizeColours.Name = "numericQuantizeColours";
            numericQuantizeColours.Size = new Size(120, 23);
            numericQuantizeColours.TabIndex = 24;
            toolTip1.SetToolTip(numericQuantizeColours, "Number of colours to use when performing quantization");
            numericQuantizeColours.Value = new decimal(new int[] { 256, 0, 0, 0 });
            // 
            // settingJpegQuality
            // 
            settingJpegQuality.Location = new Point(139, 247);
            settingJpegQuality.Name = "settingJpegQuality";
            settingJpegQuality.Size = new Size(120, 23);
            settingJpegQuality.TabIndex = 20;
            toolTip1.SetToolTip(settingJpegQuality, "Specify JPEG quality (100 is best quality, 0 is worst quality)");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 236);
            label6.Name = "label6";
            label6.Size = new Size(129, 15);
            label6.TabIndex = 10;
            label6.Text = "Files to convert (folder)";
            // 
            // comboBox1
            // 
            comboBox1.Location = new Point(0, 0);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 0;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(32, 411);
            label7.Name = "label7";
            label7.Size = new Size(77, 15);
            label7.TabIndex = 25;
            label7.Text = "Skew Percent";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(32, 321);
            label8.Name = "label8";
            label8.Size = new Size(91, 15);
            label8.TabIndex = 23;
            label8.Text = "Quantize Colors";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(276, 262);
            label9.Name = "label9";
            label9.Size = new Size(162, 15);
            label9.TabIndex = 22;
            label9.Text = "0 - worst (most compression)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(274, 247);
            label10.Name = "label10";
            label10.Size = new Size(164, 15);
            label10.TabIndex = 21;
            label10.Text = "100 - best (least compression)";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(32, 249);
            label11.Name = "label11";
            label11.Size = new Size(73, 15);
            label11.TabIndex = 19;
            label11.Text = "JPEG Quality";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(500, 247);
            label12.Name = "label12";
            label12.Size = new Size(111, 15);
            label12.TabIndex = 27;
            label12.Text = "Watermark location";
            // 
            // comboBoxWatermarkLoc
            // 
            comboBoxWatermarkLoc.FormattingEnabled = true;
            comboBoxWatermarkLoc.Items.AddRange(new object[] { "Top", "Top Left", "Top Right", "Bottom Left", "Bottom Right", "Center" });
            comboBoxWatermarkLoc.Location = new Point(663, 251);
            comboBoxWatermarkLoc.Name = "comboBoxWatermarkLoc";
            comboBoxWatermarkLoc.Size = new Size(121, 23);
            comboBoxWatermarkLoc.TabIndex = 28;
            comboBoxWatermarkLoc.SelectedIndexChanged += comboBoxWatermarkLoc_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(493, 289);
            label13.Name = "label13";
            label13.Size = new Size(138, 15);
            label13.TabIndex = 29;
            label13.Text = "Watermark Transparency";
            // 
            // watermarkTransparency
            // 
            watermarkTransparency.Location = new Point(664, 289);
            watermarkTransparency.Name = "watermarkTransparency";
            watermarkTransparency.Size = new Size(120, 23);
            watermarkTransparency.TabIndex = 30;
            watermarkTransparency.ValueChanged += watermarkTransparency_ValueChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label14.Location = new Point(664, 339);
            label14.Name = "label14";
            label14.Size = new Size(102, 15);
            label14.TabIndex = 31;
            label14.Text = "100 - fully opaque";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            label15.Location = new Point(664, 324);
            label15.Name = "label15";
            label15.Size = new Size(112, 15);
            label15.TabIndex = 32;
            label15.Text = "0 - fully transparent";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(493, 379);
            label16.Name = "label16";
            label16.Size = new Size(129, 15);
            label16.TabIndex = 33;
            label16.Text = "Watermark Size (width)";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(493, 403);
            label17.Name = "label17";
            label17.Size = new Size(133, 15);
            label17.TabIndex = 34;
            label17.Text = "Watermark Size (height)";
            // 
            // tbWatermarkWidth
            // 
            tbWatermarkWidth.Location = new Point(675, 374);
            tbWatermarkWidth.Name = "tbWatermarkWidth";
            tbWatermarkWidth.Size = new Size(100, 23);
            tbWatermarkWidth.TabIndex = 35;
            tbWatermarkWidth.Text = "100";
            // 
            // tbWatermarkHeight
            // 
            tbWatermarkHeight.Location = new Point(675, 403);
            tbWatermarkHeight.Name = "tbWatermarkHeight";
            tbWatermarkHeight.Size = new Size(100, 23);
            tbWatermarkHeight.TabIndex = 36;
            tbWatermarkHeight.Text = "100";
            // 
            // bCaptionFont
            // 
            bCaptionFont.Location = new Point(613, 455);
            bCaptionFont.Name = "bCaptionFont";
            bCaptionFont.Size = new Size(177, 53);
            bCaptionFont.TabIndex = 37;
            bCaptionFont.Text = "Set Caption Font";
            bCaptionFont.UseVisualStyleBackColor = true;
            bCaptionFont.Click += bCaptionFont_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(500, 464);
            label18.Name = "label18";
            label18.Size = new Size(76, 15);
            label18.TabIndex = 38;
            label18.Text = "Caption Font";
            // 
            // bCaptionColor
            // 
            bCaptionColor.Location = new Point(612, 538);
            bCaptionColor.Name = "bCaptionColor";
            bCaptionColor.Size = new Size(178, 57);
            bCaptionColor.TabIndex = 39;
            bCaptionColor.Text = "Caption Color";
            bCaptionColor.UseVisualStyleBackColor = true;
            bCaptionColor.Click += button2_Click;
            // 
            // fSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 744);
            Controls.Add(bCaptionColor);
            Controls.Add(label18);
            Controls.Add(bCaptionFont);
            Controls.Add(tbWatermarkHeight);
            Controls.Add(tbWatermarkWidth);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(watermarkTransparency);
            Controls.Add(label13);
            Controls.Add(comboBoxWatermarkLoc);
            Controls.Add(label12);
            Controls.Add(settingSkewPct);
            Controls.Add(label7);
            Controls.Add(numericQuantizeColours);
            Controls.Add(label8);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(settingJpegQuality);
            Controls.Add(label11);
            Controls.Add(bCancel);
            Controls.Add(bOK);
            Controls.Add(groupBox1);
            Name = "fSettings";
            Text = "Settings";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)settingSkewPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantizeColours).EndInit();
            ((System.ComponentModel.ISupportInitialize)settingJpegQuality).EndInit();
            ((System.ComponentModel.ISupportInitialize)watermarkTransparency).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button bOK;
        private Button bCancel;
        private Label label1;
        private TextBox settingTempDir;
        private GroupBox groupBox1;
        private FolderBrowserDialog folderBrowserDialog1;
        private TextBox settingMaxMem;
        private Label label2;
        private ToolTip toolTip1;
        private Label label3;
        private Label label4;
        private Label settingTotalMem;
        private Label settingMaxMemoryAssigned;
        private Label label5;
        private Label label6;
        private ComboBox comboBox1;
        private NumericUpDown settingSkewPct;
        private Label label7;
        private NumericUpDown numericQuantizeColours;
        private Label label8;
        private Label label9;
        private Label label10;
        private NumericUpDown settingJpegQuality;
        private Label label11;
        private Button button1;
        private Label label12;
        private ComboBox comboBoxWatermarkLoc;
        private Label label13;
        private NumericUpDown watermarkTransparency;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private TextBox tbWatermarkWidth;
        private TextBox tbWatermarkHeight;
        private FontDialog fontDialog1;
        private Button bCaptionFont;
        private Label label18;
        private ColorDialog colorDialog1;
        private Button bCaptionColor;
    }
}