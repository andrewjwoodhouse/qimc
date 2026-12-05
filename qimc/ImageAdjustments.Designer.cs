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
            label1 = new Label();
            rbPickSource = new RadioButton();
            rbPickTarget = new RadioButton();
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
            srcColorPreview.BorderStyle = BorderStyle.Fixed3D;
            srcColorPreview.Cursor = Cursors.Hand;
            srcColorPreview.Location = new Point(126, 32);
            srcColorPreview.Name = "srcColorPreview";
            srcColorPreview.Size = new Size(90, 76);
            srcColorPreview.TabIndex = 5;
            srcColorPreview.TabStop = false;
            srcColorPreview.Click += srcColorPreview_Click;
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
            tgtColorPreview.BackColor = SystemColors.Control;
            tgtColorPreview.BorderStyle = BorderStyle.FixedSingle;
            tgtColorPreview.Cursor = Cursors.Hand;
            tgtColorPreview.Location = new Point(404, 32);
            tgtColorPreview.Name = "tgtColorPreview";
            tgtColorPreview.Size = new Size(90, 76);
            tgtColorPreview.TabIndex = 6;
            tgtColorPreview.TabStop = false;
            tgtColorPreview.Click += tgtColorPreview_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 243);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 8;
            label2.Text = "Fuzziness (%)";
            // 
            // fuzzControl
            // 
            fuzzControl.DecimalPlaces = 2;
            fuzzControl.Increment = new decimal(new int[] { 1, 0, 0, 65536 });
            fuzzControl.Location = new Point(126, 243);
            fuzzControl.Name = "fuzzControl";
            fuzzControl.Size = new Size(120, 23);
            fuzzControl.TabIndex = 8;
            fuzzControl.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(rbPickTarget);
            groupBox1.Controls.Add(rbPickSource);
            groupBox1.Controls.Add(label1);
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
            // rbPickSource
            // 
            rbPickSource.AutoSize = true;
            rbPickSource.Checked = true;
            rbPickSource.Location = new Point(30, 122);
            rbPickSource.Name = "rbPickSource";
            rbPickSource.Size = new Size(155, 19);
            rbPickSource.TabIndex = 10;
            rbPickSource.TabStop = true;
            rbPickSource.Text = "Eyedropper: Source Color";
            rbPickSource.UseVisualStyleBackColor = true;
            rbPickSource.CheckedChanged += EyedropperMode_CheckedChanged;
            // 
            // rbPickTarget
            // 
            rbPickTarget.AutoSize = true;
            rbPickTarget.Location = new Point(308, 122);
            rbPickTarget.Name = "rbPickTarget";
            rbPickTarget.Size = new Size(152, 19);
            rbPickTarget.TabIndex = 11;
            rbPickTarget.Text = "Eyedropper: Target Color";
            rbPickTarget.UseVisualStyleBackColor = true;
            rbPickTarget.CheckedChanged += EyedropperMode_CheckedChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Popup;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(30, 158);
            label1.Name = "label1";
            label1.Size = new Size(460, 15);
            label1.TabIndex = 9;
            label1.Text = "Right-click on image to pick selected color (or Shift + right-click for Target Color)";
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
            FormClosed += ImageAdjustments_FormClosed;
            Load += ImageAdjustments_Load;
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
        private Label label1;
        private RadioButton rbPickSource;
        private RadioButton rbPickTarget;
    }
}