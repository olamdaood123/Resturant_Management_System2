using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsPersonData
    {
        public static bool GetPersonInfoByID(int PersonID, ref string FirstName, ref string MidName, ref string LastName, ref DateTime? DateOfBirth, ref string Phone,
            ref string Email, ref string Address, ref string NationalNo, ref short? Gendor, ref string ImagePath)
        {
            bool IsFound = false;
            string query = "SELECT * FROM People where PersonID= @PersonID";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            IsFound = true;
                            FirstName = (string)reader["FirstName"];
                            MidName = reader["MidName"] as string ?? "";
                            LastName = (string)reader["LastName"];
                            DateOfBirth = reader["DateOfBirth"] as DateTime?;
                            Phone = reader["Phone"] as string ?? "";
                            Email = reader["Email"] as string ?? "";
                            Address = reader["Address"] as string ?? "";
                            NationalNo = (string)reader["NationalNo"];
                            Gendor = reader["Gendor"] as short?;
                            ImagePath = reader["ImagePath"] as string ?? "";
                        }
                        reader.Close();
                    }
                    catch { IsFound = false; }
                }
            }
            return IsFound;
        }
        public static bool GetPersonInfoNationalNo(ref int PersonID, ref string FirstName, ref string MidName, ref string LastName, ref DateTime? DateOfBirth, ref string Phone,
           ref string Email, ref string Address, string NationalNo, ref short? Gendor, ref string ImagePath)
        {
            bool IsFound = false;
            string query = "SELECT * FROM People where NationalNo= @NationalNo";

            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            IsFound = true;
                            FirstName = (string)reader["FirstName"];
                            MidName = reader["MidName"] as string ?? "";
                            LastName = (string)reader["LastName"];
                            DateOfBirth = reader["DateOfBirth"] as DateTime?;
                            Phone = reader["Phone"] as string ?? "";
                            Email = reader["Email"] as string ?? "";
                            Address = reader["Address"] as string ?? "";
                            PersonID = (int)reader["PersonID"];
                            Gendor = reader["Gendor"] as short?;
                            ImagePath = reader["ImagePath"] as string ?? "";
                        }
                        reader.Close();
                    }
                    catch { IsFound = false; }
                }
            }
            return IsFound;
        }

        public static int AddNewPerson(string FirstName, string MidName, string LastName, DateTime? DateOfBirth, string Phone,
             string Email, string Address, string NationalNo, short? Gendor, string ImagePath)
        {
            int PersonID = -1;

            string query = "INSERT INTO People([FirstName],[MidName],[LastName],[DateOfBirth],[Phone],[Email],[Address],[NationalNo],[Gendor],[ImagePath])" +
                "VALUES (@FirstName,@MidName,@LastName,@DateOfBirth,@Phone,@Email,@Address,@NationalNo,@Gendor,@ImagePath);" +
                "SELECT SCOPE_IDENTITY();";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@MidName", string.IsNullOrEmpty(MidName) ? (object)DBNull.Value : MidName);
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", (object)DateOfBirth ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(Phone) ? (object)DBNull.Value : Phone);
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(Address) ? (object)DBNull.Value : Address);
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@Gendor", (object)Gendor ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);
                    try
                    {
                        connection.Open();
                        object Result = command.ExecuteScalar();
                        if (Result != null && int.TryParse(Result.ToString(), out int intResult))
                        {
                            PersonID = intResult;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }
                    return PersonID;
                }

            }
        }
        public static bool UpdatePerson(int PersonID, string FirstName, string MidName, string LastName, DateTime? DateOfBirth, string Phone,
           string Email, string Address, string NationalNo, short? Gendor, string ImagePath)
        {
            int RowAfficted = -1;
            string query = @"Update  People  
                            set FirstName = @FirstName,
                                MidName = @MidName,
                                LastName = @LastName, 
                                NationalNo = @NationalNo,
                                DateOfBirth = @DateOfBirth,
                                Gendor=@Gendor,
                                Address = @Address,  
                                Phone = @Phone,
                                Email = @Email, 
                                ImagePath =@ImagePath
                                where PersonID = @PersonID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(@"PersonID", PersonID);
                    command.Parameters.AddWithValue("@FirstName", FirstName);
                    command.Parameters.AddWithValue("@MidName", string.IsNullOrEmpty(MidName) ? (object)DBNull.Value : MidName);
                    command.Parameters.AddWithValue("@LastName", LastName);
                    command.Parameters.AddWithValue("@DateOfBirth", (object)DateOfBirth ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(Phone) ? (object)DBNull.Value : Phone);
                    command.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(Email) ? (object)DBNull.Value : Email);
                    command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(Address) ? (object)DBNull.Value : Address);
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
                    command.Parameters.AddWithValue("@Gendor", (object)Gendor ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ImagePath", string.IsNullOrEmpty(ImagePath) ? (object)DBNull.Value : ImagePath);
                    try
                    {
                        connection.Open();
                        RowAfficted = command.ExecuteNonQuery();
                    }
                    catch (Exception ex) { Console.WriteLine(ex.ToString()); }
                   
                    return RowAfficted > 0;
                }
            }
        }
        public static bool IsPersonExtst(string NationalNo)
        {
            int ID = -1;
            string query = "select IsFond = 1 from People where NationalNo Like @NationalNo";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@NationalNo", NationalNo);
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

