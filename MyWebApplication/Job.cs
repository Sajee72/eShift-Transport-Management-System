using System;
using System.Windows.Forms;
using MyWebApplication;

namespace MyWebApplication
{
    public class Job
    {
        public string JobID { get; set; }
        public string CustomerID { get; set; }
        public string StartLocation { get; set; }
        public string Destination { get; set; }
        public string Status { get; set; }
        public DateTime Date { get; set; }

        public bool UpdateJob(string customMessage = "Do you want to update this job?")
        {
            string sql = $"UPDATE Job SET CustomerID='{CustomerID}', StartLocation='{StartLocation}', Destination='{Destination}', Status='{Status}', Date='{Date}' WHERE JobID='{JobID}'";
            return xcode.Update(sql, customMessage); // Added customMessage
        }

        public bool DeleteJob(string customMessage = "Do you want to delete this job?")
        {
            string sql = $"DELETE FROM Job WHERE JobID='{JobID}'";
            return xcode.Delete(sql, customMessage); // New method for delete
        }

        public void LoadJobs(DataGridView grid)
        {
            xcode.LoadDataToGrid("SELECT JobID, CustomerID, StartLocation, Destination, Status, Date FROM Job", grid);
        }

        public void LoadStaff(DataGridView grid)
        {
            xcode.LoadDataToGrid("SELECT StaffID, FullName, Role, Phone FROM Staff", grid); // Changed StaffTypeID to Role (adjust if different)
        }

        public void LoadLorries(DataGridView grid)
        {
            xcode.LoadDataToGrid("SELECT LorryID, LorryNumber, LoadCapacity, Status FROM Lorry", grid); // Changed Capacity to LoadCapacity, ContainerID to Status (adjust if different)
        }

        public void LoadMaintenance(DataGridView grid)
        {
            xcode.LoadDataToGrid("SELECT MaintenanceID, LorryID, MaintenanceDate, Cost, Notes FROM Maintenance", grid); // Changed Description to Notes (adjust if different)
        }
    }
}