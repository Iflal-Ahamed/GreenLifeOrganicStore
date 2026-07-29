using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace GreenLifeOrganicStore

{
    public partial class AdminReport : Form
    {
        string connStr = @"Data Source=.;Initial Catalog=dbgreenlife;Integrated Security=True";

        public AdminReport()
        {
            InitializeComponent();
        }

        //Load report
        private void LoadSelectedReport()
        {
            string selectedReport = cmbReportType.SelectedItem.ToString();

            switch (selectedReport)
            {
                case "Sales Report":
                    LoadSalesReport();
                    break;

                case "Stock Report":
                    LoadStockReport();
                    break;

                case "Customer Order History":
                    LoadCustomerReport();
                    break;
            }
        }
        private void LoadSalesReport()
        {
            try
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
                WHERE o.OrderDate BETWEEN @from AND @to";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@to", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvReport.DataSource = dt;

                    lblTotalorder.Text = "Total Orders : " + dt.Rows.Count;

                    decimal totalSales = 0;
                    foreach (DataRow row in dt.Rows)
                        totalSales += Convert.ToDecimal(row["TotalAmount"]);

                    lblTotalsales.Text = "Total Sales : Rs. " + totalSales.ToString("0.00");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadStockReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"
                SELECT 
                    ProductName,
                    Category,
                    Price,
                Stock,Supplier
                FROM tblProduct";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvReport.DataSource = dt;

                    lblTotalorder.Text = "Total Products : " + dt.Rows.Count;
                    lblTotalsales.Text = "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void LoadCustomerReport()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = @"
                SELECT 
                    u.Name,
                    o.OrderID,
                    o.OrderDate,
                    o.TotalAmount,
                    o.Status
                FROM tblOrders o
                INNER JOIN tblUser u ON o.UserID = u.UserID
                WHERE o.OrderDate BETWEEN @from AND @to
                ORDER BY u.Name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                    cmd.Parameters.AddWithValue("@to", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvReport.DataSource = dt;

                    
                    lblTotalsales.Text = "";
                    lblTotalorder.Text = "Total Records : " + dt.Rows.Count;
                    dgvReport.Visible = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        // pdf export
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (txtReport.Text.Trim() == "")
            {
                MessageBox.Show("Enter report name", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvReport.Rows.Count == 0)
            {
                MessageBox.Show("No data to export", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    FileName = txtReport.Text + ".pdf",
                    Filter = "PDF Files (*.pdf)|*.pdf"
                };

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    Document doc = new Document(PageSize.A4, 20f, 20f, 30f, 30f);
                    PdfWriter.GetInstance(doc, new FileStream(sfd.FileName, FileMode.Create));
                    doc.Open();

                    // Title
                    Font titleFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 18, BaseColor.BLACK);
                    string reportTitle = cmbReportType.SelectedItem.ToString();

                    Paragraph title = new Paragraph("GreenLife Organic Store - " + reportTitle, titleFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingAfter = 20f
                    };
                    doc.Add(title);

                    // Date Range

                    if(cmbReportType.SelectedIndex == 1)
                    {
                        Font dateFont = FontFactory.GetFont(FontFactory.TIMES, 12, BaseColor.BLACK);
                        Paragraph dateRange = new Paragraph($"Date {dtTo.Value:yyyy-MM-dd}", dateFont)
                        {
                            Alignment = Element.ALIGN_CENTER,
                            SpacingAfter = 15f
                        };
                        doc.Add(dateRange);
                    }
                    else { 
                    Font dateFont = FontFactory.GetFont(FontFactory.TIMES, 12, BaseColor.BLACK);
                    Paragraph dateRange = new Paragraph($"Period - From: {dtFrom.Value:yyyy-MM-dd}    to: {dtTo.Value:yyyy-MM-dd}", dateFont)
                    {
                        Alignment = Element.ALIGN_CENTER,
                        SpacingAfter = 15f
                    };
                    doc.Add(dateRange);
                     }
                    // Table
                    PdfPTable table = new PdfPTable(dgvReport.Columns.Count)
                    {
                        WidthPercentage = 100,
                        SpacingBefore = 10f,
                        SpacingAfter = 20f
                    };

                    // Header row
                    Font headerFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12, BaseColor.WHITE);
                    BaseColor headerBgColor = BaseColor.BLACK;

                    foreach (DataGridViewColumn col in dgvReport.Columns)
                    {
                        PdfPCell cell = new PdfPCell(new Phrase(col.HeaderText, headerFont))
                        {
                            BackgroundColor = headerBgColor,
                            HorizontalAlignment = Element.ALIGN_CENTER,
                            Padding = 5
                        };
                        table.AddCell(cell);
                    }

                    // Data rows
                    Font dataFont = FontFactory.GetFont(FontFactory.HELVETICA, 11, BaseColor.BLACK);

                    foreach (DataGridViewRow row in dgvReport.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                PdfPCell pdfCell = new PdfPCell(new Phrase(cell.Value?.ToString(), dataFont))
                                {
                                    Padding = 5
                                };

                                // Align total amount values to right side
                                if (cell.OwningColumn.HeaderText.Contains("TotalAmount"))
                                    pdfCell.HorizontalAlignment = Element.ALIGN_RIGHT;

                                // Align status values to center
                                else if(cell.OwningColumn.HeaderText == "Status")
                                    pdfCell.HorizontalAlignment = Element.ALIGN_CENTER;

                                else
                                    pdfCell.HorizontalAlignment = Element.ALIGN_LEFT;

                                // Color Status fonts
                                if (cell.OwningColumn.HeaderText == "Status")
                                {
                                    string status = cell.Value?.ToString() ?? "";
                                    
                                    switch (status)
                                    {
                                        case "Pending":
                                            pdfCell.BackgroundColor = BaseColor.LIGHT_GRAY;
                                            break;
                                        case "Shipped":
                                            pdfCell.BackgroundColor = BaseColor.GRAY;
                                            break;
                                        case "Delivered":
                                            pdfCell.BackgroundColor = BaseColor.WHITE;
                                            break;
                                    }
                                }

                                table.AddCell(pdfCell);
                            }
                        }
                    }

                    doc.Add(table);

                    // Total
                    if (cmbReportType.SelectedIndex == 0)
                    {
                        Font TotalFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12, BaseColor.BLACK);
                        Paragraph total = new Paragraph($"{lblTotalorder.Text}   |   {lblTotalsales.Text}", TotalFont)
                        {
                            Alignment = Element.ALIGN_RIGHT
                        };
                        doc.Add(total);

                        doc.Close();
                    }
                    else
                    {
                        Font TotalFont = FontFactory.GetFont(FontFactory.TIMES_BOLD, 12, BaseColor.BLACK);
                        Paragraph total = new Paragraph($"{lblTotalorder.Text}", TotalFont)
                        {
                            Alignment = Element.ALIGN_RIGHT
                        };
                        doc.Add(total);

                        doc.Close();
                    }

                    MessageBox.Show("PDF exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtReport.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Export error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Changing the date 
        private void dtFrom_ValueChanged_1(object sender, EventArgs e) => LoadSelectedReport();
        private void dtTo_ValueChanged(object sender, EventArgs e) => LoadSelectedReport();

        //clear button
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtReport.Clear();
            dgvReport.DataSource = null;
            lblTotalorder.Text = "Total Orders : 0";
            lblTotalsales.Text = "Total Sales : Rs. 0.00";
        }

        //Side Bar Navigations 
        private void label2_Click(object sender, EventArgs e) 
        { 
            new AdminDashboard().Show(); this.Hide(); 
        }

        private void label3_Click(object sender, EventArgs e) 
        { 
            new AdminManageProducts().Show(); this.Hide(); 
        }

        private void label4_Click(object sender, EventArgs e) 
        { 
            new AdminManageCustomer().Show(); this.Hide(); 
        }

        private void label5_Click(object sender, EventArgs e) 
        { 
            new ManageOrder().Show(); this.Hide(); 
        }

        private void label7_Click(object sender, EventArgs e) 
        { 
            new LoginForm().Show(); this.Hide(); 
        }

        private void AdminReport_Load(object sender, EventArgs e)

        {
            //dgvReport.Visible = false;

            cmbReportType.Items.Add("Sales Report");
                cmbReportType.Items.Add("Stock Report");
                cmbReportType.Items.Add("Customer Order History");

                cmbReportType.SelectedIndex = 0; // default
            
        }

        private void cmbReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cmbReportType.SelectedIndex == 1)
            {
                dtFrom.Visible = false;
                dtTo.Visible=false;
                lblfrom.Visible = false;
                lblto.Visible=false;

            }
            else
            {
                dtFrom.Visible = true;
                dtTo.Visible = true;
                lblfrom.Visible = true;
                lblto.Visible = true;
            }
                LoadSelectedReport();
            
        }
    }
}