using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MimeKit;
using System.Configuration;

namespace GreenLifeOrganicStore
{
    public partial class ForgotPasswordForm : Form
    {
        public ForgotPasswordForm()
        {
            InitializeComponent();
        }

        private void btnSendReset_Click(object sender, EventArgs e)
        {
            string input = txtEmail.Text.Trim();

            // Validation
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Please enter your  email.", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //  Detect input type (email )
            bool isEmail = input.Contains("@");
            if (isEmail == false)
            {
                MessageBox.Show("Not Validate Email Address Format", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string query;
           
                query = "SELECT Userid, Email,Name FROM tblUser WHERE Email=@input";
           
           

            SqlParameter[] parameters = {
                new SqlParameter("@input", input)
            };

            DataTable dt = dbHelper.ExecuteQuery(query, parameters);

            //  User not found
            if (dt == null || dt.Rows.Count == 0)
            {
                MessageBox.Show("User not found.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userName = dt.Rows[0]["Name"].ToString();
            int userID = Convert.ToInt32(dt.Rows[0]["UserID"]);
            string userEmail = dt.Rows[0]["Email"].ToString();

            //  Generate token
            string token = Guid.NewGuid().ToString();

            //  Save token to DB (5 minutes expiry)
            string insertQuery = @"INSERT INTO password_resets (UserID, Token, ExpiryTime) 
                                   VALUES (@UserID, @Token, @Expiry)";

            SqlParameter[] insertParams = {
                new SqlParameter("@UserID", userID),
                new SqlParameter("@Token", token),
                new SqlParameter("@Expiry", DateTime.Now.AddMinutes(5))
            };

            dbHelper.ExecuteNonQuery(insertQuery, insertParams);

            //  Send email
            try
            {
                SendResetEmail(userEmail, token);
                DialogResult result= MessageBox.Show("Password reset link sent to your email.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                
                if(result == DialogResult.OK)
                {
                    new ResetPasswordForm().Show();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error sending email: " + ex.Message,
                    "Email Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //  Email Function
        private void SendResetEmail(string toEmail, string token)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("GreenLife Store", "iflaliflal401@gmail.com"));   // Replace with your SMTP email
            message.To.Add(new MailboxAddress("userName", toEmail));
            message.Subject = "Password Reset Request";

            // email message body format
            message.Body = new TextPart("html")
            {
                Text = $"Hi,<br><br>" +
                       $"Use this token to reset your password:<br><br>" +
                       $"<b>{token}</b><br><br>" +
                       $"This token will expire in 5 minutes.<br><br>" +
                       $"Regards,<br>GreenLife Organic Store"
            };

            //   SMTP (MailKit)
            using (var client = new MailKit.Net.Smtp.SmtpClient())
            {
                client.Connect("smtp.gmail.com", 587, false);
                string email = ConfigurationManager.AppSettings["Email"];           // replace your email in App.config file
                string password = ConfigurationManager.AppSettings["AppPassword"];  // replace your App password in App.config file
                client.Authenticate(email, password);
                client.Send(message);
                client.Disconnect(true);
                
            }
        }
        private void ForgotPasswordForm_Load(object sender, EventArgs e)
        {
           
        }

        private void lblback_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void btnSendReset_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Close();
        }
    }
}