using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MyWebApplication
{
    internal class xcode
    {
        private static SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-AFRR5SS;Initial Catalog=AD;Integrated Security=True"); // Updated to AD

        private static void EnsureConnection()
        {
            if (conn.State == ConnectionState.Closed || conn.State == ConnectionState.Broken)
            {
                conn.Open();
            }
        }

        private static void CloseConnection()
        {
            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
        }

        public static bool Save(string sql)
        {
            bool result = false;
            try
            {
                EnsureConnection();
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    int rows = cmd.ExecuteNonQuery();
                    result = rows > 0;
                    MessageBox.Show(result ? "Data inserted successfully" : "Sorry, retry", result ? "Success" : "Failed",
                        MessageBoxButtons.OK, result ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
            return result;
        }

        public static bool Update(string sql, string confirmationMessage = "Do you want to update?")
        {
            bool result = false;
            if (MessageBox.Show(confirmationMessage, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    EnsureConnection();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int rows = cmd.ExecuteNonQuery();
                        result = rows > 0;
                        MessageBox.Show(result ? "Updated successfully" : "Check again", result ? "Success" : "Failed",
                            MessageBoxButtons.OK, result ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
            return result;
        }

        public static bool Delete(string sql, string confirmationMessage = "Do you want to delete?")
        {
            bool result = false;
            if (MessageBox.Show(confirmationMessage, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    EnsureConnection();
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        int rows = cmd.ExecuteNonQuery();
                        result = rows > 0;
                        MessageBox.Show(result ? "Deleted successfully" : "Check again", result ? "Success" : "Failed",
                            MessageBoxButtons.OK, result ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    CloseConnection();
                }
            }
            return result;
        }
        public static void LoadDataToGrid(string sql, DataGridView grid)
        {
            try
            {
                EnsureConnection();
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
        }

        public static DataTable GetData(string sql)
        {
            DataTable dt = new DataTable();
            try
            {
                EnsureConnection();
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
            return dt;
        }

        public static void LoadFKData(string sql, ComboBox combo, string idColumn, string nameColumn)
        {
            try
            {
                EnsureConnection();
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
                combo.DataSource = dt;
                combo.DisplayMember = nameColumn;
                combo.ValueMember = idColumn;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                CloseConnection();
            }
        }
    }
}