using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsDescount
    {
        public int DescountID { get; set; }
        public string DescountName { get; set; }
        public decimal DescountRate { get; set; }
        public bool IsActive { get; set; }
        public enum enMode
        {
            AddNew = 0, Update = 1
        }
        public enMode Mode = enMode.AddNew;
        public clsDescount()
        {
            DescountID = -1;
            DescountName = string.Empty;
            DescountRate = 0;
            IsActive = true;
            Mode = enMode.AddNew;
        }
        private clsDescount(int DescountID, string DescountName, decimal DescountRate, bool IsActive)
        {
            this.DescountID = DescountID;
            this.DescountName = DescountName;
            this.DescountRate = DescountRate;
            this.IsActive = IsActive;
            Mode = enMode.Update;
        }
    }
}
