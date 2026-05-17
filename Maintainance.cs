using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GymEquipmentTracker
{
    public partial class Maintainance : Form
    {
        string connectionString = "Data Source=DESKTOP-ULSIMED\\SQLEXPRESS;Initial Catalog=GymEquipmentTracker;Integrated Security=True;TrustServerCertificate=True;";
        public Maintainance()
        {
            InitializeComponent();
        }
        private void LoadMaintenanceData()
        {
            try
            {
                string query = "SELECT MaintenanceID, SerialNumber, StaffID, ReportedDate, IssueDescription FROM Maintenance ORDER BY ReportedDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvMaintenance.DataSource = dt;
                    dgvMaintenance.Columns["MaintenanceID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Maintainance_Load(object sender, EventArgs e)
        {

        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadMaintenanceData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSerialNo.Text) ||
      string.IsNullOrWhiteSpace(txtStaffID.Text) ||
      string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Serial Number, Staff ID, and Description are required!");
                return;
            }

            try
            {
                string query = "INSERT INTO Maintenance (SerialNumber, StaffID, ReportedDate, IssueDescription) VALUES (@serial, @staff, @date, @desc)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@serial", txtSerialNo.Text);
                    cmd.Parameters.AddWithValue("@staff", Convert.ToInt32(txtStaffID.Text));
                    cmd.Parameters.AddWithValue("@date", dtpReportedDate.Value);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Maintenance record added!");

                    // Clear form
                    txtSerialNo.Clear();
                    txtStaffID.Clear();
                    txtDescription.Clear();
                    dtpReportedDate.Value = DateTime.Now;

                    // Refresh grid
                    LoadMaintenanceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMaintenance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to delete");
                return;
            }

            DialogResult result = MessageBox.Show("Delete this maintenance record?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = (int)dgvMaintenance.SelectedRows[0].Cells["MaintenanceID"].Value;

                    string query = "DELETE FROM Maintenance WHERE MaintenanceID = @id";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Record deleted!");
                        LoadMaintenanceData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSerialNo.Clear();
            txtStaffID.Clear();
            txtDescription.Clear();
            dtpReportedDate.Value = DateTime.Now;
            dgvMaintenance.ClearSelection();

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMaintenance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a record to edit");
                return;
            }

            try
            {
                int id = (int)dgvMaintenance.SelectedRows[0].Cells["MaintenanceID"].Value;

                string query = "UPDATE Maintenance SET SerialNumber=@serial, StaffID=@staff, ReportedDate=@date, IssueDescription=@desc WHERE MaintenanceID=@id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@serial", txtSerialNo.Text);
                    cmd.Parameters.AddWithValue("@staff", Convert.ToInt32(txtStaffID.Text));
                    cmd.Parameters.AddWithValue("@date", dtpReportedDate.Value);
                    cmd.Parameters.AddWithValue("@desc", txtDescription.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Record updated!");
                    LoadMaintenanceData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Get Total Number of Issues
                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM Maintenance", conn);
                    int totalIssues = (int)cmdTotal.ExecuteScalar();

                    // 2. Get the most frequently broken Equipment Serial Number
                    // This is a "Smart" query for your report
                    string topIssueQuery = "SELECT TOP 1 SerialNumber FROM Maintenance GROUP BY SerialNumber ORDER BY COUNT(*) DESC";
                    SqlCommand cmdTop = new SqlCommand(topIssueQuery, conn);
                    object result = cmdTop.ExecuteScalar();
                    string mostBroken = result != null ? result.ToString() : "None";

                    // 3. Construct the "Report" string
                    string reportBody = "=== GYM MAINTENANCE ANALYTICS REPORT ===\n\n" +
                                        $"Date Generated: {DateTime.Now.ToShortDateString()}\n" +
                                        $"------------------------------------------\n" +
                                        $"Total Maintenance Logs: {totalIssues}\n" +
                                        $"Most Frequent Issue Item (Serial): {mostBroken}\n\n" +
                                        "Recommendation:\n" +
                                        (totalIssues > 5 ? "- High maintenance volume detected. Consider equipment replacement." : "- Maintenance levels are stable.") +
                                        "\n\n--- End of Report ---";

                    // 4. Show the report in a professional-looking MessageBox
                    MessageBox.Show(reportBody, "Maintenance Summary Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Report Error: " + ex.Message);
            }
        }

        private void dgvMaintenance_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMaintenance.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvMaintenance.SelectedRows[0];

                txtSerialNo.Text = row.Cells["SerialNumber"].Value.ToString();
                txtStaffID.Text = row.Cells["StaffID"].Value.ToString();
                txtDescription.Text = row.Cells["IssueDescription"].Value.ToString();

                if (row.Cells["ReportedDate"].Value != DBNull.Value)
                {
                    dtpReportedDate.Value = (DateTime)row.Cells["ReportedDate"].Value;
                }
            }  
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void panel5_Paint(object sender, PaintEventArgs e)
        {
           
            
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Equipment_Management equip = new Equipment_Management();
            equip.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff stf = new Staff();
            stf.Show();
            this.Hide();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            Login log = new Login();
            log.Show();
            this.Close(); // Shuts down the current form session
        }

        private void label14_Click(object sender, EventArgs e)
        {
            {
                DialogResult result = MessageBox.Show("Are you sure you want to exit the system?", "Exit Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
        }
    }
}
