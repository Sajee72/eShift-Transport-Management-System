using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MyWebApplication
{
    public partial class ManageCustomers : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        public ManageCustomers()
        {
            InitializeComponent();
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Customer"; // Correct SQL table name
                    SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tableName}", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"No data found in {tableName} table! The table might be empty. Add some data to see it in the grid.");
                    }
                    ManageCustomergdview.DataSource = dt;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading Customers: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Customers data: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = ManageCustomergdview.Rows[e.RowIndex];
                Cusidtxt.Text = row.Cells["CustomerID"].Value.ToString();
                Nametxt.Text = row.Cells["FullName"].Value.ToString();
                Usernametxt.Text = row.Cells["Username"].Value.ToString();
                Phonetxt.Text = row.Cells["Phone"].Value.ToString();
                textBox2.Text = row.Cells["Email"].Value.ToString();
                Addresstxt.Text = row.Cells["Address"].Value.ToString();
                Passwordtxt.Text = row.Cells["Password"].Value.ToString();
            }
        }

        private void ManageCustomers_Load(object sender, EventArgs e)
        {

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Customer"; // Correct SQL table name
                    string query = $"INSERT INTO {tableName} (CustomerID, FullName, Username, Phone, Email, Address, Password) " +
                                   "VALUES (@CustomerID, @FullName, @Username, @Phone, @Email, @Address, @Password)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", Cusidtxt.Text);
                    cmd.Parameters.AddWithValue("@FullName", Nametxt.Text);
                    cmd.Parameters.AddWithValue("@Username", Usernametxt.Text);
                    cmd.Parameters.AddWithValue("@Phone", Phonetxt.Text);
                    cmd.Parameters.AddWithValue("@Email", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Address", Addresstxt.Text);
                    cmd.Parameters.AddWithValue("@Password", Passwordtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Added Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error adding Customer: " + ex.Message);
                }
                LoadCustomers();
                ClearFields();
            }
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Customer"; // Correct SQL table name
                    string query = $"UPDATE {tableName} SET FullName=@FullName, Username=@Username, Phone=@Phone, Email=@Email, Address=@Address, Password=@Password " +
                                   "WHERE CustomerID=@CustomerID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", Cusidtxt.Text);
                    cmd.Parameters.AddWithValue("@FullName", Nametxt.Text);
                    cmd.Parameters.AddWithValue("@Username", Usernametxt.Text);
                    cmd.Parameters.AddWithValue("@Phone", Phonetxt.Text);
                    cmd.Parameters.AddWithValue("@Email", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Address", Addresstxt.Text);
                    cmd.Parameters.AddWithValue("@Password", Passwordtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Updated Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error updating Customer: " + ex.Message);
                }
                LoadCustomers();
                ClearFields();
            }
        }

        private void dltbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Customer"; // Correct SQL table name
                    string query = $"DELETE FROM {tableName} WHERE CustomerID=@CustomerID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", Cusidtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Customer Deleted Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error deleting Customer: " + ex.Message);
                }
                LoadCustomers();
                ClearFields();
            }
        }
        private void ClearFields()
        {
            Cusidtxt.Clear();
            Nametxt.Clear();
            Usernametxt.Clear();
            Phonetxt.Clear();
            textBox2.Clear();
            Addresstxt.Clear();
            Passwordtxt.Clear();
        }
    }
}
