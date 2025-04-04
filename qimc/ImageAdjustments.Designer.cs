namespace qimc
{
    partial class ImageAdjustments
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
            colorDialog1 = new ColorDialog();
            bOK = new Button();
            bCancel = new Button();
            button1 = new Button();
            srcColorPreview = new PictureBox();
            button2 = new Button();
            tgtColorPreview = new PictureBox();
            label2 = new Label();
            fuzzControl = new NumericUpDown();
            groupBox1 = new GroupBox();
            button3 = new Button();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)srcColorPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tgtColorPreview).BeginInit();
            ((System.ComponentModel.ISupportInitialize)fuzzControl).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // bOK
            // 
            bOK.Location = new Point(665, 383);
            bOK.Name = "bOK";
            bOK.Size = new Size(75, 36);
            bOK.TabIndex = 19;
            bOK.Text = "OK";
            bOK.UseVisualStyleBackColor = true;
            bOK.Click += bOK_Click;
            // 
            // bCancel
            // 
            bCancel.Location = new Point(540, 383);
            bCancel.Name = "bCancel";
            bCancel.Size = new Size(75, 36);
            bCancel.TabIndex = 20;
            bCancel.Text = "Cancel";
            bCancel.UseVisualStyleBackColor = true;
            bCancel.Click += bCancel_Click;
            // 
            // button1
            // 
            button1.Location = new Point(30, 32);
            button1.Name = "button1";
            button1.Size = new Size(90, 76);
            button1.TabIndex = 2;
            button1.Text = "Choose Source Color";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // srcColorPreview
            // 
            srcColorPreview.Location = new Point(126, 32);
            srcColorPreview.Name = "srcColorPreview";
            srcColorPreview.Size = new Size(90, 76);
            srcColorPreview.TabIndex = 5;
            srcColorPreview.TabStop = false;
            // 
            // button2
            // 
            button2.Location = new Point(308, 32);
            button2.Name = "button2";
            button2.Size = new Size(90, 76);
            button2.TabIndex = 3;
            button2.Text = "Choose Target Color";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // tgtColorPreview
            // 
            tgtColorPreview.Location = new Point(404, 32);
            tgtColorPreview.Name = "tgtColorPreview";
            tgtColorPreview.Size = new Size(90, 76);
            tgtColorPreview.TabIndex = 6;
            tgtColorPreview.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 251);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 8;
            label2.Text = "Fuzziness";
            // 
            // fuzzControl
            // 
            fuzzControl.DecimalPlaces = 2;
            fuzzControl.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            fuzzControl.Location = new Point(96, 249);
            fuzzControl.Name = "fuzzControl";
            fuzzControl.Size = new Size(120, 23);
            fuzzControl.TabIndex = 8;
            fuzzControl.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(fuzzControl);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(tgtColorPreview);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(srcColorPreview);
            groupBox1.Controls.Add(button1);
            groupBox1.Location = new Point(25, 25);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(730, 306);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Colour Replacement";
            // 
            // button3
            // 
            button3.Location = new Point(30, 169);
            button3.Name = "button3";
            button3.Size = new Size(90, 38);
            button3.TabIndex = 0;
            button3.Text = "Get Colour";
            toolTip1.SetToolTip(button3, "Right click on the image to select the color\r\n");
            button3.Click += button3_Click;
            // 
            // toolTip1
            // 
            toolTip1.ToolTipIcon = ToolTipIcon.Info;
            toolTip1.UseAnimation = false;
            // 
            // ImageAdjustments
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoValidate = AutoValidate.EnableAllowFocusChange;
            ClientSize = new Size(800, 450);
            Controls.Add(bCancel);
            Controls.Add(bOK);
            Controls.Add(groupBox1);
            Name = "ImageAdjustments";
            Text = "Colour Replacement";
            ((System.ComponentModel.ISupportInitialize)srcColorPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)tgtColorPreview).EndInit();
            ((System.ComponentModel.ISupportInitialize)fuzzControl).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ColorDialog colorDialog1;
        private Button bOK;
        private Button bCancel;
        private Button button1;
        private PictureBox srcColorPreview;
        private Button button2;
        private PictureBox tgtColorPreview;
        private Label label2;
        public NumericUpDown fuzzControl;
        private GroupBox groupBox1;
        private Button button3;
        private ToolTip toolTip1;
    }
}