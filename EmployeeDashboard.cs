using System;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Payroll
{
    public partial class EmployeeDashboard : Form
    {
        // 1. Create a variable to store the logged-in user's name
        private string currentUser;
        public EmployeeDashboard(string username)
        {
            InitializeComponent();

            // 3. Save the username and display a custom welcome message!
            currentUser = username;
            this.Text = $"Dashboard - Logged in as: {currentUser}";

        }

        private void LoadEmployeeProfile()
        {
            // Your standard connection string
            string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // We look up the employee in the 'employee1' table by matching their name to the logged-in username
                // (Note: In a real system, you might link the Users table and employee1 table by ID, but since 'emp_test' isn't a real name in employee1 yet, this query might return blank if we don't handle it!)
                string query = "SELECT id, name, department, jobRole FROM employee1 WHERE name = @username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", currentUser);

                    try
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Success! We found their record. Update the UI labels:
                                lblWelcomeHeader.Text = $"Welcome back, {reader["name"].ToString()}!";
                                lblName.Text = reader["name"].ToString();
                                lblEmpId.Text = reader["id"].ToString();
                                lblDepartment.Text = reader["department"].ToString();
                                lblDesignation.Text = reader["jobRole"].ToString();
                            }
                            else
                            {
                                // If 'emp_test' doesn't exist in the employee1 table yet, show a generic message
                                lblWelcomeHeader.Text = $"Welcome, {currentUser} (Profile Data Pending)";
                                lblName.Text = "Not found";
                                lblEmpId.Text = "Not found";
                                lblDepartment.Text = "Not found";
                                lblDesignation.Text = "Not found";
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading profile: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {
            LoadEmployeeProfile();
        }

        private void btnDownloadPayslip_Click(object sender, EventArgs e)
        {
            // 1.Establish Database Connection
    string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // We look up all relevant details for the currently logged-in user
                string query = "SELECT id, name, department, jobRole, joiningdate, salary FROM employee1 WHERE name = @username";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", currentUser);

                    try
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // 2. Extract Data from Database
                                string empName = reader["name"].ToString();
                                string empId = reader["id"].ToString();
                                string designation = reader["jobRole"].ToString();

                                // Safely handle dates
                                string doj = "-";
                                if (DateTime.TryParse(reader["joiningdate"].ToString(), out DateTime joinDate))
                                {
                                    doj = joinDate.ToString("dd-MM-yyyy");
                                }

                                // Parse the base salary for calculations
                                double baseSalary = 0;
                                double.TryParse(reader["salary"].ToString(), out baseSalary);

                                // 3. Perform Salary Calculations (Mirroring Form2 logic)
                                double basic = baseSalary * 0.40;
                                double hra = basic * 0.60;
                                double education = 100;
                                double conveyance = 1600;
                                double fixedAllowance = baseSalary - (basic + hra + education + conveyance);
                                if (fixedAllowance < 0) fixedAllowance = 0; // Prevent negative allowances

                                double grossEarnings = basic + hra + education + conveyance + fixedAllowance;

                                double epf = basic * 0.12;
                                double tds = basic * 0.05;
                                double professionalTax = 300;
                                double esi = basic * 0.0025; // 0.25%

                                double totalDeductions = epf + tds + professionalTax + esi;
                                double netPay = grossEarnings - totalDeductions;

                                // Pay period placeholders
                                string payPeriod = DateTime.Today.ToString("MMMM yyyy");
                                string payDate = DateTime.Today.ToString("dd-MM-yyyy");
                                string salaryMonth = DateTime.Today.ToString("MMMM");

                                // 4. Generate the PDF Document
                                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                                string filePath = Path.Combine(desktopPath, $"{empName}_Payslip_{salaryMonth}.pdf");

                                using (PdfWriter writer = new PdfWriter(filePath))
                                using (PdfDocument pdf = new PdfDocument(writer))
                                using (Document document = new Document(pdf))
                                {
                                    PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                                    PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                                    // --- HEADER ---
                                    Table headerTable = new Table(2).UseAllAvailableWidth();
                                    headerTable.AddCell(new Cell().Add(new Paragraph("INFOSYS PAYROLL").SetFont(boldFont).SetFontSize(18)).SetBorder(Border.NO_BORDER));
                                    headerTable.AddCell(new Cell().Add(new Paragraph($"Payslip for the Month\n{salaryMonth.ToUpper()}").SetFont(boldFont).SetFontSize(12).SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)).SetBorder(Border.NO_BORDER));
                                    document.Add(headerTable);
                                    document.Add(new Paragraph("\n"));

                                    // --- EMPLOYEE SUMMARY ---
                                    document.Add(new Paragraph("EMPLOYEE SUMMARY").SetFont(boldFont).SetFontSize(10).SetFontColor(ColorConstants.GRAY));
                                    Table summaryTable = new Table(2).UseAllAvailableWidth();
                                    summaryTable.SetMarginBottom(20);

                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Employee Name   : {empName}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Employee ID     : {empId}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Designation     : {designation}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Date of Joining : {doj}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Pay Period      : {payPeriod}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Pay Date        : {payDate}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                                    document.Add(summaryTable);

                                    // --- 6-COLUMN ACCOUNTS TABLE ---
                                    Table table = new Table(new float[] { 3, 2, 2, 3, 2, 2 }).UseAllAvailableWidth();
                                    iText.Kernel.Colors.Color headerBg = ColorConstants.LIGHT_GRAY;

                                    table.AddHeaderCell(new Cell().Add(new Paragraph("EARNINGS").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                                    table.AddHeaderCell(new Cell().Add(new Paragraph("AMOUNT").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                                    table.AddHeaderCell(new Cell().Add(new Paragraph("YTD").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                                    table.AddHeaderCell(new Cell().Add(new Paragraph("DEDUCTIONS").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                                    table.AddHeaderCell(new Cell().Add(new Paragraph("AMOUNT").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                                    table.AddHeaderCell(new Cell().Add(new Paragraph("YTD").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));

                                    // ROW 1
                                    table.AddCell(new Cell().Add(new Paragraph("Basic").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(basic.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("EPF Contribution").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(epf.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));

                                    // ROW 2
                                    table.AddCell(new Cell().Add(new Paragraph("House Rent Allowance").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(hra.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("TDS").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(tds.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));

                                    // ROW 3
                                    table.AddCell(new Cell().Add(new Paragraph("Children Education").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(education.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("Professional Tax").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(professionalTax.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));

                                    // ROW 4
                                    table.AddCell(new Cell().Add(new Paragraph("Conveyance Allowance").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(conveyance.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("ESI").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(esi.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));

                                    // ROW 5
                                    table.AddCell(new Cell().Add(new Paragraph("Fixed Allowance").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph(fixedAllowance.ToString("F2")).SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("").SetFont(regularFont).SetFontSize(9))); // Blank
                                    table.AddCell(new Cell().Add(new Paragraph("").SetFont(regularFont).SetFontSize(9)));
                                    table.AddCell(new Cell().Add(new Paragraph("").SetFont(regularFont).SetFontSize(9)));

                                    // --- TABLE FOOTER ---
                                    table.AddCell(new Cell().Add(new Paragraph("Gross Earnings").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    table.AddCell(new Cell().Add(new Paragraph(grossEarnings.ToString("F2")).SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    table.AddCell(new Cell().Add(new Paragraph("Total Deductions").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    table.AddCell(new Cell().Add(new Paragraph(totalDeductions.ToString("F2")).SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                                    document.Add(table);
                                    document.Add(new Paragraph("\n"));

                                    // --- NET PAYABLE HIGHLIGHT BLOCK ---
                                    Table netTable = new Table(2).UseAllAvailableWidth();
                                    netTable.AddCell(new Cell().Add(new Paragraph("TOTAL NET PAYABLE\nGross Earnings - Total Deductions").SetFont(boldFont).SetFontSize(12)).SetBorder(Border.NO_BORDER));
                                    netTable.AddCell(new Cell().Add(new Paragraph("Rs. " + netPay.ToString("F2")).SetFont(boldFont).SetFontSize(16).SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)).SetBorder(Border.NO_BORDER));
                                    document.Add(netTable);

                                    // --- FOOTER DISCLAIMER ---
                                    document.Add(new Paragraph("\n\nThis document has been automatically generated; therefore, a signature is not required.")
                                        .SetFont(regularFont).SetFontSize(8).SetFontColor(ColorConstants.GRAY).SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                                }

                                MessageBox.Show($"Payslip generated successfully!\nSaved to Desktop as: {empName}_Payslip_{salaryMonth}.pdf", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Could not find employee details to generate payslip.", "Data Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database or PDF error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
