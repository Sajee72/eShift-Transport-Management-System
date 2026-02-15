using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MyWebApplication
{
    public partial class JobForm : Form
    {
        string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        private AdminDashBoard adminDashBoard;

        public JobForm()
        {
            InitializeComponent();
            LoadJobs();
            LoadTransportUnits();
            adminDashBoard =  Application.OpenForms.OfType<AdminDashBoard>().FirstOrDefault();
            if (adminDashBoard == null)
            {
                adminDashBoard = new AdminDashBoard();
                adminDashBoard.Show();
            }
        }

        private void LoadJobs()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Job WHERE Status != 'Declined'", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No non-declined jobs found!");
                    }
                    Jobgdview.DataSource = dt;
                    Jobgdview.Refresh();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading jobs: " + ex.Message);
                }
            }
        }


        private void LoadTransportUnits()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT TransportUnitID FROM TransportUnit WHERE Status = 'Available'", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    transcbox.DataSource = dt;
                    transcbox.DisplayMember = "TransportUnitID";
                    transcbox.ValueMember = "TransportUnitID";
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error loading transport units: " + ex.Message);
                }
            }
        }

        private void JobForm_Load(object sender, EventArgs e)
        {
            
        }

        private void Acceptbtn_Click(object sender, EventArgs e)
        {
            if (Jobgdview.SelectedRows.Count > 0)
            {
                string jobId = Jobgdview.SelectedRows[0].Cells["JobID"].Value.ToString();
                string customerId = Jobgdview.SelectedRows[0].Cells["CustomerID"].Value?.ToString() ?? "Unknown";
                string transportUnitId = transcbox.SelectedValue?.ToString();
                if (string.IsNullOrEmpty(transportUnitId))
                {
                    MessageBox.Show("Please select a transport unit!");
                    return;
                }
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();
                        try
                        {
                            SqlCommand cmdJob = new SqlCommand("UPDATE Job SET Status = @status WHERE JobID = @jobId", conn, transaction);
                            cmdJob.Parameters.AddWithValue("@jobId", jobId);
                            cmdJob.Parameters.AddWithValue("@status", "Accepted");
                            cmdJob.ExecuteNonQuery();
                            SqlCommand cmdTransport = new SqlCommand("UPDATE TransportUnit SET Status = 'InUse' WHERE TransportUnitID = @transportUnitId", conn, transaction);
                            cmdTransport.Parameters.AddWithValue("@transportUnitId", transportUnitId);
                            cmdTransport.ExecuteNonQuery();
                            transaction.Commit();
                            MessageBox.Show($"Job {jobId} accepted successfully! Transport unit {transportUnitId} assigned.");
                            SendNotification(customerId, $"Job {jobId} is accepted.");
                            if (adminDashBoard != null && !adminDashBoard.IsDisposed)
                            {
                                adminDashBoard.AddToReportGrid(jobId); // Use method, not direct access
                            }
                            else
                            {
                                MessageBox.Show("Admin Dashboard instance not available!");
                            }
                            LoadJobs();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Database error accepting job: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job to accept!");
            }
        }
        public void AddToReportGrid(string jobId)
        {
            
        }

        private void declinebtn_Click(object sender, EventArgs e)
        {
            if (Jobgdview.SelectedRows.Count > 0)
            {
                string jobId = Jobgdview.SelectedRows[0].Cells["JobID"].Value.ToString();
                string customerId = Jobgdview.SelectedRows[0].Cells["CustomerID"].Value?.ToString() ?? "Unknown";
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        SqlTransaction transaction = conn.BeginTransaction();
                        try
                        {
                            SqlCommand cmd = new SqlCommand("UPDATE Job SET Status = @status WHERE JobID = @jobId", conn, transaction);
                            cmd.Parameters.AddWithValue("@jobId", jobId);
                            cmd.Parameters.AddWithValue("@status", "Declined");
                            cmd.ExecuteNonQuery();
                            SqlCommand cmdTransport = new SqlCommand("UPDATE TransportUnit SET Status = 'Available' WHERE TransportUnitID IN (SELECT TransportUnitID FROM TransportUnit WHERE Status = 'InUse')",
                                conn, transaction);
                            cmdTransport.ExecuteNonQuery();
                            transaction.Commit();
                            MessageBox.Show($"Job {jobId} declined successfully.");
                            SendNotification(customerId, $"Job {jobId} is declined.");
                            LoadJobs();
                        }
                        catch (Exception)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Database error declining job: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job to decline!");
            }
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            if (Jobgdview.SelectedRows.Count > 0)
            {
                string jobId = Jobgdview.SelectedRows[0].Cells["JobID"].Value.ToString();
                string startLocation = starttxt.Text.Trim();
                string endLocation = desttxt.Text.Trim();
                string status = Statustxt.Text.Trim();
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Job SET StartLocation = @startLocation, EndLocation = @endLocation, Status = @status WHERE JobID = @jobId", conn);
                        cmd.Parameters.AddWithValue("@jobId", jobId);
                        cmd.Parameters.AddWithValue("@startLocation", (object)startLocation ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@endLocation", (object)endLocation ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Job updated successfully!");
                        LoadJobs();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Database error updating job: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job to update!");
            }
        }

        private void Statustxt_TextChanged(object sender, EventArgs e)
        {
            if (Jobgdview.SelectedRows.Count > 0)
            {
                string jobId = Jobgdview.SelectedRows[0].Cells["JobID"].Value.ToString();
                string status = Statustxt.Text;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Job SET Status = @status WHERE JobID = @jobId", conn);
                        cmd.Parameters.AddWithValue("@jobId", jobId);
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show($"Job {jobId} status updated to {status.ToLower()} successfully!");
                        string customerId = Jobgdview.SelectedRows[0].Cells["CustomerID"].Value?.ToString() ?? "Unknown";
                        if (status == "Accepted")
                        {
                            SendNotification(customerId, $"Job {jobId} is accepted.");
                            if (adminDashBoard != null && !adminDashBoard.IsDisposed)
                            {
                                adminDashBoard.AddToReportGrid(jobId); // Use method, not direct access
                            }
                            else
                            {
                                MessageBox.Show("Admin Dashboard instance not available!");
                            }
                        }
                        else if (status == "Declined")
                        {
                            SendNotification(customerId, $"Job {jobId} is declined.");
                        }
                        LoadJobs();
                    }
                    catch (SqlException ex)
                    {
                        MessageBox.Show("Database error updating job status: " + ex.Message);
                    }
                }
            }
        }

        private void Jobgdview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           if (e.RowIndex >= 0)
            {
                DataGridViewRow row = Jobgdview.Rows[e.RowIndex];
                starttxt.Text = row.Cells["StartLocation"].Value?.ToString() ?? "";
                desttxt.Text = row.Cells["EndLocation"].Value?.ToString() ?? "";
                Statustxt.Text = row.Cells["Status"].Value?.ToString() ?? "";
            }
        }
        private void SendNotification(string customerId, string message)
        {
            NotificationManager.AddNotification(customerId, message);
        }
       

        private void backbtn_Click(object sender, EventArgs e)
        {

        }
    }
   
}
