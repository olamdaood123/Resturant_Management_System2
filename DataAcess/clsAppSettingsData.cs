using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAcess
{
    public class clsAppSettingsData
    {
        public static DataTable GettAllAppSettings()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM AppSettings";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dt.Load(reader);
                            }
                        }

                    }
                    catch
                    {
                        return null;
                    }
                }
            }
            return dt;
        }
        public static int AddAppSettings(string RestaurantName, string Currency, decimal? DefaultTaxRate, string Phone
            , string Email, string Address, decimal? DefaultServiceFee, decimal? DefaultDeliveryFee, int? TaxID, int? DescountID)
        {
            int AppSettingsID = -1;
            string query = "Insert Into AppSettings (RestaurantName,Currency,DefaultTaxRate,Phone,Email,Address,DefaultServiceFee,DefaultDeliveryFee,TaxID,DescountID)" +
               "values(@RestaurantName,@Currency,@DefaultTaxRate,@Phone,@Email,@Address,@DefaultServiceFee,@DefaultDeliveryFee,@TaxID,@DescountID);" +
                   "SELECT SCOPE_IDENTITY();";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@RestaurantName", RestaurantName);
                    command.Parameters.AddWithValue("@Currency", Currency);
                    command.Parameters.AddWithValue("@DefaultTaxRate", DefaultTaxRate.HasValue ? (object)DefaultTaxRate.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", (object)Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Email", (object)Email ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Address", (object)Address ?? DBNull.Value );
                    command.Parameters.AddWithValue("@DefaultServiceFee", DefaultServiceFee.HasValue ? (object)DefaultServiceFee.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@DefaultDeliveryFee", DefaultDeliveryFee.HasValue ? (object)DefaultDeliveryFee.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@TaxID", TaxID.HasValue ? (object)TaxID.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@DescountID", DescountID.HasValue ? (object)DescountID.Value : DBNull.Value);
                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int Intresult))
                        {
                            AppSettingsID = Intresult;
                        }
                    }
                    catch (Exception ex) { }
                }
            }
            return AppSettingsID;
        }


        public static bool UpdateAppSettings(int AppSettingsID, string RestaurantName, string Currency, decimal? DefaultTaxRate, string Phone
                , string Email, string Address, decimal? DefaultServiceFee, decimal? DefaultDeliveryFee, int TaxID, int DescountID)
        {
            int RowAfficted = -1;
            string query = @"Update AppSettings
            set RestaurantName=@RestaurantName,
            Currency=@Currency,
            DefaultTaxRate=@DefaultTaxRate,
            Phone=@Phone,
            Email=@Email,
            Address=@Address,
            DefaultServiceFee=@DefaultServiceFee,
            DefaultDeliveryFee=@DefaultDeliveryFee,
            TaxID=@TaxID,
            DescountID=@DescountID
            where AppSettingsID=@AppSettingsID";
            using (SqlConnection connection = new SqlConnection(clsDataSettings.ConnactionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@AppSettingsID", AppSettingsID);
                    command.Parameters.AddWithValue("@RestaurantName", RestaurantName);
                    command.Parameters.AddWithValue("@Currency", Currency);
                    command.Parameters.AddWithValue("@DefaultTaxRate", DefaultTaxRate.HasValue ? (object)DefaultTaxRate.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@Phone", Phone);
                    command.Parameters.AddWithValue("@Email", Email);
                    command.Parameters.AddWithValue("@Address", Address);
                    command.Parameters.AddWithValue("@DefaultServiceFee", DefaultServiceFee.HasValue ? (object)DefaultServiceFee.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@DefaultDeliveryFee", DefaultDeliveryFee.HasValue ? (object)DefaultDeliveryFee.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@TaxID", TaxID);
                    command.Parameters.AddWithValue("@DescountID", DescountID); ;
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
    }
}
