using BusinessLayer;
using Resturant_2.Dashboard.BuildView.Orders;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.Dashboard.BuildView
{
    public partial class frmActiveOrderScreen : Form
    {
        private static DataTable _dtAllActiveOrder;
        private DataTable _dtOrders;
        private void _RefreshActiveOrderList()
        {
            _dtAllActiveOrder= clsOrders.GetAllActiveOrder();
            if (_dtAllActiveOrder == null||dgvManageActiveOrders.Columns.Count==0) { dgvManageActiveOrders.DataSource = null;lblRecordsCount.Text = "لا يوجد طلبات نشطه"; return; }
            _dtOrders = _dtAllActiveOrder.DefaultView.ToTable(false, "OrderID", "UserID", "CustomerID", "OrderStatus",
            "OrderDate", "TotalAmount");
            dgvManageActiveOrders.DataSource = _dtOrders;
            lblRecordsCount.Text=dgvManageActiveOrders.Rows.Count.ToString();
            if (dgvManageActiveOrders.Rows.Count>0)
            {
                dgvManageActiveOrders.Columns[0].HeaderText = "Order ID";
                dgvManageActiveOrders.Columns[0].Width = 110;
                dgvManageActiveOrders.Columns[1].HeaderText = "User ID";
                dgvManageActiveOrders.Columns[1].Width = 110;
                dgvManageActiveOrders.Columns[2].HeaderText = "Customer ID";
                dgvManageActiveOrders.Columns[2].Width = 110;
                dgvManageActiveOrders.Columns[3].HeaderText = "Order Status";
                dgvManageActiveOrders.Columns[3].Width = 200;
                dgvManageActiveOrders.Columns[4].HeaderText = "Order Date";
                dgvManageActiveOrders.Columns[4].Width = 220;
                dgvManageActiveOrders.Columns[5].HeaderText = "Total Amount";
                dgvManageActiveOrders.Columns[5].Width = 220;

                cmbFilterBy.SelectedIndex = 0;
            }
        }
        public frmActiveOrderScreen()
        {
            InitializeComponent();
        }

        private void frmActiveOrderScreen_Load(object sender, EventArgs e)
        {
            _RefreshActiveOrderList();
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            frmSelectMenuItemcs frm =new frmSelectMenuItemcs();
            frm.ShowDialog();
        }

        private void showDetaintsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form form = new frmSelectMenuItemcs((int)dgvManageActiveOrders.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            _RefreshActiveOrderList();
        }
    }
}
