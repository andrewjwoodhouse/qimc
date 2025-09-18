namespace qimc
{
    partial class exifViewer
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
            dataGridView0 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView0).BeginInit();
            SuspendLayout();
            // 
            // dataGridView0
            // 
            dataGridView0.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView0.Location = new Point(29, 28);
            dataGridView0.Name = "dataGridView0";
            dataGridView0.Size = new Size(739, 355);
            dataGridView0.TabIndex = 2;
            dataGridView0.Visible = false;
            // 
            // exifViewer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView0);
            Name = "exifViewer";
            Text = "exifViewer";
            ((System.ComponentModel.ISupportInitialize)dataGridView0).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView0;
    }
}