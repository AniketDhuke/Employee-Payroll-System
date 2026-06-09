using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Payroll
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Convert the password string into a byte array
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Convert the byte array back into a readable hexadecimal string
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Trim whitespace so accidental spaces don't break the login
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();
            string hashedPassword = HashPassword(password);

            // Validate inputs before bothering the database
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Your exact connection string 
            string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT Role FROM Users WHERE Username = @username AND Password = @password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", hashedPassword);

                    try
                    {
                        con.Open();
                        object result = cmd.ExecuteScalar();

                        // If result is NOT null, it means the username and password matched!
                        if (result != null)
                        {
                            string role = result.ToString();
                            MessageBox.Show($"Login successful! Welcome, {username}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // --- TRAFFIC CONTROLLER ROUTING ---
                            if (role == "Admin")
                            {
                                // Admins go to the main master dashboard (Form4)
                                Form4 adminDash = new Form4();
                                adminDash.Show();
                            }
                            else if (role == "Employee")
                            {
                                // Employees go to their restricted portal (and we pass their name over!)
                                EmployeeDashboard empDash = new EmployeeDashboard(username);
                                empDash.Show();
                            }

                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }
    }
}
