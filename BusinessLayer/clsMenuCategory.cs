using DataAcess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer
{
    public class clsMenuCategory
    {
        public int CategoryID { get; set; }
        public string CategoryName {  get; set; }
        public bool IsActive { get; set; }
        public string ImagePath { get; set; }
        public enum enMode
        {
            AddNew=0,
            Update=1
        }
        enMode Mode=enMode.AddNew;
        public clsMenuCategory()
        {
            this.CategoryID = -1;
            this.CategoryName = "";
            this.IsActive = true;
            this.ImagePath = string.Empty;
            Mode = enMode.AddNew;
        }
        private clsMenuCategory(int categoryID, string categoryName, bool isActive, string imagePath)
        {
            CategoryID = categoryID;
            CategoryName = categoryName;
            IsActive = isActive;
            ImagePath = imagePath;
            Mode = enMode.Update;
        }

        public static DataTable ListActiveMenuCategory()
        {
            return clsMenuCategoryData.GetActiveAllMenuGategury();
        }

    }
}
