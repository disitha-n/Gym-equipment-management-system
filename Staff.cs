using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GymEquipmentTracker
{
    public partial class Staff : Form
    {
        string connectionString = "Data Source=DESKTOP-ULSIMED\\SQLEXPRESS;Initial Catalog=GymEquipmentTracker;Integrated Security=True;TrustServerCertificate=True;";
        public Staff()
        {
            InitializeComponent();
        }
        private void LoadStaffData()
        {
            try
            {
                string query = "SELECT StaffID, FirstName, LastName, ContactNo, Role FROM Staff";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvStaff.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadStaffData();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First Name and Last Name are required!");
                return;
            }

            try
            {
                string query = "INSERT INTO Staff (FirstName, LastName, ContactNo, Role) VALUES (@first, @last, @contact, @role)";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@first", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@last", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Staff added!");

                    txtStaffID.Text = "";
                    txtFirstName.Clear();
                    txtLastName.Clear();
                    txtContact.Clear();
                    cmbRole.SelectedIndex = -1;

                    LoadStaffData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select staff to edit");
                return;
            }

            try
            {
                int id = (int)dgvStaff.SelectedRows[0].Cells["StaffID"].Value;

                string query = "UPDATE Staff SET FirstName=@first, LastName=@last, ContactNo=@contact, Role=@role WHERE StaffID=@id";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@first", txtFirstName.Text);
                    cmd.Parameters.AddWithValue("@last", txtLastName.Text);
                    cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.Text);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Staff updated!");
                    LoadStaffData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select staff to delete");
                return;
            }

            DialogResult result = MessageBox.Show("Delete this staff member?", "Confirm", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = (int)dgvStaff.SelectedRows[0].Cells["StaffID"].Value;

                    string query = "DELETE FROM Staff WHERE StaffID = @id";

                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);

                        conn.Open();
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Staff deleted!");

                        txtStaffID.Text = "";
                        txtFirstName.Clear();
                        txtLastName.Clear();
                        txtContact.Clear();
                        cmbRole.SelectedIndex = -1;

                        LoadStaffData();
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
            txtStaffID.Text = "";
            txtFirstName.Clear();
            txtLastName.Clear();
            txtContact.Clear();
            cmbRole.SelectedIndex = -1;
            dgvStaff.ClearSelection();
        }

        private void dgvStaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvStaff.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvStaff.SelectedRows[0];

                txtStaffID.Text = row.Cells["StaffID"].Value.ToString();
                txtFirstName.Text = row.Cells["FirstName"].Value.ToString();
                txtLastName.Text = row.Cells["LastName"].Value.ToString();
                txtContact.Text = row.Cells["ContactNo"].Value.ToString();
                cmbRole.Text = row.Cells["Role"].Value.ToString();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Maintainance maintenanceForm = new Maintainance();
            maintenanceForm.Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Equipment_Management equip = new Equipment_Management();
            equip.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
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
