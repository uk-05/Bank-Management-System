
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public class DBConnection
    {
        public static SqlConnection conn = new SqlConnection(
            "Data Source=DESKTOP-AT5NBVO;" +
            "Initial Catalog=banking_system;" +
            "User ID=Haider;" +
            "Password=12345678910;" +
            "TrustServerCertificate=True;"
        );

        public static void TestConnection()
        {
            try
            {
                conn.Open();

                MessageBox.Show("Database Connected Successfully!");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection Failed: " + ex.Message);

                if (conn.State == System.Data.ConnectionState.Open)
                {
                    conn.Close();
                }
            }
        }
    }
}
