using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net.NetworkInformation;
using System.Reflection;

namespace MyWebApplication
{
    public partial class CustomerDashBoard : Form
    {
        public static CustomerDashBoard Instance { get; private set; }
        private List<Job> jobList;
        private Customer cust;
        private string connStr = "Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";
        private List<Job> jobs = new List<Job>();
        private List<TransportUnit> transportUnits = new List<TransportUnit>();
        private Customer currentCustomer;


        private class Job
        {
            public string JobId { get; private set; }
            public string CustomerId { get; set; }
            public string LorryId { get; private set; }
            public string StartLocation { get; private set; }
            public string Destination { get; private set; }
            public DateTime Date { get; private set; }
            public string Status { get; set; }

            public Job(string jobId, string customerId, string lorryId, string startLocation, string destination, DateTime date, string status)
            {
                JobId = jobId;
                CustomerId = customerId;
                LorryId = lorryId;
                StartLocation = startLocation;
                Destination = destination;
                Date = date;
                Status = status;
            }

            public bool IsAvailable() => Status == "Pending" && string.IsNullOrEmpty(CustomerId);
        }

        private class TransportUnit
        {
            public string TransportUnitId { get; private set; }
            public string LorryId { get; private set; }
            // Removed DriverID, AssistantID, ContainerID; adjust based on actual schema
            public string Status { get; set; }

            public TransportUnit(string transportUnitId, string lorryId, string status)
            {
                TransportUnitId = transportUnitId;
                LorryId = lorryId;
                Status = status;
            }

            public bool IsAvailable() => Status == "Available";
        }
        public class Customer
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            private List<string> _bookedJobs = new List<string>();

            public Customer(string id, string name, string email, string phone)
            {
                Id = id;
                Name = name;
                Email = email;
                Phone = phone;
            }

            public bool BookJob(string jobId)
            {
                if (!string.IsNullOrEmpty(jobId) && !_bookedJobs.Contains(jobId))
                {
                    _bookedJobs.Add(jobId);
                    return true;
                }
                return false;
            }

            public bool CancelBooking(string jobId) // Added to fix CS1061
            {
                if (_bookedJobs.Contains(jobId))
                {
                    _bookedJobs.Remove(jobId);
                    return true;
                }
                return false;
            }

            public List<string> GetBookedJobs() => new List<string>(_bookedJobs);

            public string GetProfile() => $"Name: {Name}, Email: {Email}, Phone: {Phone}";
        }

        public CustomerDashBoard()
        {
            InitializeComponent();
            Instance = this;
            jobList = new List<Job>();
            cust = new Customer("", "", "", ""); // Placeholder constructor
            currentCustomer = new Customer("", "", "", ""); // Initialize to avoid null
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                LoadJobs();
                LoadTransportUnits();
                UpdateUI();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void LoadJobs()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT JobID, CustomerID, LorryID, StartLocation, Destination, Date, Status FROM Job", conn);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);
                    jobs.Clear();
                    if (dt.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow row in dt.Rows)
                        {
                            jobs.Add(new Job(
                                row["JobID"].ToString(),
                                row["CustomerID"].ToString(),
                                row["LorryID"].ToString(),
                                row["StartLocation"].ToString(),
                                row["Destination"].ToString(),
                                Convert.ToDateTime(row["Date"]),
                                row["Status"].ToString()
                            ));
                        }
                    }
                    else
                    {
                        MessageBox.Show("No jobs found in the database. Please add jobs with Status 'Pending'.");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error loading jobs: " + ex.Message);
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
                    SqlDataAdapter da = new SqlDataAdapter("SELECT TransportUnitID, LorryID, Status FROM TransportUnit", conn);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    da.Fill(dt);
                    transportUnits.Clear();
                    if (dt.Rows.Count > 0)
                    {
                        foreach (System.Data.DataRow row in dt.Rows)
                        {
                            transportUnits.Add(new TransportUnit(
                                row["TransportUnitID"].ToString(),
                                row["LorryID"].ToString(),
                                row["Status"].ToString()
                            ));
                        }
                    }
                    else
                    {
                        MessageBox.Show("No transport units found in the database.");
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error loading transport units: " + ex.Message);
                }
            }
        }
        private void UpdateUI()
        {
            UpdateJobComboBox();
            UpdateBookedJobsList();
        }
        private void UpdateJobComboBox()
        {
            cbxAvailableJobs.Items.Clear();
            cbxAvailableJobs.Items.Add("Select a job");
            cbxAvailableJobs.SelectedIndex = 0;
            if (jobs != null && jobs.Count > 0)
            {
                foreach (var job in jobs)
                {
                    if (job.IsAvailable() && (string.IsNullOrEmpty(job.CustomerId) || job.CustomerId != cust.Id))
                    {
                        cbxAvailableJobs.Items.Add($"{job.JobId} - {job.StartLocation} to {job.Destination} (Date: {job.Date:yyyy-MM-dd})");
                    }
                }
                if (cbxAvailableJobs.Items.Count == 1) // Only "Select a job"
                {
                    MessageBox.Show("No available jobs to display. Please check the database or ensure jobs have Status 'Pending' and no CustomerID.");
                }
            }
            else
            {
                MessageBox.Show("No jobs loaded. Please check the database connection or table data.");
            }
        }
        private void UpdateBookedJobsList()
        {
            lstBookedJobs.Items.Clear();
            if (cust != null && cust.GetBookedJobs() != null)
            {
                foreach (var jobId in cust.GetBookedJobs())
                {
                    lstBookedJobs.Items.Add(jobId);
                }
            }
            // No message here; empty list is valid initially
        }

        private void CustomerDashBoard_Load(object sender, EventArgs e)
        {
            LoadData();
            UpdateUI();
        }

        private void btnBookJob_Click(object sender, EventArgs e)
        {
            if (cbxAvailableJobs.SelectedItem != null && cbxAvailableJobs.SelectedIndex > 0)
            {
                string selectedText = cbxAvailableJobs.SelectedItem.ToString();
                string jobId = selectedText.Split('-')[0].Trim();
                if (cust.BookJob(jobId))
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        try
                        {
                            conn.Open();
                            SqlCommand cmd = new SqlCommand("UPDATE Job SET CustomerID = @customerId, Status = 'Booked' WHERE JobId = @jobId", conn);
                            cmd.Parameters.AddWithValue("@customerId", cust.Id);
                            cmd.Parameters.AddWithValue("@jobId", jobId);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                var job = jobs.Find(j => j.JobId == jobId);
                                if (job != null) { job.CustomerId = cust.Id; job.Status = "Booked"; }
                                MessageBox.Show("booked...!");
                                txtNotifications.Text += $"Job {jobId} booked on {DateTime.Now}\r\n";
                                LoadData();
                            }
                            else
                            {
                                MessageBox.Show("Failed to book job. Please try again.");
                            }
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("Database error during job booking: " + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a job from the list or ensure jobs are available.");
            }
        }
       

        private void btnCancelJob_Click(object sender, EventArgs e)
        {
            if (lstBookedJobs.SelectedIndex >= 0)
            {
                string jobId = lstBookedJobs.SelectedItem.ToString();
                if (cust.CancelBooking(jobId))
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        try
                        {
                            conn.Open();
                            SqlCommand cmd = new SqlCommand("UPDATE Job SET CustomerID = NULL, Status = 'Pending' WHERE JobId = @jobId", conn);
                            cmd.Parameters.AddWithValue("@jobId", jobId);
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                var job = jobs.Find(j => j.JobId == jobId);
                                if (job != null) { job.CustomerId = null; job.Status = "Pending"; }
                                MessageBox.Show("canceled");
                                txtNotifications.Text += $"Job {jobId} canceled on {DateTime.Now}\r\n";
                                LoadData(); // Reload to refresh available jobs
                            }
                            else
                            {
                                MessageBox.Show("Failed to cancel job. Please try again.");
                            }
                        }
                        catch (SqlException ex)
                        {
                            MessageBox.Show("Database error during job cancellation: " + ex.Message);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("You can only cancel your own booked jobs!");
                }
            }
            else
            {
                MessageBox.Show("Please select a booked job to cancel!");
            }
        }

        private void txtNotifications_TextChanged(object sender, EventArgs e)
        {

        }
        public void NotifyStatusChange(string jobId, string status)
        {
            Job job = jobs.Find(j => j.JobId == jobId);
            if (job != null && (job.CustomerId == currentCustomer.Id || !string.IsNullOrEmpty(job.CustomerId) && job.CustomerId == currentCustomer.Id))
            {
                string message = $"{jobId} {status.ToLower()}";
                MessageBox.Show(message);
                txtNotifications.Text += $"{message} on {DateTime.Now}\r\n";
                job.Status = status;
                UpdateUI();
            }
        }

        private void Paybtn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Paytxt.Text) && decimal.TryParse(Paytxt.Text, out decimal amount) && amount > 0)
            {
                DialogResult result = MessageBox.Show($"Confirm payment of ${amount} using {Paytxt.Text} for customer {cust.Id}?", "Payment Confirmation", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    txtNotifications.Text += $"Payment of ${amount} using {Paytxt.Text} successful on {DateTime.Now}\r\n";
                    MessageBox.Show("Payment successfully...!");
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid payment method and amount!");
            }
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void cbxAvailableJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxAvailableJobs.SelectedIndex > 0)
            {
                string selectedText = cbxAvailableJobs.SelectedItem.ToString();
                string jobId = selectedText.Split('-')[0].Trim();
                var selectedJob = jobs.Find(j => j.JobId == jobId);
                if (selectedJob != null)
                {
                    MessageBox.Show($"Selected Job Details:\nJob ID: {selectedJob.JobId}\nStart: {selectedJob.StartLocation}\nDestination: {selectedJob.Destination}\nDate: " +
                        $"{selectedJob.Date:yyyy-MM-dd}\nStatus: {selectedJob.Status}");
                }
                else
                {
                    MessageBox.Show("Job details not found. Check job data.");
                }
            }
        }

        private void lstBookedJobs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBookedJobs.SelectedIndex >= 0)
            {
                string jobId = lstBookedJobs.SelectedItem.ToString();
                var selectedJob = jobs.Find(j => j.JobId == jobId);
                if (selectedJob != null)
                {
                    MessageBox.Show($"Selected Booked Job Details:\nJob ID: {selectedJob.JobId}\nStart: {selectedJob.StartLocation}\nDestination: {selectedJob.Destination}\nDate:" +
                        $" {selectedJob.Date:yyyy-MM-dd}\nStatus: {selectedJob.Status}");
                }
                else
                {
                    MessageBox.Show("Booked job details not found. Check job data or synchronization.");
                }
            }
        }
    }

      
}

