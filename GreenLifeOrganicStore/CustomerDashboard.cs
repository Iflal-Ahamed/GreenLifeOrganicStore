using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class CustomerDashboard : Form
    {
        // Store Login Customer UserID
        private int currentUserID;

        public CustomerDashboard(int userID)
        {
            InitializeComponent();

            // Assign UserID
            currentUserID = userID;

            // Load dashboard info
            LoadCustomerInfo();
            LoadDashboardStatus();
        }

        // Load Customer Name
        private void LoadCustomerInfo()
        {
            string query = "SELECT Name FROM tblUser WHERE UserID=@UserID";
            SqlParameter[] parameters =
            {
                new SqlParameter("@UserID", currentUserID)
            };

            object result = dbHelper.ExecuteScalar(query, parameters);
            lblWelcome.Text = result != null ? "Welcome, " + result.ToString() : "Welcome";
        }

        // Load Dashboard Status 
        private void LoadDashboardStatus()
        {
            // Total Orders
            string queryTotalOrders = "SELECT COUNT(*) FROM tblOrders WHERE UserID=@UserID";
            SqlParameter[] paramTotalOrders = { new SqlParameter("@UserID", currentUserID) };
            object totalOrdersObj = dbHelper.ExecuteScalar(queryTotalOrders, paramTotalOrders);
            lblTotalOrder.Text = totalOrdersObj != null ? totalOrdersObj.ToString() : "0";

            // Pending + Shipped Orders = Incomplete Orders
            string queryPending = @"SELECT COUNT(*) 
                                    FROM tblOrders 
                                    WHERE UserID=@UserID 
                                    AND Status IN ('Pending','Shipped')";
            SqlParameter[] paramPending = { new SqlParameter("@UserID", currentUserID) };
            object pendingObj = dbHelper.ExecuteScalar(queryPending, paramPending);
            lblIncompleteOrder.Text = pendingObj != null ? pendingObj.ToString() : "0";

            // Total Money Spent
            string queryMoney = @"SELECT ISNULL(SUM(TotalAmount),0) 
                                  FROM tblOrders 
                                  WHERE UserID=@UserID";
            SqlParameter[] paramMoney = { new SqlParameter("@UserID", currentUserID) };
            object moneyObj = dbHelper.ExecuteScalar(queryMoney, paramMoney);
            lblMoney.Text = moneyObj != null ? Convert.ToDecimal(moneyObj).ToString("N2") : "0.00";
        }

        // Side bar navigations 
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
        
        private void label7_Click(object sender, EventArgs e)
        {
           
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void CustomerDashboard_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            new CustomerProfile(currentUserID).Show();
            this.Hide();
        }
    }
}