using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsTaxes
    {
        public int TaxID { get; set; }
        public string TaxName { get; set; }
        public decimal TaxRate { get; set; }
        public bool IsActive { get; set; }
        public enum enMode
        {
            AddNew=0,Update=1
        }
        public enMode Mode=enMode.AddNew;
        public clsTaxes()
        {
            this.IsActive = true;
            this.TaxID = -1;
            this.TaxName = "";
            this.TaxRate = 0;  
            Mode = enMode.AddNew;
        }
        private clsTaxes(int taxId,string taxName,decimal taxRate,bool isActive)
        {
            this.IsActive=isActive;
            this.TaxID = taxId;
            this.TaxName = taxName;
            this.TaxRate = taxRate;
            Mode = enMode.Update;
        }

    }
}
