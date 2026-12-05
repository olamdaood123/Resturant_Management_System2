using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsMenuCategoryData
    {
        public static DataTable GetActiveAllMenuGategury()
        {
            DataTable dataTable = new DataTable();
            string query = "Select * from MenuCategories where IsActive=1";
            using (SqlConnection connection=new SqlConnection(clsDataSettings.ConnactionString))
            {
                using(SqlCommand command=new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            dataTable.Load(reader);

                        }
                        reader.Close();
                    }
                    catch (Exception ex) { }
                    return dataTable;
                    
                }
            }
        }
    }
}
