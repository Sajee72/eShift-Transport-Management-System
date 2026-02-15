using System;
using System.Collections;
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
using MyWebApplication;


namespace MyWebApplication
{
    public partial class AdminDashBoard : Form
    {
        private Form activeForm;
        private DatabaseHelper dbHelper;
        public AdminDashBoard()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            Searchtxt.TextChanged += new EventHandler(Searchtxt_TextChanged);
        }
        private void OpenChildForm(Form childForm, bool isNew)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            this.Controls.Add(childForm);
            childForm.Show();
        }
        private void AdminDashBoard_Load(object sender, EventArgs e)
        {
            if (dataGridViewAdmin == null || Searchtxt == null || Adminbtn == null || Lorrybtn == null ||
                 Loadbtn == null || Staffbtn == null || TransportOperationsbtn == null ||
                 Customerbtn == null || ReportGenerationbtn == null || Jobbtn == null || Paybtn == null || logoutbtn == null ||
                 reportgriview == null)
            {
                MessageBox.Show("One or more controls are not initialized! Check AdminDashBoard.Designer.cs.");
            }
            else
            {
                LoadDashboardGrid();
                LoadAcceptedJobs();
                InitializeReportGrid();
            }
        }
        private void LoadDashboardGrid()
        {
            try
            {
                DataTable table = dbHelper.GetData("SELECT JobID, CustomerID, StartLocation, Status FROM Job");
                if (table == null || table.Rows.Count == 0)
                {
                    MessageBox.Show("No jobs found!");
                    dataGridViewAdmin.DataSource = null;
                }
                else
                {
                    dataGridViewAdmin.DataSource = table;
                    dataGridViewAdmin.Refresh();
                    MessageBox.Show($"Loaded {table.Rows.Count} rows successfully in main grid!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard grid: " + ex.Message);
                dataGridViewAdmin.DataSource = null;
            }
        }
        private void LoadAcceptedJobs()
        {
            try
            {
                DataTable table = dbHelper.GetData("SELECT JobID, CustomerID, StartLocation, Status FROM Job WHERE Status = 'Accepted'");
                if (table == null || table.Rows.Count == 0)
                {
                    MessageBox.Show("No accepted jobs found!");
                    reportgriview.DataSource = null;
                }
                else
                {
                    reportgriview.DataSource = table;
                    reportgriview.Columns["JobID"].HeaderText = "Job ID";
                    reportgriview.Columns["CustomerID"].HeaderText = "Customer ID";
                    reportgriview.Columns["StartLocation"].HeaderText = "Start Location";
                    reportgriview.Columns["Status"].HeaderText = "Status";
                    reportgriview.AutoResizeColumns();
                    reportgriview.Refresh();
                    MessageBox.Show($"Loaded {table.Rows.Count} accepted jobs successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading accepted jobs: " + ex.Message);
                reportgriview.DataSource = null;
            }
        }
        private void InitializeReportGrid()
        {
            if (reportgriview.Columns.Count == 0)
            {
                reportgriview.Columns.Add("JobIDStatus", "Job ID Status");
            }
        }
        public void AddToReportGrid(string jobId) // Ensure this is public
        {
            if (reportgriview.InvokeRequired)
            {
                reportgriview.Invoke(new Action<string>(AddToReportGrid), jobId);
            }
            else
            {
                reportgriview.Rows.Add($"{jobId} accepted");
            }
        }

        private void LoadAdminData()
        {
           
        }
        private void LoadTable(string query)
        {
            try
            {
                DataTable table = dbHelper.GetData(query);
                if (table == null || table.Rows.Count == 0)
                {
                    MessageBox.Show("No admin data found in Users table! Ensure 'adminuser' and 'pass123' exist.");
                    dataGridViewAdmin.DataSource = null;
                }
                else
                {
                    dataGridViewAdmin.DataSource = table;
                    dataGridViewAdmin.Refresh();
                    MessageBox.Show($"Loaded {table.Rows.Count} rows successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message + " - Verify database connection.");
                dataGridViewAdmin.DataSource = null;
            }
        }


        private void searchbtn_Click(object sender, EventArgs e)
        {
            string searchValue = Searchtxt.Text.Trim();
            if (!string.IsNullOrEmpty(searchValue))
            {
                try
                {
                    string query = @"
                    SELECT TOP 10 'Job' AS Source, JobID, CustomerID, StartLocation, NULL AS EndLocation, Status
                    FROM Job WHERE Status = 'Pending' AND (JobID LIKE @searchValue OR CustomerID LIKE @searchValue OR StartLocation LIKE @searchValue)
                    UNION
                    SELECT TOP 10 'User' AS Source, Username, NULL AS CustomerID, NULL AS StartLocation, NULL AS EndLocation, UserType
                    FROM Users WHERE Username LIKE @searchValue OR UserType LIKE @searchValue
                    UNION
                    SELECT TOP 10 'TransportUnit' AS Source, TransportUnitID, NULL AS CustomerID, NULL AS StartLocation, NULL AS EndLocation, Status
                    FROM TransportUnit WHERE TransportUnitID LIKE @searchValue OR Status LIKE @searchValue
                    ORDER BY 1, 2";
                    DataTable table = dbHelper.GetData(query,
                        new SqlParameter("@searchValue", "%" + searchValue + "%"));
                    if (table == null || table.Rows.Count == 0)
                    {
                        MessageBox.Show("No results found for the search criteria!");
                        dataGridViewAdmin.DataSource = null;
                    }
                    else
                    {
                        dataGridViewAdmin.DataSource = table;
                        dataGridViewAdmin.Refresh();
                        MessageBox.Show($"Found {table.Columns.Count} columns across {table.Rows.Count} rows!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching: " + ex.Message);
                    dataGridViewAdmin.DataSource = null;
                }
            }
            else
            {
                dataGridViewAdmin.DataSource = null;
            }
        }
       


        private void dataGridViewAdmin_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewAdmin.Rows[e.RowIndex];
                ShowRowDetails(row);
            }
        }
        private void ShowRowDetails(DataGridViewRow row)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < dataGridViewAdmin.Columns.Count; i++)
            {
                string colName = dataGridViewAdmin.Columns[i].Name;
                object val = row.Cells[i].Value;
                sb.AppendLine($"{colName}: {val}");
            }
            MessageBox.Show(sb.ToString(), "Record details");
        }

        private void Adminbtn_Click(object sender, EventArgs e)
        {
            new Admin().Show(); // Open as standalone form
        }

        private void Lorrybtn_Click(object sender, EventArgs e)
        {
            new Lorry().Show(); 
        }

        private void Loadbtn_Click(object sender, EventArgs e)
        {
            new ManageLoads().Show(); 
        }

        private void Staffbtn_Click(object sender, EventArgs e)
        {
            new Staff().Show(); 
        }

        private void TransportOperationsbtn_Click(object sender, EventArgs e)
        {
            new ManageTransportUnit().Show(); 
        }

        private void Customerbtn_Click(object sender, EventArgs e)
        {
            new ManageCustomers().Show(); 
        }

        private void ReportGenerationbtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Report generation feature is not implemented yet.");
        }

        private void logoutbtn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Logout successfully!");
            this.Close();
            new Login().Show();
        }

        private void Jobbtn_Click(object sender, EventArgs e)
        {
            JobForm jobForm = new JobForm();
            jobForm.FormClosed += (s, args) => this.Show(); // Show AdminDashBoard when JobForm closes
            jobForm.Show();
            this.Hide();
        }

        private void Paybtn_Click(object sender, EventArgs e)
        {
            new Payment().Show(); 
        }

        private void Searchtxt_TextChanged(object sender, EventArgs e)
        {
            string searchValue = Searchtxt.Text.Trim();
            if (!string.IsNullOrEmpty(searchValue))
            {
                try
                {
                    string query = @"
                    SELECT TOP 10 'Job' AS Source, JobID, CustomerID, StartLocation, NULL AS EndLocation, Status
                    FROM Job WHERE Status = 'Pending' AND (JobID LIKE @searchValue OR CustomerID LIKE @searchValue OR StartLocation LIKE @searchValue)
                    UNION
                    SELECT TOP 10 'User' AS Source, Username, NULL AS CustomerID, NULL AS StartLocation, NULL AS EndLocation, UserType
                    FROM Users WHERE Username LIKE @searchValue OR UserType LIKE @searchValue
                    UNION
                    SELECT TOP 10 'TransportUnit' AS Source, TransportUnitID, NULL AS CustomerID, NULL AS StartLocation, NULL AS EndLocation, Status
                    FROM TransportUnit WHERE TransportUnitID LIKE @searchValue OR Status LIKE @searchValue
                    ORDER BY 1, 2";
                    DataTable table = dbHelper.GetData(query,
                        new SqlParameter("@searchValue", "%" + searchValue + "%"));
                    if (table == null || table.Rows.Count == 0)
                    {
                        dataGridViewAdmin.DataSource = null;
                    }
                    else
                    {
                        dataGridViewAdmin.DataSource = table;
                        dataGridViewAdmin.Refresh();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching: " + ex.Message);
                    dataGridViewAdmin.DataSource = null;
                }
            }
            else
            {
                dataGridViewAdmin.DataSource = null;
            }
        }



    

        private void reportgriview_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string jobIdStatus = reportgriview.Rows[e.RowIndex].Cells["JobIDStatus"].Value?.ToString() ?? "";
                string jobId = jobIdStatus.Split(' ')[0]; //Extract "J001" from "J001 accepted"
                if (!string.IsNullOrEmpty(jobId))
                {
                    MessageBox.Show($"Selected Job: {jobId}");
                }
            }
        }
    }
    public class DatabaseHelper
    {
        private string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";

        public DataTable GetData(string query, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                try
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddRange(parameters);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    throw new Exception("Database error: " + ex.Message);
                }
            }
            return dt;
        }
    }

}

    


   
   