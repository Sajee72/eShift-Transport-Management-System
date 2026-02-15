using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyWebApplication
{
    public partial class Staff : Form
    {
        private string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";

        public Staff()
        {
            InitializeComponent();
            LoadData();
            StaffTypeIDCbox.Items.AddRange(new string[] { "Driver", "Assistant" }); // Initialize combo box
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Staff", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    Staffgdview.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO Staff (StaffID, FullName, Phone, Email, StaffTypeID, LicenseNumber, ExperienceYear) " +
                        "VALUES (@id, @name, @phone, @mail, @typeid, @license, @exp)", conn);
                    cmd.Parameters.AddWithValue("@id", StaffIDtxt.Text);
                    cmd.Parameters.AddWithValue("@name", FullNametxt.Text);
                    cmd.Parameters.AddWithValue("@phone", Phonetxt.Text);
                    cmd.Parameters.AddWithValue("@mail", Emailtxt.Text);
                    cmd.Parameters.AddWithValue("@typeid", StaffTypeIDCbox.Text);
                    cmd.Parameters.AddWithValue("@license", LicenseNumbertxt.Text);
                    cmd.Parameters.AddWithValue("@exp", ExperienceYeartxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Staff added successfully!");
                }
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding staff: " + ex.Message);
            }
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "UPDATE Staff SET FullName=@name, Phone=@phone, Email=@mail, StaffTypeID=@typeid, LicenseNumber=@license, ExperienceYear=@exp " +
                        "WHERE StaffID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", StaffIDtxt.Text);
                    cmd.Parameters.AddWithValue("@name", FullNametxt.Text);
                    cmd.Parameters.AddWithValue("@phone", Phonetxt.Text);
                    cmd.Parameters.AddWithValue("@mail", Emailtxt.Text);
                    cmd.Parameters.AddWithValue("@typeid", StaffTypeIDCbox.Text);
                    cmd.Parameters.AddWithValue("@license", LicenseNumbertxt.Text);
                    cmd.Parameters.AddWithValue("@exp", ExperienceYeartxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Staff updated successfully!");
                }
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating staff: " + ex.Message);
            }
        }

        private void Dltbtn_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Staff WHERE StaffID=@id", conn);
                    cmd.Parameters.AddWithValue("@id", StaffIDtxt.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Staff deleted successfully!");
                }
                LoadData();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting staff: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            StaffIDtxt.Clear();
            FullNametxt.Clear();
            Phonetxt.Clear();
            Emailtxt.Clear();
            StaffTypeIDCbox.SelectedIndex = -1;
            LicenseNumbertxt.Clear();
            ExperienceYeartxt.Clear();
        }

        private void Staffgdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && Staffgdview.Rows[e.RowIndex].Cells["StaffID"].Value != null)
            {
                DataGridViewRow row = Staffgdview.Rows[e.RowIndex];
                StaffIDtxt.Text = row.Cells["StaffID"].Value.ToString();
                FullNametxt.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                Phonetxt.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                Emailtxt.Text = row.Cells["Email"].Value?.ToString() ?? "";
                StaffTypeIDCbox.Text = row.Cells["StaffTypeID"].Value?.ToString() ?? "";
                LicenseNumbertxt.Text = row.Cells["LicenseNumber"].Value?.ToString() ?? "";
                ExperienceYeartxt.Text = row.Cells["ExperienceYear"].Value?.ToString() ?? "";
            }
        }

        private void Staff_Load(object sender, EventArgs e)
        {

        }
    }
}