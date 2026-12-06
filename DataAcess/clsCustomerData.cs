using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsCustomerData
    {
        public static DataTable GetAllCustomerByID(int CustomerID)
        {
            string query = "Select * From Customers Where CustomerID=@CustomerID ";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerID", CustomerID);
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

        public static DataTable GetAllCustomer( )
        {
            string query = "Select Customers.CustomerID,CONCAT(People.FirstName,' ',People.MidName,' ',People.LastName)" +
                " As FullName from  Customers inner join People on Customers.PersonID=People.PersonID";
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
              
                    try
                    {
                       
                        dt.Columns.Add("CustomerID", typeof(int));
                        dt.Columns.Add("FullName", typeof(String));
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
