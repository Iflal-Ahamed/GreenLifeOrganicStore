using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            txtPhone.KeyPress += txtPhone_KeyPress;
        }

        // Click event for Register button
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Empty Textbox Validation(to track validation errors)
            bool hasError = false;

            //name validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                lblName.Visible = true;   // Show error label
                hasError = true;          
                txtName.Focus();
            }
            // email validation
            bool isEmail = txtEmail.Text.Contains("@");
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                lblEmail.Visible = true;
                hasError = true;
            }

            // to check email address contain @ symbol
            
            else if (!isEmail)
            {
               // MessageBox.Show("Not Validate Email Address Format", "Missing Information",
                  // MessageBoxButtons.OK, MessageBoxIcon.Error);
                  lblEmailformat.Visible = true;
                hasError = true;
            }
            // phone number validation
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                lblPhone.Visible = true;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblPassword.Visible = true;
                hasError = true;
            }

            if (string.IsNullOrWhiteSpace(txtCpassword.Text))
            {
                lblCpassword.Visible = true;
                lblCpassword.Text = "* Enter Confirm password";
                hasError = true;
            }

            if (hasError)  //Stop running if any validation error exists
                return;

            // Password and Confirm Password Match Verification
            if (txtPassword.Text != txtCpassword.Text)
            {
                lblCpassword.Visible = true;
                lblCpassword.Text = "Confirm Password does not match with Password";
                txtCpassword.Focus();
                return;
            }

            // Password hashing(convert plain password into secure hash password & stored database)
            string hashedPassword = PasswordHasher.HashPassword(txtPassword.Text.Trim());

            // Insert new user(customer) into the Database(sql insert query)
            string query = "INSERT INTO tblUser(Name, Email, Phone, Password, Type) " +
                           "VALUES(@Name, @Email, @Phone, @Password, @Type)";

            // SQL Parameters (Prevent SQL Injection)
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Name", txtName.Text.Trim()),
                new SqlParameter("@Email", txtEmail.Text.Trim()),
                new SqlParameter("@Phone", txtPhone.Text.Trim()),
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@Type", "C") // 'C'  means Customer role
            };

            bool success = dbHelper.ExecuteNonQuery(query, parameters);

            if (success)
            {
                MessageBox.Show("Successfully Registered!", "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //  Clear all input fields after successful registration
                txtName.Clear();
                txtEmail.Clear();
                txtPhone.Clear();
                txtPassword.Clear();
                txtCpassword.Clear();
            }
            else
            {
                MessageBox.Show("Registration Failed!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  Hide Validation Labels when user types on input fields
        private void txtName_TextChanged(object sender, EventArgs e) => lblName.Visible = false;
        private void txtEmail_TextChanged(object sender, EventArgs e) => lblEmail.Visible = false;
        private void lblEmailformat_TextChanged(object sender, EventArgs e) => lblEmailformat.Visible = false;
        private void txtPhone_TextChanged(object sender, EventArgs e) => lblPhone.Visible = false;
        private void txtPassword_TextChanged(object sender, EventArgs e) => lblPassword.Visible = false;
        private void txtCpassword_TextChanged(object sender, EventArgs e) => lblCpassword.Visible = false;


        // Contact number verify 
        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
            // Limit phone number length to 10 digits
            if (txtPhone.Text.Length >= 10 && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // Back Button Click
        private void btnBack_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}