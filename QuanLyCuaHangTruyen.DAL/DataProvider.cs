using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyCuaHangTruyen.DAL
{
    public class DataProvider
    {
        
        private string connectionSTR = @"Data Source=LOCALHOST\SQLEXPRESS;Initial Catalog=QuanLyCuaHangTruyen;Integrated Security=True";
        public DataTable ExecuteQuery(string query)
        {
            DataTable data = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                try
                {
                    connection.Open(); 
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(data); 
                }
                catch (Exception ex)
                {
                    
                    throw new Exception("Lỗi kết nối: " + ex.Message);
                }
            }
            return data;
        }
    }
}