using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resturant_2
{
    public class clsAppData
    {
        public enum enAppSection
        {
           None=0, Dashboard = 1, Pos = 2, Order = 3, ShifeAndCash = 4, Kitchen = 5, Table = 6, Inquiries = 7, Menu = 8, MenuCategories = 9, Addons = 10, Inventory = 11, Purchases = 12,
            Customers = 13, Suppliers = 14, Expenses = 15, Assets = 16, Reports = 17, Users = 18, Settings = 19, Shortcuts = 20
        }
        public enum enDashboardSection
        {
            None = 0, ActiveOrder=1,Table=2,UnPaidOrders=3,CustomerCredit=4,MenuItem=5,CustomerAndSuppliers=6,TodaySalary=7,TodayOperatingExpenses=8,TodayPackagingAndServing=9,
            TodayRawMatierialPuchases=10,TodayCollections=11,TodayNet=12
        }
    }
}
