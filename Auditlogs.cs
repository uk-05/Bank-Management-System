
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class Auditlogs : Form
    {
        public Auditlogs()
        {
            InitializeComponent();
        }

        private void Auditlogs_Load(object sender, EventArgs e)
        {
            LoadAuditLogs();
        }

        private void LoadAuditLogs()
        {
            try
            {
                string query = "SELECT * FROM AuditLogs ORDER BY LogID DESC";

                SqlCommand cmd = new SqlCommand(query, DBConnection.conn);

                if (DBConnection.conn.State == ConnectionState.Closed)
                {
                    DBConnection.conn.Open();
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvAuditLogs.DataSource = dt;

                DBConnection.conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Loading Audit Logs: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAuditLogs();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
