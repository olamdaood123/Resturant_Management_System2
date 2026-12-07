namespace Resturant_2.Dashboard.BuildView
{
    partial class frmActiveOrderScreen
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterBy = new System.Windows.Forms.TextBox();
            this.dgvManageActiveOrders = new System.Windows.Forms.DataGridView();
            this.cmsActiveOrders = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showDetaintsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.ppActiveOrder = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageActiveOrders)).BeginInit();
            this.cmsActiveOrders.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ppActiveOrder)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Trebuchet MS", 19.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Gold;
            this.label1.Location = new System.Drawing.Point(397, 176);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 42);
            this.label1.TabIndex = 2;
            this.label1.Text = "الطلبات النشطه الان";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Goldenrod;
            this.label2.Location = new System.Drawing.Point(12, 251);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 25);
            this.label2.TabIndex = 4;
            this.label2.Text = "Filter By:";
            // 
            // cmbFilterBy
            // 
            this.cmbFilterBy.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.cmbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbFilterBy.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFilterBy.FormattingEnabled = true;
            this.cmbFilterBy.Items.AddRange(new object[] {
            "None",
            "Order ID",
            "User ID",
            "Order Status",
            "Order Date",
            "Customer ID"});
            this.cmbFilterBy.Location = new System.Drawing.Point(142, 243);
            this.cmbFilterBy.Name = "cmbFilterBy";
            this.cmbFilterBy.Size = new System.Drawing.Size(321, 33);
            this.cmbFilterBy.TabIndex = 6;
            this.cmbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cmbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterBy
            // 
            this.txtFilterBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFilterBy.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterBy.Location = new System.Drawing.Point(469, 242);
            this.txtFilterBy.Name = "txtFilterBy";
            this.txtFilterBy.Size = new System.Drawing.Size(300, 34);
            this.txtFilterBy.TabIndex = 7;
            this.txtFilterBy.Visible = false;
            this.txtFilterBy.TextChanged += new System.EventHandler(this.txtFilterBy_TextChanged);
            // 
            // dgvManageActiveOrders
            // 
            this.dgvManageActiveOrders.AllowUserToAddRows = false;
            this.dgvManageActiveOrders.AllowUserToDeleteRows = false;
            this.dgvManageActiveOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvManageActiveOrders.ContextMenuStrip = this.cmsActiveOrders;
            this.dgvManageActiveOrders.Location = new System.Drawing.Point(17, 293);
            this.dgvManageActiveOrders.Name = "dgvManageActiveOrders";
            this.dgvManageActiveOrders.ReadOnly = true;
            this.dgvManageActiveOrders.RowHeadersWidth = 51;
            this.dgvManageActiveOrders.RowTemplate.Height = 26;
            this.dgvManageActiveOrders.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvManageActiveOrders.Size = new System.Drawing.Size(1134, 264);
            this.dgvManageActiveOrders.TabIndex = 8;
            // 
            // cmsActiveOrders
            // 
            this.cmsActiveOrders.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsActiveOrders.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showDetaintsToolStripMenuItem});
            this.cmsActiveOrders.Name = "cmsActiveOrders";
            this.cmsActiveOrders.Size = new System.Drawing.Size(122, 42);
            // 
            // showDetaintsToolStripMenuItem
            // 
            this.showDetaintsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showDetaintsToolStripMenuItem.Image = global::Resturant_2.Properties.Resources.edit_32;
            this.showDetaintsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.showDetaintsToolStripMenuItem.Name = "showDetaintsToolStripMenuItem";
            this.showDetaintsToolStripMenuItem.Size = new System.Drawing.Size(121, 38);
            this.showDetaintsToolStripMenuItem.Text = "Edit";
            this.showDetaintsToolStripMenuItem.Click += new System.EventHandler(this.showDetaintsToolStripMenuItem_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Goldenrod;
            this.label3.Location = new System.Drawing.Point(12, 573);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(118, 25);
            this.label3.TabIndex = 9;
            this.label3.Text = "# Record :";
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.ForeColor = System.Drawing.Color.Goldenrod;
            this.lblRecordsCount.Location = new System.Drawing.Point(136, 573);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(96, 25);
            this.lblRecordsCount.TabIndex = 10;
            this.lblRecordsCount.Text = "#######";
            // 
            // btnAddNew
            // 
            this.btnAddNew.BackColor = System.Drawing.Color.GreenYellow;
            this.btnAddNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNew.Image = global::Resturant_2.Properties.Resources.AddAppointment_32___Copy;
            this.btnAddNew.Location = new System.Drawing.Point(1076, 234);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(75, 50);
            this.btnAddNew.TabIndex = 12;
            this.btnAddNew.UseVisualStyleBackColor = false;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            // 
            // ppActiveOrder
            // 
            this.ppActiveOrder.Image = global::Resturant_2.Properties.Resources.WhatsApp_Image_2026_11_30_at_1_30_49_AM;
            this.ppActiveOrder.Location = new System.Drawing.Point(438, 12);
            this.ppActiveOrder.Name = "ppActiveOrder";
            this.ppActiveOrder.Size = new System.Drawing.Size(164, 161);
            this.ppActiveOrder.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.ppActiveOrder.TabIndex = 0;
            this.ppActiveOrder.TabStop = false;
            // 
            // frmActiveOrderScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1175, 607);
            this.Controls.Add(this.btnAddNew);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvManageActiveOrders);
            this.Controls.Add(this.txtFilterBy);
            this.Controls.Add(this.cmbFilterBy);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ppActiveOrder);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmActiveOrderScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmActiveOrder";
            this.Load += new System.EventHandler(this.frmActiveOrderScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvManageActiveOrders)).EndInit();
            this.cmsActiveOrders.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ppActiveOrder)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox ppActiveOrder;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbFilterBy;
        private System.Windows.Forms.TextBox txtFilterBy;
        private System.Windows.Forms.DataGridView dgvManageActiveOrders;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ContextMenuStrip cmsActiveOrders;
        private System.Windows.Forms.ToolStripMenuItem showDetaintsToolStripMenuItem;
        private System.Windows.Forms.Button btnAddNew;
    }
}