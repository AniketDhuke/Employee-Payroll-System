using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.VisualBasic.Logging;
namespace Payroll
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void LoadEmployeeData()
        {
            string connectionString = "Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True";

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    // Fetch all employee records
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM employee1", con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    // Bind the data to your new grid
                    dataGridView1.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True"))
            {
                con.Open();
                string insertQuery = "INSERT INTO employee1 (name,email,mobile,address,jobRole,salary,department,joiningdate) VALUES (@name,@email,@mobile,@address,@jobRole,@salary,@department,@joiningdate)";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", textBox9.Text.Trim());
                    cmd.Parameters.AddWithValue("@mobile", textBox8.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@jobRole", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@salary", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@department", textBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@joiningdate", textBox5.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Insert Successfully", "Registerinfo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData();

                    textBox1.Clear();
                }
                //Form2 ee = new Form2();
                //ee.Show();
                //this.Hide();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True"))
            {
                con.Open();
                string insertQuery = "update employee1 set name=@name,email=@email,mobile=@mobile,address=@address,jobRole=@jobRole,salary=@salary,department=@department, joiningdate=@joiningdate where id='" + textBox10.Text + "' ";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {
                    cmd.Parameters.AddWithValue("@name", textBox1.Text.Trim());
                    cmd.Parameters.AddWithValue("@email", textBox9.Text.Trim());
                    cmd.Parameters.AddWithValue("@mobile", textBox8.Text.Trim());
                    cmd.Parameters.AddWithValue("@address", textBox2.Text.Trim());
                    cmd.Parameters.AddWithValue("@jobRole", textBox3.Text.Trim());
                    cmd.Parameters.AddWithValue("@salary", textBox4.Text.Trim());
                    cmd.Parameters.AddWithValue("@department", textBox6.Text.Trim());
                    cmd.Parameters.AddWithValue("@joiningdate", textBox5.Text.Trim());

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Updated Successfully", "Registerinfo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData();
                    textBox1.Clear();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection("Data Source=DESKTOP-ATGVA6P\\ANIKET;Initial Catalog=EmployeeInfo;Integrated Security=True;Trust Server Certificate=True"))
            {
                con.Open();
                string insertQuery = "delete from employee1 where id='" + textBox10.Text + "' ";
                using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                {

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record Deleted Successfully", "Registerinfo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployeeData();
                    textBox1.Clear();
                }
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {
            LoadEmployeeData();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
            this.Hide();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            try
            {
                // This filters the grid based on ID or Name
                (dataGridView1.DataSource as DataTable).DefaultView.RowFilter =
                    string.Format("Convert(id, 'System.String') LIKE '%{0}%' OR name LIKE '%{0}%'", txtSearch.Text.Trim());
            }
            catch { } // Catch any silent filtering errors if the grid is temporarily empty
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure they clicked a valid row (and not the table header)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];

                // Fill the top-right ID box so your Update/Delete buttons know who to target
                textBox10.Text = row.Cells["id"].Value.ToString();

                // Fill the rest of the form based on your specific layout
                textBox1.Text = row.Cells["name"].Value.ToString();
                textBox9.Text = row.Cells["email"].Value.ToString();
                textBox8.Text = row.Cells["mobile"].Value.ToString();
                textBox2.Text = row.Cells["address"].Value.ToString();
                textBox3.Text = row.Cells["jobRole"].Value.ToString();
                textBox4.Text = row.Cells["salary"].Value.ToString();
                textBox6.Text = row.Cells["department"].Value.ToString();

                // Handle dates carefully to avoid formatting crashes
                if (DateTime.TryParse(row.Cells["joiningdate"].Value.ToString(), out DateTime joinDate))
                {
                    textBox5.Text = joinDate.ToString("dd-MM-yyyy");
                }
                else
                {
                    textBox5.Text = row.Cells["joiningdate"].Value.ToString();
                }
            }
        }
    }
}
