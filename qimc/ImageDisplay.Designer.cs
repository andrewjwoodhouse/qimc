namespace qimc
{
    partial class ImageDisplay
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise false.</param>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageDisplay));
            imageDisplayBox = new CustomPictureBox();
            menuStrip1 = new MenuStrip();
            convertToolStripMenuItem = new ToolStripMenuItem();
            jPEGToolStripMenuItem = new ToolStripMenuItem();
            pNGToolStripMenuItem = new ToolStripMenuItem();
            tIFFToolStripMenuItem = new ToolStripMenuItem();
            gIFToolStripMenuItem = new ToolStripMenuItem();
            bMPToolStripMenuItem = new ToolStripMenuItem();
            wEBPToolStripMenuItem = new ToolStripMenuItem();
            PBMToolStripMenuItem = new ToolStripMenuItem();
            pDFToolStripMenuItem = new ToolStripMenuItem();
            aVIFToolStripMenuItem = new ToolStripMenuItem();
            editToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            rotate90ToolStripMenuItem = new ToolStripMenuItem();
            rotate90ToolStripMenuItem1 = new ToolStripMenuItem();
            rotate180ToolStripMenuItem = new ToolStripMenuItem();
            settingToolStripMenuItem = new ToolStripMenuItem();
            convertToGreyscaleToolStripMenuItem = new ToolStripMenuItem();
            adaptiveBlurToolStripMenuItem = new ToolStripMenuItem();
            adaptiveSharpenToolStripMenuItem = new ToolStripMenuItem();
            quantizeToolStripMenuItem = new ToolStripMenuItem();
            negateToolStripMenuItem = new ToolStripMenuItem();
            despeckleToolStripMenuItem = new ToolStripMenuItem();
            embossToolStripMenuItem = new ToolStripMenuItem();
            oilPaintToolStripMenuItem = new ToolStripMenuItem();
            solarizeToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            autoLevelToolStripMenuItem = new ToolStripMenuItem();
            colorSpaceCMYKToolStripMenuItem = new ToolStripMenuItem();
            cMYKToolStripMenuItem = new ToolStripMenuItem();
            sRGBToolStripMenuItem = new ToolStripMenuItem();
            sepiaToneToolStripMenuItem = new ToolStripMenuItem();
            deSkewToolStripMenuItem = new ToolStripMenuItem();
            resizeToolStripMenuItem = new ToolStripMenuItem();
            watermarkToolStripMenuItem = new ToolStripMenuItem();
            textWatermarkToolStripMenuItem = new ToolStripMenuItem();
            vignetteToolStripMenuItem = new ToolStripMenuItem();
            cartoonifyToolStripMenuItem = new ToolStripMenuItem();
            cropToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            oCRToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            imageDataToolStripMenuItem = new ToolStripMenuItem();
            eXIFDataToolStripMenuItem = new ToolStripMenuItem();
            zoomInToolStripMenuItem = new ToolStripMenuItem();
            zoomOutToolStripMenuItem = new ToolStripMenuItem();
            resetZoomToolStripMenuItem = new ToolStripMenuItem();
            fitToWindowToolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            panel1 = new Panel();
            lRgbLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)imageDisplayBox).BeginInit();
            menuStrip1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // imageDisplayBox
            // 
            imageDisplayBox.BackColor = SystemColors.Desktop;
            imageDisplayBox.ErrorImage = Properties.Resources.OIP;
            imageDisplayBox.Image = Properties.Resources.imageBoxDefault1300851;
            imageDisplayBox.InitialImage = Properties.Resources.imageBoxDefault1300851;
            imageDisplayBox.Location = new Point(11, 28);
            imageDisplayBox.Name = "imageDisplayBox";
            imageDisplayBox.Size = new Size(1348, 851);
            imageDisplayBox.SizeMode = PictureBoxSizeMode.Zoom;
            imageDisplayBox.TabIndex = 0;
            imageDisplayBox.TabStop = false;
            imageDisplayBox.WaitOnLoad = true;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.MenuBar;
            menuStrip1.Items.AddRange(new ToolStripItem[] { convertToolStripMenuItem, editToolStripMenuItem, viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1372, 24);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // convertToolStripMenuItem
            // 
            convertToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { jPEGToolStripMenuItem, pNGToolStripMenuItem, tIFFToolStripMenuItem, gIFToolStripMenuItem, bMPToolStripMenuItem, wEBPToolStripMenuItem, PBMToolStripMenuItem, pDFToolStripMenuItem, aVIFToolStripMenuItem });
            convertToolStripMenuItem.Name = "convertToolStripMenuItem";
            convertToolStripMenuItem.Size = new Size(68, 20);
            convertToolStripMenuItem.Text = "Save As...";
            // 
            // jPEGToolStripMenuItem
            // 
            jPEGToolStripMenuItem.Name = "jPEGToolStripMenuItem";
            jPEGToolStripMenuItem.Size = new Size(105, 22);
            jPEGToolStripMenuItem.Text = "JPEG";
            jPEGToolStripMenuItem.Click += jPEGToolStripMenuItem_Click;
            // 
            // pNGToolStripMenuItem
            // 
            pNGToolStripMenuItem.Name = "pNGToolStripMenuItem";
            pNGToolStripMenuItem.Size = new Size(105, 22);
            pNGToolStripMenuItem.Text = "PNG";
            pNGToolStripMenuItem.Click += pNGToolStripMenuItem_Click;
            // 
            // tIFFToolStripMenuItem
            // 
            tIFFToolStripMenuItem.Name = "tIFFToolStripMenuItem";
            tIFFToolStripMenuItem.Size = new Size(105, 22);
            tIFFToolStripMenuItem.Text = "TIFF";
            tIFFToolStripMenuItem.Click += tIFFToolStripMenuItem_Click;
            // 
            // gIFToolStripMenuItem
            // 
            gIFToolStripMenuItem.Name = "gIFToolStripMenuItem";
            gIFToolStripMenuItem.Size = new Size(105, 22);
            gIFToolStripMenuItem.Text = "GIF";
            gIFToolStripMenuItem.Click += gIFToolStripMenuItem_Click;
            // 
            // bMPToolStripMenuItem
            // 
            bMPToolStripMenuItem.Name = "bMPToolStripMenuItem";
            bMPToolStripMenuItem.Size = new Size(105, 22);
            bMPToolStripMenuItem.Text = "BMP";
            bMPToolStripMenuItem.Click += bMPToolStripMenuItem_Click;
            // 
            // wEBPToolStripMenuItem
            // 
            wEBPToolStripMenuItem.Name = "wEBPToolStripMenuItem";
            wEBPToolStripMenuItem.Size = new Size(105, 22);
            wEBPToolStripMenuItem.Text = "WEBP";
            wEBPToolStripMenuItem.Click += wEBPToolStripMenuItem_Click;
            // 
            // PBMToolStripMenuItem
            // 
            PBMToolStripMenuItem.Name = "PBMToolStripMenuItem";
            PBMToolStripMenuItem.Size = new Size(105, 22);
            PBMToolStripMenuItem.Text = "PBM";
            PBMToolStripMenuItem.Click += PBMToolStripMenuItem_Click;
            // 
            // pDFToolStripMenuItem
            // 
            pDFToolStripMenuItem.Name = "pDFToolStripMenuItem";
            pDFToolStripMenuItem.Size = new Size(105, 22);
            pDFToolStripMenuItem.Text = "PDF";
            pDFToolStripMenuItem.Click += pDFToolStripMenuItem_Click;
            // 
            // aVIFToolStripMenuItem
            // 
            aVIFToolStripMenuItem.Name = "aVIFToolStripMenuItem";
            aVIFToolStripMenuItem.Size = new Size(105, 22);
            aVIFToolStripMenuItem.Text = "AVIF";
            aVIFToolStripMenuItem.Click += aVIFToolStripMenuItem_Click;
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem2, rotate90ToolStripMenuItem, settingToolStripMenuItem, convertToGreyscaleToolStripMenuItem, adaptiveBlurToolStripMenuItem, adaptiveSharpenToolStripMenuItem, quantizeToolStripMenuItem, negateToolStripMenuItem, despeckleToolStripMenuItem, embossToolStripMenuItem, oilPaintToolStripMenuItem, solarizeToolStripMenuItem, toolStripMenuItem1, autoLevelToolStripMenuItem, colorSpaceCMYKToolStripMenuItem, sepiaToneToolStripMenuItem, deSkewToolStripMenuItem, resizeToolStripMenuItem, watermarkToolStripMenuItem, textWatermarkToolStripMenuItem, vignetteToolStripMenuItem, cartoonifyToolStripMenuItem, cropToolStripMenuItem, oCRToolStripMenuItem, settingsToolStripMenuItem });
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(39, 20);
            editToolStripMenuItem.Text = "Edit";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(191, 22);
            toolStripMenuItem2.Text = "Revert to Original";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // rotate90ToolStripMenuItem
            // 
            rotate90ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { rotate90ToolStripMenuItem1, rotate180ToolStripMenuItem });
            rotate90ToolStripMenuItem.Name = "rotate90ToolStripMenuItem";
            rotate90ToolStripMenuItem.Size = new Size(191, 22);
            rotate90ToolStripMenuItem.Text = "Rotate";
            // 
            // rotate90ToolStripMenuItem1
            // 
            rotate90ToolStripMenuItem1.Name = "rotate90ToolStripMenuItem1";
            rotate90ToolStripMenuItem1.Size = new Size(129, 22);
            rotate90ToolStripMenuItem1.Text = "Rotate 90";
            rotate90ToolStripMenuItem1.Click += rotate90ToolStripMenuItem1_Click;
            // 
            // rotate180ToolStripMenuItem
            // 
            rotate180ToolStripMenuItem.Name = "rotate180ToolStripMenuItem";
            rotate180ToolStripMenuItem.Size = new Size(129, 22);
            rotate180ToolStripMenuItem.Text = "Flip Image";
            rotate180ToolStripMenuItem.Click += rotate180ToolStripMenuItem_Click;
            // 
            // settingToolStripMenuItem
            // 
            settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            settingToolStripMenuItem.Size = new Size(191, 22);
            settingToolStripMenuItem.Text = "Colour Replacement...";
            settingToolStripMenuItem.Click += settingToolStripMenuItem_Click;
            // 
            // convertToGreyscaleToolStripMenuItem
            // 
            convertToGreyscaleToolStripMenuItem.Name = "convertToGreyscaleToolStripMenuItem";
            convertToGreyscaleToolStripMenuItem.Size = new Size(191, 22);
            convertToGreyscaleToolStripMenuItem.Text = "Convert to Greyscale";
            convertToGreyscaleToolStripMenuItem.Click += convertToGreyscaleToolStripMenuItem_Click;
            // 
            // adaptiveBlurToolStripMenuItem
            // 
            adaptiveBlurToolStripMenuItem.Name = "adaptiveBlurToolStripMenuItem";
            adaptiveBlurToolStripMenuItem.Size = new Size(191, 22);
            adaptiveBlurToolStripMenuItem.Text = "Adaptive Blur";
            adaptiveBlurToolStripMenuItem.Click += adaptiveBlurToolStripMenuItem_Click;
            // 
            // adaptiveSharpenToolStripMenuItem
            // 
            adaptiveSharpenToolStripMenuItem.Name = "adaptiveSharpenToolStripMenuItem";
            adaptiveSharpenToolStripMenuItem.Size = new Size(191, 22);
            adaptiveSharpenToolStripMenuItem.Text = "Adaptive Sharpen";
            adaptiveSharpenToolStripMenuItem.Click += adaptiveSharpenToolStripMenuItem_Click;
            // 
            // quantizeToolStripMenuItem
            // 
            quantizeToolStripMenuItem.Name = "quantizeToolStripMenuItem";
            quantizeToolStripMenuItem.Size = new Size(191, 22);
            quantizeToolStripMenuItem.Text = "Quantize";
            quantizeToolStripMenuItem.Click += quantizeToolStripMenuItem_Click;
            // 
            // negateToolStripMenuItem
            // 
            negateToolStripMenuItem.Name = "negateToolStripMenuItem";
            negateToolStripMenuItem.Size = new Size(191, 22);
            negateToolStripMenuItem.Text = "Negate";
            negateToolStripMenuItem.Click += negateToolStripMenuItem_Click;
            // 
            // despeckleToolStripMenuItem
            // 
            despeckleToolStripMenuItem.Name = "despeckleToolStripMenuItem";
            despeckleToolStripMenuItem.Size = new Size(191, 22);
            despeckleToolStripMenuItem.Text = "Despeckle";
            despeckleToolStripMenuItem.Click += despeckleToolStripMenuItem_Click;
            // 
            // embossToolStripMenuItem
            // 
            embossToolStripMenuItem.Name = "embossToolStripMenuItem";
            embossToolStripMenuItem.Size = new Size(191, 22);
            embossToolStripMenuItem.Text = "Emboss";
            embossToolStripMenuItem.Click += embossToolStripMenuItem_Click;
            // 
            // oilPaintToolStripMenuItem
            // 
            oilPaintToolStripMenuItem.Name = "oilPaintToolStripMenuItem";
            oilPaintToolStripMenuItem.Size = new Size(191, 22);
            oilPaintToolStripMenuItem.Text = "Oil Paint";
            oilPaintToolStripMenuItem.Click += oilPaintToolStripMenuItem_Click;
            // 
            // solarizeToolStripMenuItem
            // 
            solarizeToolStripMenuItem.Name = "solarizeToolStripMenuItem";
            solarizeToolStripMenuItem.Size = new Size(191, 22);
            solarizeToolStripMenuItem.Text = "Solarize";
            solarizeToolStripMenuItem.Click += solarizeToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(191, 22);
            toolStripMenuItem1.Text = "Auto Gamma";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // autoLevelToolStripMenuItem
            // 
            autoLevelToolStripMenuItem.Name = "autoLevelToolStripMenuItem";
            autoLevelToolStripMenuItem.Size = new Size(191, 22);
            autoLevelToolStripMenuItem.Text = "Auto Level";
            autoLevelToolStripMenuItem.Click += autoLevelToolStripMenuItem_Click;
            // 
            // colorSpaceCMYKToolStripMenuItem
            // 
            colorSpaceCMYKToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cMYKToolStripMenuItem, sRGBToolStripMenuItem });
            colorSpaceCMYKToolStripMenuItem.Name = "colorSpaceCMYKToolStripMenuItem";
            colorSpaceCMYKToolStripMenuItem.Size = new Size(191, 22);
            colorSpaceCMYKToolStripMenuItem.Text = "Color Space";
            // 
            // cMYKToolStripMenuItem
            // 
            cMYKToolStripMenuItem.Name = "cMYKToolStripMenuItem";
            cMYKToolStripMenuItem.Size = new Size(107, 22);
            cMYKToolStripMenuItem.Text = "CMYK";
            cMYKToolStripMenuItem.Click += cMYKToolStripMenuItem_Click;
            // 
            // sRGBToolStripMenuItem
            // 
            sRGBToolStripMenuItem.Name = "sRGBToolStripMenuItem";
            sRGBToolStripMenuItem.Size = new Size(107, 22);
            sRGBToolStripMenuItem.Text = "sRGB";
            sRGBToolStripMenuItem.Click += sRGBToolStripMenuItem_Click;
            // 
            // sepiaToneToolStripMenuItem
            // 
            sepiaToneToolStripMenuItem.Name = "sepiaToneToolStripMenuItem";
            sepiaToneToolStripMenuItem.Size = new Size(191, 22);
            sepiaToneToolStripMenuItem.Text = "Sepia Tone";
            sepiaToneToolStripMenuItem.Click += sepiaToneToolStripMenuItem_Click;
            // 
            // deSkewToolStripMenuItem
            // 
            deSkewToolStripMenuItem.Name = "deSkewToolStripMenuItem";
            deSkewToolStripMenuItem.Size = new Size(191, 22);
            deSkewToolStripMenuItem.Text = "De-Skew";
            deSkewToolStripMenuItem.Click += deSkewToolStripMenuItem_Click;
            // 
            // resizeToolStripMenuItem
            // 
            resizeToolStripMenuItem.Name = "resizeToolStripMenuItem";
            resizeToolStripMenuItem.Size = new Size(191, 22);
            resizeToolStripMenuItem.Text = "Resize...";
            resizeToolStripMenuItem.Click += resizeToolStripMenuItem_Click;
            // 
            // watermarkToolStripMenuItem
            // 
            watermarkToolStripMenuItem.Name = "watermarkToolStripMenuItem";
            watermarkToolStripMenuItem.Size = new Size(191, 22);
            watermarkToolStripMenuItem.Text = "Image Watermark";
            watermarkToolStripMenuItem.Click += watermarkToolStripMenuItem_Click;
            // 
            // textWatermarkToolStripMenuItem
            // 
            textWatermarkToolStripMenuItem.Name = "textWatermarkToolStripMenuItem";
            textWatermarkToolStripMenuItem.Size = new Size(191, 22);
            textWatermarkToolStripMenuItem.Text = "Add Caption";
            textWatermarkToolStripMenuItem.Click += textWatermarkToolStripMenuItem_Click;
            // 
            // vignetteToolStripMenuItem
            // 
            vignetteToolStripMenuItem.Name = "vignetteToolStripMenuItem";
            vignetteToolStripMenuItem.Size = new Size(191, 22);
            vignetteToolStripMenuItem.Text = "Vignette";
            vignetteToolStripMenuItem.Click += vignetteToolStripMenuItem_Click;
            // 
            // cartoonifyToolStripMenuItem
            // 
            cartoonifyToolStripMenuItem.Name = "cartoonifyToolStripMenuItem";
            cartoonifyToolStripMenuItem.Size = new Size(191, 22);
            cartoonifyToolStripMenuItem.Text = "Cartoonify";
            cartoonifyToolStripMenuItem.Click += cartoonifyToolStripMenuItem_Click;
            // 
            // cropToolStripMenuItem
            // 
            cropToolStripMenuItem.Name = "cropToolStripMenuItem";
            cropToolStripMenuItem.Size = new Size(191, 22);
            cropToolStripMenuItem.Text = "Crop...";
            cropToolStripMenuItem.Click += cropToolStripMenuItem_Click;
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(191, 22);
            settingsToolStripMenuItem.Text = "Settings...";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // oCRToolStripMenuItem
            // 
            oCRToolStripMenuItem.Name = "oCRToolStripMenuItem";
            oCRToolStripMenuItem.Size = new Size(191, 22);
            oCRToolStripMenuItem.Text = "OCR...";
            oCRToolStripMenuItem.Click += oCRToolStripMenuItem_Click;
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { imageDataToolStripMenuItem, eXIFDataToolStripMenuItem, zoomInToolStripMenuItem, zoomOutToolStripMenuItem, resetZoomToolStripMenuItem, fitToWindowToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "View";
            // 
            // imageDataToolStripMenuItem
            // 
            imageDataToolStripMenuItem.Name = "imageDataToolStripMenuItem";
            imageDataToolStripMenuItem.Size = new Size(148, 22);
            imageDataToolStripMenuItem.Text = "Image Info";
            imageDataToolStripMenuItem.Click += imageDataToolStripMenuItem_Click;
            // 
            // eXIFDataToolStripMenuItem
            // 
            eXIFDataToolStripMenuItem.Name = "eXIFDataToolStripMenuItem";
            eXIFDataToolStripMenuItem.Size = new Size(148, 22);
            eXIFDataToolStripMenuItem.Text = "EXIF Data";
            eXIFDataToolStripMenuItem.Click += eXIFDataToolStripMenuItem_Click;
            // 
            // zoomInToolStripMenuItem
            // 
            zoomInToolStripMenuItem.Enabled = false;
            zoomInToolStripMenuItem.Name = "zoomInToolStripMenuItem";
            zoomInToolStripMenuItem.Size = new Size(148, 22);
            zoomInToolStripMenuItem.Text = "Zoom In";
            zoomInToolStripMenuItem.Click += zoomInToolStripMenuItem_Click;
            // 
            // zoomOutToolStripMenuItem
            // 
            zoomOutToolStripMenuItem.Enabled = false;
            zoomOutToolStripMenuItem.Name = "zoomOutToolStripMenuItem";
            zoomOutToolStripMenuItem.Size = new Size(148, 22);
            zoomOutToolStripMenuItem.Text = "Zoom Out";
            zoomOutToolStripMenuItem.Click += zoomOutToolStripMenuItem_Click;
            // 
            // resetZoomToolStripMenuItem
            // 
            resetZoomToolStripMenuItem.Enabled = false;
            resetZoomToolStripMenuItem.Name = "resetZoomToolStripMenuItem";
            resetZoomToolStripMenuItem.Size = new Size(148, 22);
            resetZoomToolStripMenuItem.Text = "Reset Zoom";
            resetZoomToolStripMenuItem.Click += resetZoomToolStripMenuItem_Click;
            // 
            // fitToWindowToolStripMenuItem
            // 
            fitToWindowToolStripMenuItem.Checked = true;
            fitToWindowToolStripMenuItem.CheckState = CheckState.Checked;
            fitToWindowToolStripMenuItem.Name = "fitToWindowToolStripMenuItem";
            fitToWindowToolStripMenuItem.Size = new Size(148, 22);
            fitToWindowToolStripMenuItem.Text = "Fit to Window";
            fitToWindowToolStripMenuItem.Click += fitToWindowToolStripMenuItem_Click;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.Filter = "JPEG Image|*.jpg";
            // 
            // panel1
            // 
            panel1.AutoScroll = true;
            panel1.AutoSize = true;
            panel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panel1.BackColor = SystemColors.Desktop;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lRgbLabel);
            panel1.Controls.Add(imageDisplayBox);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.MinimumSize = new Size(1200, 800);
            panel1.Name = "panel1";
            panel1.Size = new Size(1372, 892);
            panel1.TabIndex = 5;
            panel1.Paint += panel1_Paint;
            // 
            // lRgbLabel
            // 
            lRgbLabel.AutoSize = true;
            lRgbLabel.ForeColor = SystemColors.ActiveCaption;
            lRgbLabel.Location = new Point(46, 53);
            lRgbLabel.Name = "lRgbLabel";
            lRgbLabel.Size = new Size(12, 15);
            lRgbLabel.TabIndex = 2;
            lRgbLabel.Text = "-";
            lRgbLabel.Visible = false;
            // 
            // ImageDisplay
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScroll = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            ClientSize = new Size(1372, 892);
            Controls.Add(menuStrip1);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "ImageDisplay";
            Text = "Image Display";
            ((System.ComponentModel.ISupportInitialize)imageDisplayBox).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem convertToolStripMenuItem;
        private ToolStripMenuItem jPEGToolStripMenuItem;
        private ToolStripMenuItem pNGToolStripMenuItem;
        private ToolStripMenuItem tIFFToolStripMenuItem;
        private ToolStripMenuItem gIFToolStripMenuItem;
        private ToolStripMenuItem bMPToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem rotate90ToolStripMenuItem;
        private ToolStripMenuItem convertToGreyscaleToolStripMenuItem;
        private ToolStripMenuItem quantizeToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem eXIFDataToolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
        private ToolStripMenuItem negateToolStripMenuItem;
        private ToolStripMenuItem adaptiveSharpenToolStripMenuItem;
        private ToolStripMenuItem adaptiveBlurToolStripMenuItem;
        private ToolStripMenuItem despeckleToolStripMenuItem;
        private ToolStripMenuItem embossToolStripMenuItem;
        private ToolStripMenuItem oilPaintToolStripMenuItem;
        private ToolStripMenuItem solarizeToolStripMenuItem;
        private ToolStripMenuItem imageDataToolStripMenuItem;
        private ToolStripMenuItem colorSpaceCMYKToolStripMenuItem;
        private ToolStripMenuItem cMYKToolStripMenuItem;
        private ToolStripMenuItem sRGBToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem rotate90ToolStripMenuItem1;
        private ToolStripMenuItem rotate180ToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem autoLevelToolStripMenuItem;
        private ToolStripMenuItem sepiaToneToolStripMenuItem;
        private ToolStripMenuItem deSkewToolStripMenuItem;
        private ToolStripMenuItem resizeToolStripMenuItem;
        private Panel panel1;
        private ToolStripMenuItem settingToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem wEBPToolStripMenuItem;
        private ToolStripMenuItem PBMToolStripMenuItem;
        private ToolStripMenuItem pDFToolStripMenuItem;
        private ToolStripMenuItem aVIFToolStripMenuItem;
        private ToolStripMenuItem zoomInToolStripMenuItem;
        private ToolStripMenuItem zoomOutToolStripMenuItem;
        private ToolStripMenuItem resetZoomToolStripMenuItem;
        private ToolStripMenuItem fitToWindowToolStripMenuItem;
        internal Label lRgbLabel;
        private ToolStripMenuItem watermarkToolStripMenuItem;
        private ToolStripMenuItem textWatermarkToolStripMenuItem;
        public CustomPictureBox imageDisplayBox;
        private ToolStripMenuItem vignetteToolStripMenuItem;
        private ToolStripMenuItem cartoonifyToolStripMenuItem;
        private ToolStripMenuItem cropToolStripMenuItem;
        private ToolStripMenuItem oCRToolStripMenuItem;
    }
}