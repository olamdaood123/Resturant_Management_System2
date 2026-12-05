namespace Resturant_2.Dashboard.Controls
{
    partial class ctrlStatCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblValue = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.ppIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ppIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.Location = new System.Drawing.Point(66, 15);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblTitle.Size = new System.Drawing.Size(96, 23);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "طلبات نشطه";
            // 
            // lblValue
            // 
            this.lblValue.AutoSize = true;
            this.lblValue.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValue.Location = new System.Drawing.Point(66, 47);
            this.lblValue.Margin = new System.Windows.Forms.Padding(10);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(21, 23);
            this.lblValue.TabIndex = 2;
            this.lblValue.Text = "1";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.Location = new System.Drawing.Point(66, 79);
            this.lblSubtitle.Margin = new System.Windows.Forms.Padding(10);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(151, 23);
            this.lblSubtitle.TabIndex = 3;
            this.lblSubtitle.Text = "جديد+تحضير+جاهز";
            // 
            // ppIcon
            // 
            this.ppIcon.Image = global::Resturant_2.Properties.Resources.WhatsApp_Image_2026_11_30_at_1_11_33_AM__2_;
            this.ppIcon.Location = new System.Drawing.Point(3, 19);
            this.ppIcon.Name = "ppIcon";
            this.ppIcon.Size = new System.Drawing.Size(58, 51);
            this.ppIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ppIcon.TabIndex = 1;
            this.ppIcon.TabStop = false;
            // 
            // ctrlStatCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Snow;
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.ppIcon);
            this.Controls.Add(this.lblTitle);
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "ctrlStatCard";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(239, 141);
            ((System.ComponentModel.ISupportInitialize)(this.ppIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox ppIcon;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.Label lblSubtitle;
    }
}
