using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class AdminManageCustomer : Form
    {
        public AdminManageCustomer()
        {
            InitializeComponent();

            // Load Customers when form is opened
            LoadCustomers();
        }

        //Load Customers in data grid view
        private void LoadCustomers()
        {
            string query = @"SELECT UserID, LTRIM(RTRIM(Name)) AS Name, 
                                    LTRIM(RTRIM(Email)) AS Email, 
                                    LTRIM(RTRIM(Phone)) AS Phone 
                             FROM tblUser 
                             WHERE Type='C'";
            DataTable dt = dbHelper.ExecuteQuery(query, null);
            dgvCustomer.DataSource = dt;

            txtCustomerID.Text = "";
            dgvCustomer.Columns["UserID"].Visible = false;
        }

        //Cell Click on DataGridView
        private void dgvCustomer_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Fill the textboxes with data from the selected row
                DataGridViewRow row = dgvCustomer.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["UserID"].Value.ToString();
                txtCustomerName.Text = row.Cells["Name"].Value.ToString().Trim();
                txtEmail.Text = row.Cells["Email"].Value.ToString().Trim();
                txtPhone.Text = row.Cells["Phone"].Value.ToString().Trim();
            }
        }

        //Update Customer Details
        private void btnCustomerUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCustomerID.Text))
            {
                MessageBox.Show("Please Select a Customer to Update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Validate all input fields before updating
            if (!ValidateCustomerFields()) return;

            string query = @"UPDATE tblUser 
                             SET Name=@Name, Email=@Email, Phone=@Phone 
                             WHERE UserID=@UserID";
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@UserID", Convert.ToInt32(txtCustomerID.Text)),
                new SqlParameter("@Name", txtCustomerName.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim())
            };

            if (dbHelper.ExecuteNonQuery(query, parameters))
            {
                MessageBox.Show("Customer Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadCustomers();
            }
        }

        //Clear Fields
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtCustomerID.Clear();
            txtCustomerName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtSearch.Clear();
        }

        //Fields whitespace Validation
        private bool ValidateCustomerFields()
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                MessageBox.Show("Enter Customer Name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomerName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Enter Customer Email.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Enter Customer Phone.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return false;
            }

            return true; // All fields are valid
        }

        //Load Customers Details when click on manage customer
        private void label4_Click(object sender, EventArgs e)
        {
            LoadCustomers();
        }


        // Search Function
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = @"SELECT UserID, LTRIM(RTRIM(Name)) AS Name, 
                                    LTRIM(RTRIM(Email)) AS Email, 
                                    LTRIM(RTRIM(Phone)) AS Phone 
                             FROM tblUser 
                             WHERE Type='C' AND 
                                   (Name LIKE @Keyword OR Email LIKE @Keyword OR Phone LIKE @Keyword)";
            SqlParameter[] parameters = { new SqlParameter("@Keyword", "%" + keyword + "%") };
            DataTable dt = dbHelper.ExecuteQuery(query, parameters);
            dgvCustomer.DataSource = dt;
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }

            // Limit maximum length to 10 characters
            if (txtPhone.Text.Length >= 10 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        //Side bar navigation
        private void label2_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            new AdminManageProducts().Show();
            this.Hide();
        }
        private void label5_Click(object sender, EventArgs e)
        {
            new ManageOrder().Show();
            this.Hide();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            new AdminReport().Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }
    }
}