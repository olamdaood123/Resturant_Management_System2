using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsOrderType
    {
        public int OrderTypeid { get; set; }
        public string OrderTypeName { get; set; }
        public string OrderTypeDescription { get; set; }
        public bool IsActive { get; set; }
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        public enMode Mode = enMode.AddNew;
        public clsOrderType()
        {
            OrderTypeid = 0;
            OrderTypeName = string.Empty;
            OrderTypeDescription = string.Empty;
            IsActive = true;
            Mode = enMode.AddNew;
        }
        private clsOrderType(int OrderTypeid, string OrderTypeName, string OrderTypeDescription, bool IsActive)
        {
            this.OrderTypeid = OrderTypeid;
            this.OrderTypeName = OrderTypeName;
            this.OrderTypeDescription = OrderTypeDescription;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }

        public static DataTable GetAllOrderType()
        {
            return clsOrderTypeData.GetAllOrderType();


        }
    }
}
