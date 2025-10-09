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
            watermarkTransparency = new NumericUpDown();
            label6 = new Label();
            comboBox1 = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            label11 = new Label();
            label12 = new Label();
            comboBoxWatermarkLoc = new ComboBox();
            label13 = new Label();
            label16 = new Label();
            label17 = new Label();
            tbWatermarkWidth = new TextBox();
            tbWatermarkHeight = new TextBox();
            fontDialog1 = new FontDialog();
            bCaptionFont = new Button();
            label18 = new Label();
            colorDialog1 = new ColorDialog();
            bCaptionColor = new Button();
            label19 = new Label();
            groupBox2 = new GroupBox();
            groupBox3 = new GroupBox();
            label9 = new Label();
            button2 = new Button();
            cbEnableOCR = new CheckBox();
            folderBrowserDialogOCRPath = new FolderBrowserDialog();
            txtOCRDataPath = new Label();
            groupBox4 = new GroupBox();
            bDlTestData = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)settingSkewPct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantizeColours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)settingJpegQuality).BeginInit();
            ((System.ComponentModel.ISupportInitialize)watermarkTransparency).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // bOK
            // 
            bOK.Location = new Point(943, 671);
            bOK.Name = "bOK";
            bOK.Size = new Size(85, 36);
            bOK.TabIndex = 0;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // bCancel
            // 
            bCancel.Location = new Point(851, 671);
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
            groupBox1.Text = "Memory and Storage Settings";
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
            settingSkewPct.Location = new Point(127, 148);
            settingSkewPct.Name = "settingSkewPct";
            settingSkewPct.Size = new Size(120, 23);
            settingSkewPct.TabIndex = 26;
            toolTip1.SetToolTip(settingSkewPct, "Skew %");
            settingSkewPct.Value = new decimal(new int[] { 40, 0, 0, 0 });
            // 
            // numericQuantizeColours
            // 
            numericQuantizeColours.Location = new Point(127, 103);
            numericQuantizeColours.Maximum = new decimal(new int[] { 65536, 0, 0, 0 });
            numericQuantizeColours.Name = "numericQuantizeColours";
            numericQuantizeColours.Size = new Size(120, 23);
            numericQuantizeColours.TabIndex = 24;
            toolTip1.SetToolTip(numericQuantizeColours, "Number of colours to use when performing quantization");
            numericQuantizeColours.Value = new decimal(new int[] { 256, 0, 0, 0 });
            // 
            // settingJpegQuality
            // 
            settingJpegQuality.Location = new Point(127, 53);
            settingJpegQuality.Name = "settingJpegQuality";
            settingJpegQuality.Size = new Size(120, 23);
            settingJpegQuality.TabIndex = 20;
            toolTip1.SetToolTip(settingJpegQuality, "Specify JPEG quality (100 is best quality, 0 is worst quality)");
            // 
            // watermarkTransparency
            // 
            watermarkTransparency.Location = new Point(714, 323);
            watermarkTransparency.Name = "watermarkTransparency";
            watermarkTransparency.Size = new Size(212, 23);
            watermarkTransparency.TabIndex = 30;
            toolTip1.SetToolTip(watermarkTransparency, "0 - fully opaque\r\n100 - fully transparent");
            watermarkTransparency.ValueChanged += watermarkTransparency_ValueChanged;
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
            label7.Location = new Point(20, 156);
            label7.Name = "label7";
            label7.Size = new Size(77, 15);
            label7.TabIndex = 25;
            label7.Text = "Skew Percent";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 103);
            label8.Name = "label8";
            label8.Size = new Size(91, 15);
            label8.TabIndex = 23;
            label8.Text = "Quantize Colors";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(20, 55);
            label11.Name = "label11";
            label11.Size = new Size(73, 15);
            label11.TabIndex = 19;
            label11.Text = "JPEG Quality";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(488, 283);
            label12.Name = "label12";
            label12.Size = new Size(164, 15);
            label12.TabIndex = 27;
            label12.Text = "Watermark / Caption location";
            // 
            // comboBoxWatermarkLoc
            // 
            comboBoxWatermarkLoc.FormattingEnabled = true;
            comboBoxWatermarkLoc.Items.AddRange(new object[] { "Top", "Top Left", "Top Right", "Bottom Left", "Bottom Right", "Center" });
            comboBoxWatermarkLoc.Location = new Point(712, 283);
            comboBoxWatermarkLoc.Name = "comboBoxWatermarkLoc";
            comboBoxWatermarkLoc.Size = new Size(214, 23);
            comboBoxWatermarkLoc.TabIndex = 28;
            comboBoxWatermarkLoc.SelectedIndexChanged += comboBoxWatermarkLoc_SelectedIndexChanged;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(488, 325);
            label13.Name = "label13";
            label13.Size = new Size(191, 15);
            label13.TabIndex = 29;
            label13.Text = "Watermark / Caption Transparency";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(488, 389);
            label16.Name = "label16";
            label16.Size = new Size(182, 15);
            label16.TabIndex = 33;
            label16.Text = "Watermark / Caption Size (width)";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(488, 434);
            label17.Name = "label17";
            label17.Size = new Size(186, 15);
            label17.TabIndex = 34;
            label17.Text = "Watermark / Caption Size (height)";
            // 
            // tbWatermarkWidth
            // 
            tbWatermarkWidth.Location = new Point(712, 381);
            tbWatermarkWidth.Name = "tbWatermarkWidth";
            tbWatermarkWidth.Size = new Size(214, 23);
            tbWatermarkWidth.TabIndex = 35;
            tbWatermarkWidth.Text = "100";
            // 
            // tbWatermarkHeight
            // 
            tbWatermarkHeight.Location = new Point(714, 431);
            tbWatermarkHeight.Name = "tbWatermarkHeight";
            tbWatermarkHeight.Size = new Size(212, 23);
            tbWatermarkHeight.TabIndex = 36;
            tbWatermarkHeight.Text = "100";
            // 
            // bCaptionFont
            // 
            bCaptionFont.Location = new Point(240, 241);
            bCaptionFont.Name = "bCaptionFont";
            bCaptionFont.Size = new Size(214, 39);
            bCaptionFont.TabIndex = 37;
            bCaptionFont.Text = "Caption Font";
            bCaptionFont.UseVisualStyleBackColor = true;
            bCaptionFont.Click += bCaptionFont_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(122, 265);
            label18.Name = "label18";
            label18.Size = new Size(76, 15);
            label18.TabIndex = 38;
            label18.Text = "Caption Font";
            // 
            // bCaptionColor
            // 
            bCaptionColor.Location = new Point(240, 306);
            bCaptionColor.Name = "bCaptionColor";
            bCaptionColor.Size = new Size(214, 35);
            bCaptionColor.TabIndex = 39;
            bCaptionColor.Text = "Caption Color";
            bCaptionColor.UseVisualStyleBackColor = true;
            bCaptionColor.Visible = false;
            bCaptionColor.Click += button2_Click;
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(118, 316);
            label19.Name = "label19";
            label19.Size = new Size(81, 15);
            label19.TabIndex = 40;
            label19.Text = "Caption Color";
            label19.Visible = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(bCaptionColor);
            groupBox2.Controls.Add(label19);
            groupBox2.Controls.Add(bCaptionFont);
            groupBox2.Controls.Add(label18);
            groupBox2.Location = new Point(472, 244);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(556, 406);
            groupBox2.TabIndex = 41;
            groupBox2.TabStop = false;
            groupBox2.Text = "Watermark and Caption Settings";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(numericQuantizeColours);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(settingJpegQuality);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(settingSkewPct);
            groupBox3.Location = new Point(12, 244);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(439, 210);
            groupBox3.TabIndex = 42;
            groupBox3.TabStop = false;
            groupBox3.Text = "Image Processing Settings";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(17, 75);
            label9.Name = "label9";
            label9.Size = new Size(155, 15);
            label9.TabIndex = 43;
            label9.Text = "Tesseract OCR Training Data";
            // 
            // button2
            // 
            button2.Location = new Point(17, 104);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 44;
            button2.Text = "Select";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // cbEnableOCR
            // 
            cbEnableOCR.AutoSize = true;
            cbEnableOCR.Location = new Point(23, 35);
            cbEnableOCR.Name = "cbEnableOCR";
            cbEnableOCR.Size = new Size(88, 19);
            cbEnableOCR.TabIndex = 45;
            cbEnableOCR.Text = "Enable OCR";
            cbEnableOCR.UseVisualStyleBackColor = true;
            // 
            // txtOCRDataPath
            // 
            txtOCRDataPath.AutoSize = true;
            txtOCRDataPath.Location = new Point(191, 75);
            txtOCRDataPath.Name = "txtOCRDataPath";
            txtOCRDataPath.Size = new Size(12, 15);
            txtOCRDataPath.TabIndex = 46;
            txtOCRDataPath.Text = "-";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(bDlTestData);
            groupBox4.Controls.Add(txtOCRDataPath);
            groupBox4.Controls.Add(cbEnableOCR);
            groupBox4.Controls.Add(button2);
            groupBox4.Controls.Add(label9);
            groupBox4.Location = new Point(12, 485);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(439, 165);
            groupBox4.TabIndex = 47;
            groupBox4.TabStop = false;
            groupBox4.Text = "OCR (Experimental)";
            // 
            // bDlTestData
            // 
            bDlTestData.Location = new Point(224, 31);
            bDlTestData.Name = "bDlTestData";
            bDlTestData.Size = new Size(159, 23);
            bDlTestData.TabIndex = 47;
            bDlTestData.Text = "Download Training Data";
            bDlTestData.UseVisualStyleBackColor = true;
            bDlTestData.Click += bDlTestData_Click;
            // 
            // fSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1041, 717);
            Controls.Add(tbWatermarkHeight);
            Controls.Add(tbWatermarkWidth);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(watermarkTransparency);
            Controls.Add(label13);
            Controls.Add(comboBoxWatermarkLoc);
            Controls.Add(label12);
            Controls.Add(bCancel);
            Controls.Add(bOK);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Name = "fSettings";
            Text = "Settings";
            Load += fSettings_Load_1;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)settingSkewPct).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericQuantizeColours).EndInit();
            ((System.ComponentModel.ISupportInitialize)settingJpegQuality).EndInit();
            ((System.ComponentModel.ISupportInitialize)watermarkTransparency).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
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
        private NumericUpDown settingJpegQuality;
        private Label label11;
        private Button button1;
        private Label label12;
        private ComboBox comboBoxWatermarkLoc;
        private Label label13;
        private NumericUpDown watermarkTransparency;
        private Label label16;
        private Label label17;
        private TextBox tbWatermarkWidth;
        private TextBox tbWatermarkHeight;
        private FontDialog fontDialog1;
        private Button bCaptionFont;
        private Label label18;
        private ColorDialog colorDialog1;
        private Button bCaptionColor;
        private Label label19;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private Label label9;
        private Button button2;
        private CheckBox cbEnableOCR;
        private FolderBrowserDialog folderBrowserDialogOCRPath;
        private Label txtOCRDataPath;
        private GroupBox groupBox4;
        private Button bDlTestData;
    }
}