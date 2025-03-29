namespace qimc
{
    partial class ImageDisplayFullResolution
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageDisplayFullResolution));
            pbFullRes = new PictureBox();
            panelPicture = new Panel();
            pictureBox2 = new PictureBox();
            pictureBox3 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pbFullRes).BeginInit();
            panelPicture.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // pbFullRes
            // 
            resources.ApplyResources(pbFullRes, "pbFullRes");
            pbFullRes.Name = "pbFullRes";
            pbFullRes.TabStop = false;
            // 
            // panelPicture
            // 
            resources.ApplyResources(panelPicture, "panelPicture");
            panelPicture.Controls.Add(pbFullRes);
            panelPicture.Name = "panelPicture";
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = SystemColors.ButtonFace;
            pictureBox2.BorderStyle = BorderStyle.FixedSingle;
            pictureBox2.Image = Properties.Resources.img_size_fit;
            resources.ApplyResources(pictureBox2, "pictureBox2");
            pictureBox2.Name = "pictureBox2";
            pictureBox2.TabStop = false;
            pictureBox2.Click += pictureBox2_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.BackColor = SystemColors.ButtonFace;
            pictureBox3.BorderStyle = BorderStyle.FixedSingle;
            resources.ApplyResources(pictureBox3, "pictureBox3");
            pictureBox3.Name = "pictureBox3";
            pictureBox3.TabStop = false;
            pictureBox3.Click += pictureBox3_Click;
            // 
            // ImageDisplayFullResolution
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Dpi;
            Controls.Add(pictureBox3);
            Controls.Add(pictureBox2);
            Controls.Add(panelPicture);
            DoubleBuffered = true;
            Name = "ImageDisplayFullResolution";
            Load += ImageDisplayFullResolution_Load;
            ((System.ComponentModel.ISupportInitialize)pbFullRes).EndInit();
            panelPicture.ResumeLayout(false);
            panelPicture.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
        }

        #endregion
        public PictureBox pbFullRes;
        private Panel panelPicture;
        private PictureBox pictureBox2;
        private PictureBox pictureBox3;
    }
}