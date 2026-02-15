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
    public partial class Payment : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        public Payment()
        {
            InitializeComponent();
            LoadPayments();
        }
        private void LoadPayments()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Payment", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No payments found!");
                    }
                    paygdview.DataSource = dt;
                    paygdview.Refresh();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading payments: " + ex.Message);
                }
            }
        }

        private void Payment_Load(object sender, EventArgs e)
        {

        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            if (paygdview.SelectedRows.Count > 0)
            {
                string paymentId = paygdview.SelectedRows[0].Cells["PaymentID"].Value.ToString();
                decimal amount = Convert.ToDecimal(Amounttxt.Text);
                string paymentMethod = paytxt.Text; // TextBox input                DateTime paymentDate = PaymentDatepicker.Value;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Payment SET Amount = @amount, PaymentMethod = @paymentMethod, PaymentDate = @paymentDate WHERE PaymentID = @paymentId", conn);
                        cmd.Parameters.AddWithValue("@paymentId", paymentId);
                        cmd.Parameters.AddWithValue("@amount", amount);
                        cmd.Parameters.AddWithValue("@paymentMethod", paymentMethod);
                        cmd.Parameters.AddWithValue("@paymentDate", date);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Payment {paymentId} updated successfully!");
                        LoadPayments();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Database error updating payment: " + ex.Message);
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Please enter a valid amount!");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a payment to update!");
            }
        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("INSERT INTO Payment (PaymentID, Amount, PaymentMethod, PaymentDate) VALUES (@paymentId, @amount, @paymentMethod, @paymentDate)", conn);
                    cmd.Parameters.AddWithValue("@paymentId", PaymentIDtxt.Text);
                    cmd.Parameters.AddWithValue("@amount", Convert.ToDecimal(Amounttxt.Text));
                    cmd.Parameters.AddWithValue("@paymentMethod", paytxt.Text);
                    cmd.Parameters.AddWithValue("@paymentDate", date.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Payment added successfully!");
                    LoadPayments();
                    ClearFields();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error adding payment: " + ex.Message);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter a valid amount!");
                }
            }

        }
        private void ClearFields()
        {
            PaymentIDtxt.Clear();
            paytxt.Clear();
            paytxt.Clear(); // Clear text box
            date.Value = DateTime.Now; // Reset to current date
        }

        private void paygdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = paygdview.Rows[e.RowIndex];
                PaymentIDtxt.Text = row.Cells["PaymentID"].Value?.ToString() ?? "";
                Amounttxt.Text = row.Cells["Amount"].Value?.ToString() ?? "";
                paytxt.Text = row.Cells["PaymentMethod"].Value?.ToString() ?? ""; // TextBox input
                date.Value = row.Cells["PaymentDate"].Value != DBNull.Value ? Convert.ToDateTime(row.Cells["PaymentDate"].Value) : DateTime.Now;
            }
        }
    }
}
