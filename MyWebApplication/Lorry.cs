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
    public partial class Lorry : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        public Lorry()
        {
            InitializeComponent();
            LoadData();

        }
        void LoadData()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Lorry", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                lorrygdview.DataSource = dt;
            }
        }

        void Clear()
        {
            Lorrytxt.Clear();
            lntxt.Clear();
            Capacitytxt.Clear();
            Containercbox.SelectedIndex = -1;
        }

        private void Lorry_Load(object sender, EventArgs e)
        {

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UPDATE Lorry SET LorryNumber=@number, Capacity=@capacity, ContainerID=@container WHERE LorryID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", Lorrytxt.Text);
                cmd.Parameters.AddWithValue("@number", lntxt.Text);
                cmd.Parameters.AddWithValue("@capacity", Capacitylbl.Text);
                cmd.Parameters.AddWithValue("@container", Containercbox.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            Clear();
        }

        private void Dltbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Lorry WHERE LorryID=@id", conn))
            {
                cmd.Parameters.AddWithValue("@id", Lorrytxt.Text);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
            LoadData();
            Clear();
        }

        private void lorrygdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = lorrygdview.Rows[e.RowIndex];
                Lorrytxt.Text = row.Cells["LorryID"].Value.ToString();
                lntxt.Text = row.Cells["LorryNumber"].Value.ToString();
                Capacitytxt.Text = row.Cells["Capacity"].Value.ToString();
                Containercbox.Text = row.Cells["ContainerID"].Value.ToString();
            }
        }
    }
}
