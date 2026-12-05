using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsMenuItem
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public decimal Price { get; set; }
        public int? PrepTimeMinutes { get; set; }
        public bool IsAvailable { get; set; }
        public string Describtion { get; set; }
        public string ImagePath { get; set; }
        public int CategoryID { get; set; }
        public bool IsActive {  get; set; }
        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }
        public enMode Mode = enMode.AddNew;
        public clsMenuItem()
        {
            this.ItemID = -1;
            this.ItemName = "";
            this.Price = 0;
            this.PrepTimeMinutes = 0;
            this.IsAvailable = false;
            this.Describtion = "";
            this.ImagePath = "";
            this.CategoryID = -1;
            this.IsActive = false;  
            Mode = enMode.AddNew;
        }
        private clsMenuItem(int itemID, string itemName, decimal price, int? prepTimeMinutes, bool isAvailable,
            string describtion, string imagePath, int categoryID,bool isActive)
        {
            ItemID = itemID;
            ItemName = itemName;
            Price = price;
            PrepTimeMinutes = prepTimeMinutes;
            IsAvailable = isAvailable;
            Describtion = describtion;
            ImagePath = imagePath;
            CategoryID = categoryID;
            IsActive = isActive;
            Mode = enMode.Update;
        }
        public static clsMenuItem Find(int itemID)
        {
            string ItemName = "", describtion = "", imagePath = "";
            decimal Price = 0;
            int? prepTimeMinutes = 0;
            bool isAvailable = false, IsActive=false;
            int categoryID = -1;
            bool IsFound = clsMenuItemData.GetMenuItemInfoByID(itemID, ref ItemName, ref Price, ref prepTimeMinutes, ref isAvailable,
                ref describtion, ref imagePath, ref categoryID,ref IsActive);
            if (IsFound)
            {
                return new clsMenuItem(itemID, ItemName, Price, prepTimeMinutes, isAvailable, describtion, imagePath, categoryID, IsActive);
            }
            else
            {
                return null;
            }
        }
        private bool _AddNewMenuItem()
        {


            this.ItemID = clsMenuItemData.AddNewMenuItem(this.ItemName, this.Price, this.PrepTimeMinutes, this.IsAvailable, this.Describtion, this.ImagePath, this.CategoryID,this.IsActive);

            return (this.ItemID != -1);
        }
        private bool _UpdateMenuItem()
        {


            return clsMenuItemData.UpdateMenuItem(this.ItemID, this.ItemName, this.Price, this.PrepTimeMinutes, this.IsAvailable, this.Describtion, this.ImagePath, this.CategoryID,this.IsActive);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewMenuItem())
                    {

                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:

                    return _UpdateMenuItem();

            }

            return false;
        }
        public static bool IsMenuItemExist(int MenuItemID)
        {
            return clsMenuItemData.IsMenuItemExist(MenuItemID);
        }
        public static DataTable GetAllActiveAndAvailableMenuOrder(int CategoryID)
        {
            return clsMenuItemData.GetAllActiveAndAvailableMenuOrderbyCategoryID(CategoryID);
        }
    }
}