using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2.Dashboard.Classes
{
    public class clsItemOrderItem
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public decimal UnitPrice {  get; set; }
        public int Quantity {  get; set; }
        public decimal TotalPrice { get { return UnitPrice * Quantity; } }

    }
}
