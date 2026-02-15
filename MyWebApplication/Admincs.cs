using System.Data;
using System.Data.SqlClient;

namespace MyWebApplication
{
    public class Admincs
    {
        // Properties for Admin entity
        public string AdminID { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }

        // Connection string - only ONE copy here
        private readonly string connStr = @"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True";

        // Get all admins
        public DataTable GetAllAdmins()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Admins", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Search admins by ID or FullName
        public DataTable SearchAdmins(string searchText)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Admins WHERE AdminID LIKE @search OR FullName LIKE @search";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Add new admin
        public void AddAdmin()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "INSERT INTO Admins (AdminID, FullName, Username, Password, Email) VALUES (@id, @name, @user, @pass, @mail)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", AdminID);
                cmd.Parameters.AddWithValue("@name", FullName);
                cmd.Parameters.AddWithValue("@user", Username);
                cmd.Parameters.AddWithValue("@pass", Password);
                cmd.Parameters.AddWithValue("@mail", Email);
                cmd.ExecuteNonQuery();
            }
        }

        // Update existing admin
        public void UpdateAdmin()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "UPDATE Admins SET FullName=@name, Username=@user, Password=@pass, Email=@mail WHERE AdminID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", AdminID);
                cmd.Parameters.AddWithValue("@name", FullName);
                cmd.Parameters.AddWithValue("@user", Username);
                cmd.Parameters.AddWithValue("@pass", Password);
                cmd.Parameters.AddWithValue("@mail", Email);
                cmd.ExecuteNonQuery();
            }
        }

        // Delete admin by ID
        public void DeleteAdmin()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "DELETE FROM Admins WHERE AdminID=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", AdminID);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
