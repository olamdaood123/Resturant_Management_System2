namespace Resturant_2.Dashboard.BuildView.Orders.Controls
{
    partial class ctrlMenuItemCard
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
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemPrice = new System.Windows.Forms.Label();
            this.btnOrderNow = new System.Windows.Forms.Button();
            this.ppImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ppImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblItemName.Font = new System.Drawing.Font("Verdana", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.ForeColor = System.Drawing.Color.Gold;
            this.lblItemName.Location = new System.Drawing.Point(135, 141);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblItemName.Size = new System.Drawing.Size(54, 20);
            this.lblItemName.TabIndex = 0;
            this.lblItemName.Text = "شاورما";
            // 
            // lblItemPrice
            // 
            this.lblItemPrice.AutoSize = true;
            this.lblItemPrice.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemPrice.ForeColor = System.Drawing.Color.Chartreuse;
            this.lblItemPrice.Location = new System.Drawing.Point(3, 135);
            this.lblItemPrice.Name = "lblItemPrice";
            this.lblItemPrice.Size = new System.Drawing.Size(55, 26);
            this.lblItemPrice.TabIndex = 3;
            this.lblItemPrice.Text = "0.0$";
            // 
            // btnOrderNow
            // 
            this.btnOrderNow.BackColor = System.Drawing.Color.Chartreuse;
            this.btnOrderNow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnOrderNow.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrderNow.Font = new System.Drawing.Font("Trebuchet MS", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrderNow.ForeColor = System.Drawing.Color.Red;
            this.btnOrderNow.Location = new System.Drawing.Point(0, 166);
            this.btnOrderNow.Margin = new System.Windows.Forms.Padding(10);
            this.btnOrderNow.Name = "btnOrderNow";
            this.btnOrderNow.Size = new System.Drawing.Size(192, 38);
            this.btnOrderNow.TabIndex = 5;
            this.btnOrderNow.Text = "Order Now";
            this.btnOrderNow.UseVisualStyleBackColor = false;
            this.btnOrderNow.Click += new System.EventHandler(this.btnOrderNow_Click);
            // 
            // ppImage
            // 
            this.ppImage.Dock = System.Windows.Forms.DockStyle.Top;
            this.ppImage.Image = global::Resturant_2.Properties.Resources.pp_Shawerma;
            this.ppImage.Location = new System.Drawing.Point(0, 0);
            this.ppImage.Name = "ppImage";
            this.ppImage.Size = new System.Drawing.Size(192, 132);
            this.ppImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ppImage.TabIndex = 1;
            this.ppImage.TabStop = false;
            // 
            // ctrlMenuItemCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Controls.Add(this.btnOrderNow);
            this.Controls.Add(this.lblItemPrice);
            this.Controls.Add(this.ppImage);
            this.Controls.Add(this.lblItemName);
            this.Name = "ctrlMenuItemCard";
            this.Size = new System.Drawing.Size(192, 204);
            ((System.ComponentModel.ISupportInitialize)(this.ppImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.PictureBox ppImage;
        private System.Windows.Forms.Label lblItemPrice;
        private System.Windows.Forms.Button btnOrderNow;
    }
}
