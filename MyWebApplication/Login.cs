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
using MyWebApplication;

namespace MyWebApplication
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
            Usertypecobx.Items.AddRange(new string[] { "admin", "customer" });
            Usertypecobx.SelectedIndex = 0;

            passwordtxtbox.PasswordChar = '*';

        }

        private void Usernamelbl_Click(object sender, EventArgs e)
        {

        }

        private void Loginbtn(object sender, EventArgs e)
        {
            string username = Usertxt.Text;
            string password = passwordtxtbox.Text;
            if (string.IsNullOrEmpty(Usertypecobx.Text))
            {
                MessageBox.Show("Please select a user type!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True"))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT UserType FROM Users WHERE Username = @user AND Password = @pass";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);
                        object result = cmd.ExecuteScalar();
                        string userType = result != DBNull.Value && result != null ? result.ToString() : "";
                        if (!string.IsNullOrEmpty(userType))
                        {
                            MessageBox.Show("Login successfully...!");
                            if (userType == "admin")
                            {
                                AdminDashBoard dashboard = new AdminDashBoard();
                                dashboard.Show();
                                this.Hide();
                            }
                            else if (userType == "customer")
                            {
                                CustomerDashBoard customerDashboard = new CustomerDashBoard();
                                customerDashboard.Show();
                                this.Hide();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Invalid username or password!");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void Usertxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
