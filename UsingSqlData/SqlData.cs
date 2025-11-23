using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UsingSqlData
{
    public class SqlData
    {
        public static void Print(String connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(
                "SELECT * FROM Products;",
                connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.HasRows)
                {
                    while (reader.Read())
                    {

                        Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}", reader.GetInt32(0), reader.GetInt32(1),
                        reader.GetString(2), reader.GetString(3), reader.GetInt32(4), reader.GetString(5));
                    }
                }
                else
                {
                    Console.WriteLine("No rows found.");
                    reader.Close();
                }
            }
        }

        public static int FillTable(int newCId, string newPName, string newDescrip,
            int newPrice, string newPicUrl, string connectionString)
        {
            int rows = 0;
            string sql =
            "INSERT INTO Products VALUES (@cId, @pName, @descrip, @price, @picUrl);";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.Add("@cId", SqlDbType.Int);
                cmd.Parameters["@cId"].Value = newCId;
                cmd.Parameters.Add("@pName", SqlDbType.NVarChar);
                cmd.Parameters["@pName"].Value = newPName;
                cmd.Parameters.Add("@descrip", SqlDbType.NVarChar);
                cmd.Parameters["@descrip"].Value = newDescrip;
                cmd.Parameters.Add("@price", SqlDbType.Int);
                cmd.Parameters["@price"].Value = newPrice;
                cmd.Parameters.Add("@picUrl", SqlDbType.NVarChar);
                cmd.Parameters["@picUrl"].Value = newPicUrl;

                try
                {

                    connection.Open();
                    rows =cmd.ExecuteNonQuery();

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return rows;
        }
    }
}





