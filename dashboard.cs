
using System;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {
                    
        }

      
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.ShowDialog();
        }

       
        private void btnBranch_Click(object sender, EventArgs e)
        {
            Form3 f = new Form3();
            f.ShowDialog();
        }

     
        private void btnAccount_Click(object sender, EventArgs e)
        {
            Account f = new Account();
            f.ShowDialog();
        }

     
        private void btnTransactions_Click(object sender, EventArgs e)
        {
            Form4 f = new Form4();
            f.ShowDialog();
        }

      
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }

        private void btnAuditLogs_Click(object sender, EventArgs e)
        {
            new Auditlogs().ShowDialog();
        }
    }
}
