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
    public partial class ManageLoads : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        public ManageLoads()
        {
            InitializeComponent();
            LoadData();

        }
        private void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Load"; // Correct SQL table name
                    SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tableName}", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"No data found in {tableName} table! The table might be empty. Add some data to see it in the grid.");
                    }
                    ManageLoadsgrdview.DataSource = dt;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading Loads: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading Loads data: " + ex.Message);
                }
            }
        }

        private void ManageLoads_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "Load"; // Correct SQL table name
                    SqlCommand cmd = new SqlCommand($"INSERT INTO {tableName} (LoadID, Description, Weight) VALUES (@id, @desc, @weight)", conn);
                    cmd.Parameters.AddWithValue("@id", Loadtxt.Text);
                    cmd.Parameters.AddWithValue("@desc", Weighttxt.Text);
                    cmd.Parameters.AddWithValue("@weight", Descriptiontxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Load added successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error adding Load: " + ex.Message);
                }
                LoadData();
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
                    string tableName = "Load"; // Correct SQL table name
                    SqlCommand cmd = new SqlCommand($"UPDATE {tableName} SET Description=@desc, Weight=@weight WHERE LoadID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", Loadtxt.Text);
                    cmd.Parameters.AddWithValue("@desc", Weighttxt.Text);
                    cmd.Parameters.AddWithValue("@weight", Descriptiontxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Load updated successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error updating Load: " + ex.Message);
                }
                LoadData();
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
                    string tableName = "Load"; // Correct SQL table name
                    SqlCommand cmd = new SqlCommand($"DELETE FROM {tableName} WHERE LoadID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", Loadtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Load deleted successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error deleting Load: " + ex.Message);
                }
                LoadData();
                ClearFields();
            }
        }
        private void ClearFields()
        {
            Loadtxt.Clear();
            Weighttxt.Clear();
            Descriptiontxt.Clear();
        }
        private void ManageLoadsgrdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = ManageLoadsgrdview.Rows[e.RowIndex];
                Loadtxt.Text = row.Cells["LoadID"].Value.ToString();
                Descriptiontxt.Text = row.Cells["Description"].Value.ToString();
                Weighttxt.Text = row.Cells["Weight"].Value.ToString();
            }
        }
    }
}
