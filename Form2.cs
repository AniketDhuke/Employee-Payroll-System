using iText.IO.Font.Constants;
using iText.Kernel.Font;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;
using iText.Kernel.Colors;
using iText.Layout.Borders;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextElement = iText.Layout.Element; // We create an alias here


namespace Payroll
{
    public partial class Form2 : Form
    {


        public Form2()
        {
            InitializeComponent();
        }


        public Form2(double paidDays, double workingDays)
        {
            InitializeComponent();

            // Set values in Form2 controls

            //textBox15.Text = paidDays.ToString();
            //textBox13.Text = workingDays.ToString();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT name FROM employee1", con);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    comboBox1.Items.Add(reader["name"].ToString());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
        }



        private void label20_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        // gross earinings button
        private void button1_Click(object sender, EventArgs e)
        {


            calculateallowances();
            //ytdearningscalculate();
            try
            {
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid integers in both textboxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        //calculate earnings and ytds
        private void calculateallowances()
        {
            double num = double.Parse(textBox40.Text);//read salary

            double basic = num / 100 * 40;
            textBox6.Text = basic.ToString("F2");

            double rent = (basic / 100) * 60;
            textBox7.Text = rent.ToString("F2");

            double education = 100;
            textBox8.Text = education.ToString("F2");

            double conveyance = 1600;
            textBox9.Text = conveyance.ToString("F2");

            double special = num - (basic + rent + education + conveyance);
            textBox10.Text = special.ToString("F2");

            double sum1 = basic + rent + education + conveyance + special;
            textBox11.Text = sum1.ToString("F2");
            textBox12.Text = sum1.ToString("F2");


            //to calculate ytd earinings
            double totalMonths = double.Parse(textBox38.Text);
            double m = totalMonths;

            //calculate 
            double ytd1 = m * basic;
            double ytd2 = m * rent;
            double ytd3 = m * education;
            double ytd4 = m * conveyance;
            double ytd5 = m * special;

            //print values
            textBox28.Text = ytd1.ToString("F2");
            textBox27.Text = ytd2.ToString("F2");
            textBox24.Text = ytd3.ToString("F2");
            textBox25.Text = ytd4.ToString("F2");
            textBox26.Text = ytd5.ToString("F2");

            double sum = ytd1 + ytd2 + ytd3 + ytd4 + ytd5;
            textBox34.Text = sum.ToString("F2");

        }


        //name combobox code to fetch other values
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedName = comboBox1.SelectedItem.ToString();
            string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("SELECT * FROM employee1 WHERE name = @name", con);
            cmd.Parameters.AddWithValue("@name", selectedName);

            DateTime payDate = DateTime.Today;

            textBox4.Text = payDate.ToString("dd-MM-yyyy");


            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox1.Text = reader["id"].ToString();
                    textBox40.Text = reader["salary"].ToString();
                    textBox3.Text = reader["jobRole"].ToString();
                    DateTime joiningDate = Convert.ToDateTime(reader["joiningdate"]);
                    textBox5.Text = joiningDate.ToString("dd-MM-yyyy");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            //code 12-06-25 21:46 starts here to fetch records 
            string empId = textBox1.Text.Trim();
            string empName = comboBox1.SelectedItem.ToString();
            string key = $"{empId}_{empName}";

            if (Form3.AttendanceSummary.ContainsKey(key))
            {
                var result = Form3.AttendanceSummary[key];
                textBox13.Text = result.WorkingDays.ToString();
                textBox15.Text = result.OffDays.ToString();
            }
            else
            {
                textBox13.Text = "N/A";
                textBox15.Text = "N/A";
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void label22_Click(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        //deductions button
        private void button2_Click(object sender, EventArgs e)
        {
            deductionscalculate();
            //try
            //{

            //}
            //catch (FormatException)
            //{
            //    MessageBox.Show("Please enter valid integers in both textboxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}   
        }

        private void deductionscalculate()
        {
            double off = double.Parse(textBox39.Text);
            double basic2 = double.Parse(textBox6.Text);
            double pf = (basic2 / 100) * 12;
            textBox21.Text = pf.ToString("F2");
            double tax = (basic2 / 100) * 5;
            textBox20.Text = tax.ToString("F2");
            double pt = 300;
            textBox19.Text = pt.ToString("F2");
            double esi = (basic2 / 100) * 0.25;
            textBox18.Text = esi.ToString("F2");

            // Calculate sum of monthly earnings
            double sum = pf + tax + pt + esi + off;

            //ytd deductions calculation
            double months = int.Parse(textBox38.Text);
            double ytd1 = pf * months;
            double ytd2 = tax * months;
            double ytd3 = pt * months;
            double ytd4 = esi * months;

            //display ytd deductions
            textBox32.Text = ytd1.ToString("F2");
            textBox31.Text = ytd2.ToString("F2");
            textBox30.Text = ytd3.ToString("F2");
            textBox29.Text = ytd4.ToString("F2");

            // Calculate sum of ytd earnings
            double sum2 = ytd1 + ytd2 + ytd3 + ytd4;

            // Display sum in result textbox
            textBox22.Text = sum.ToString("F2");
            textBox33.Text = sum2.ToString("F2");
        }

        //net pay for the month button
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Read integer values from textboxes
                double num1 = double.Parse(textBox11.Text);
                double num2 = double.Parse(textBox22.Text);

                // Calculate net pay for month
                double sub = num1 - num2;

                // Display difference in result textbox
                textBox35.Text = sub.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid integers in both textboxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        //per day button
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                // Read integer values from textboxes
                double num1 = double.Parse(textBox12.Text);
                double num2 = double.Parse(textBox13.Text);

                // Calculate sum of monthly earnings
                double div = num1 / num2;

                // Display sum in result textbox
                textBox14.Text = div.ToString("F2");
                textBox17.Text = div.ToString("F2");
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid integers in both textboxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //off salary button
        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                // Read integer values from textboxes
                double num1 = double.Parse(textBox17.Text);
                double num2 = double.Parse(textBox15.Text);

                // Calculate sum of monthly earnings
                double mul = num1 * num2;


                // Display sum in result textbox
                textBox16.Text = mul.ToString("F2");
                textBox39.Text = mul.ToString("F2");
                //textBox6.Text = mul.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid integers in both textboxes.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void textBox38_TextChanged(object sender, EventArgs e)
        {

        }

        //YTD button
        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime joiningDate;
                if (!DateTime.TryParse(textBox5.Text, out joiningDate))
                {
                    MessageBox.Show("Invalid joining date.");
                    return;
                }


                DateTime payDate = DateTime.Today;

                int ytdYear = (payDate.Month >= 4) ? payDate.Year : payDate.Year - 1;
                DateTime ytdStart = new DateTime(ytdYear, 4, 1);

                // Compare only the date part, ignore time
                DateTime startDate = (joiningDate.Date > ytdStart.Date) ? joiningDate.Date : ytdStart.Date;

                int totalMonths = (payDate.Year - startDate.Year) * 12 + (payDate.Month - startDate.Month);
                if (totalMonths < 0) totalMonths = 0;

                textBox36.Text = payDate.ToString("dd-MM-yyyy");
                textBox37.Text = startDate.ToString("dd-MM-yyyy");
                textBox38.Text = totalMonths.ToString();




                //DateTime joiningDate = DateTime.Parse(textBox4.Text);

                //DateTime payDate = DateTime.Today; // or your given pay date


                //// Step 1: Find start of financial year (YTD date)
                //int ytdYear = (payDate.Month >= 4) ? payDate.Year : payDate.Year - 1;
                //DateTime ytdStart
                //    = new DateTime(ytdYear, 4, 1);

                //// Step 2: Actual start date = later of YTD or Joining Date
                //DateTime startDate = (joiningDate > ytdStart) ? joiningDate : ytdStart;

                //// Step 3: Calculate total months between startDate and payDate
                //int totalMonths = (payDate.Year - startDate.Year) * 12 + (payDate.Month - startDate.Month);

                //// Optional: if payDate is before startDate, force 0
                //if (totalMonths < 0) totalMonths = 0;

                //textBox36.Text = payDate.ToString("dd-MM-yyyy");
                //textBox37.Text = startDate.ToString();
                //textBox38.Text = totalMonths.ToString();








                //DateTime startdate = new DateTime(2025, 4, 1);
                //DateTime paydate = new DateTime(2025, 6, 2);
                ////accept the dates
                //startdate = DateTime.Parse(textBox37.Text);
                //paydate = DateTime.Parse(textBox36.Text);

                //// Calculate number of months from start date to end date
                ////TimeSpan difference = date2 - date1;

                //int totalMonths = (paydate.Year - startdate.Year) * 12 + (paydate.Month - startdate.Month);
                //textBox38.Text = $"{totalMonths}";


            }
            catch (FormatException)
            {

                MessageBox.Show("Please enter valid dates in yyyy-MM-dd format.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        //calculate ytd earnings
        private void ytdearningscalculate()
        {



        }

        private void label35_Click(object sender, EventArgs e)
        {

        }

        private void textBox15_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox16_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox13_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            this.Hide();
        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void textBox34_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox37_TextChanged(object sender, EventArgs e)
        {

        }


        private void buttonGeneratePDF_Click(object sender, EventArgs e)
        {
            // 1. Check if Net Pay is calculated yet
            if (string.IsNullOrEmpty(textBox35.Text))
            {
                MessageBox.Show("Please calculate the Net Pay before generating a payslip.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // 2. Safely grab Employee Summary details
                string empName = string.IsNullOrWhiteSpace(comboBox1.Text) ? "Employee" : comboBox1.Text.Trim();
                string empId = string.IsNullOrWhiteSpace(textBox1.Text) ? "-" : textBox1.Text;
                string designation = string.IsNullOrWhiteSpace(textBox3.Text) ? "-" : textBox3.Text;
                string doj = string.IsNullOrWhiteSpace(textBox5.Text) ? "-" : textBox5.Text;
                string payPeriod = string.IsNullOrWhiteSpace(textBox2.Text) ? "-" : textBox2.Text;
                string payDate = string.IsNullOrWhiteSpace(textBox4.Text) ? "-" : textBox4.Text;
                string salaryMonth = string.IsNullOrWhiteSpace(textBox23.Text) ? "Month" : textBox23.Text;

                // 3. Set up the file path
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string filePath = Path.Combine(desktopPath, $"{empName}_Payslip.pdf");

                // 4. Initialize the PDF Writer and Document
                using (PdfWriter writer = new PdfWriter(filePath))
                using (PdfDocument pdf = new PdfDocument(writer))
                using (Document document = new Document(pdf))
                {
                    PdfFont regularFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA);
                    PdfFont boldFont = PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD);

                    // --- 1. HEADER (Company Name & Month) ---
                    Table headerTable = new Table(2).UseAllAvailableWidth();
                    headerTable.AddCell(new Cell().Add(new Paragraph("INFOSYS PAYROLL").SetFont(boldFont).SetFontSize(18)).SetBorder(Border.NO_BORDER));
                    headerTable.AddCell(new Cell().Add(new Paragraph($"Payslip for the Month\n{salaryMonth.ToUpper()}").SetFont(boldFont).SetFontSize(12).SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)).SetBorder(Border.NO_BORDER));
                    document.Add(headerTable);
                    document.Add(new Paragraph("\n")); // Space

                    // --- 2. EMPLOYEE SUMMARY (Borderless Table) ---
                    document.Add(new Paragraph("EMPLOYEE SUMMARY").SetFont(boldFont).SetFontSize(10).SetFontColor(ColorConstants.GRAY));

                    Table summaryTable = new Table(2).UseAllAvailableWidth();
                    summaryTable.SetMarginBottom(20);

                    // Left Side Data
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Employee Name   : {empName}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Employee ID     : {empId}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Designation     : {designation}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Date of Joining : {doj}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Pay Period      : {payPeriod}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));
                    summaryTable.AddCell(new Cell().Add(new Paragraph($"Pay Date        : {payDate}").SetFont(regularFont)).SetBorder(Border.NO_BORDER));

                    document.Add(summaryTable);

                    // --- 3. THE 6-COLUMN ACCOUNTS TABLE ---
                    // Column widths: Description gets slightly more space than numbers
                    Table table = new Table(new float[] { 3, 2, 2, 3, 2, 2 }).UseAllAvailableWidth();

                    // Table Headers (Light Gray Background)
                    iText.Kernel.Colors.Color headerBg = ColorConstants.LIGHT_GRAY;
                    table.AddHeaderCell(new Cell().Add(new Paragraph("EARNINGS").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("AMOUNT").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("YTD").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("DEDUCTIONS").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("AMOUNT").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));
                    table.AddHeaderCell(new Cell().Add(new Paragraph("YTD").SetFont(boldFont).SetFontSize(9)).SetBackgroundColor(headerBg));

                    // ROW 1: Basic & EPF
                    table.AddCell(new Cell().Add(new Paragraph("Basic").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox6.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox28.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("EPF Contribution").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox21.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox32.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));

                    // ROW 2: HRA & TDS
                    table.AddCell(new Cell().Add(new Paragraph("House Rent Allowance").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox7.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox27.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("TDS").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox20.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox31.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));

                    // ROW 3: Child Education & Professional Tax
                    table.AddCell(new Cell().Add(new Paragraph("Children Education").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox8.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox24.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("Professional Tax").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox19.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox30.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));

                    // ROW 4: Conveyance & ESI
                    table.AddCell(new Cell().Add(new Paragraph("Conveyance Allowance").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox9.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox25.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("ESI").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox18.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox29.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));

                    // ROW 5: Fixed Allowance & Off Salary (No YTD for off salary)
                    table.AddCell(new Cell().Add(new Paragraph("Fixed Allowance").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox10.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox26.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("Off Salary").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph(textBox39.Text ?? "0.00").SetFont(regularFont).SetFontSize(9)));
                    table.AddCell(new Cell().Add(new Paragraph("-").SetFont(regularFont).SetFontSize(9))); // Blank YTD for Off Salary

                    // --- 4. TABLE FOOTER (Gross Totals) ---
                    table.AddCell(new Cell().Add(new Paragraph("Gross Earnings").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                    table.AddCell(new Cell().Add(new Paragraph(textBox11.Text ?? "0.00").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                    table.AddCell(new Cell().Add(new Paragraph(textBox34.Text ?? "0.00").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                    table.AddCell(new Cell().Add(new Paragraph("Total Deductions").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                    table.AddCell(new Cell().Add(new Paragraph(textBox22.Text ?? "0.00").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));
                    table.AddCell(new Cell().Add(new Paragraph(textBox33.Text ?? "0.00").SetFont(boldFont).SetFontSize(10)).SetBackgroundColor(headerBg));

                    document.Add(table);
                    document.Add(new Paragraph("\n"));

                    // --- 5. NET PAYABLE HIGHLIGHT BLOCK ---
                    Table netTable = new Table(2).UseAllAvailableWidth();
                    netTable.AddCell(new Cell().Add(new Paragraph("TOTAL NET PAYABLE\nGross Earnings - Total Deductions").SetFont(boldFont).SetFontSize(12)).SetBorder(Border.NO_BORDER));
                    netTable.AddCell(new Cell().Add(new Paragraph("Rs. " + textBox35.Text).SetFont(boldFont).SetFontSize(16).SetTextAlignment(iText.Layout.Properties.TextAlignment.RIGHT)).SetBorder(Border.NO_BORDER));
                    document.Add(netTable);

                    // --- 6. FOOTER DISCLAIMER ---
                    document.Add(new Paragraph("\n\nThis document has been automatically generated; therefore, a signature is not required.")
                        .SetFont(regularFont).SetFontSize(8).SetFontColor(ColorConstants.GRAY).SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER));
                }

                MessageBox.Show($"Payslip successfully generated and saved to your Desktop!\n\nFile: {empName}_Payslip.pdf", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating PDF:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}


