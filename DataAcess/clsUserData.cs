using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsUserData
    {
        public static int AddNewUser(string UserName, string Password, bool IsActive, int PersonID)
        {
            string query = "Insert Into Users (UserName,Password,IsActive,PersonID)" +
               "values(@UserName,@Password,@IsActive,@PersonID);" +
                   "SELECT SCOPE_IDENTITY();";
            int OrderID = -1;
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", UserName);

                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@PersonID", PersonID);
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
        public static bool UpdateUser(int UserID,string UserName, string Password, bool IsActive, int PersonID)
        {
            int RowAfficted = -1;
            string query = @"Update Users
            set UserName=@UserName,
            Password=@Password,
            IsActive=@IsActive,
            PersonID=@PersonID
            where UserID=@UserID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@UserName", UserName);
                    command.Parameters.AddWithValue("@Password", Password);
                    command.Parameters.AddWithValue("@IsActive", IsActive);
                    command.Parameters.AddWithValue("@PersonID", PersonID); ;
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
        public static bool GetUserInfoByID(int UserID, ref string UserName, ref string PassWord,ref bool IsActive,ref int PersonID)
        {
            bool IsFound = false;
            string query = "SELECT * FROM Users where UserID= @UserID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            IsFound = true;
                            UserID = (int)reader["UserID"];
                            UserName = (string)reader["UserName"];
                            PassWord = (string)reader["PassWord"];
                            IsActive = (bool)reader["IsActive"];
                            PersonID = (int)reader["PersonID"];


                        }
                        reader.Close();
                    }
                    catch { IsFound = false; }
                }
            }
            return IsFound;
        }
        public static bool IsUserExtst(int UserID)
        {
            int ID = -1;
            string query = "select IsFond = 1 from Users where UserID = @UserID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", UserID);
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

    }
}
