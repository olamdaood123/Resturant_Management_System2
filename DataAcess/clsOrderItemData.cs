using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsOrderItemData
    {
        public static int AddNewOrderItem(int OrderID, int ItemID, int Quantity, decimal UnitPrice)
        {
            int OrderItemID = -1;
            string query = "Insert Into OrderItems (OrderID,ItemID,Quantity,UnitPrice)" +
                "values(@OrderID,@ItemID,@Quantity,@UnitPrice);" +
                "SELECT SCOPE_IDENTITY();";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    command.Parameters.AddWithValue("@ItemID", ItemID);
                    command.Parameters.AddWithValue("@Quantity", Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int Intresult))
                        {
                            OrderItemID = Intresult;
                        }
                    }
                    catch (Exception ex) { }
                    return OrderItemID;
                }
            }
        }
        public static bool UpdateOrderItem(int OrderItemID, int OrderID, int ItemID, int Quantity, decimal UnitPrice)
        {
            int RowAfficted = -1;
            string query = @"Update OrderItems
            set OrderID=@OrderID,
            ItemID=@ItemID,
            Quantity=@Quantity,
            UnitPrice=@UnitPrice
            where OrderItemID=@OrderItemiD";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("OrderItemID", OrderItemID);
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    command.Parameters.AddWithValue("@ItemID", ItemID);
                    command.Parameters.AddWithValue("@Quantity", Quantity);
                    command.Parameters.AddWithValue("@UnitPrice", UnitPrice);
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
        public static bool GetOrderItemInfoByID(int OrderItemID, ref int OrderID, ref int ItemID, ref int Quantity, ref decimal UnitPrice)
        {
            bool IsFound = false;
            string query = "SELECT * FROM OrderItems where OrderItemID= @OrderItemID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            IsFound = true;
                            OrderID = (int)reader["OrderID"];
                            ItemID = (int)reader["ItemID"];
                            Quantity = (int)reader["Quantity"];
                            UnitPrice = (decimal)reader["UnitPrice"];



                        }
                        reader.Close();
                    }
                    catch { IsFound = false; }
                }
            }
            return IsFound;
        }
        public static bool IsOrderItemExtst(int OrderItemID)
        {
            int ID = -1;
            string query = "select IsFond = 1 from OrderItems where OrderItemID = @OrderItemID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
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
        public static DataTable GetOrderItemByID(int OrderItemID)
        {
            string query = "Select * From OrderItems Where OrderItemID=@OrderItemID";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                        reader.Close();
                    }
                    catch (Exception ex) { }
                    return dt;
                }
            }

        }
        public static DataTable GetAllOrderItemByOrderID(int OrderID)
        {
            string query = "Select OrderItems.OrderItemID,OrderItems.OrderID,OrderItems.ItemID, " +
                "OrderItems.Quantity,OrderItems.UnitPrice,MenuItems.ItemName From OrderItems inner join MenuItems On OrderItems.ItemID=MenuItems.ItemID " +
                "where OrderItems.OrderID=@OrderID";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                        reader.Close();
                    }
                    catch (Exception ex) { }
                    return dt;
                }
            }

        }
        public static DataTable GetAllOrderItem()
        {
            string query = "Select * From OrderItems";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {

                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }
                        reader.Close();
                    }
                    catch (Exception ex) { }
                    return dt;
                }
            }
        }
        public static bool DeleteOrderItem(int OrderItemID)
        {
            int RowAfficted = -1;
            string query = "Delete From OrderItems where OrderItemID=@OrderItemID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderItemID", OrderItemID);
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
        public static bool DeleteOrderItemByOrderID(int OrderID)
        {
            bool IsDeleted = false; 
     
            string query = "Delete From OrderItems where OrderID=@OrderID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        IsDeleted = true;
                    }
                    catch (Exception ex) {IsDeleted = false; }
                }
                return IsDeleted; 
            }
        }
    }
}