using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class CustomerProfile : Form
    {
        // To Store Login Customer UserID
        private int currentUserID;

        string connStr = @"Data Source=.;Initial Catalog=dbgreenlife;Integrated Security=True";

        public CustomerProfile(int userID)
        {
            InitializeComponent();
            currentUserID = userID;

            LoadUserData();
        }

        // Load User Data Method
        private void LoadUserData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "SELECT Name, Email, Phone FROM tblUser WHERE UserID=@UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);

                    conn.Open();

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        txtUsername.Text = dr["Name"].ToString().Trim();
                        txtEmail.Text = dr["Email"].ToString().Trim();
                        txtPhone.Text = dr["Phone"].ToString().Trim();
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading profile: " + ex.Message);
            }
        }

        // To Update Profile 
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }

            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Enter a valid email address", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"UPDATE tblUser 
                                     SET Name=@Name, Email=@Email, Phone=@Phone
                                     WHERE UserID=@UserID";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@Name", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Profile Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        // To Clear Profile
        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadUserData();
        }

        // To Update Password 
        private void btnPassupdate_Click(object sender, EventArgs e)
        {
            if (txtcurrent.Text.Trim() == "" || txtPassword.Text.Trim() == "" || txtCpassword.Text.Trim() == "")
            {
                MessageBox.Show("Enter Current Password, New Password and Confirm Password",
                                "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

           

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    //  Get stored password hash
                    string query = "SELECT Password FROM tblUser WHERE UserID=@UserID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);

                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("User not found!");
                        return;
                    }

                    string storedHash = result.ToString();

                    //  Verify current password
                    bool isValid = PasswordHasher.VerifyPassword(txtcurrent.Text.Trim(), storedHash);

                    if (!isValid)
                    {
                        MessageBox.Show("Current password is wrong",
                                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtcurrent.Clear();
                        return;
                    }
                    if (txtPassword.Text != txtCpassword.Text)
                    {
                        MessageBox.Show("Passwords do not Match",
                                        "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Hash new password
                    string newHashedPassword = PasswordHasher.HashPassword(txtPassword.Text.Trim());

                    //  Update password
                    string updateQuery = "UPDATE tblUser SET Password=@Password WHERE UserID=@UserID";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn);

                    updateCmd.Parameters.AddWithValue("@Password", newHashedPassword);
                    updateCmd.Parameters.AddWithValue("@UserID", currentUserID);

                    updateCmd.ExecuteNonQuery();

                    MessageBox.Show("Password Updated Successfully!",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear fields
                    txtcurrent.Clear();
                    txtPassword.Clear();
                    txtCpassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Password update error: " + ex.Message);
            }
        }

        // To Clear Password 
        private void btnPassclear_Click(object sender, EventArgs e)
        {
            txtPassword.Clear();
            txtCpassword.Clear();
        }

        // App Control(close,minimize)
        private void AppClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void AppMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Navigation(other forms)
        private void label2_Click(object sender, EventArgs e)
        {
            new CustomerDashboard(currentUserID).Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            new CustomerPlaceOrder(currentUserID).Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            new CustomerTrackOrder(currentUserID).Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only numbers and backspace
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

             // Limit to 10 digits
             if (txtPhone.Text.Length >= 10 && !char.IsControl(e.KeyChar))
             {
                e.Handled = true;
             }
        }

        private void CustomerProfile_Load(object sender, EventArgs e)
        {
            txtcurrent.PasswordChar = '●';   // to hide password
            txtPassword.PasswordChar = '●';
            txtCpassword.PasswordChar = '●';
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
           
                bool show = chkShowPassword.Checked;

                txtcurrent.PasswordChar = show ? '\0' : '●';    // first condition password is visible
                                                                // 2nd condition password is hiiden
                txtPassword.PasswordChar = show ? '\0' : '●';
                txtCpassword.PasswordChar = show ? '\0' : '●';
            
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}