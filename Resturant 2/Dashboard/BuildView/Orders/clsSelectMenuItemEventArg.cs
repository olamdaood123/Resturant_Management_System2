using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2.Dashboard.BuildView.Orders
{
    public class clsSelectMenuItemEventArg:EventArgs
    {
        public int ItemID { get; }
        public string ItemName { get; }
        public decimal ItemPrice { get; }
        public Image ItemImage { get; }
        public clsSelectMenuItemEventArg(int itemID,string itemName, decimal itemPrice, Image itemImage)
        {
             ItemID = itemID;
            ItemName = itemName;
            ItemPrice = itemPrice;
            ItemImage = itemImage;
        }
    }
}
