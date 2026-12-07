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

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Visible = (cmbFilterBy.Text != "None");
            if (txtFilterBy.Visible)
            {
                txtFilterBy.Text = "";
                txtFilterBy.Focus();
            }
        }
        private void ApplyOrdersFilter()
        {
            string FilterColumn = "";
            switch (cmbFilterBy.Text)
            {
                case "Order ID":
                    FilterColumn = "OrderID";
                    break;
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Order Status":
                    FilterColumn = "OrderStatus";
                    break;
                case "Order Date":
                    FilterColumn = "OrderDate";
                    break;
                case "Customer ID":
                    FilterColumn = "CustomerID";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }
            if (_dtAllActiveOrder == null)
                return;

            string searchText = txtFilterBy.Text.Trim();

            if (string.IsNullOrEmpty(searchText) || FilterColumn == "None" || string.IsNullOrEmpty(FilterColumn))
            {
                _dtAllActiveOrder.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvManageActiveOrders.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "OrderDate")
            {
                if (DateTime.TryParse(searchText, out DateTime selectedDate))
                {
                    DateTime startOfDay = selectedDate.Date;
                    DateTime endOfDay = startOfDay.AddDays(1);

                    _dtAllActiveOrder.DefaultView.RowFilter = string.Format(
                        "OrderDate >= #{0:MM/dd/yyyy}# AND OrderDate < #{1:MM/dd/yyyy}#",
                        startOfDay,
                        endOfDay
                    );
                }
                else
                {
                    _dtAllActiveOrder.DefaultView.RowFilter = "";
                }
            }
            else if (FilterColumn == "OrderID" || FilterColumn == "UserID" || FilterColumn == "CustomerID")
            {
                if (int.TryParse(searchText, out int idValue))
                {
                    _dtAllActiveOrder.DefaultView.RowFilter = string.Format("{0} = {1}", FilterColumn, idValue);
                }
                else
                {
                    _dtAllActiveOrder.DefaultView.RowFilter = "";
                }
            }
            else if (FilterColumn == "OrderStatus")
            {
                if (bool.TryParse(searchText, out bool statusBool))
                {
                    _dtAllActiveOrder.DefaultView.RowFilter = string.Format("OrderStatus = {0}", statusBool);
                }
                else if (searchText == "1" || searchText == "0")
                {
                    bool bitValue = searchText == "1";
                    _dtAllActiveOrder.DefaultView.RowFilter = string.Format("OrderStatus = {0}", bitValue);
                }
                else
                {
                    _dtAllActiveOrder.DefaultView.RowFilter = "";
                }
            }
            else
            {
                string safeText = searchText.Replace("'", "''");
                _dtAllActiveOrder.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", FilterColumn, safeText);
            }

            lblRecordsCount.Text = dgvManageActiveOrders.Rows.Count.ToString();
        }
        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            ApplyOrdersFilter();
        }
    }
}
