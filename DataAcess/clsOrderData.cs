using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsOrderData
    {
        public static DataTable GetAllActiveOrder()
        {
            string query = "Select * From Orders Where OrderStatus in (1,2,3)";
            DataTable dt = new DataTable();
            using (SqlConnection connection=new SqlConnection(clsDataSettings.ConnactionString))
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
                    catch (Exception ex) {}
                    return dt;
                }
            }
        }
        public static int GetActiveOrderCount()
        {
           int count = 0;
            string query = " Select count(*)  From Orders Where OrderStatus in (1,2,3)";
            using (SqlConnection connection=new SqlConnection(clsDataSettings.ConnactionString) )
            {
                using (SqlCommand command=new SqlCommand(query,connection))
                {
                    try
                    {
                        connection.Open();
                      object result= command.ExecuteScalar();

                        if (result != null && int.TryParse(result.ToString(), out int OrderCount))
                        {
                            count = OrderCount;
                        }
                    }
                    catch (Exception ex) { }
                    return count;
                }
            }

        }
        public static int AddNewOrder(int UserID,int? CustomerID,byte OrderStatus,DateTime OrderDate,decimal TotalAmount,int OrderTypeID)
        {
            string query = "Insert Into Orders (UserID,CustomerID,OrderStatus,OrderDate,TotalAmount,OrderTypeID)" +
                "values(@UserID,@CustomerID,@OrderStatus,@OrderDate,@TotalAmount,@OrderTypeID);" + 
                    "SELECT SCOPE_IDENTITY();";
            int OrderID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID",UserID);
                    command.Parameters.AddWithValue("@CustomerID",CustomerID.HasValue?(object)CustomerID.Value:DBNull.Value);
                    command.Parameters.AddWithValue("@OrderStatus", OrderStatus);
                    command.Parameters.AddWithValue("@OrderDate", OrderDate);
                    command.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    command.Parameters.AddWithValue("@OrderTypeID", OrderTypeID);
                    try
                    {
                        connection.Open();
                        object result= command.ExecuteScalar();
                        if (result!=null &&int.TryParse(result.ToString(),out int Intresult))
                        {
                            OrderID = Intresult;
                        }
                    }
                    catch (Exception ex) { }
                    return OrderID;
                }
            }

        }
        public static bool UpdateOrder(int OrderID, int UserID, int? CustomerID, byte OrderStatus, DateTime OrderDate, decimal TotalAmount,int OrderTypeID)
        {
            int RowAfficted = -1;
            string query = @"Update Orders
            set UserID=@UserID,
            CustomerID=@CustomerID,
            OrderStatus=@OrderStatus,
            OrderDate=@OrderDate,
            TotalAmount=@TotalAmount'
            OrderTypeID=@OrderTypeID
             where OrderID=@OrderID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("OrderID",OrderID);
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@CustomerID", CustomerID.HasValue ? (object)CustomerID.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@OrderStatus", OrderStatus);
                    command.Parameters.AddWithValue("@OrderDate", OrderDate);
                    command.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    command.Parameters.AddWithValue("@OrderTypeID", OrderTypeID);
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
            
          public static bool GetOrderInfoByID(int OrderID,ref int UserID,ref int? CustomerID,ref DateTime OrderDate,ref decimal TotalAmount,ref byte OrderStatus,ref int OrderTypeID)
        {
            bool IsFound=false;
            string query = "Select * From Orders Where OrderID =@OrderID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            IsFound = true;
                            UserID = (int)reader["UserID"];
                            OrderStatus = (byte)reader["OrderStatus"];
                            CustomerID = (reader["CustomerID"] !=DBNull.Value) ? (int?)reader["CustomerID"]:null;
                             OrderDate =(DateTime) reader["OrderDate"];
                            TotalAmount = (decimal)reader["TotalAmount"];
                            OrderTypeID=(int)reader["OrderTypeID"]; 
                        }
                        reader.Close();
                    }
                    catch { IsFound = false; }
                }
            }
            return IsFound;
        }
        public static bool IsOrderExtst(int OrderID)
        {
            int ID = -1;
            string query = "select IsFond = 1 from Orders where OrderID = @OrderID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID", OrderID);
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
        public static DataTable GetOrderByID(int OrderID)
        {
            string query = "Select * From Orders Where OrderID=@OrderID";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@OrderID",OrderID);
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

    }
}
