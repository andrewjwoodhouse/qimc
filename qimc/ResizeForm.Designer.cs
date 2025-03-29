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
            label1.Location = new Point(130, 96);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 0;
            label1.Text = "Width";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(130, 148);
            label2.Name = "label2";
            label2.Size = new Size(43, 15);
            label2.TabIndex = 1;
            label2.Text = "Height";
            // 
            // valWidth
            // 
            valWidth.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            valWidth.Location = new Point(220, 85);
            valWidth.Name = "valWidth";
            valWidth.Size = new Size(100, 33);
            valWidth.TabIndex = 2;
            valWidth.Text = "1920";
            // 
            // valHeight
            // 
            valHeight.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            valHeight.Location = new Point(220, 137);
            valHeight.Name = "valHeight";
            valHeight.Size = new Size(100, 33);
            valHeight.TabIndex = 3;
            valHeight.Text = "1080";
            // 
            // bDoResize
            // 
            bDoResize.Location = new Point(460, 93);
            bDoResize.Name = "bDoResize";
            bDoResize.Size = new Size(110, 80);
            bDoResize.TabIndex = 4;
            bDoResize.Text = "Resize (maintain aspect ratio)";
            toolTip1.SetToolTip(bDoResize, "Height set to preserve aspect ratio");
            bDoResize.UseVisualStyleBackColor = true;
            bDoResize.Click += bDoResize_Click;
            // 
            // bClose
            // 
            bClose.Location = new Point(692, 383);
            bClose.Name = "bClose";
            bClose.Size = new Size(75, 44);
            bClose.TabIndex = 5;
            bClose.Text = "Close";
            bClose.UseVisualStyleBackColor = true;
            bClose.Click += bClose_Click;
            // 
            // button1
            // 
            button1.Location = new Point(606, 96);
            button1.Name = "button1";
            button1.Size = new Size(110, 80);
            button1.TabIndex = 6;
            button1.Text = "Resize (ignore aspect ratio)";
            toolTip1.SetToolTip(button1, "Aspect ratio ignored");
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // ResizeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(bClose);
            Controls.Add(bDoResize);
            Controls.Add(valHeight);
            Controls.Add(valWidth);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ResizeForm";
            Text = "Image Resize";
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