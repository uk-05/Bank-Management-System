
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class Account : Form
    {
        public Account()
        {
            InitializeComponent();

            this.Load += Account_Load;
            dgvAccounts.CellClick += dgvAccounts_CellClick;
        }

        private void Account_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            LoadBranches();

            cmbType.Items.Clear();
            cmbType.Items.Add("savings");
            cmbType.Items.Add("checking");

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add("active");
            cmbStatus.Items.Add("inactive");

            LoadAccounts();
        }

        private void LoadCustomers()
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id, first_name + ' ' + last_name AS FullName FROM Customers",
                    DBConnection.conn);

                DBConnection.conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                cmbCustomer.DataSource = dt;
                cmbCustomer.DisplayMember = "FullName";
                cmbCustomer.ValueMember = "id";
                cmbCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Customer Loading Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }
        private void LoadBranches()
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id, branch_name FROM Branches",
                    DBConnection.conn);

                DBConnection.conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                cmbBranch.DataSource = dt;
                cmbBranch.DisplayMember = "branch_name";
                cmbBranch.ValueMember = "id";
                cmbBranch.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Branch Loading Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

        
        private void LoadAccounts()
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Accounts", DBConnection.conn);

                DBConnection.conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                dgvAccounts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Account Loading Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            int accountID;
            decimal balance;

            if (txtID.Text == "" ||
                cmbCustomer.SelectedIndex == -1 ||
                cmbBranch.SelectedIndex == -1 ||
                txtNumber.Text == "" ||
                cmbType.SelectedIndex == -1 ||
                txtBalance.Text == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            if (!int.TryParse(txtID.Text, out accountID))
            {
                MessageBox.Show("Enter a valid Account ID.");
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out balance))
            {
                MessageBox.Show("Enter a valid balance.");
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "OpenAccount", DBConnection.conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@AccountID", accountID);
                cmd.Parameters.AddWithValue("@CustomerID", Convert.ToInt32(cmbCustomer.SelectedValue));
                cmd.Parameters.AddWithValue("@BranchID", Convert.ToInt32(cmbBranch.SelectedValue));
                cmd.Parameters.AddWithValue("@AccountNumber", txtNumber.Text);
                cmd.Parameters.AddWithValue("@AccountType", cmbType.Text.ToLower());
                cmd.Parameters.AddWithValue("@Balance", balance);

                DBConnection.conn.Open();

                cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                MessageBox.Show("Account Added Successfully!");

                LoadAccounts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Add Account Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

        
        private void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAccounts.Rows[e.RowIndex];

                txtID.Text = row.Cells["id"].Value.ToString();

                txtNumber.Text = row.Cells["account_number"].Value.ToString();

                txtBalance.Text = row.Cells["balance"].Value.ToString();

                cmbCustomer.SelectedValue = row.Cells["customer_id"].Value;

                cmbBranch.SelectedValue = row.Cells["branch_id"].Value;

                cmbType.Text = row.Cells["account_type"].Value.ToString();

                cmbStatus.Text = row.Cells["status"].Value.ToString();
            }
        }

        
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int accountID;
            decimal balance;

            if (!int.TryParse(txtID.Text, out accountID))
            {
                MessageBox.Show("Select a valid Account.");
                return;
            }

            if (!decimal.TryParse(txtBalance.Text, out balance))
            {
                MessageBox.Show("Enter a valid Balance.");
                return;
            }

            if (cmbCustomer.SelectedIndex == -1 ||
                cmbBranch.SelectedIndex == -1 ||
                cmbType.SelectedIndex == -1 ||
                cmbStatus.SelectedIndex == -1 ||
                txtNumber.Text == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Accounts SET customer_id=@CustomerID, " +
                    "branch_id=@BranchID, account_number=@Number, " +
                    "account_type=@Type, balance=@Balance, status=@Status " +
                    "WHERE id=@ID", DBConnection.conn);

                cmd.Parameters.AddWithValue("@CustomerID",
                    Convert.ToInt32(cmbCustomer.SelectedValue));

                cmd.Parameters.AddWithValue("@BranchID",
                    Convert.ToInt32(cmbBranch.SelectedValue));

                cmd.Parameters.AddWithValue("@Number", txtNumber.Text);

                cmd.Parameters.AddWithValue("@Type", cmbType.Text.ToLower());

                cmd.Parameters.AddWithValue("@Balance", balance);

                cmd.Parameters.AddWithValue("@Status", cmbStatus.Text.ToLower());

                cmd.Parameters.AddWithValue("@ID", accountID);

                DBConnection.conn.Open();

                int result = cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                if (result > 0)
                    MessageBox.Show("Account Updated Successfully!");
                else
                    MessageBox.Show("Account not found.");

                LoadAccounts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update Account Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

       
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

       
        private void ClearFields()
        {
            txtID.Clear();
            txtNumber.Clear();
            txtBalance.Clear();

            cmbCustomer.SelectedIndex = -1;
            cmbBranch.SelectedIndex = -1;
            cmbType.SelectedIndex = -1;
            cmbStatus.SelectedIndex = -1;
        }

        
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
