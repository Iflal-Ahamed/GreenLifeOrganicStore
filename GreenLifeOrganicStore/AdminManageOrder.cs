using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class ManageOrder : Form
    {
        string connStr = @"Data Source=.;Initial Catalog=dbgreenlife;Integrated Security=True";

        public ManageOrder()
        {
            InitializeComponent();

            // Load Orders
            LoadOrders();

            // Add ComboBox List
            cbOrderstatus.Items.Add("Pending");
            cbOrderstatus.Items.Add("Shipped");
            cbOrderstatus.Items.Add("Delivered");

            dgvOrders.CellFormatting += dgvOrders_CellFormatting;
        }

        //Load Orders 
        private void LoadOrders(string keyword = "")
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
                SELECT 
                    o.OrderID,
                    u.Name AS CustomerName,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status
                FROM tblOrders o
                INNER JOIN tblUser u ON o.UserID = u.UserID
                WHERE 
                    u.Name LIKE @Keyword OR
                    o.Status LIKE @Keyword OR
                    CONVERT(VARCHAR,o.OrderDate,23) LIKE @Keyword";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@Keyword", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrders.DataSource = dt;

                if (dgvOrders.Columns["TotalAmount"] != null)
                    dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Format = "N2"; //(2 decimal places)
                    dgvOrders.Columns["TotalAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

                if (dgvOrders.Columns["Status"] != null)
                    dgvOrders.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }

        //status Color Formatting
        private void dgvOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvOrders.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();

                if (status == "Pending")
                {
                    e.CellStyle.BackColor = Color.Red;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (status == "Shipped")
                {
                    e.CellStyle.BackColor = Color.Blue;
                    e.CellStyle.ForeColor = Color.White;
                }
                else if (status == "Delivered")
                {
                    e.CellStyle.BackColor = Color.Green;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        //search Function
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadOrders(txtSearch.Text.Trim());
        }

        // Load selected order to textboxes
        private void dgvOrders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvOrders.Rows[e.RowIndex];

                txtOrderid.Text = row.Cells["OrderID"].Value.ToString();
                txtName.Text = row.Cells["CustomerName"].Value.ToString();

                if (row.Cells["OrderDate"].Value != DBNull.Value)
                {
                    txtOrderdate.Text = Convert.ToDateTime(
                    row.Cells["OrderDate"].Value).ToString("yyyy-MM-dd");  // convert date format
                }
                else
                {
                    txtOrderdate.Text = "";
                }

                if (row.Cells["TotalAmount"].Value != DBNull.Value)
                {
                    txtPrice.Text = Convert.ToDecimal(
                   row.Cells["TotalAmount"].Value).ToString("N2");  // Format decimal(2 decimal places)
                }
                else
                {
                    txtPrice.Text = "";
                }

                cbOrderstatus.Text = row.Cells["Status"].Value.ToString();  // Set status ComboBox
            }
        }

        //Update order status
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtOrderid.Text))
            {
                MessageBox.Show("Please select an order first.",
                    "Select Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cbOrderstatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a order status.",
                    "Select Status", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string query = "UPDATE tblOrders SET Status=@Status WHERE OrderID=@OrderID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", cbOrderstatus.Text);
                cmd.Parameters.AddWithValue("@OrderID", txtOrderid.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Order status updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadOrders();
                ClearForm();
            }
        }

        //Clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        //Clear form method
        private void ClearForm()
        {
            txtOrderid.Clear();
            txtName.Clear();
            txtOrderdate.Clear();
            txtPrice.Clear();
            cbOrderstatus.SelectedIndex = -1;
            txtSearch.Clear();
        }

        //Side bar Navigation 
        private void label5_Click(object sender, EventArgs e)
        {
            LoadOrders();
        }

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

        private void label4_Click(object sender, EventArgs e)
        {
            new AdminManageCustomer().Show();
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

        private void txtOrderid_TextChanged(object sender, EventArgs e)
        {

        }

        private void ManageOrder_Load(object sender, EventArgs e)
        {

        }
    }
}