using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsCustomer
    {
        public int CustomerID { get; set; }
        public decimal CreditLimit { get; set; }
        public decimal BalanceDue {  get; set; }
        public int PersonID { get; set; }
        public enum enMode
        {
            AddNew=0,Update=1
        }
        public enMode Mode=enMode.AddNew;
        public clsCustomer()
        {
            this.CustomerID = 0;
            this.CreditLimit = 0;
            this.BalanceDue = 0;
            this.PersonID = 0;
            this.Mode = enMode.AddNew;
        }
        private clsCustomer(int customerID, decimal creditLimit, decimal balanceDue, int personID)
        {
            CustomerID = customerID;
            CreditLimit = creditLimit;
            BalanceDue = balanceDue;
            PersonID = personID;
            Mode = enMode.Update;
        }
        public static DataTable GetAllCustomerByID(int customerID) {return clsCustomerData.GetAllCustomerByID(customerID);}
        public static DataTable GetAllCustomer() { return clsCustomerData.GetAllCustomer(); }

    }
}
