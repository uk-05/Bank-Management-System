
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class Form1 : Form
    {
        public static int LoggedInUserID;
        public static string LoggedInUsername;
        public static string LoggedInRole;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            try
            {
                if (DBConnection.conn.State == ConnectionState.Closed)
                {
                    DBConnection.conn.Open();
                }

                SqlCommand cmd = new SqlCommand("UserLogin", DBConnection.conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@Username", SqlDbType.VarChar, 50).Value =
                    txtUsername.Text.Trim();

                cmd.Parameters.Add("@Password", SqlDbType.VarChar, 100).Value =
                    txtPassword.Text;

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    LoggedInUserID = Convert.ToInt32(dr["user_id"]);
                    LoggedInUsername = dr["username"].ToString();
                    LoggedInRole = dr["role"].ToString();

                    dr.Close();

                    DBConnection.conn.Close();

                    MessageBox.Show("Login Successful! Welcome " +
                        LoggedInUsername);

                    dashboard d = new dashboard();

                    this.Hide();
                    d.ShowDialog();
                    this.Show();
                }
                else
                {
                    dr.Close();
                    DBConnection.conn.Close();

                    MessageBox.Show("Invalid Username or Password!");
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Login Error: " + ex.Message);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
