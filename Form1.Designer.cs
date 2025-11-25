namespace ImageGPSInserter
{
    partial class ImageGPSInserter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ImageGPSInserter));
            textBoxImg = new TextBox();
            BtnBrowseImg = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            BtnBrowseGPS = new Button();
            textBoxGPS = new TextBox();
            BtnRun = new Button();
            SuspendLayout();
            // 
            // textBoxImg
            // 
            textBoxImg.Location = new Point(12, 71);
            textBoxImg.Name = "textBoxImg";
            textBoxImg.Size = new Size(270, 23);
            textBoxImg.TabIndex = 0;
            // 
            // BtnBrowseImg
            // 
            BtnBrowseImg.Location = new Point(12, 100);
            BtnBrowseImg.Name = "BtnBrowseImg";
            BtnBrowseImg.Size = new Size(75, 23);
            BtnBrowseImg.TabIndex = 1;
            BtnBrowseImg.Text = "Browse";
            BtnBrowseImg.UseVisualStyleBackColor = true;
            BtnBrowseImg.Click += BtnBrowseImg_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 53);
            label1.Name = "label1";
            label1.Size = new Size(82, 15);
            label1.TabIndex = 2;
            label1.Text = "Image Folder :";
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(52, 9);
            label3.Name = "label3";
            label3.Size = new Size(197, 30);
            label3.TabIndex = 3;
            label3.Text = "Image GPS Inserter";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 148);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 6;
            label4.Text = "GPS File :";
            // 
            // BtnBrowseGPS
            // 
            BtnBrowseGPS.Location = new Point(12, 195);
            BtnBrowseGPS.Name = "BtnBrowseGPS";
            BtnBrowseGPS.Size = new Size(75, 23);
            BtnBrowseGPS.TabIndex = 5;
            BtnBrowseGPS.Text = "Browse";
            BtnBrowseGPS.UseVisualStyleBackColor = true;
            BtnBrowseGPS.Click += BtnBrowseGPS_Click;
            // 
            // textBoxGPS
            // 
            textBoxGPS.Location = new Point(12, 166);
            textBoxGPS.Name = "textBoxGPS";
            textBoxGPS.Size = new Size(270, 23);
            textBoxGPS.TabIndex = 4;
            // 
            // BtnRun
            // 
            BtnRun.Location = new Point(216, 259);
            BtnRun.Name = "BtnRun";
            BtnRun.Size = new Size(75, 23);
            BtnRun.TabIndex = 7;
            BtnRun.Text = "Run";
            BtnRun.UseVisualStyleBackColor = true;
            BtnRun.Click += BtnRun_Click;
            // 
            // ImageGPSInserter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(303, 294);
            Controls.Add(BtnRun);
            Controls.Add(label4);
            Controls.Add(BtnBrowseGPS);
            Controls.Add(textBoxGPS);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(BtnBrowseImg);
            Controls.Add(textBoxImg);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ImageGPSInserter";
            Text = "GPS Inserter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxImg;
        private Button BtnBrowseImg;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button BtnBrowseGPS;
        private TextBox textBoxGPS;
        private Button BtnRun;
    }
}
