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
        private void _RefreshActiveOrderList()//دالة لتحديث قائمة الطلبات النشطة
        {
            _dtAllActiveOrder= clsOrders.GetAllActiveOrder();
          
            _dtOrders = _dtAllActiveOrder.DefaultView.ToTable(false, "OrderID", "UserID", "CustomerID", "OrderStatus",
            "OrderDate", "TotalAmount");
            dgvManageActiveOrders.DataSource = _dtAllActiveOrder;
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

        private void frmActiveOrderScreen_Load(object sender, EventArgs e)//عند تحميل النموذج، يتم استدعاء الدالة _RefreshActiveOrderList لتحديث قائمة الطلبات النشطة
        {
            _RefreshActiveOrderList();
        }

        private void btnAddNew_Click(object sender, EventArgs e)// عند النقر على زر "Add New"، يتم إنشاء نموذج frmSelectMenuItemcs جديد وعرضه كنافذة حوارية
        {
            frmSelectMenuItemcs frm =new frmSelectMenuItemcs();
            frm.ShowDialog();
        }

        private void showDetaintsToolStripMenuItem_Click(object sender, EventArgs e)// عند النقر على خيار "Show Details" في القائمة السياقية، يتم التحقق من وجود بيانات في الجدول dgvManageActiveOrders. إذا كان هناك بيانات، يتم إنشاء نموذج frmSelectMenuItemcs
                                                                                    // جديد وتمرير معرف الطلب الحالي (OrderID) إلى النموذج. بعد إغلاق النموذج، يتم تحديث قائمة الطلبات النشطة عن طريق استدعاء الدالة
                                                                                    // _RefreshActiveOrderList.
        {
            if (dgvManageActiveOrders.Rows.Count == 0) { return; }//التحقق من وجود بيانات في الجدول قبل المتابعة
            Form form = new frmSelectMenuItemcs((int)dgvManageActiveOrders.CurrentRow.Cells[0].Value);
            form.ShowDialog();
            _RefreshActiveOrderList();
        }
    }
}
