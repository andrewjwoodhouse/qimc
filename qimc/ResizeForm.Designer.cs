namespace qimc
{
    partial class ResizeForm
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
            label1 = new Label();
            label2 = new Label();
            valWidth = new TextBox();
            valHeight = new TextBox();
            bDoResize = new Button();
            bClose = new Button();
            button1 = new Button();
            toolTip1 = new ToolTip(components);
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 36);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 0;
            label1.Text = "Width (px)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 86);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 1;
            label2.Text = "Height (px)";
            // 
            // valWidth
            // 
            valWidth.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            valWidth.Location = new Point(116, 28);
            valWidth.Name = "valWidth";
            valWidth.Size = new Size(125, 29);
            valWidth.TabIndex = 2;
            valWidth.Text = "1920";
            // 
            // valHeight
            // 
            valHeight.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            valHeight.Location = new Point(116, 78);
            valHeight.Name = "valHeight";
            valHeight.Size = new Size(125, 29);
            valHeight.TabIndex = 3;
            valHeight.Text = "1080";
            // 
            // bDoResize
            // 
            bDoResize.Location = new Point(272, 26);
            bDoResize.Name = "bDoResize";
            bDoResize.Size = new Size(188, 38);
            bDoResize.TabIndex = 4;
            bDoResize.Text = "Resize (keep aspect ratio)";
            toolTip1.SetToolTip(bDoResize, "Preserves the image's aspect ratio");
            bDoResize.UseVisualStyleBackColor = true;
            bDoResize.Click += bDoResize_Click;
            // 
            // button1
            // 
            button1.Location = new Point(272, 74);
            button1.Name = "button1";
            button1.Size = new Size(188, 38);
            button1.TabIndex = 5;
            button1.Text = "Resize (ignore aspect ratio)";
            toolTip1.SetToolTip(button1, "Stretches to exact width and height");
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // bClose
            // 
            bClose.Location = new Point(372, 144);
            bClose.Name = "bClose";
            bClose.Size = new Size(88, 32);
            bClose.TabIndex = 6;
            bClose.Text = "Close";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += bClose_Click;
            // 
            // ResizeForm
            // 
            AcceptButton = bDoResize;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = bClose;
            ClientSize = new Size(488, 198);
            Controls.Add(button1);
            Controls.Add(bClose);
            Controls.Add(bDoResize);
            Controls.Add(valHeight);
            Controls.Add(valWidth);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ResizeForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Resize Image";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox valWidth;
        private TextBox valHeight;
        private Button bDoResize;
        private Button bClose;
        private Button button1;
        private ToolTip toolTip1;
    }
}