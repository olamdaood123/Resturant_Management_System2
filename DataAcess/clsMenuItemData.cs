using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsMenuItemData
    {
        public static bool GetMenuItemInfoByID(int ItemID, ref string ItemName, ref decimal Price, ref int? PrepTimeMinutes,
            ref bool isAvailable, ref string Describtion, ref string ImagePath, ref int CategoryID, ref bool IsActive)
        {
            bool ISFound = false;
            string query = "select * from MenuItemds where ItemID=@ItemID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("ItemID", ItemID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            ISFound = true;
                            ItemID = (int)reader["ItemID"];
                            ItemName = (string)reader["@ItemName"];
                            Price = (decimal)reader["Price"];
                            PrepTimeMinutes = (reader["PrepTimeMinutes"] != DBNull.Value) ? (int?)reader["PrepTimeMinutes"] : null;
                            isAvailable = (bool)reader["@isAvailable"];
                            Describtion = (string)reader["@Description"];
                            ImagePath = (string)reader["@ImagePath"];
                            CategoryID = (int)reader["CategoryID"];
                            IsActive = (bool)reader["IsActive"];
                        }
                        reader.Close();

                    }
                    catch (Exception ex) { }
                    return ISFound;
                }
            }
        }
        public static int AddNewMenuItem(string ItemName, decimal Price, int? PrepTimeMinutes,
             bool isAvailable, string Describtion, string ImagePath, int CategoryID, bool IsActive)
        {
            string query = "Insert Into MenuItems (ItemName,Price,PrepTimeMinutes,isAvailable,Describtion,ImagePath,CategoryID,IsActive)" +
               "values(@ItemName,@Price,@PrepTimeMinutes,@isAvailable,@Describtion,@ImagePath,@CategoryID,IsActive);" +
                   "SELECT SCOPE_IDENTITY();";
            int OrderID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", ItemName);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@PrepTimeMinutes", PrepTimeMinutes);
                    command.Parameters.AddWithValue("@isAvailable", isAvailable);
                    command.Parameters.AddWithValue("@Describtion", Describtion);
                    command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    command.Parameters.AddWithValue("CategoryID", CategoryID);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int Intresult))
                        {
                            OrderID = Intresult;
                        }
                    }
                    catch (Exception ex) { }
                    return OrderID;
                }
            }
        }
        public static bool UpdateMenuItem(int ItemID, string ItemName, decimal Price, int? PrepTimeMinutes,
             bool isAvailable, string Describtion, string ImagePath, int CategoryID, bool IsActive)
        {
            int RowAfficted = -1;
            string query = @"Update MenueItems
            set ItemName=@ItemName,
            Price=@Price,
            PrepTimeMinutes=@PrepTimeMinutes,
            isAvailable=@isAvailable,
            Describtion=@Describtion,
            CategoryID=@CategoryID,
             IsActive=@IsActive
            where UserID=@UserID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ItemName", ItemName);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@PrepTimeMinutes", PrepTimeMinutes);
                    command.Parameters.AddWithValue("@isAvailable", isAvailable);
                    command.Parameters.AddWithValue("@Describtion", Describtion);
                    command.Parameters.AddWithValue("@ImagePath", ImagePath);
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    try
                    {
                        connection.Open();
                        RowAfficted = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) { }
                }
                return RowAfficted > 0;

            }

        }
        public static bool IsMenuItemExist(int MenuItemID)
        {
            int ID = -1;
            string query = "select IsFond = 1 from MenuItems where MenuItemID = @MenuItemID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@MenuItemID", MenuItemID);
                    try
                    {
                        connection.Open();
                        object Result = command.ExecuteScalar();
                        if (Result != null && int.TryParse(Result.ToString(), out int intResult))
                        {
                            ID = intResult;
                        }
                        else
                        {
                            ID = -1;
                        }
                    }
                    catch (Exception ex) { Console.WriteLine(ex.Message); }
                    finally { connection.Close(); }
                    return ID != -1;
                }

            }
        }

        public static DataTable GetAllActiveAndAvailableMenuOrderbyCategoryID(int CategoryID)
        {
            DataTable table = new DataTable();
            string query = "Select * from MenuItems where CategoryID=@CategoryID and  IsActive=1 and IsAvailable=1 ";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CategoryID", CategoryID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            table.Load(reader);
                        }
                        reader.Close();
                    }
                    catch (Exception ex) { }
                }
                return table;

            }
        }
    }
}
