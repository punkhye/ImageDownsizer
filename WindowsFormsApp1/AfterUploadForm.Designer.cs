namespace WindowsFormsApp1
{
    partial class AfterUploadForm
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
            this.image1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.labelOrgSize = new System.Windows.Forms.Label();
            this.labelAfterResize = new System.Windows.Forms.Label();
            this.labelPerf = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.image1)).BeginInit();
            this.SuspendLayout();
            // 
            // image1
            // 
            this.image1.InitialImage = null;
            this.image1.Location = new System.Drawing.Point(81, 12);
            this.image1.Name = "image1";
            this.image1.Size = new System.Drawing.Size(373, 318);
            this.image1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.image1.TabIndex = 0;
            this.image1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 367);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Original size : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 414);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "After resizing : ";
            // 
            // labelOrgSize
            // 
            this.labelOrgSize.AutoSize = true;
            this.labelOrgSize.Location = new System.Drawing.Point(145, 367);
            this.labelOrgSize.Name = "labelOrgSize";
            this.labelOrgSize.Size = new System.Drawing.Size(44, 16);
            this.labelOrgSize.TabIndex = 3;
            this.labelOrgSize.Text = "label3";
            // 
            // labelAfterResize
            // 
            this.labelAfterResize.AutoSize = true;
            this.labelAfterResize.Location = new System.Drawing.Point(145, 414);
            this.labelAfterResize.Name = "labelAfterResize";
            this.labelAfterResize.Size = new System.Drawing.Size(44, 16);
            this.labelAfterResize.TabIndex = 4;
            this.labelAfterResize.Text = "label4";

            // labelPerf
            // 
            this.labelPerf.AutoSize = true;
            this.labelPerf.Location = new System.Drawing.Point(37, 446);
            this.labelPerf.Name = "labelPerf";
            this.labelPerf.Size = new System.Drawing.Size(0, 16);
            this.labelPerf.TabIndex = 5;
            // 
            // AfterUploadForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(544, 477);
            this.Controls.Add(this.labelPerf);
            this.Controls.Add(this.labelAfterResize);
            this.Controls.Add(this.labelOrgSize);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.image1);
            this.Name = "AfterUploadForm";
            this.Text = "AfterUploadForm";
            ((System.ComponentModel.ISupportInitialize)(this.image1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox image1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label labelOrgSize;
        private System.Windows.Forms.Label labelAfterResize;
        private System.Windows.Forms.Label labelPerf;
    }
}