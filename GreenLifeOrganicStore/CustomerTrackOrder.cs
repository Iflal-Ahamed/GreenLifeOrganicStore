using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class CustomerTrackOrder : Form
    {
        // Store login UserID
        private int currentUserID;
        private string connStr = @"Data Source=.;Initial Catalog=dbgreenlife;Integrated Security=True";

        public CustomerTrackOrder(int userID)
        {
            InitializeComponent();

            // Assign UserID
            currentUserID = userID;

            // Load order Details
            LoadOrders();

            // Apply status color after binding
            dgvTrack.DataBindingComplete += dgvTrack_DataBindingComplete;
        }

        
        //Load orders
        private void LoadOrders(string keyword = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"
                        SELECT 
                            o.OrderID,
                            o.OrderDate,
                            o.Status,
                            o.TotalAmount
                        FROM tblOrders o
                        WHERE o.UserID=@UserID
                          AND (CAST(o.OrderID AS NVARCHAR) LIKE @Keyword
                               OR CAST(o.TotalAmount AS NVARCHAR) LIKE @Keyword
                               OR o.Status LIKE @Keyword
                               OR CONVERT(VARCHAR,o.OrderDate,23) LIKE @Keyword)
                        ORDER BY o.OrderDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    da.SelectCommand.Parameters.AddWithValue("@UserID", currentUserID);
                    da.SelectCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvTrack.DataSource = dt;

                    if (dgvTrack.Columns["TotalAmount"] != null)
                        dgvTrack.Columns["TotalAmount"].DefaultCellStyle.Format = "0.00";

                    // Total orders and total spent
                    lblTotalorder.Text = "Total Orders: " + dt.Rows.Count;
                    decimal totalSpent = dt.AsEnumerable().Sum(r => r.Field<decimal>("TotalAmount"));
                    lblTotalspent.Text = "Total Spent: Rs. " + totalSpent.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading orders: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Status Color formatting
        private void dgvTrack_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvTrack.Rows)
            {
                string status = row.Cells["Status"].Value?.ToString();
                if (status == "Pending")
                    row.Cells["Status"].Style.BackColor = Color.Yellow;
                else if (status == "Shipped")
                    row.Cells["Status"].Style.BackColor = Color.LightBlue;
                else if (status == "Delivered")
                    row.Cells["Status"].Style.BackColor = Color.LightGreen;
            }
        }

        // Search Orders
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadOrders(txtSearch.Text.Trim());
        }

        //Side bar Navigation
        private void label3_Click(object sender, EventArgs e)
        {
            new CustomerPlaceOrder(currentUserID).Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            new CustomerDashboard(currentUserID).Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            new CustomerProfile(currentUserID).Show();
            this.Hide();
        }

        private void label8_Click(object sender, EventArgs e)
        {
            new LoginForm().Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void CustomerTrackOrder_Load(object sender, EventArgs e)
        {

        }
    }
}