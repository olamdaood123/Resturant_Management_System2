using BusinessLayer;
using DataAcess;
using Resturant_2.Dashboard.BuildView.Orders.Controls;
using Resturant_2.Dashboard.Classes;
using Resturant_2.GlopalClasses;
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
        private List<clsItemOrderItem> ListItem=new List<clsItemOrderItem> ();//قائمة لتخزين العناصر المحددة في الطلب
        public event Action<List<clsItemOrderItem>, decimal> OrderConfirmed;
        private void _FillAllCustomerInComBox()//دالة لملء قائمة العملاء في ComboBox
        {
            DataTable dtCustomerList = clsCustomer.GetAllCustomer();
            DataRow defoltRow = dtCustomerList.NewRow();
            defoltRow["FullName"] = "لا يوجد عميل";
            defoltRow["CustomerID"]=DBNull.Value;
            dtCustomerList.Rows.InsertAt(defoltRow, 0);
           
                cmbCustomerName.DataSource = dtCustomerList;
                cmbCustomerName.DisplayMember = "FullName";
                cmbCustomerName.ValueMember = "CustomerID";
            
        
        }
        private void _FillOrderTypesInComBox()
        {
            DataTable dtOrderType= clsOrderType.GetAllOrderType();
          
            cmbOrderType.DataSource = dtOrderType;
            cmbOrderType.DisplayMember = "OrderTypeName";
            cmbOrderType.ValueMember = "OrderTypeID";
        }
        private void _ResetDefoltValus()//دالة لإعادة تعيين القيم الافتراضية للنموذج
        {
            _FillOrderTypesInComBox();
            _FillAllCustomerInComBox();
            if (Mode == enMode.AddNew)
            {
                _order = new clsOrders();
            }
                cmbOrderStatus.DataSource = Enum.GetValues(typeof(clsOrders.enOrderStatus));
                cmbOrderStatus.SelectedItem = clsOrders.enOrderStatus.New;
                cmbOrderType.SelectedIndex = 0;
            cmbCustomerName.SelectedIndex = 0;
                lblOrderID.Text = "###";
                dtpOrderDate.Value=DateTime.Now;
                lblUserName.Text = clsGlobal.CurrentUser.UserName;
                lblTotalPrice.Text = "###";
            
        }
        private void _LoadData()//دالة لتحميل بيانات الطلب الحالي في النموذج
        {
            _FillAllCustomerInComBox();
            _FillOrderTypesInComBox();
            _order=clsOrders.Find(_OrderID);
            if (_order==null)
            {
                MessageBox.Show("No Order with ID = " + _OrderID, "Order Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
          
            cmbOrderStatus.DataSource = Enum.GetValues(typeof(clsOrders.enOrderStatus));
            cmbOrderStatus.SelectedItem = _order.OrderStatus;
            if (_order.CustomerID!=null)
            {
                cmbCustomerName.SelectedIndex = Convert.ToInt32(_order.CustomerID);
            }
            else
            {
                cmbCustomerName.SelectedIndex = 0;
            }
            cmbOrderType.SelectedIndex = 0;
            lblOrderID.Text = _order.OrderID.ToString();
            dtpOrderDate.Value = _order.OrderDate;
            lblUserName.Text = _order.UserID.ToString();
            lblTotalPrice.Text = _order.TotalAmount.ToString();
            if (Mode == enMode.Update)// إذا كان وضع النموذج هو التحديث، يتم تحميل عناصر الطلب المرتبطة بالطلب الحالي
            {
                DataTable data = clsOrderItem.GetAllOrderItemByOrderID(_OrderID);// استدعاء دالة GetAllOrderItemByOrderID للحصول على عناصر الطلب المرتبطة بالطلب الحالي

                ListItem.Clear();// مسح قائمة العناصر الحالية قبل إضافة العناصر الجديدة
                foreach (DataRow Row in data.Rows)
                {
                    clsItemOrderItem item = new clsItemOrderItem();
                    item.ItemID = Convert.ToInt32(Row["ItemID"]);
                    item.ItemName = Row["ItemName"].ToString();
                    item.UnitPrice = Convert.ToDecimal(Row["UnitPrice"]);
                    item.Quantity = Convert.ToInt32(Row["Quantity"]);
                    ListItem.Add(item);
                }
            }
            else {ListItem.Clear(); }
            RefreshOrderItemView();
        }
        private void LoadCategories()//دالة لتحميل فئات القائمة وعرضها في FlowLayoutPanel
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
        private void BtnCategory_Click(object sender, EventArgs e)//دالة لمعالجة حدث النقر على زر الفئة
                                                                  //وتحميل عناصر القائمة المرتبطة بالفئة المحددة
        {
            Button clicedButton=(Button)sender;
            int CategoryID=Convert.ToInt32(clicedButton.Tag);
            LoadMenuItemByCategoryID(CategoryID);
        }
        private void LoadMenuItemByCategoryID(int CategoryID)//دالة لتحميل عناصر القائمة المرتبطة بفئة معينة وعرضها في
                                                             //FlowLayoutPanel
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
        private void AddOrUpdateCartItem(clsSelectMenuItemEventArg itemdatd)//دالة لإضافة عنصر إلى سلة الطلب
                                                                            //أو تحديث الكمية إذا كان العنصر موجودًا بالفعل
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
        private void ctrlmenuitem_Click(object sender,clsSelectMenuItemEventArg e)//دالة لمعالجة حدث النقر
                                                                                  //على عنصر القائمة وإضافة العنصر المحدد إلى سلة الطلب
        {
            ctrlMenuItemCard card=(ctrlMenuItemCard)sender;
            if (e == null)
            {
                return;
            }
            AddOrUpdateCartItem(e);


        }
        public void RefreshOrderItemView() //دالة لتحديث عرض عناصر الطلب في FlowLayoutPanel وحساب السعر الإجمالي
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
        private void Row_QuantityChange(object sender, EventArgs e)//دالة لمعالجة حدث تغيير الكمية في
                                                                   //عنصر الطلب وتحديث الكمية في القائمة وحساب السعر الإجمالي
        {
            ctrlSelectOrderItem row = sender as ctrlSelectOrderItem;
            if (row == null) { return; }
            clsItemOrderItem existingItem=ListItem.FirstOrDefault(item=>item.ItemID == row.ItemID);
            if (existingItem != null) { existingItem.Quantity = row.Quantity; }
  
            RefreshOrderItemView();
        }
        private decimal CalculateTotalPrice()//دالة لحساب السعر الإجمالي للطلب وعرضه في Label
        {
            decimal totalPrice = 0;
            foreach (clsItemOrderItem item in ListItem)
            {
                totalPrice += item.TotalPrice;
              
            }
            lblTotalAmount.Text = totalPrice.ToString();
            lblTotalPrice.Text = totalPrice.ToString();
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
       
        private int SaveOrderItem()//دالة لحفظ عناصر الطلب في قاعدة البيانات
        {
            
            
            
                _OrderID=SaveOrder(_OrderID);// حفظ الطلب واسترجاع معرف الطلب
            if (_OrderID <= 0)//إذا فشل حفظ الطلب، يتم إرجاع -1 للإشارة إلى حدوث خطأ
            {
                return -1;
            }
                clsOrderItem.DeleteOrderItemByOrderID(_OrderID);//حذف العناصر السابقة للطلب إذا كان موجودًا
            
            foreach (clsItemOrderItem item in ListItem)//حفظ كل عنصر في القائمة في قاعدة البيانات
            {
                clsOrderItem orderItem = new clsOrderItem();//إنشاء كائن جديد من clsOrderItem لتمثيل عنصر الطلب
                orderItem.OrderID = _OrderID;
                orderItem.ItemID = item.ItemID;
                orderItem.Quantity = item.Quantity;
                orderItem.UnitPrice = item.UnitPrice;

                if (!orderItem.Save())//إذا فشل حفظ عنصر الطلب، يتم إرجاع -1 للإشارة إلى حدوث خطأ
                {
                    return -1;
                }

            }
            ListItem.Clear();//مسح قائمة العناصر بعد حفظها في قاعدة البيانات
            return _OrderID;

        }
        private int SaveOrder(int OrderID)
        {
            int orderID=OrderID;//تعيين معرف الطلب الحالي إلى متغير orderID
            _order.UserID= clsGlobal.CurrentUser.UserID;//تعيين معرف المستخدم الحالي إلى خاصية UserID في كائن الطلب
            if (cmbCustomerName.SelectedIndex>0&&cmbCustomerName.SelectedValue !=null && cmbCustomerName.SelectedValue != DBNull.Value)//التحقق مما إذا تم تحديد عميل في ComboBox
            {
                _order.CustomerID = Convert.ToInt32(cmbCustomerName.SelectedValue);//تعيين معرف العميل المحدد إلى خاصية CustomerID في كائن الطلب
            }
            else
            {
                _order.CustomerID = null;//إذا لم يتم تحديد عميل، يتم تعيين خاصية CustomerID إلى null
            }

            _order.OrderStatus = (clsOrders.enOrderStatus)Enum.Parse(typeof(clsOrders.enOrderStatus),  cmbOrderStatus.SelectedItem.ToString());//تعيين حالة الطلب المحددة في ComboBox إلى خاصية
                                                                                                                                               //OrderStatus في كائن الطلب
            _order.OrderDate = dtpOrderDate.Value;//تعيين تاريخ الطلب المحدد في DateTimePicker إلى خاصية OrderDate في كائن الطلب
            _order.TotalAmount = CalculateTotalPrice();//تعيين المبلغ الإجمالي للطلب إلى خاصية TotalAmount في كائن الطلب
            if (_order.Save())//حفظ الطلب في قاعدة البيانات باستخدام دالة Save() في كائن الطلب
            {
                Mode= enMode.Update;//تغيير وضع النموذج إلى التحديث بعد حفظ الطلب
                return _order.OrderID;//إرجاع معرف الطلب بعد حفظه
            }
            return -1;
        }
       
        
        private void btnOrderNow_Click(object sender, EventArgs e)
        {
            if (ListItem.Count==0)
            {
                return;
            }
          
            DialogResult result=  MessageBox.Show("Are you sure you want to order now ", "Question", MessageBoxButtons.OKCancel,MessageBoxIcon.Question);
            if (result==DialogResult.OK)
            {
                if (!this.ValidateChildren())
                {

                    MessageBox.Show("Some fileds are not valide!, put the mouse over the red icon(s) to see the erro",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;

                }
                int OrderID = SaveOrderItem();
                if (OrderID > 0)
                {
                    MessageBox.Show("Order Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    OrderConfirmed?.Invoke(ListItem, CalculateTotalPrice());
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Error Saving Order", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }

        }
      
        private void SelectFirstCategoryAndLoadItems()
        {
            if (flpCategories.Controls.Count==0)
            {
                return;
            }
            Button FirstButton = (Button)flpCategories.Controls[0];
            int firstID = Convert.ToInt32(FirstButton.Tag);
            LoadMenuItemByCategoryID(firstID);
        }
        private void frmSelectMenuItemcs_Load(object sender, EventArgs e)
        {

          
            _ResetDefoltValus();
            if (Mode==enMode.Update)
            {
                _LoadData();
            }
            SelectFirstCategoryAndLoadItems();
        }
    }
}
