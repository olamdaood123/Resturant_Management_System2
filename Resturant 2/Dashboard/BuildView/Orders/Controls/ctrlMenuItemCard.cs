using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Resturant_2.Dashboard.BuildView.Orders.Controls
{
    public partial class ctrlMenuItemCard : UserControl
    {
        public event EventHandler<clsSelectMenuItemEventArg> OnOrderCreate;
        public void Create(int ItemID,string ItemName,decimal TotalAmount,Image ItemImage)
        {
            if (OnOrderCreate!=null)
            {
                OnOrderCreate(this, new clsSelectMenuItemEventArg(ItemID, ItemName, TotalAmount, ItemImage));
            }
        }
        public int ItemID { get; set; }
        public string ItemName { get { return lblItemName.Text; } set { lblItemName.Text = value; } }
        public decimal ItemPrice { get { return Convert.ToDecimal( lblItemPrice.Text); } set { lblItemPrice.Text = value.ToString(); } }
        public Image ItemImage { get { return ppImage.Image; } set { ppImage.Image = value; } }
        public ctrlMenuItemCard()
        {
            InitializeComponent();
        }

        private void btnOrderNow_Click(object sender, EventArgs e)
        {
            
              Create(this.ItemID,this.ItemName,this.ItemPrice,this.ItemImage);
        }

       
    }
}
