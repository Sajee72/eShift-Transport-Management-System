using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyWebApplication
{
    public partial class Admin : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";

        public Admin()
        {
            InitializeComponent();
            LoadData();
        }

        void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Admin", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                Admingdview.DataSource = dt;
            }
        }

        void Clear()
        {
            Adtxt.Clear();
            Nametxt.Clear();
            Usernametxt.Clear();
            Passwordtxt.Clear();
            textBox2.Clear();
        }

        private void Admin_Load(object sender, EventArgs e)
        {
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO Admin VALUES(@id,@name,@user,@pass,@email)", conn))
            {
                cmd.Parameters.AddWithValue("@id", Adtxt.Text);
                cmd.Parameters.AddWithValue("@name", Nametxt.Text);
                cmd.Parameters.AddWithValue("@user", Usernametxt.Text);
                cmd.Parameters.AddWithValue("@pass", Passwordtxt.Text);
                cmd.Parameters.AddWithValue("@email", textBox2.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            Clear();
            MessageBox.Show("Add successfully!");
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UPDATE Admin SET FullName=@name, Username=@user, Password=@pass, Email=@email WHERE AdminID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", Adtxt.Text);
                cmd.Parameters.AddWithValue("@name", Nametxt.Text);
                cmd.Parameters.AddWithValue("@user", Usernametxt.Text);
                cmd.Parameters.AddWithValue("@pass", Passwordtxt.Text);
                cmd.Parameters.AddWithValue("@email", textBox2.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            Clear();
            MessageBox.Show("Update successfully!");
        }

        private void Dltbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Adtxt.Text))
            {
                MessageBox.Show("Please select a row to delete.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Admin WHERE AdminID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", Adtxt.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            Clear();
            MessageBox.Show("Delete successfully!");
        }

        private void Admingdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = Admingdview.Rows[e.RowIndex];
                Adtxt.Text = row.Cells["AdminID"].Value?.ToString() ?? "";
                Nametxt.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                Usernametxt.Text = row.Cells["Username"].Value?.ToString() ?? "";
                Passwordtxt.Text = row.Cells["Password"].Value?.ToString() ?? "";
                textBox2.Text = row.Cells["Email"].Value?.ToString() ?? "";
            }
        }

        public void PopulateFields(string adminID, string fullName, string username, string password, string email)
        {
            Adtxt.Text = adminID;
            Nametxt.Text = fullName;
            Usernametxt.Text = username;
            Passwordtxt.Text = password;
            textBox2.Text = email;
        }
    }
}