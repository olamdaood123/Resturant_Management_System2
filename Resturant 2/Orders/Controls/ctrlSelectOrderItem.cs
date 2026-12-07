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
    public partial class ctrlSelectOrderItem : UserControl
    {
        public event EventHandler QuantityChange;
        public int ItemID { get; set; }
        private string _ItemName;
        public string ItemName { get { return _ItemName; } set { _ItemName = value; lblItemName.Text = _ItemName; } }
        private int _Quantity;
        public int Quantity { get { return _Quantity; } set { _Quantity = value; nudItemAmount.Value = _Quantity; } }
        private decimal _ItemPrice;
        public decimal ItemPrice { get { return _ItemPrice; }set { _ItemPrice = value; lblPrice.Text = _ItemPrice.ToString(); } }
        public ctrlSelectOrderItem()
        {
            InitializeComponent();
        }

        private void nudItemAmount_ValueChanged(object sender, EventArgs e)
        {
            _Quantity=(int)nudItemAmount.Value;
            QuantityChange?.Invoke(this, EventArgs.Empty);
        }
    }
}
