using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Connection Verification
            string message;
            if (!dbHelper.ConnectionVerify(out message))
            {
                MessageBox.Show(message, "Connection Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Redirect to register form when click on register label
        private void lblRegister_Click(object sender, EventArgs e)
        {
            new RegisterForm().Show();
            this.Hide();
        }

        //login button
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();


            // Empty Textbox Validation(to track validation errors)
            bool hasError = false;

            // Validation - check whitespace on username and password fields
            if ((string.IsNullOrWhiteSpace(username)) && (string.IsNullOrWhiteSpace(password)))
            {
                MessageBox.Show("Enter Username and Password", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                hasError = true;
            }
            else if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Enter Password", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                hasError = true;
            }
            else if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Enter Username", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                hasError = true;

            }

            if (hasError)
                return;

            // Get  hashpassword, role, and UserID from usertable
            string query = "SELECT UserID, Password, Type FROM tblUser WHERE Name=@Username";
            SqlParameter[] parameters = { new SqlParameter("@Username", username) };
            DataTable dt = dbHelper.ExecuteQuery(query, parameters);

            if (dt != null && dt.Rows.Count > 0)
            {
                // get customerID
                int customerID = Convert.ToInt32(dt.Rows[0]["UserID"]); 

                string storedHash = dt.Rows[0]["Password"].ToString();
                string role = dt.Rows[0]["Type"].ToString();

                // Verify Password
                if (PasswordHasher.VerifyPassword(password, storedHash))
                {
                    //  Role based Redirect 
                    if (role == "A")
                    {
                        new AdminDashboard().Show();
                        this.Hide();
                    }
                    else if (role == "C")
                    {
                        // Pass customerID to CustomerDashboard
                        new CustomerDashboard(customerID).Show();
                        this.Hide();
                    }
                    else
                    
                    {
                        MessageBox.Show("Unknown Role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else

                {  // to show password is wrong
                    MessageBox.Show("Incorrect Username or Password", "Incorrect Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);  // if password verification fails
                }
            }
            else
            {   // to show user does not exist in user table

                MessageBox.Show("Incorrect Username or Password", "Incorrect Credentials", MessageBoxButtons.OK, MessageBoxIcon.Error);   // if query returns no rows
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

        }

        private void lblForgotPassword_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            lblForgotPassword.Text = "Forgot Password?";
            lblForgotPassword.LinkClicked += lblForgotPassword_LinkClicked;
            new ForgotPasswordForm().Show();
            this.Hide();
        }
    }
}