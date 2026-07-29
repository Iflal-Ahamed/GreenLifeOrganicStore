using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class ResetPasswordForm : Form
    {
        public ResetPasswordForm()
        {
            InitializeComponent();
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            string token = txtToken.Text.Trim();
            string newPassword = txtNewPassword.Text.Trim();
            string confirmPassword = txtConfirmPassword.Text.Trim();

            // Validation for input fields
            if (string.IsNullOrWhiteSpace(token) ||
                string.IsNullOrWhiteSpace(newPassword) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("All fields are required.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //  Check token
            string query = @"SELECT UserID FROM password_resets 
                             WHERE Token=@Token AND ExpiryTime > GETDATE()";

            SqlParameter[] param = {
                new SqlParameter("@Token", token)
            };

            DataTable dt = dbHelper.ExecuteQuery(query, param);

            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("Invalid or expired token.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int userID = Convert.ToInt32(dt.Rows[0]["UserID"]);

            //  Hash password
            string hashedPassword = PasswordHasher.HashPassword(newPassword);

            //  Update password
            string updateQuery = "UPDATE tblUser SET Password=@Password WHERE UserID=@UserID";

            SqlParameter[] updateParams = {
                new SqlParameter("@Password", hashedPassword),
                new SqlParameter("@UserID", userID)
            };

            dbHelper.ExecuteNonQuery(updateQuery, updateParams);

            // 🧹 Delete token after use
            string deleteQuery = "DELETE FROM password_resets WHERE UserID=@UserID";
            SqlParameter[] deleteParams = {
                new SqlParameter("@UserID", userID)
            };

            dbHelper.ExecuteNonQuery(deleteQuery, deleteParams);

            MessageBox.Show("Password reset successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            
            new LoginForm().Show();
            this.Close();
        }
        private void ResetPasswordForm_Load(object sender, EventArgs e)
        {
            txtToken.PasswordChar = '●';   // to hide password
            txtNewPassword.PasswordChar = '●';
            txtConfirmPassword.PasswordChar = '●';
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;

            txtToken.PasswordChar = show ? '\0' : '●';    // first condition password is visible
                                                            // 2nd condition password is hiiden
            txtNewPassword.PasswordChar = show ? '\0' : '●';
            txtConfirmPassword.PasswordChar = show ? '\0' : '●';
        }
    }
}