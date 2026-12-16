using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            txtID.ReadOnly = true;

            this.Load += Form2_Load;
            dgvCustomer.CellClick += dgvCustomer_CellClick;
        }
        private void Form2_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            try
            {
                if (DBConnection.conn.State == ConnectionState.Closed)
                {
                    DBConnection.conn.Open();
                }

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Customers", DBConnection.conn);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvCustomer.DataSource = dt;

                DBConnection.conn.Close();
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error loading customers: " + ex.Message);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                txtNationalID.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "AddCustomer", DBConnection.conn);

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue(
                    "@FirstName", txtFirstName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@LastName", txtLastName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Email", txtEmail.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@PhoneNumber", txtPhone.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@NationalID", txtNationalID.Text.Trim());

                SqlDataReader dr = cmd.ExecuteReader();

                string newCustomerID = "";

                if (dr.Read())
                {
                    newCustomerID = dr["id"].ToString();
                }

                dr.Close();
                DBConnection.conn.Close();

                if (newCustomerID != "")
                {
                    MessageBox.Show(
                        "Customer added successfully!\nCustomer ID: " +
                        newCustomerID);

                    LoadCustomers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Customer could not be added. Email or National ID may already exist.");
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error adding customer: " + ex.Message);
            }
        }
        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    int customerID = Convert.ToInt32(
                        dgvCustomer.Rows[e.RowIndex].Cells["id"].Value);

                    DBConnection.conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "GetCustomer", DBConnection.conn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue(
                        "@CustomerID", customerID);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtID.Text = dr["id"].ToString();
                        txtFirstName.Text = dr["first_name"].ToString();
                        txtLastName.Text = dr["last_name"].ToString();
                        txtEmail.Text = dr["email"].ToString();
                        txtPhone.Text = dr["phone_number"].ToString();
                        txtNationalID.Text = dr["national_id"].ToString();
                    }

                    dr.Close();
                    DBConnection.conn.Close();
                }
                catch (Exception ex)
                {
                    if (DBConnection.conn.State == ConnectionState.Open)
                    {
                        DBConnection.conn.Close();
                    }

                    MessageBox.Show("Error getting customer: " + ex.Message);
                }
            }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            if (txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                txtNationalID.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Customers SET first_name=@FirstName, " +
                    "last_name=@LastName, email=@Email, " +
                    "phone_number=@PhoneNumber, national_id=@NationalID " +
                    "WHERE id=@CustomerID", DBConnection.conn);

                cmd.Parameters.AddWithValue(
                    "@CustomerID", Convert.ToInt32(txtID.Text));

                cmd.Parameters.AddWithValue(
                    "@FirstName", txtFirstName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@LastName", txtLastName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Email", txtEmail.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@PhoneNumber", txtPhone.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@NationalID", txtNationalID.Text.Trim());

                int result = cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                if (result > 0)
                {
                    MessageBox.Show("Customer updated successfully!");

                    LoadCustomers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Customer not found.");
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DBConnection.conn.Open();

                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM Accounts WHERE customer_id=@CustomerID",
                        DBConnection.conn);

                    checkCmd.Parameters.AddWithValue(
                        "@CustomerID", Convert.ToInt32(txtID.Text));

                    int accountCount = Convert.ToInt32(
                        checkCmd.ExecuteScalar());

                    if (accountCount > 0)
                    {
                        DBConnection.conn.Close();

                        MessageBox.Show(
                            "This customer has existing accounts. " +
                            "You cannot delete this customer.",
                            "Delete Not Allowed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Customers WHERE id=@CustomerID",
                        DBConnection.conn);

                    cmd.Parameters.AddWithValue(
                        "@CustomerID", Convert.ToInt32(txtID.Text));

                    int rows = cmd.ExecuteNonQuery();

                    DBConnection.conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Customer deleted successfully!");

                        LoadCustomers();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Customer not found.");
                    }
                }
                catch (Exception ex)
                {
                    if (DBConnection.conn.State == ConnectionState.Open)
                    {
                        DBConnection.conn.Close();
                    }

                    MessageBox.Show("Error deleting customer: " + ex.Message);
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtNationalID.Clear();

            txtFirstName.Focus();
        }
        private void backbtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}