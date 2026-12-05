namespace Resturant_2
{
    partial class ctrlSidbarItem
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
            this.lblKey = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.ppctrlIcon = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ppctrlIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // lblKey
            // 
            this.lblKey.AutoSize = true;
            this.lblKey.BackColor = System.Drawing.Color.AntiqueWhite;
            this.lblKey.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.lblKey.Location = new System.Drawing.Point(12, 12);
            this.lblKey.Margin = new System.Windows.Forms.Padding(3);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(23, 17);
            this.lblKey.TabIndex = 0;
            this.lblKey.Text = "F1";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(63, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(78, 17);
            this.lblTitle.TabIndex = 2;
            this.lblTitle.Text = "لوحه التحكم";
            // 
            // ppctrlIcon
            // 
            this.ppctrlIcon.Image = global::Resturant_2.Properties.Resources.Calendar_32;
            this.ppctrlIcon.Location = new System.Drawing.Point(156, 0);
            this.ppctrlIcon.Name = "ppctrlIcon";
            this.ppctrlIcon.Size = new System.Drawing.Size(42, 37);
            this.ppctrlIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ppctrlIcon.TabIndex = 1;
            this.ppctrlIcon.TabStop = false;
            // 
            // ctrlSidbarItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DarkGoldenrod;
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.ppctrlIcon);
            this.Controls.Add(this.lblKey);
            this.Name = "ctrlSidbarItem";
            this.Size = new System.Drawing.Size(201, 40);
            ((System.ComponentModel.ISupportInitialize)(this.ppctrlIcon)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.PictureBox ppctrlIcon;
        private System.Windows.Forms.Label lblTitle;
    }
}
