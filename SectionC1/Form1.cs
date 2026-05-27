using System;
using System.Data;
using System.Data.SqlClient; // Handles database connectivity
using System.Windows.Forms;

namespace SectionC1
{
    public partial class Form1 : Form
    {
        // Connection string pointing to your database instance
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// 1.2.1 - Inserts a record and displays "Record Added"
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtMake.Text) || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                lblOutput.Text = "Please complete all fields.";
                return;
            }

            string query = "INSERT INTO tblMobilePhones (MobileCode, Make, Quantity) VALUES (@MobileCode, @Make, @Quantity)";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobileCode", txtCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@Make", txtMake.Text.Trim());
                        cmd.Parameters.AddWithValue("@Quantity", Convert.ToInt32(txtQuantity.Text.Trim()));

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        lblOutput.Text = "Record Added";
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                lblOutput.Text = "Error adding record: " + ex.Message;
            }
        }

        /// <summary>
        /// 1.2.2 - Deletes a record matching the MobileCode
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                lblOutput.Text = "Please enter a Mobile Code.";
                return;
            }

            string query = "DELETE FROM tblMobilePhones WHERE MobileCode = @MobileCode";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobileCode", txtCode.Text.Trim());

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            lblOutput.Text = "Record Deleted";
                        }
                        else
                        {
                            lblOutput.Text = "Record NOT Found";
                        }

                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                lblOutput.Text = "Error deleting record: " + ex.Message;
            }
        }

        /// <summary>
        /// 1.2.3 - Finds a record matching the MobileCode and displays "Record Found"
        /// </summary>
        private void btnFind_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                lblOutput.Text = "Please enter a Mobile Code.";
                return;
            }

            string query = "SELECT Make, Quantity FROM tblMobilePhones WHERE MobileCode = @MobileCode";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MobileCode", txtCode.Text.Trim());

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtMake.Text = reader["Make"].ToString();
                                txtQuantity.Text = reader["Quantity"].ToString();
                                lblOutput.Text = "Record Found";
                            }
                            else
                            {
                                lblOutput.Text = "Record NOT Found";
                                txtMake.Clear();
                                txtQuantity.Clear();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblOutput.Text = "Error finding record: " + ex.Message;
            }
        }

        /// <summary>
        /// Utility helper to clean inputs
        /// </summary>
        private void ClearForm()
        {
            txtCode.Clear();
            txtMake.Clear();
            txtQuantity.Clear();
        }
    }
}