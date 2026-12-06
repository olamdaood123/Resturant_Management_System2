using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsOrderItem
    {
        public int OrderItemID {  get; set; }
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
       public clsOrders OrderInfo;
       public clsMenuItem ItemInfo;
        public enum enMode
        {
            AddNew=0,
            Update=1
        }
        public enMode Mode=enMode.AddNew;
       public clsOrderItem()
        { 
            this.OrderItemID = -1;
            this.OrderID = -1;
            this.ItemID = -1;
            this.Quantity = -1;
            this.UnitPrice = -1;
            Mode = enMode.AddNew;
        }
        private clsOrderItem(int OrderItemID, int OrderID,int ItemID,int Quantity,decimal UnitPrice)
        {
            this.OrderItemID=OrderItemID;
            this.OrderID=OrderID;
            this.ItemID=ItemID;
            this.Quantity =Quantity;
            this.UnitPrice =UnitPrice;
            this.Mode = enMode.Update;
            this.OrderInfo = clsOrders.Find(OrderID);
            this.ItemInfo= clsMenuItem.Find(ItemID);
        }
        private bool _AddNewOrderItem()
        {


            this.OrderItemID = clsOrderItemData.AddNewOrderItem(this.OrderID,this.ItemID,this.Quantity,this.UnitPrice);

            return (this.OrderItemID != -1);
        }
        private bool _UpdateOrderItem()
        {


            return clsOrderItemData.UpdateOrderItem(this.OrderItemID,this.OrderID,this.ItemID,this.Quantity,this.UnitPrice);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewOrderItem())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateOrderItem();

            }

            return false;
        }

        public static clsOrderItem Find(int OrderItemID)
        {
            int OrderID = -1, ItemID = -1, Quantity = -1;
            decimal UnitPrice = -1;
            bool IsFound = clsOrderItemData.GetOrderItemInfoByID(OrderItemID,ref OrderID,ref ItemID,ref Quantity,ref UnitPrice);
            if (IsFound)

                return new clsOrderItem(OrderItemID,OrderID,ItemID,Quantity,UnitPrice);
            else
                return null;

        }
        public static bool IsOrderItemExist(int OrderItemID) { return clsOrderItemData.IsOrderItemExtst(OrderItemID); }
        public static DataTable GetOrderItemByID(int OrderItemID)
        {
            return clsOrderItemData.GetOrderItemByID(OrderItemID);
        }
        public static DataTable GetAllOrderItem()
        {
            return clsOrderItemData.GetAllOrderItem();
        }
        public static DataTable GetAllOrderItemByOrderID(int OrderID)
        {
            return clsOrderItemData.GetAllOrderItemByOrderID( OrderID);
        }

        public static bool DeleteOrderItem(int OrderItemID)
        {
            return clsOrderItemData.DeleteOrderItem(OrderItemID);
        }
        public static bool DeleteOrderItemByOrderID(int OrderID)
        {
            return clsOrderItemData.DeleteOrderItemByOrderID(OrderID);
        }
    }
}

