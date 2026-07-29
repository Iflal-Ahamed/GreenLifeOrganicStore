using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLifeOrganicStore
{
    public partial class AdminManageProducts : Form
    {
        public AdminManageProducts()
        {
            InitializeComponent();

            // Load Products
            LoadProducts();
        }

        //Load Products on data grid view
        private void LoadProducts()
        {
            string query = @"
                SELECT p.ProductID, p.ProductName, p.Category, p.Price, p.Stock, p.Supplier,
                       d.DiscountPercent, d.StartDate AS DiscountStartDate, d.EndDate AS  DiscountEndDate,
                       CASE 
                           WHEN d.DiscountPercent IS NOT NULL AND d.DiscountPercent > 0 
                           THEN ROUND(p.Price - (p.Price * d.DiscountPercent / 100), 2)
                           ELSE NULL
                       END AS DiscountedPrice
                FROM tblProduct p
                LEFT JOIN tblDiscounts d ON p.ProductID = d.ProductID";

            DataTable dt = dbHelper.ExecuteQuery(query, null);
            dgvProducts.DataSource = dt;

            txtProductID.Clear();
            dgvProducts.Columns["ProductID"].Visible = false;

            if (dgvProducts.Columns.Contains("DiscountPercent"))
            {
                dgvProducts.Columns["DiscountPercent"].DefaultCellStyle.Format = "0.##\\%";
            }
            if (dgvProducts.Columns.Contains("DiscountedPrice"))
            {
                dgvProducts.Columns["DiscountedPrice"].DefaultCellStyle.Format = "0.00";
            }
        }

        //Add Product
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            if (!ValidateProductFields()) return;

            string query = @"INSERT INTO tblProduct(ProductName, Category, Price, Stock, Supplier)
                             VALUES(@ProductName, @Category, @Price, @Stock, @Supplier)";

            SqlParameter[] parameters = {
                new SqlParameter("@ProductName", txtProductName.Text.Trim()),
                new SqlParameter("@Category", txtCategory.Text.Trim()),
                new SqlParameter("@Price", Convert.ToDecimal(txtPrice.Text.Trim())),
                new SqlParameter("@Stock", Convert.ToInt32(txtStock.Text.Trim())),
                new SqlParameter("@Supplier", txtSupplier.Text.Trim())
            };

            if (dbHelper.ExecuteNonQuery(query, parameters))
            {
                // Get last inserted ProductID
                int productID = Convert.ToInt32(dbHelper.ExecuteScalar("SELECT TOP 1 ProductID FROM tblProduct ORDER BY ProductID DESC", null));
                
                // If discount entered
                if (decimal.TryParse(txtDiscount.Text.Trim(), out decimal discountPercent) && discountPercent > 0)
                {
                    // Insert discount
                    string queryDiscount = @"INSERT INTO tblDiscounts(ProductID, DiscountPercent, StartDate, EndDate)
                                             VALUES(@ProductID, @DiscountPercent, @StartDate, @EndDate)";
                    SqlParameter[] discountParams = {
                        new SqlParameter("@ProductID", productID),
                        new SqlParameter("@DiscountPercent", discountPercent),
                        new SqlParameter("@StartDate", DateTime.Now),
                        new SqlParameter("@EndDate", dtEndDate.Value.Date)
                    };
                    dbHelper.ExecuteNonQuery(queryDiscount, discountParams);
                }

                MessageBox.Show("Product Added Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProducts();
            }
        }

        //Update Product
        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Text))
            {
                MessageBox.Show("Select a Product to Update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateProductFields()) return;

            string query = @"UPDATE tblProduct
                             SET ProductName=@ProductName, Category=@Category, Price=@Price, Stock=@Stock, Supplier=@Supplier
                             WHERE ProductID=@ProductID";

            SqlParameter[] parameters = {
                new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text.Trim())),
                new SqlParameter("@ProductName", txtProductName.Text.Trim()),
                new SqlParameter("@Category", txtCategory.Text.Trim()),
                new SqlParameter("@Price", Convert.ToDecimal(txtPrice.Text.Trim())),
                new SqlParameter("@Stock", Convert.ToInt32(txtStock.Text.Trim())),
                new SqlParameter("@Supplier", txtSupplier.Text.Trim())
            };

            if (dbHelper.ExecuteNonQuery(query, parameters))
            {
                decimal discountPercent = 0;
                decimal.TryParse(txtDiscount.Text.Trim(), out discountPercent);

                // If discount removed → delete discount
                if (discountPercent <= 0)
                {
                    string queryDeleteDiscount = "DELETE FROM tblDiscounts WHERE ProductID=@ProductID";
                    dbHelper.ExecuteNonQuery(queryDeleteDiscount, new SqlParameter[] {
                        new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text))
                    });
                }
                else
                {
                    // Check if discount already exists
                    int count = Convert.ToInt32(dbHelper.ExecuteScalar(
                        "SELECT COUNT(*) FROM tblDiscounts WHERE ProductID=@ProductID",
                        new SqlParameter[] { new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text)) }
                    ));

                    // Update existing discount
                    if (count > 0)
                    {
                        string queryUpdateDiscount = @"UPDATE tblDiscounts
                                                       SET DiscountPercent=@DiscountPercent, StartDate=@StartDate, EndDate=@EndDate
                                                       WHERE ProductID=@ProductID";
                        SqlParameter[] updateDiscountParams = {
                            new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text)),
                            new SqlParameter("@DiscountPercent", discountPercent),
                            new SqlParameter("@StartDate", DateTime.Now),
                            new SqlParameter("@EndDate", dtEndDate.Value.Date)
                        };
                        dbHelper.ExecuteNonQuery(queryUpdateDiscount, updateDiscountParams);
                    }
                    else
                    {    // insert new discount
                        string queryInsertDiscount = @"INSERT INTO tblDiscounts(ProductID, DiscountPercent, StartDate, EndDate)
                                                       VALUES(@ProductID, @DiscountPercent, @StartDate, @EndDate)";
                        SqlParameter[] insertDiscountParams = {
                            new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text)),
                            new SqlParameter("@DiscountPercent", discountPercent),
                            new SqlParameter("@StartDate", DateTime.Now),
                            new SqlParameter("@EndDate", dtEndDate.Value.Date)
                        };
                        dbHelper.ExecuteNonQuery(queryInsertDiscount, insertDiscountParams);
                    }
                }

                MessageBox.Show("Product Updated Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProducts();
            }
        }

        //Delete Product
        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProductID.Text))
            {
                MessageBox.Show("Select a Product to Delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                 "Are you sure you want to delete this product?",
                   "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {

                string query = "DELETE FROM tblProduct WHERE ProductID=@ProductID";
                dbHelper.ExecuteNonQuery(query, new SqlParameter[] { new SqlParameter("@ProductID", Convert.ToInt32(txtProductID.Text)) });

                MessageBox.Show("Product Deleted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadProducts();
            }

            else
            {
                MessageBox.Show("Delete operation cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        
        //Clear Fields
        private void btnClear_Click(object sender, EventArgs e) => ClearFields();

        private void ClearFields()
        {
            txtProductID.Clear();
            txtProductName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtSupplier.Clear();
            txtDiscount.Clear();
            txtSearch.Clear();
            dtEndDate.Value = DateTime.Now;

            btnAddProduct.Enabled = true;
        }

        //Search Products
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string query = @"
                SELECT p.ProductID, p.ProductName, p.Category, p.Price, p.Stock, p.Supplier,
                       d.DiscountPercent, d.StartDate AS DiscountStartDate, d.EndDate AS DiscountEndDate,
                       CASE 
                           WHEN d.DiscountPercent IS NOT NULL AND d.DiscountPercent > 0 
                           THEN ROUND(p.Price - (p.Price * d.DiscountPercent / 100), 2)
                           ELSE NULL
                       END AS DiscountedPrice
                FROM tblProduct p
                LEFT JOIN tblDiscounts d ON p.ProductID = d.ProductID
                WHERE p.ProductName LIKE @Keyword OR p.Category LIKE @Keyword OR p.Supplier LIKE @Keyword
                      OR p.Price LIKE @Keyword OR p.Stock LIKE @Keyword";

            DataTable dt = dbHelper.ExecuteQuery(query, new SqlParameter[] { new SqlParameter("@Keyword", "%" + keyword + "%") });
            dgvProducts.DataSource = dt;

            if (dgvProducts.Columns.Contains("DiscountPercent"))
                dgvProducts.Columns["DiscountPercent"].DefaultCellStyle.Format = "0.##\\%";
            if (dgvProducts.Columns.Contains("DiscountedPrice"))
                dgvProducts.Columns["DiscountedPrice"].DefaultCellStyle.Format = "0.00";
        }

        //Load Selected Row to TextBoxes
        private void dgvProducts_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            txtProductID.Text = row.Cells["ProductID"].Value.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value.ToString();
            txtCategory.Text = row.Cells["Category"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();
            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();

            btnAddProduct.Enabled = false;

            txtDiscount.Clear();
            dtEndDate.Value = DateTime.Now;

            if (row.Cells["DiscountPercent"].Value != DBNull.Value)
                txtDiscount.Text = row.Cells["DiscountPercent"].Value + "%";
            if (row.Cells["DiscountEndDate"].Value != DBNull.Value)
                dtEndDate.Value = Convert.ToDateTime(row.Cells["DiscountEndDate"].Value);
        }

        //Fields Validation
        private bool ValidateProductFields()
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text)) { 
                MessageBox.Show("Enter Product Name.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtProductName.Focus(); 
                return false; }

            if (string.IsNullOrWhiteSpace(txtCategory.Text)) { 
                MessageBox.Show("Enter Category.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtCategory.Focus(); 
                return false; }

            if (string.IsNullOrWhiteSpace(txtPrice.Text)) { 
                MessageBox.Show("Enter Price.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtPrice.Focus(); 
                return false; }

            if (!decimal.TryParse(txtPrice.Text, out _)) { 
                MessageBox.Show("Price Must be a Number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtPrice.Focus(); 
                return false; }

            if (string.IsNullOrWhiteSpace(txtStock.Text)) { 
                MessageBox.Show("Enter Stock.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtStock.Focus(); 
                return false; }

            if (!int.TryParse(txtStock.Text, out _)) { 
                MessageBox.Show("Stock must be a Whole Number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtStock.Focus(); 
                return false; }

            if (string.IsNullOrWhiteSpace(txtSupplier.Text)) { 
                MessageBox.Show("Enter Supplier.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning); 
                txtSupplier.Focus(); 
                return false; }

            return true;
        }

        //Numeric value Validation
        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains(".")) e.Handled = true;
        }

        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar)) e.Handled = true;
        }

        private void txtDiscount_KeyPress_1(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.') e.Handled = true;
            if (e.KeyChar == '.' && (sender as TextBox).Text.Contains(".")) e.Handled = true;
        }

        private void label3_Click(object sender, EventArgs e) => LoadProducts();


        // Side Bar Navigation
        private void label4_Click(object sender, EventArgs e)
        {
            new AdminManageCustomer().Show();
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

        private void label1_Click(object sender, EventArgs e)
        {
            new AdminDashboard().Show();
            this.Hide();
        }
    }
}