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
    public partial class ManageTransportUnit : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        public ManageTransportUnit()
        {
            InitializeComponent();
            LoadTransportUnits();
        }
        private void LoadTransportUnits()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "TransportUnit"; // Correct SQL table name
                    SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM {tableName}", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show($"No data found in {tableName} table! The table might be empty. Add some data to see it in the grid.");
                    }
                    ManageTransportUnitsgrdview.DataSource = dt;
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading TransportUnit: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading TransportUnit data: " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = ManageTransportUnitsgrdview.Rows[e.RowIndex];
                Transportidtxt.Text = row.Cells["TransportUnitID"].Value.ToString();
                lorryidcobx.Text = row.Cells["LorryID"].Value.ToString();
                staffidcombx.Text = row.Cells["StaffID"].Value.ToString();
                StartLocationtxt.Text = row.Cells["StartLocation"].Value.ToString();
                Destinationtxt.Text = row.Cells["EndLocation"].Value.ToString();
                Statustxt.Text = row.Cells["Status"].Value.ToString();
                dateTimePicker1.Value = Convert.ToDateTime(row.Cells["TransportDate"].Value);
            }
        }

        private void ManageTransportUnit_Load(object sender, EventArgs e)
        {

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "TransportUnit"; // Correct SQL table name
                    string query = $"INSERT INTO {tableName} (TransportUnitID, LorryID, StaffID, StartLocation, EndLocation, Status, TransportDate) " +
                                   "VALUES (@TransportUnitID, @LorryID, @StaffID, @StartLocation, @EndLocation, @Status, @TransportDate)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TransportUnitID", Transportidtxt.Text);
                    cmd.Parameters.AddWithValue("@LorryID", lorryidcobx.Text);
                    cmd.Parameters.AddWithValue("@StaffID", staffidcombx.Text);
                    cmd.Parameters.AddWithValue("@StartLocation", StartLocationtxt.Text);
                    cmd.Parameters.AddWithValue("@EndLocation", Destinationtxt.Text);
                    cmd.Parameters.AddWithValue("@Status", Statustxt.Text);
                    cmd.Parameters.AddWithValue("@TransportDate", dateTimePicker1.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Transport Unit Added Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error adding TransportUnit: " + ex.Message);
                }
                LoadTransportUnits();
            }
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "TransportUnit"; // Correct SQL table name
                    string query = $"UPDATE {tableName} SET LorryID=@LorryID, StaffID=@StaffID, StartLocation=@StartLocation, " +
                                   "EndLocation=@EndLocation, Status=@Status, TransportDate=@TransportDate " +
                                   "WHERE TransportUnitID=@TransportUnitID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TransportUnitID", Transportidtxt.Text);
                    cmd.Parameters.AddWithValue("@LorryID", lorryidcobx.Text);
                    cmd.Parameters.AddWithValue("@StaffID", staffidcombx.Text);
                    cmd.Parameters.AddWithValue("@StartLocation", StartLocationtxt.Text);
                    cmd.Parameters.AddWithValue("@EndLocation", Destinationtxt.Text);
                    cmd.Parameters.AddWithValue("@Status", Statustxt.Text);
                    cmd.Parameters.AddWithValue("@TransportDate", dateTimePicker1.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Transport Unit Updated Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error updating TransportUnit: " + ex.Message);
                }
                LoadTransportUnits();
            }
        }

        private void Dltbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    string tableName = "TransportUnit"; // Correct SQL table name
                    string query = $"DELETE FROM {tableName} WHERE TransportUnitID=@TransportUnitID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TransportUnitID", Transportidtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Transport Unit Deleted Successfully!");
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error deleting TransportUnit: " + ex.Message);
                }
                LoadTransportUnits();
            }
        }
    }
}
