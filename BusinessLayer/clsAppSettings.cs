using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsAppSettings
    {
        public int AppSettingsID { get; set; }
        public string RestaurantName { get; set; }
        public string Currency { get; set; }
        public decimal? DefaultTaxRate { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public decimal? DefaultServiceFee { get; set; }
        public decimal? DefaultDeliveryFee { get; set; }
        public int TaxID { get; set; }
        public int DescountID { get; set; }
        public enum enMode
        {
            AddNew=0,Update=1
        }
        public enMode Mode=enMode.AddNew;
        public clsAppSettings()
        {
            AppSettingsID = -1;
            RestaurantName = string.Empty;
            Currency = string.Empty;
            DefaultTaxRate = null;
            Phone = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            DefaultServiceFee = null;
            DefaultDeliveryFee = null;
            TaxID = -1;
            DescountID = -1;
            Mode=enMode.AddNew;

        }
        private clsAppSettings(int AppSettingsID, string RestaurantName, string Currency, decimal? DefaultTaxRate, string Phone
            , string Email, string Address, decimal? DefaultServiceFee, decimal? DefaultDeliveryFee, int TaxID, int DescountID)
        {
            this.AppSettingsID = AppSettingsID;
            this.RestaurantName = RestaurantName;
            this.Currency = Currency;
            this.DefaultTaxRate = DefaultTaxRate;
            this.Phone = Phone;
            this.Email = Email;
            this.Address = Address;
            this.DefaultServiceFee = DefaultServiceFee;
            this.DefaultDeliveryFee = DefaultDeliveryFee;
            this.TaxID = TaxID;
            this.DescountID = DescountID;
            Mode = enMode.Update;
        }
        public static DataTable GetAllAppSettings()
        {
            return DataAcess.clsAppSettingsData.GettAllAppSettings();
        }
       private bool _AddAppSettings()
        {
            this.AppSettingsID = DataAcess.clsAppSettingsData.AddAppSettings(this.RestaurantName, this.Currency, this.DefaultTaxRate, this.Phone
                , this.Email, this.Address, this.DefaultServiceFee, this.DefaultDeliveryFee, this.TaxID, this.DescountID);
            return this.AppSettingsID!=-1;
        }
        private bool _UpdateAppSettings()
        {
            return clsAppSettingsData.UpdateAppSettings(this.AppSettingsID, this.RestaurantName, this.Currency, this.DefaultTaxRate, this.Phone
                , this.Email, this.Address, this.DefaultServiceFee, this.DefaultDeliveryFee, this.TaxID, this.DescountID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddAppSettings())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateAppSettings();

                default:
                    return false;
            }
        }
    }
}
