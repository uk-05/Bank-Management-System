
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ADBMS_s_Project
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

       
        private void Form3_Load(object sender, EventArgs e)
        {
            LoadBranches();
        }

       
        private void LoadBranches()
        {
            try
            {
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Branches", DBConnection.conn);

                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                dr.Close();
                DBConnection.conn.Close();

                dgvBranches.DataSource = dt;
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error loading branches: " + ex.Message);
            }
        }

       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim() == "" ||
                txtName.Text.Trim() == "" ||
                txtCity.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Branches (branch_code, branch_name, city) " +
                    "VALUES (@Code, @Name, @City)",
                    DBConnection.conn);

                cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());

                cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                MessageBox.Show("Branch added successfully!");

                LoadBranches();
                ClearFields();
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error adding branch: " + ex.Message);
            }
        }

        private void dgvBranches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtID.Text = dgvBranches.Rows[e.RowIndex].Cells["id"].Value.ToString();

                txtCode.Text = dgvBranches.Rows[e.RowIndex].Cells["branch_code"].Value.ToString();

                txtName.Text = dgvBranches.Rows[e.RowIndex].Cells["branch_name"].Value.ToString();

                txtCity.Text = dgvBranches.Rows[e.RowIndex].Cells["city"].Value.ToString();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a branch first.");
                return;
            }

            if (txtCode.Text.Trim() == "" ||
                txtName.Text.Trim() == "" ||
                txtCity.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            try
            {
                DBConnection.conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Branches SET branch_code=@Code, " +
                    "branch_name=@Name, city=@City WHERE id=@ID",
                    DBConnection.conn);

                cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(txtID.Text));
                cmd.Parameters.AddWithValue("@Code", txtCode.Text.Trim());
                cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@City", txtCity.Text.Trim());

                int result = cmd.ExecuteNonQuery();

                DBConnection.conn.Close();

                if (result > 0)
                {
                    MessageBox.Show("Branch updated successfully!");

                    LoadBranches();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Branch not found.");
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.conn.State == ConnectionState.Open)
                {
                    DBConnection.conn.Close();
                }

                MessageBox.Show("Error updating branch: " + ex.Message);
            }
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text.Trim() == "")
            {
                MessageBox.Show("Please select a branch first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this branch?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DBConnection.conn.Open();

             
                    SqlCommand checkCmd = new SqlCommand(
                        "SELECT id FROM Accounts WHERE branch_id=@BranchID",
                        DBConnection.conn);

                    checkCmd.Parameters.AddWithValue(
                        "@BranchID", Convert.ToInt32(txtID.Text));

                    SqlDataReader dr = checkCmd.ExecuteReader();

                    if (dr.Read())
                    {
                        dr.Close();
                        DBConnection.conn.Close();

                        MessageBox.Show(
                            "This branch has existing accounts. " +
                            "You cannot delete this branch.",
                            "Delete Not Allowed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    dr.Close();

                
                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Branches WHERE id=@BranchID",
                        DBConnection.conn);

                    cmd.Parameters.AddWithValue(
                        "@BranchID", Convert.ToInt32(txtID.Text));

                    int rows = cmd.ExecuteNonQuery();

                    DBConnection.conn.Close();

                    if (rows > 0)
                    {
                        MessageBox.Show("Branch deleted successfully!");

                        LoadBranches();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Branch not found.");
                    }
                }
                catch (Exception ex)
                {
                    if (DBConnection.conn.State == ConnectionState.Open)
                    {
                        DBConnection.conn.Close();
                    }

                    MessageBox.Show("Error deleting branch: " + ex.Message);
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
            txtCode.Clear();
            txtName.Clear();
            txtCity.Clear();

            txtCode.Focus();
        }

        
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
