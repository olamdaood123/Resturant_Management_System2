using BusinessLayer;
using Resturant_2.Dashboard.BuildView.Orders.Controls;
using Resturant_2.Dashboard.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.Dashboard.BuildView.Orders
{
    public partial class frmSelectMenuItemcs : Form
        
    {
        private int _OrderID = -1;
        private clsOrders _order;
        public enum enMode
        {
            AddNew=0,Update=1
        }
        public enMode Mode=enMode.AddNew;
        private List<clsItemOrderItem> ListItem=new List<clsItemOrderItem> ();
        public event Action<List<clsItemOrderItem>, decimal> OrderConfirmed;
        private void _FillAllCustomerInComBox()
        {
            DataTable dtCustomerList = clsCustomer.GetAllCustomer();
            if (dtCustomerList.Rows.Count > 0)
            {
                cmbCustomerName.DataSource = dtCustomerList;
                cmbCustomerName.DisplayMember = "FullName";
                cmbCustomerName.ValueMember = "CustomerID";
            }
        ;
        }
        private void _ResetDefoltValus()
        {
            _FillAllCustomerInComBox();
            if (Mode == enMode.AddNew)
            {
                _order = new clsOrders();
            }
                cmbOrderStatus.DataSource = Enum.GetValues(typeof(clsOrders.enOrderStatus));
                cmbOrderStatus.SelectedItem = clsOrders.enOrderStatus.New;
                lblOrderID.Text = "###";
                dtpOrderDate.Value=DateTime.Now;
                ///lblUserName.Text = "###";
                lblTotalPrice.Text = "###";
            
        }
        private void _LoadData()
        {
            _FillAllCustomerInComBox();
            _order=clsOrders.Find(_OrderID);
            if (_order==null)
            {
                MessageBox.Show("No Order with ID = " + _OrderID, "Order Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            if (_order.CustomerID!=null)
            {
                cmbCustomerName.SelectedValue = _order.CustomerID;
            }
            cmbOrderStatus.DataSource = Enum.GetValues(typeof(clsOrders.enOrderStatus));
            cmbOrderStatus.SelectedItem = _order.OrderStatus;
            lblOrderID.Text = _order.OrderID.ToString();
            dtpOrderDate.Value = _order.OrderDate;
           // lblUserName.Text = _order.UserID.ToString();
            lblTotalPrice.Text = _order.TotalAmount.ToString();
            DataTable data = clsOrderItem.GetAllOrderItemByOrderID(_OrderID);
            foreach (DataRow Row in data.Rows)
            {
              clsItemOrderItem item=new clsItemOrderItem();
               item.ItemID =Convert.ToInt32( Row["ItemID"] );
              item.ItemName = Row["ItemName"].ToString() ;
             item.UnitPrice = Convert.ToDecimal(Row["UnitPrice"]) ;
                item.Quantity = Convert.ToInt32(Row["Quantity"]) ;
              ListItem.Add(item);
            }
            RefreshOrderItemView();
        }
        private void LoadCategories()
        {
            DataTable data = clsMenuCategory.ListActiveMenuCategory();
            if (data == null || data.Rows.Count == 0)
            {
                return;
            }
            flpCategories.Controls.Clear();
            foreach (DataRow Row in data.Rows)
            {
                Button btnCategory = new Button();
                btnCategory.Text = Row["CategoryName"].ToString();
                btnCategory.Tag = Row["CategoryID"];
                btnCategory.Width = 140;
                btnCategory.Height = 45;
                btnCategory.BackColor = Color.White;
                btnCategory.Click += BtnCategory_Click;
                flpCategories.Controls.Add(btnCategory);
               
            }
        }
        private void BtnCategory_Click(object sender, EventArgs e)
        {
            Button clicedButton=(Button)sender;
            int CategoryID=Convert.ToInt32(clicedButton.Tag);
            LoadMenuItemByCategoryID(CategoryID);
        }
        private void LoadMenuItemByCategoryID(int CategoryID)
        {
            flpMenuItem.Controls.Clear();
            DataTable data = clsMenuItem.GetAllActiveAndAvailableMenuOrder(CategoryID);
            if (data==null||data.Rows.Count==0)
            {
                return;
            }
          
            foreach (DataRow row in data.Rows)
            {
                ctrlMenuItemCard card = new ctrlMenuItemCard();
                if (row["ItemID"]!=DBNull.Value)
                {
                    card.ItemID = Convert.ToInt32(row["ItemID"]);
                }
                else
                {
                    continue;
                }
                card.ItemName = row["ItemName"].ToString();
                card.ItemPrice = Convert.ToDecimal( row["Price"]);
                if (row["ImagePath"]!=DBNull.Value)
                {
                    string imagrPath = row["ImagePath"].ToString();
                    if (!String.IsNullOrWhiteSpace(imagrPath)&&File.Exists(imagrPath))
                    {
                        card.ItemImage=Image.FromFile(imagrPath);
                    }
                }

                card.OnOrderCreate += ctrlmenuitem_Click;
                flpMenuItem.Controls.Add(card);

            }


        }       
        private void AddOrUpdateCartItem(clsSelectMenuItemEventArg itemdatd)
        {
            
            clsItemOrderItem existingItem = ListItem.FirstOrDefault(item => item.ItemID == itemdatd.ItemID);
            if (existingItem != null) { existingItem.Quantity += 1; }
            else
            {
                clsItemOrderItem NewItem = new clsItemOrderItem();
                NewItem.ItemID = itemdatd.ItemID;
                NewItem.ItemName = itemdatd.ItemName;
                NewItem.UnitPrice = itemdatd.ItemPrice;
                NewItem.Quantity = 1;
                ListItem.Add(NewItem);
            }
            RefreshOrderItemView();
        }
        private void ctrlmenuitem_Click(object sender,clsSelectMenuItemEventArg e)
        {
            ctrlMenuItemCard card=(ctrlMenuItemCard)sender;
            if (e == null)
            {
                return;
            }
            AddOrUpdateCartItem(e);


        }
        public void RefreshOrderItemView()
        {
            flpOrderItem.Controls.Clear();
            foreach (clsItemOrderItem item in (ListItem))
            {
                ctrlSelectOrderItem row = new ctrlSelectOrderItem();
                row.ItemID = item.ItemID;
                row.ItemName = item.ItemName;
                row.Quantity = item.Quantity;

                row.ItemPrice = item.TotalPrice;
                flpOrderItem.Controls.Add(row);
                row.QuantityChange += Row_QuantityChange;
            }
            CalculateTotalPrice();
        }
        private void Row_QuantityChange(object sender, EventArgs e)
        {
            ctrlSelectOrderItem row = sender as ctrlSelectOrderItem;
            if (row == null) { return; }
            clsItemOrderItem existingItem=ListItem.FirstOrDefault(item=>item.ItemID == row.ItemID);
            if (existingItem != null) { existingItem.Quantity = row.Quantity; }
  
            RefreshOrderItemView();
        }
        private decimal CalculateTotalPrice()
        {
            decimal totalPrice = 0;
            foreach (clsItemOrderItem item in ListItem)
            {
                totalPrice += item.TotalPrice;
              
            }
            lblTotalAmount.Text = totalPrice.ToString();
            return totalPrice;
        }
        public frmSelectMenuItemcs()
        {
            InitializeComponent();
            LoadCategories();
            Mode=enMode.AddNew;
          
        }
        public frmSelectMenuItemcs(int OrderID)
        {
            InitializeComponent();
            _OrderID = OrderID;
            LoadCategories();
            Mode =enMode.Update;
        }
        private void btnOrderNow_Click(object sender, EventArgs e)
        {
            if (ListItem.Count==0)
            {
                return;
            }
            decimal totalPrice = CalculateTotalPrice();
            DialogResult result=  MessageBox.Show("Are you sure you want to order now ", "Question", MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
            if (result==DialogResult.OK)
            {
                OrderConfirmed?.Invoke(ListItem, totalPrice);
                this.Close();
            }
            
        }
        private void frmSelectMenuItemcs_Load(object sender, EventArgs e)
        {
            //LoadMenuItemByCategoryID(1);
            _ResetDefoltValus();
            if (Mode==enMode.Update)
            {
                _LoadData();
            }
        }
    }
}
