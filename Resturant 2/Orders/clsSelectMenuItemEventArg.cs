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
        public int ItemID { get; }//خاصية لتخزين معرف العنصر المحدد
        public string ItemName { get; }//خاصية لتخزين اسم العنصر المحدد
        public decimal ItemPrice { get; }//خاصية لتخزين سعر العنصر المحدد
        public Image ItemImage { get; }//خاصية لتخزين صورة العنصر المحدد
        public clsSelectMenuItemEventArg(int itemID,string itemName, decimal itemPrice, Image itemImage)
        {
             ItemID = itemID;
            ItemName = itemName;
            ItemPrice = itemPrice;
            ItemImage = itemImage;
        }
    }
}
