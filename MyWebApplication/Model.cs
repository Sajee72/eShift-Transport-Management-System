using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace MyWebApplication.Models
{
    // Abstract Base Class
    public abstract class User
    {
        public string Id { get; protected set; }
        public string Name { get; protected set; }
        protected User(string id, string name)
        {
            Id = id;
            Name = name;
        }
        public virtual string GetDetails() => $"ID: {Id}, Name: {Name}";
    }

    // Customer Class
    public class Customer : User
    {
        public string Email { get; private set; }
        public string Phone { get; private set; }
        private List<string> _bookedJobs = new List<string>();
        public Customer(string id, string name, string email, string phone) : base(id, name)
        {
            Email = email;
            Phone = phone;
        }
        public bool BookJob(string jobId)
        {
            if (ValidateJobBooking(jobId))
            {
                _bookedJobs.Add(jobId);
                return true;
            }
            return false;
        }
        public bool CancelBooking(string jobId)
        {
            return _bookedJobs.Remove(jobId);
        }
        public List<string> GetBookedJobs() => new List<string>(_bookedJobs);
        private bool ValidateJobBooking(string jobId)
        {
            return !string.IsNullOrEmpty(jobId) && !_bookedJobs.Contains(jobId);
        }
        public string GetProfile() => $"Name: {Name}, Email: {Email}, Phone: {Phone}";
    }
    // Job Class (Model)
    public class Job
    {
        public string JobId { get; private set; }
        public string CustomerId { get; set; }
        public string LorryId { get; private set; }
        public string StaffId { get; private set; }
        public string StartLocation { get; private set; }
        public string Destination { get; private set; }
        public DateTime Date { get; private set; }
        public string Status { get; set; }
        public string BookedBy { get; set; }
        public Job(string jobId, string customerId, string lorryId, string staffId, string startLocation, string destination, DateTime date, string status, string bookedBy)
        {
            JobId = jobId;
            CustomerId = customerId;
            LorryId = lorryId;
            StaffId = staffId;
            StartLocation = startLocation;
            Destination = destination;
            Date = date;
            Status = status;
            BookedBy = bookedBy;
        }
        public bool IsAvailable() => Status == "Pending" && string.IsNullOrEmpty(BookedBy);
    }

    // TransportUnit Class
    public class TransportUnit
    {
        public string TransportUnitId { get; private set; }
        public string LorryId { get; private set; }
        public string DriverId { get; private set; }
        public string AssistantId { get; private set; }
        public string ContainerId { get; private set; }
        public string Status { get; set; }
        public TransportUnit(string transportUnitId, string lorryId, string driverId, string assistantId, string containerId, string status)
        {
            TransportUnitId = transportUnitId;
            LorryId = lorryId;
            DriverId = driverId;
            AssistantId = assistantId;
            ContainerId = containerId;
            Status = status;
        }
        public bool IsAvailable() => Status == "Available";
    }

    // Notification Class
    public class Notification
    {
        public string CustomerId { get; private set; }
        public string Message { get; private set; }
        public Notification(string customerId, string message)
        {
            CustomerId = customerId;
            Message = message;
        }
        public virtual void Send()
        {
            MessageBox.Show($"Notification to {CustomerId}: {Message}");
        }
    }

    public class AcceptNotification : Notification
    {
        public AcceptNotification(string customerId, string message) : base(customerId, message) { }
        public override void Send() => base.Send();
    }

    public class DeclineNotification : Notification
    {
        public DeclineNotification(string customerId, string message) : base(customerId, message) { }
        public override void Send() => base.Send();
    }
}