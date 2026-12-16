
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{   
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();

            this.Load += Form4_Load;
        }

       
        private void Form4_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();

            cmbType.Items.Add("deposit");
            cmbType.Items.Add("withdrawal");
            cmbType.Items.Add("transfer");

            LoadAccounts();
            LoadTransactions();
        }

        private void LoadAccounts()
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT id, account_number FROM Accounts WHERE status='active'",
                    DBConnection.conn);

                DBConnection.conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                DataTable sourceTable = dt.Copy();
                DataTable destinationTable = dt.Copy();

                cmbSource.DataSource = sourceTable;
                cmbSource.DisplayMember = "account_number";
                cmbSource.ValueMember = "id";
                cmbSource.SelectedIndex = -1;

                cmbDestination.DataSource = destinationTable;
                cmbDestination.DisplayMember = "account_number";
                cmbDestination.ValueMember = "id";
                cmbDestination.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Account Loading Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

        private void LoadTransactions()
        {
            try
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Transactions", DBConnection.conn);

                DBConnection.conn.Open();

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                dgvTransactions.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction Loading Error: " + ex.Message);

                if (DBConnection.conn.State == ConnectionState.Open)
                    DBConnection.conn.Close();
            }
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            int transactionID;
            decimal amount;

            if (
                cmbType.SelectedIndex == -1 ||
                txtAmount.Text == "" ||
                txtReference.Text == "")
            {
                MessageBox.Show("Please fill all required fields.");
                return;
            }

            //if (!int.TryParse(txtID.Text, out transactionID))
            //{
            //    MessageBox.Show("Enter a valid Transaction ID.");
            //    return;
            //}

            if (!decimal.TryParse(txtAmount.Text, out amount))
            {
                MessageBox.Show("Enter a valid Amount.");
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show("Amount must be greater than zero.");
                return;
            }

            string type = cmbType.Text.ToLower();

            object sourceID = DBNull.Value;
            object destinationID = DBNull.Value;

            if (type == "deposit")
            {
                if (cmbDestination.SelectedIndex == -1)
                {
                    MessageBox.Show("Select the account for deposit.");
                    return;
                }

                destinationID = Convert.ToInt32(cmbDestination.SelectedValue);
            }
            else if (type == "withdrawal")
            {
                if (cmbSource.SelectedIndex == -1)
                {
                    MessageBox.Show("Select the account for withdrawal.");
                    return;
                }

                sourceID = Convert.ToInt32(cmbSource.SelectedValue);
            }
            else if (type == "transfer")
            {
                if (cmbSource.SelectedIndex == -1 ||
                    cmbDestination.SelectedIndex == -1)
                {
                    MessageBox.Show("Select both source and destination accounts.");
                    return;
                }

                sourceID = Convert.ToInt32(cmbSource.SelectedValue);
                destinationID = Convert.ToInt32(cmbDestination.SelectedValue);

                if (Convert.ToInt32(sourceID) == Convert.ToInt32(destinationID))
                {
                    MessageBox.Show("Source and destination accounts cannot be same.");
                    return;
                }
            }

            try
            {
                SqlCommand cmd = new SqlCommand(
                    "AddTransaction", DBConnection.conn);

                cmd.CommandType = CommandType.StoredProcedure;

                //cmd.Parameters.AddWithValue("@TransactionID", transactionID);
                cmd.Parameters.AddWithValue("@SourceAccountID", sourceID);
                cmd.Parameters.AddWithValue("@DestinationAccountID", destinationID);
                cmd.Parameters.AddWithValue("@TransactionType", type);
                cmd.Parameters.AddWithValue("@Amount", amount);
                cmd.Parameters.AddWithValue("@ReferenceNumber", txtReference.Text);

                DBConnection.conn.Open();

                cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                MessageBox.Show("Transaction Processed Successfully!");

                LoadTransactions();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Transaction Error: " + ex.Message);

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
            txtAmount.Clear();
            txtReference.Clear();

            cmbType.SelectedIndex = -1;
            cmbSource.SelectedIndex = -1;
            cmbDestination.SelectedIndex = -1;
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            string type = cmbType.SelectedItem.ToString();

            
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM dbo.GetTransactionsByType(@Type)",
                    DBConnection.conn);

                cmd.Parameters.AddWithValue("@Type", type);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                adapter.Fill(dt);

                dgvTransactions.DataSource = dt;

                DBConnection.conn.Close();

                MessageBox.Show("Transactions retrieved successfully!");
            }
    }
}
