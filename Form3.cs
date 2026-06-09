using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Windows.Forms;

namespace Payroll
{
    public partial class Form3 : Form
    {
        private const string ConnectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";

        public Form3()
        {
            InitializeComponent();
        }
        // At the top of Form3.cs
        public static Dictionary<string, (double WorkingDays, double OffDays)> AttendanceSummary
            = new Dictionary<string, (double, double)>();

        private void CheckAttendanceStatus()
        {
            string empID = textBox1.Text.Trim();
            if (string.IsNullOrEmpty(empID)) return;

            button1.Enabled = false;
            button2.Enabled = false;

            DateTime today = DateTime.Today;
            TimeSpan now = DateTime.Now.TimeOfDay;
            TimeSpan start = new TimeSpan(9, 0, 0);
            TimeSpan end = new TimeSpan(18, 0, 0);

            if (now < start || now > end)
            {
                textBox3.Text = "Attendance only between 9 AM to 6 PM.";
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = @"SELECT status FROM Attendance 
                                 WHERE eid = @id AND CAST(timestamp AS DATE) = @today";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", empID);
                cmd.Parameters.AddWithValue("@today", today);

                try
                {
                    con.Open();
                    List<string> statuses = new List<string>();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        statuses.Add(reader["status"].ToString());
                    }

                    if (!statuses.Contains("IN"))
                    {
                        button1.Enabled = true;  // Mark In
                    }
                    else if (!statuses.Contains("OUT"))
                    {
                        button2.Enabled = true;  // Mark Out only if Mark In done
                    }
                    else
                    {
                        textBox3.Text = "Attendance completed for today.";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Today;
            dateTimePicker1.Enabled = false;
        }

        // Mark In code
        private void button1_Click(object sender, EventArgs e)
        {
            string empID = textBox1.Text.Trim();
            string empName = comboBox1.Text.Trim();
            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
            TimeSpan currentTime = now.TimeOfDay;

            TimeSpan start = new TimeSpan(9, 0, 0);
            TimeSpan end = new TimeSpan(18, 0, 0);

            if (string.IsNullOrEmpty(empID) || string.IsNullOrEmpty(empName))
            {
                MessageBox.Show("Enter both Employee ID and Name.");
                return;
            }

            if (currentTime < start || currentTime > end)
            {
                MessageBox.Show("Mark In allowed only between 9:00 AM and 6:00 PM.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string checkQuery = "SELECT COUNT(*) FROM attendance WHERE eid = @id AND CAST(timestamp AS DATE) = @today AND status = 'IN'";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@id", empID);
                checkCmd.Parameters.AddWithValue("@today", today);

                try
                {
                    con.Open();
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        MessageBox.Show("You have already marked IN today.");
                        return;
                    }

                    string query = "INSERT INTO attendance (eid, name, status, timestamp) VALUES (@id, @name, 'IN', @time)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", empID);
                    cmd.Parameters.AddWithValue("@name", empName);
                    cmd.Parameters.AddWithValue("@time", now);
                    cmd.ExecuteNonQuery();

                    listBox1.Items.Add($"{empID}, {empName}, IN, {now}");
                    MessageBox.Show("IN attendance marked!");

                    button1.Enabled = false;
                    button2.Enabled = true; // Enable Mark Out
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Mark Out code
        private void button2_Click(object sender, EventArgs e)
        {
            string empID = textBox1.Text.Trim();
            string empName = comboBox1.Text.Trim();
            DateTime now = DateTime.Now;
            DateTime today = DateTime.Today;
            TimeSpan currentTime = now.TimeOfDay;

            TimeSpan start = new TimeSpan(9, 0, 0);
            TimeSpan end = new TimeSpan(18, 0, 0);

            if (string.IsNullOrEmpty(empID) || string.IsNullOrEmpty(empName))
            {
                MessageBox.Show("Enter both Employee ID and Name.");
                return;
            }

            if (currentTime < start || currentTime > end)
            {
                MessageBox.Show("Mark Out allowed only between 9:00 AM and 6:00 PM.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string checkInQuery = "SELECT COUNT(*) FROM attendance WHERE eid = @id AND CAST(timestamp AS DATE) = @today AND status = 'IN'";
                string checkOutQuery = "SELECT COUNT(*) FROM attendance WHERE eid = @id AND CAST(timestamp AS DATE) = @today AND status = 'OUT'";

                SqlCommand checkInCmd = new SqlCommand(checkInQuery, con);
                checkInCmd.Parameters.AddWithValue("@id", empID);
                checkInCmd.Parameters.AddWithValue("@today", today);

                SqlCommand checkOutCmd = new SqlCommand(checkOutQuery, con);
                checkOutCmd.Parameters.AddWithValue("@id", empID);
                checkOutCmd.Parameters.AddWithValue("@today", today);

                try
                {
                    con.Open();

                    int inCount = (int)checkInCmd.ExecuteScalar();
                    int outCount = (int)checkOutCmd.ExecuteScalar();

                    if (inCount == 0)
                    {
                        MessageBox.Show("You must Mark In before Marking Out.");
                        return;
                    }
                    if (outCount > 0)
                    {
                        MessageBox.Show("You have already marked OUT today.");
                        return;
                    }

                    string query = "INSERT INTO attendance (eid, name, status, timestamp) VALUES (@id, @name, 'OUT', @time)";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", empID);
                    cmd.Parameters.AddWithValue("@name", empName);
                    cmd.Parameters.AddWithValue("@time", now);
                    cmd.ExecuteNonQuery();

                    listBox2.Items.Add($"{empID}, {empName}, OUT, {now}");
                    MessageBox.Show("OUT attendance marked!");

                    button2.Enabled = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            button2.Enabled = false;
            CheckAttendanceStatus();
            LoadAttendanceRecords();
            LoadEmployeeNames();
        }

        private void LoadAttendanceRecords()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                string query = "SELECT * FROM attendance ORDER BY timestamp DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        string record = $"{reader["eid"]}, {reader["name"]}, {reader["status"]}, {reader["timestamp"]}";
                        listBox3.Items.Add(record);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void LoadEmployeeNames()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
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
            }
        }

        //calculate button
        private void button3_Click(object sender, EventArgs e)
        {
            string eid = textBox1.Text.Trim();
            string empName = comboBox1.Text.Trim();

            if (string.IsNullOrEmpty(eid))
            {
                MessageBox.Show("Please enter Employee ID.");
                return;
            }

            DateTime selectedMonth = dateTimePicker2.Value;
            int year = selectedMonth.Year;
            int month = selectedMonth.Month;

            double totalWeekdays = CountWeekdays(year, month);
            (int fullDays, int halfDays) = CalculateAttendance(eid, month, year);

            double presentDays = fullDays + halfDays; // total attended days (for reporting)
            double paidDays = fullDays + (0.5 * halfDays); // actual paid value
            double offDays = totalWeekdays - presentDays;

            richTextBox1.Text = $"Month: {selectedMonth:MMMM yyyy}\n" +
                                 $"Working Days (Mon–Fri): {totalWeekdays}\n" +
                                 $"Full Days Present: {fullDays}\n" +
                                 $"Half Days Present: {halfDays}\n" +
                                 $"Total Paid Days: {paidDays}\n" +
                                 $"Off Days: {offDays}";
            //textBox4.Text = halfDays.ToString();
            string key = $"{eid}_{empName}";
            AttendanceSummary[key] = (totalWeekdays, offDays);



            Form2 frm2 = new Form2((double)Math.Ceiling(paidDays), totalWeekdays);
            //frm2.Show();
        }

        private int CountWeekdays(int year, int month)
        {
            int totalWeekdays = 0;
            int daysInMonth = DateTime.DaysInMonth(year, month);

            for (int day = 1; day <= daysInMonth; day++)
            {
                DateTime dt = new DateTime(year, month, day);
                if (dt.DayOfWeek != DayOfWeek.Saturday && dt.DayOfWeek != DayOfWeek.Sunday)
                {
                    totalWeekdays++;
                }
            }
            return totalWeekdays;
        }

        private (int fullDays, int halfDays) CalculateAttendance(string eid, int month, int year)
        {
            int fullDays = 0;
            int halfDays = 0;

            AutoMarkHalfDay();

            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                string query = @"
SELECT 
    CAST(timestamp AS DATE) AS AttDate,
    SUM(CASE WHEN RTRIM(status) = 'IN' THEN 1 ELSE 0 END) AS InCount,
    SUM(CASE WHEN RTRIM(status) = 'OUT' THEN 1 ELSE 0 END) AS OutCount,
    SUM(CASE WHEN RTRIM(status) = 'Half Day' THEN 1 ELSE 0 END) AS HalfDayCount
FROM attendance
WHERE RTRIM(eid) = @empID AND MONTH(timestamp) = @month AND YEAR(timestamp) = @year
GROUP BY CAST(timestamp AS DATE)";


                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@empID", eid);
                cmd.Parameters.AddWithValue("@month", month);
                cmd.Parameters.AddWithValue("@year", year);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        int inCount = Convert.ToInt32(reader["InCount"]);
                        int outCount = Convert.ToInt32(reader["OutCount"]);
                        int halfDayCount = Convert.ToInt32(reader["HalfDayCount"]);

                        if (inCount > 0 && outCount > 0)
                        {
                            fullDays++;
                        }
                        //else if (inCount > 0 && outCount == 0)
                        //{
                        //    halfDays++;
                        //}
                        //else if (halfDayCount > 0)
                        //{
                        //    halfDays += halfDayCount;
                        //}
                        if (halfDayCount > 0)
                        {
                            halfDays += halfDayCount;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            return (fullDays, halfDays);
        }

        private void AutoMarkHalfDay()
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                //query to auto insert half day status
                string query = @"
                INSERT INTO attendance (eid, name, status, timestamp)
                SELECT a.eid, a.name, 'Half Day', GETDATE()
                FROM attendance a
                WHERE a.status = 'IN'
                  AND CONVERT(DATE, a.timestamp) = CONVERT(DATE, GETDATE())
                  AND NOT EXISTS (
                      SELECT 1 FROM attendance b

                      WHERE b.eid = a.eid AND b.status = 'OUT' 
                        AND CAST(b.timestamp AS DATE) = CAST(GETDATE() AS DATE)
                  )";

                SqlCommand cmd = new SqlCommand(query, con);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedName = comboBox1.SelectedItem.ToString();
            using (SqlConnection con = new SqlConnection(ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM employee1 WHERE name = @name", con);
                cmd.Parameters.AddWithValue("@name", selectedName);

                try
                {
                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        textBox1.Text = reader["id"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }

            CheckAttendanceStatus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
