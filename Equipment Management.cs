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
    public partial class Equipment_Management : Form
    {

        string connectionString = "Data Source=DESKTOP-ULSIMED\\SQLEXPRESS;Initial Catalog=GymEquipmentTracker;Integrated Security=True;TrustServerCertificate=True;";

        public Equipment_Management()
        {
            InitializeComponent();
        }

        private void LoadEquipmentData()
        {
            
        }
                private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadEquipmentData();
        }

        private void btnLoad_Click_1(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
             if (string.IsNullOrWhiteSpace(txtSerial.Text) || string.IsNullOrWhiteSpace(txtName.Text))
    {
        MessageBox.Show("Serial Number and Name are required!");
        return;
    }
    
    try
    {
        string query = "INSERT INTO Equipment (SerialNumber, Name, Brand, PurchaseDate, Status) VALUES (@serial, @name, @brand, @date, @status)";
        
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand(query, conn);
            
            cmd.Parameters.AddWithValue("@serial", txtSerial.Text);
            cmd.Parameters.AddWithValue("@name", txtName.Text);
            cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
            cmd.Parameters.AddWithValue("@date", dtpPurchaseDate.Value);
            cmd.Parameters.AddWithValue("@status", cmbStatus.Text);
            
            conn.Open();
            cmd.ExecuteNonQuery();
            
            MessageBox.Show("Equipment added successfully!");
            
            // Clear form
            txtSerial.Clear();
            txtName.Clear();
            txtBrand.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show("Error: " + ex.Message);
    }
        }

        private void btnLoad_Click_2(object sender, EventArgs e)
        {
            try
            {
                string query = "SELECT SerialNumber, Name, Brand, PurchaseDate, Status FROM Equipment";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvEquipment.DataSource = dt;

                    MessageBox.Show("Data loaded: " + dt.Rows.Count + " rows");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSerial.Clear();
            txtName.Clear();
            txtBrand.Clear();
            dtpPurchaseDate.Value = DateTime.Now;
            cmbStatus.SelectedIndex = -1;
            dgvEquipment.ClearSelection();
        }

        private void dgvEquipment_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvEquipment.SelectedRows[0];

                txtSerial.Text = row.Cells["SerialNumber"].Value.ToString();
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtBrand.Text = row.Cells["Brand"].Value.ToString();

                if (row.Cells["PurchaseDate"].Value != DBNull.Value)
                {
                    dtpPurchaseDate.Value = (DateTime)row.Cells["PurchaseDate"].Value;
                }

                cmbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select equipment to edit");
                return;
            }

            try
            {
                string serial = dgvEquipment.SelectedRows[0].Cells["SerialNumber"].Value.ToString();

                string query = "UPDATE Equipment SET Name=@name, Brand=@brand, PurchaseDate=@date, Status=@status WHERE SerialNumber=@serial";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@serial", serial);
                    cmd.Parameters.AddWithValue("@name", txtName.Text);
                    cmd.Parameters.AddWithValue("@brand", txtBrand.Text);
                    cmd.Parameters.AddWithValue("@date", dtpPurchaseDate.Value);
                    cmd.Parameters.AddWithValue("@status", cmbStatus.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Equipment updated!");

                    // Refresh grid
                    btnLoad_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Staff staff = new Staff();
            staff.Show();
        }

        private void dgvEquipment_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvEquipment_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvEquipment.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string val = e.Value.ToString();

                if (val == "Operational" || val == "Functional")
                {
                    e.CellStyle.BackColor = Color.LightGreen;
                    e.CellStyle.ForeColor = Color.Black;
                }
                else if (val == "Under Maintenance" || val == "Faulty")
                {
                    e.CellStyle.BackColor = Color.Salmon;
                    e.CellStyle.ForeColor = Color.White;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                // We search for matches in Name, Brand, or Serial Number
                string query = "SELECT SerialNumber, Name, Brand, PurchaseDate, Status FROM Equipment " +
                               "WHERE Name LIKE @search OR Brand LIKE @search OR SerialNumber LIKE @search";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    // The % signs mean "contains" - so searching "Tread" finds "Treadmill"
                    cmd.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvEquipment.DataSource = dt;

                    if (dt.Rows.Count == 0)
                    {
                        MessageBox.Show("No equipment found matching that search.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Maintainance maint = new Maintainance(); 
            maint.Show();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // 1. Check if a row is actually selected
            if (dgvEquipment.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select an equipment record from the list to delete.");
                return;
            }

            // 2. Ask for confirmation (Safety first!)
            DialogResult result = MessageBox.Show("Are you sure you want to delete this equipment? This action cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    // 3. Get the Serial Number from the selected row
                    string serial = dgvEquipment.SelectedRows[0].Cells["SerialNumber"].Value.ToString();

                    // 4. Run the SQL Delete command
                    string query = "DELETE FROM Equipment WHERE SerialNumber = @serial";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@serial", serial);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Equipment record deleted successfully!");

                        // 5. Clear the textboxes
                        txtSerial.Clear();
                        txtName.Clear();
                        txtBrand.Clear();
                        cmbStatus.SelectedIndex = -1;

                        // 6. Refresh the grid so the item disappears
                        btnLoad_Click_2(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
    }
