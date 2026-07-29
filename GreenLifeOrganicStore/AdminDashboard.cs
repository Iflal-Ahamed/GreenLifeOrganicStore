using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace GreenLifeOrganicStore
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();

            // Load overview cards (top summary values)
            LoadOverview();

            // Setup chart
            SetupCharts();

            // Load dashboard contents
            LoadMonthlySales();
            LoadOrderStatus();
            LoadLowStock();
        }

        //Charts setting up
        private void SetupCharts()
        {
            // Monthly Sales Chart
            MonthlySales.Series.Clear();  // Remove old series
            MonthlySales.Titles.Clear();  // Remove old Titles
            MonthlySales.Titles.Add("Monthly Sales Overview");  // Add new title

            Series salesSeries = new Series("Sales");  // Create new series
            salesSeries.ChartType = SeriesChartType.Column; // Column  chart
            salesSeries.IsValueShownAsLabel = true;  // Show values on bars
            MonthlySales.Series.Add(salesSeries);   // add series to chart
            //Axis labels
            MonthlySales.ChartAreas[0].AxisX.Title = "Month";
            MonthlySales.ChartAreas[0].AxisY.Title = "Total Sales";
            MonthlySales.ChartAreas[0].AxisX.Interval = 1;  // Show all months


            // Order Status Chart
            OrderStatus.Series.Clear();
            OrderStatus.Titles.Clear();
            OrderStatus.Titles.Add("Overall Order Status");

            Series statusSeries = new Series("Status");
            statusSeries.ChartType = SeriesChartType.Pie;  // Show values on pie chart
            statusSeries.IsValueShownAsLabel = true;
            OrderStatus.Series.Add(statusSeries);


            // Low Stock Chart
            LowStock.Series.Clear();
            LowStock.Titles.Clear();
            LowStock.Titles.Add("Low Stock Products");

            Series stockSeries = new Series("Stock");
            stockSeries.ChartType = SeriesChartType.Bar;  // Horizontal bar chart
            stockSeries.IsValueShownAsLabel = true;
            LowStock.Series.Add(stockSeries);

            LowStock.ChartAreas[0].AxisX.Title = "Product";
            LowStock.ChartAreas[0].AxisY.Title = "Stock Quantity";
        }

        //Monthly Sales Data
        private void LoadMonthlySales()
        {
            string query = @"
                SELECT 
                    DATENAME(MONTH, OrderDate) AS MonthName, 
                    MONTH(OrderDate) AS MonthNumber,
                    SUM(TotalAmount) AS TotalSales
                    FROM tblOrders
                    GROUP BY DATENAME(MONTH, OrderDate), MONTH(OrderDate)
                    ORDER BY MonthNumber";

            DataTable dt = dbHelper.ExecuteQuery(query, null);

            MonthlySales.Series["Sales"].Points.Clear();   // Clear previous chart data
            // add data into chart using loop
            foreach (DataRow row in dt.Rows)
            {
                MonthlySales.Series["Sales"].Points.AddXY(
                    row["MonthName"].ToString(),  // x axis
                    Convert.ToDecimal(row["TotalSales"])  // y axiss
                );
            }
        }

        //Order Status Data
        private void LoadOrderStatus()
        { //  count orders by status
            string query = @"
                SELECT Status, COUNT(*) AS Total
                FROM tblOrders
                GROUP BY Status";

            DataTable dt = dbHelper.ExecuteQuery(query, null);

            OrderStatus.Series["Status"].Points.Clear();
            // Add data into pie chart using loop
            foreach (DataRow row in dt.Rows)
            {
                OrderStatus.Series["Status"].Points.AddXY(
                    row["Status"].ToString(),
                    Convert.ToInt32(row["Total"])
                );
            }
        }

        //Low Stock_Data 
        private void LoadLowStock()
        {
            //to get products with low stock (below 5)
            string query = @"
                SELECT ProductName, Stock
                FROM tblProduct
                WHERE Stock < 5";

            DataTable dt = dbHelper.ExecuteQuery(query, null);

            LowStock.Series["Stock"].Points.Clear();

            foreach (DataRow row in dt.Rows)
            {
                LowStock.Series["Stock"].Points.AddXY(
                    row["ProductName"].ToString(),
                    Convert.ToInt32(row["Stock"])
                );
            }
        }


        private void LoadOverview()
        {
            // Total Sales Amount
            object totalSales = dbHelper.ExecuteScalar("SELECT ISNULL(SUM(TotalAmount),0) FROM tblOrders", null);
            lblTotalSales.Text = totalSales != null ? Convert.ToDecimal(totalSales).ToString("N2") : "0.00";

            // Total Products Count
            object totalProducts = dbHelper.ExecuteScalar("SELECT ISNULL(SUM(Stock),0) FROM tblProduct", null);
            lblTotalProduct.Text = totalProducts != null ? totalProducts.ToString() : "0";

            // Count Of Active Orders
            object activeOrders = dbHelper.ExecuteScalar("SELECT COUNT(*) FROM tblOrders WHERE Status IN ('Pending','Shipped')", null);
            lblActiveOrder.Text = activeOrders != null ? activeOrders.ToString() : "0";
        }

        //Load Charts
        private void label2_Click(object sender, EventArgs e)
        {
            LoadOverview();
            LoadMonthlySales();
            LoadOrderStatus();
            LoadLowStock();
        }

        // Side Bar Navigation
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

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {

        }
    }
}