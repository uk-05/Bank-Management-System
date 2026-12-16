namespace ADBMS_s_Project
{
    partial class Form2
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblCustomerID;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblNationalID;

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtNationalID;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnBack;

        private System.Windows.Forms.DataGridView dgvCustomer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.lblTitle = new System.Windows.Forms.Label();
            this.lblCustomerID = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblNationalID = new System.Windows.Forms.Label();

            this.txtID = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtNationalID = new System.Windows.Forms.TextBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();

            this.dgvCustomer = new System.Windows.Forms.DataGridView();

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).BeginInit();
            this.SuspendLayout();

            // Form
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(953, 572);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form2";
            this.Text = "Customer Management";

            // Title
            this.lblTitle.Text = "CUSTOMER MANAGEMENT";
            this.lblTitle.Font = new System.Drawing.Font(
                "Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.BackColor = System.Drawing.Color.Navy;
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Size = new System.Drawing.Size(953, 65);

            // Customer ID Label
            this.lblCustomerID.Text = "Customer ID";
            this.lblCustomerID.Location = new System.Drawing.Point(50, 95);
            this.lblCustomerID.Size = new System.Drawing.Size(140, 25);
            this.lblCustomerID.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblCustomerID.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblCustomerID);

            // First Name Label
            this.lblFirstName.Text = "First Name";
            this.lblFirstName.Location = new System.Drawing.Point(50, 155);
            this.lblFirstName.Size = new System.Drawing.Size(140, 25);
            this.lblFirstName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblFirstName.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblFirstName);

            // Last Name Label
            this.lblLastName.Text = "Last Name";
            this.lblLastName.Location = new System.Drawing.Point(500, 155);
            this.lblLastName.Size = new System.Drawing.Size(140, 25);
            this.lblLastName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblLastName.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblLastName);

            // Email Label
            this.lblEmail.Text = "Email";
            this.lblEmail.Location = new System.Drawing.Point(50, 215);
            this.lblEmail.Size = new System.Drawing.Size(140, 25);
            this.lblEmail.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblEmail);

            // Phone Label
            this.lblPhone.Text = "Phone Number";
            this.lblPhone.Location = new System.Drawing.Point(500, 215);
            this.lblPhone.Size = new System.Drawing.Size(140, 25);
            this.lblPhone.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblPhone);

            // National ID Label
            this.lblNationalID.Text = "National ID";
            this.lblNationalID.Location = new System.Drawing.Point(50, 275);
            this.lblNationalID.Size = new System.Drawing.Size(140, 25);
            this.lblNationalID.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lblNationalID.ForeColor = System.Drawing.Color.Navy;
            this.Controls.Add(this.lblNationalID);

            // Customer ID TextBox
            this.txtID.Location = new System.Drawing.Point(200, 92);
            this.txtID.Size = new System.Drawing.Size(230, 28);
            this.txtID.Font = new System.Drawing.Font("Arial", 10F);
            this.txtID.ReadOnly = true;
            this.Controls.Add(this.txtID);

            // First Name TextBox
            this.txtFirstName.Location = new System.Drawing.Point(200, 152);
            this.txtFirstName.Size = new System.Drawing.Size(230, 28);
            this.txtFirstName.Font = new System.Drawing.Font("Arial", 10F);
            this.Controls.Add(this.txtFirstName);

            // Last Name TextBox
            this.txtLastName.Location = new System.Drawing.Point(650, 152);
            this.txtLastName.Size = new System.Drawing.Size(230, 28);
            this.txtLastName.Font = new System.Drawing.Font("Arial", 10F);
            this.Controls.Add(this.txtLastName);

            // Email TextBox
            this.txtEmail.Location = new System.Drawing.Point(200, 212);
            this.txtEmail.Size = new System.Drawing.Size(230, 28);
            this.txtEmail.Font = new System.Drawing.Font("Arial", 10F);
            this.Controls.Add(this.txtEmail);

            // Phone TextBox
            this.txtPhone.Location = new System.Drawing.Point(650, 212);
            this.txtPhone.Size = new System.Drawing.Size(230, 28);
            this.txtPhone.Font = new System.Drawing.Font("Arial", 10F);
            this.Controls.Add(this.txtPhone);

            // National ID TextBox
            this.txtNationalID.Location = new System.Drawing.Point(200, 272);
            this.txtNationalID.Size = new System.Drawing.Size(230, 28);
            this.txtNationalID.Font = new System.Drawing.Font("Arial", 10F);
            this.Controls.Add(this.txtNationalID);

            // Add Button
            this.btnAdd.Text = "Add Customer";
            this.btnAdd.Location = new System.Drawing.Point(50, 335);
            this.btnAdd.Size = new System.Drawing.Size(135, 38);
            this.btnAdd.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.BackColor = System.Drawing.Color.Navy;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Controls.Add(this.btnAdd);

            // Update Button
            this.btnUpdate.Text = "Update";
            this.btnUpdate.Location = new System.Drawing.Point(230, 335);
            this.btnUpdate.Size = new System.Drawing.Size(135, 38);
            this.btnUpdate.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnUpdate.BackColor = System.Drawing.Color.Navy;
            this.btnUpdate.ForeColor = System.Drawing.Color.White;
            this.btnUpdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Controls.Add(this.btnUpdate);

            // Delete Button
            this.btnDelete.Text = "Delete";
            this.btnDelete.Location = new System.Drawing.Point(380, 335);
            this.btnDelete.Size = new System.Drawing.Size(135, 38);
            this.btnDelete.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.BackColor = System.Drawing.Color.Navy;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Controls.Add(this.btnDelete);

            // Clear Button
            this.btnClear.Text = "Clear";
            this.btnClear.Location = new System.Drawing.Point(530, 335);
            this.btnClear.Size = new System.Drawing.Size(135, 38);
            this.btnClear.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.BackColor = System.Drawing.Color.Navy;
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Controls.Add(this.btnClear);

            // Back Button
            this.btnBack.Text = "Back";
            this.btnBack.Location = new System.Drawing.Point(680, 335);
            this.btnBack.Size = new System.Drawing.Size(135, 38);
            this.btnBack.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btnBack.BackColor = System.Drawing.Color.Navy;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Controls.Add(this.btnBack);

            // Button Events
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.btnBack.Click += new System.EventHandler(this.backbtn_Click);

            // DataGridView
            this.dgvCustomer.Location = new System.Drawing.Point(50, 395);
            this.dgvCustomer.Size = new System.Drawing.Size(850, 145);
            this.dgvCustomer.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomer.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomer.AllowUserToAddRows = false;
            this.dgvCustomer.ReadOnly = true;
            this.dgvCustomer.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomer.MultiSelect = false;
            this.dgvCustomer.ColumnHeadersHeight = 30;

            this.Controls.Add(this.dgvCustomer);
            this.Controls.Add(this.lblTitle);

            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomer)).EndInit();
            this.ResumeLayout(false);
        }
    }
}