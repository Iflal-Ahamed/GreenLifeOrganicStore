using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class CustomerPlaceOrder : Form
    {
        // Store Login Customer UserID
        private int currentUserID;

        // Add to Cart
        private List<CartItem> cart = new List<CartItem>();
        private string connStr = @"Data Source=.;Initial Catalog=dbgreenlife;Integrated Security=True";

        // Review Panel
        private List<Review> currentProductReviews = new List<Review>();
        private int currentReviewIndex = 0;
        private Timer reviewTimer;

        public CustomerPlaceOrder(int userID)
        {
            InitializeComponent();

            // Assign UserID
            currentUserID = userID;

            // Load Products
            LoadProducts();

            // Setup review timer
            reviewTimer = new Timer();
            reviewTimer.Interval = 3000; // 3 seconds
            reviewTimer.Tick += ReviewTimer_Tick;
        }

        //Load Products with discount price
        private void LoadProducts(string keyword = "")
        {
            string query = @"
                SELECT p.ProductID, p.ProductName, p.Category, p.Price,
                       p.Stock,
                       ISNULL(d.DiscountPercent,0) AS DiscountPercent,
                       p.Price - ISNULL(d.DiscountPercent,0)*p.Price/100 AS DiscountedPrice
                FROM tblProduct p
                LEFT JOIN tblDiscounts d
                ON p.ProductID = d.ProductID
                   AND GETDATE() BETWEEN d.StartDate AND d.EndDate
                WHERE p.ProductName LIKE @Keyword 
                   OR p.Category LIKE @Keyword 
                   OR CAST(p.Price AS NVARCHAR) LIKE @Keyword";

            SqlParameter[] parameters = { new SqlParameter("@Keyword", "%" + keyword + "%") };
            DataTable dt = dbHelper.ExecuteQuery(query, parameters);

            dgvProducts.DataSource = dt;

            // Hide DiscountPercent column
            if (dgvProducts.Columns.Contains("DiscountPercent"))
                dgvProducts.Columns["DiscountPercent"].Visible = false;

            // Show DiscountedPrice as "Price" with 2 decimals
            if (dgvProducts.Columns.Contains("DiscountedPrice"))
            {
                dgvProducts.Columns["DiscountedPrice"].HeaderText = "Price";
                dgvProducts.Columns["DiscountedPrice"].DefaultCellStyle.Format = "N2";
            }

            // Hide original Price column
            if (dgvProducts.Columns.Contains("Price"))
                dgvProducts.Columns["Price"].Visible = false;
        }

        //Select Product from Grid
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                //when click a row, its price will show in lblprice
                if (row.Cells["DiscountedPrice"].Value != DBNull.Value)
                {
                    decimal price = Convert.ToDecimal(row.Cells["DiscountedPrice"].Value);
                    lblPrice.Text = price.ToString("N2");
                }
                else
                {
                    lblPrice.Text = "0.00";
                }

                //when click a row, its name will show in lblproduct in review
                lblProductname.Text = dgvProducts.Rows[e.RowIndex].Cells["ProductName"].Value.ToString();

                if (row.Cells["ProductID"].Value != DBNull.Value)
                {
                    int productID = Convert.ToInt32(row.Cells["ProductID"].Value);
                    LoadProductReviews(productID);
                }
            }
        }

        //Quantity Validation & Total Price
        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;

            if (char.IsDigit(e.KeyChar) || e.KeyChar == (char)Keys.Back)
            {
                int qty;
                if (int.TryParse(txtQuantity.Text + e.KeyChar, out qty))
                {
                    if (dgvProducts.CurrentRow != null)
                    {
                        int stock = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Stock"].Value);
                        if (qty > stock)
                        {
                            MessageBox.Show("Please enter a quantity within available stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            e.Handled = true;
                        }
                        else
                        {
                            decimal price = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["DiscountedPrice"].Value);
                            lblTotal.Text = (price * qty).ToString("N2");
                        }
                    }
                }
            }
        }

        //Add Product to Cart
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please Select a Product First!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Enter Quantity!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);
            string productName = dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["DiscountedPrice"].Value);
            int stock = Convert.ToInt32(dgvProducts.CurrentRow.Cells["Stock"].Value);
            int quantity = Convert.ToInt32(txtQuantity.Text);

            if (quantity > stock)
            {
                MessageBox.Show("Please enter a quantity within available stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var existing = cart.FirstOrDefault(c => c.ProductID == productID);
            if (existing != null)
            {
                if (existing.Quantity + quantity > stock)
                {
                    MessageBox.Show("Total Quantity Cannot Exceed Stock!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductID = productID,
                    ProductName = productName,
                    Price = price,
                    Quantity = quantity
                });
            }

            // Decrease stock immediately in grid only
            dgvProducts.CurrentRow.Cells["Stock"].Value = stock - quantity;

            txtQuantity.Clear();
            UpdateCartSummary();
        }

        //Update Cart Summary
        private void UpdateCartSummary()
        {

            lblTotalproducts.Text = cart.Sum(c => c.Quantity).ToString();
            lblTotal.Text = cart.Sum(c => c.Price * c.Quantity).ToString("N2");

            // Bind cart to grid
            dgvCart.DataSource = null;
            dgvCart.DataSource = cart.Select(c => new
            {
                c.ProductID,
                c.ProductName,
                c.Price,
                c.Quantity,
                SubTotal = c.Price * c.Quantity
            }).ToList();

            // Hide ProductID
            if (dgvCart.Columns.Contains("ProductID"))
                dgvCart.Columns["ProductID"].Visible = false;
            // Format columns 
            if (dgvCart.Columns.Contains("Price"))
                dgvCart.Columns["Price"].DefaultCellStyle.Format = "N2";

            if (dgvCart.Columns.Contains("SubTotal"))
                dgvCart.Columns["SubTotal"].DefaultCellStyle.Format = "N2";

            // Auto size columns
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            
            dgvCart.RowHeadersVisible = false;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        //Place Order
        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cart.Count == 0)
            {
                MessageBox.Show("Please add Products to Cart First!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string queryOrder = @"INSERT INTO tblOrders(UserID, Status, TotalAmount)
                                          VALUES(@UserID, 'Pending', @TotalAmount);
                                          SELECT SCOPE_IDENTITY();";
                    SqlCommand cmdOrder = new SqlCommand(queryOrder, conn, transaction);
                    cmdOrder.Parameters.AddWithValue("@UserID", currentUserID);
                    cmdOrder.Parameters.AddWithValue("@TotalAmount", cart.Sum(c => c.Price * c.Quantity));
                    int orderId = Convert.ToInt32(cmdOrder.ExecuteScalar());

                    foreach (var item in cart)
                    {
                        string queryDetail = @"INSERT INTO tblOrderDetails(OrderID, ProductID, Quantity, Price)
                                               VALUES(@OrderID, @ProductID, @Quantity, @Price)";
                        SqlCommand cmdDetail = new SqlCommand(queryDetail, conn, transaction);
                        cmdDetail.Parameters.AddWithValue("@OrderID", orderId);
                        cmdDetail.Parameters.AddWithValue("@ProductID", item.ProductID);
                        cmdDetail.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmdDetail.Parameters.AddWithValue("@Price", item.Price);
                        cmdDetail.ExecuteNonQuery();

                        // Update stock in DB
                        string updateStock = "UPDATE tblProduct SET Stock = Stock - @Quantity WHERE ProductID=@ProductID";
                        SqlCommand cmdStock = new SqlCommand(updateStock, conn, transaction);
                        cmdStock.Parameters.AddWithValue("@Quantity", item.Quantity);
                        cmdStock.Parameters.AddWithValue("@ProductID", item.ProductID);
                        cmdStock.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Order Placed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cart.Clear();
                    UpdateCartSummary();
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error placing order: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        //Clear form and cart
        private void btnClear_Click(object sender, EventArgs e)
        {
            cart.Clear();
            txtQuantity.Clear();
            lblTotal.Text = "0.00";
            lblTotalproducts.Text = "0";
            lblPrice.Text = "0.00";
            txtSearch.Clear();
            LoadProducts();
        }

        //side bar navigation
        private void label2_Click(object sender, EventArgs e)
        {
            new CustomerDashboard(currentUserID).Show();
            this.Hide();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        private void label4_Click(object sender, EventArgs e)
        {
            new CustomerTrackOrder(currentUserID).Show();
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

        private void cbRating_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        // Submit review
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(lblProductname.Text))
            {
                MessageBox.Show("Please Select a Product First!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbRating.SelectedIndex == -1)
            {
                MessageBox.Show("Please Select a Rating!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(rtComment.Text))
            {
                MessageBox.Show("Please Enter a Comment!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"INSERT INTO tblProductReviews(ProductID, UserID, Rating, Comment)
                             VALUES(@ProductID, @UserID, @Rating, @Comment)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    int productID = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductID"].Value);

                    cmd.Parameters.AddWithValue("@ProductID", productID);
                    cmd.Parameters.AddWithValue("@UserID", currentUserID);
                    cmd.Parameters.AddWithValue("@Rating", Convert.ToInt32(cbRating.SelectedItem));
                    cmd.Parameters.AddWithValue("@Comment", rtComment.Text.Trim());

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Review Submitted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear review fields
                    lblProductname.Text = "";
                    cbRating.SelectedIndex = -1;
                    rtComment.Clear();

                    // Refresh reviews immediately
                    LoadProductReviews(productID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting review: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReviewclear_Click(object sender, EventArgs e)
        {
            lblProductname.Text = "";
            cbRating.SelectedIndex = -1;
            rtComment.Clear();
        }

        //Review Panel Methods 
        private void LoadProductReviews(int productID)
        {
            currentProductReviews.Clear();
            currentReviewIndex = 0;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT u.Name AS CustomerName, r.Rating, r.Comment
                                 FROM tblProductReviews r
                                 INNER JOIN tblUser u ON r.UserID = u.UserID
                                 WHERE r.ProductID=@ProductID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ProductID", productID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    currentProductReviews.Add(new Review
                    {
                        CustomerName = reader["CustomerName"].ToString(),
                        Rating = Convert.ToInt32(reader["Rating"]),
                        Comment = reader["Comment"].ToString()
                    });
                }
                conn.Close();
            }

            if (currentProductReviews.Count > 0)
            {
                ShowReview(currentProductReviews[0]);
                reviewTimer.Start();
            }
            else
            {
                ClearReviewPanel();
                reviewTimer.Stop();
            }
        }

        private void ShowReview(Review r)
        {
            lblCustomername.Text = r.CustomerName;
            lblRating.Text = r.Rating + " / 5";
            rtReview.Text = r.Comment;
        }

        private void ClearReviewPanel()
        {
            lblCustomername.Text = "";
            lblRating.Text = "";
            rtReview.Text = "";
        }

        private void ReviewTimer_Tick(object sender, EventArgs e)
        {
            if (currentProductReviews.Count == 0) return;

            currentReviewIndex++;
            if (currentReviewIndex >= currentProductReviews.Count)
                currentReviewIndex = 0;

            ShowReview(currentProductReviews[currentReviewIndex]);
        }

        private void CustomerPlaceOrder_Load(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)       // reomove button in cart
        {
            
                if (dgvCart.CurrentRow == null)
                {
                    MessageBox.Show("Please select an item to remove!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int productID = Convert.ToInt32(dgvCart.CurrentRow.Cells["ProductID"].Value);

                var item = cart.FirstOrDefault(c => c.ProductID == productID);
                if (item != null)
                {
                    // Restore stock in product grid
                    foreach (DataGridViewRow row in dgvProducts.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["ProductID"].Value) == productID)
                        {
                            int stock = Convert.ToInt32(row.Cells["Stock"].Value);
                            row.Cells["Stock"].Value = stock + item.Quantity;
                            break;
                        }
                    }

                    cart.Remove(item);
                    UpdateCartSummary();
                
            }
        }

        private void btnUpdateQty_Click(object sender, EventArgs e)
        {
           
            
                if (dgvCart.CurrentRow == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    MessageBox.Show("Select item and enter quantity!", "Warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int productID = Convert.ToInt32(dgvCart.CurrentRow.Cells["ProductID"].Value);
                int newQty = Convert.ToInt32(txtQuantity.Text);

                var item = cart.FirstOrDefault(c => c.ProductID == productID);
                if (item != null)
                {
                    int difference = newQty - item.Quantity;

                    // Check stock
                    foreach (DataGridViewRow row in dgvProducts.Rows)
                    {
                        if (Convert.ToInt32(row.Cells["ProductID"].Value) == productID)
                        {
                            int stock = Convert.ToInt32(row.Cells["Stock"].Value);

                            if (difference > stock)
                            {
                                MessageBox.Show("Not enough stock!", "Warning",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }

                            row.Cells["Stock"].Value = stock - difference;
                            break;
                        }
                    }

                    item.Quantity = newQty;
                    UpdateCartSummary();
                }
            
        }
    }

    //class cart item
    public class CartItem
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }

    //class review
    public class Review
    {
        public string CustomerName { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
}