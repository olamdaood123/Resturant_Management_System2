using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsOrderTypeData
    {
        public static DataTable GetAllOrderType()
        {
            DataTable data=new DataTable();
            string query = "SELECT * FROM OrderTypes";
            using (SqlConnection connection=new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command=new SqlCommand(query,connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                data.Load(reader);
                            }
                        }
                    }

                    catch (Exception ex)
                    {
                        // Handle exception (e.g., log it)
                        throw;
                    }
                }
            }
            return data;
        }
    }
}
