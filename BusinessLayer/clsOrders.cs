using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsOrders
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public int? CustomerID { get; set; }
        public enum enOrderStatus : byte
        {
            None = 0, New = 1, Preparing = 2, Ready = 3
        }
        public enOrderStatus OrderStatus { get; set; } = enOrderStatus.New;
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int OrderTypeID { get; set; }



        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }
        public enMode Mode = enMode.AddNew;
        public clsOrders()
        {
            this.OrderID = -1;
            this.OrderStatus = enOrderStatus.None;
            this.OrderDate = DateTime.Now;
            this.TotalAmount = 0;
            this.UserID = -1;
            this.CustomerID = null;

            Mode = enMode.AddNew;

        }
        private clsOrders(int orderID, enOrderStatus orderStatus, DateTime orderDate, decimal totalAmount, int userID, int? customerID)
        {
            OrderID = orderID;
            OrderStatus = orderStatus;
            OrderDate = orderDate;
            TotalAmount = totalAmount;
            UserID = userID;
            CustomerID = customerID;
            Mode = enMode.Update;
        }
        public static DataTable GetAllActiveOrder()
        {
            return clsOrderData.GetAllActiveOrder();
        }
        public static int GetActiveOrderCount()
        {
            return clsOrderData.GetActiveOrderCount();
        }
        private bool _AddNewOrder()
        {
            this.OrderID = clsOrderData.AddNewOrder(this.UserID, this.CustomerID, (byte)this.OrderStatus, this.OrderDate, this.TotalAmount, this.OrderTypeID);
            return this.OrderID != -1;
        }
        private bool _UpdateOrder()
        {
            return clsOrderData.UpdateOrder(this.OrderID, this.UserID, this.CustomerID, (byte)this.OrderStatus, this.OrderDate, this.TotalAmount, this.OrderTypeID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewOrder())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateOrder();

                default:
                    return false;
            }
        }
        public static clsOrders Find(int OrderID)
        {

            int UserID = -1, OrderTypeID=-1;
            byte OrderStatus = 0;
            int? CustomerID = null;
            decimal TotalAmount = 0;
            DateTime OrderDate = DateTime.Now;
            bool IsFound = clsOrderData.GetOrderInfoByID(OrderID, ref UserID, ref CustomerID, ref OrderDate, ref TotalAmount, ref OrderStatus,ref OrderTypeID);
            if (IsFound)

                return new clsOrders(OrderID, (enOrderStatus)OrderStatus, OrderDate, TotalAmount, UserID, CustomerID);
            else
                return null;

        }
        public static bool IsOrderExist(int OrderID) { return clsOrderData.IsOrderExtst(OrderID); }
        public static DataTable GetOrderByID(int OrderID)
        {
            return clsOrderData.GetOrderByID(OrderID);
        }
    }
}
