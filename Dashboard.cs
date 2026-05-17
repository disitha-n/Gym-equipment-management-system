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
    public partial class Dashboard : Form
    {
        string connectionString = "Data Source=DESKTOP-ULSIMED\\SQLEXPRESS;Initial Catalog=GymEquipmentTracker;Integrated Security=True;TrustServerCertificate=True;";
        public Dashboard()
        {
            InitializeComponent();
        }

        private void LoadDashboardStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Get Equipment Count
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Equipment", conn);
                    lblTotalEquip.Text = cmd1.ExecuteScalar().ToString();

                    // 2. Get Staff Count
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Staff", conn);
                    lblTotalStaff.Text = cmd2.ExecuteScalar().ToString();

                    // 3. Get Maintenance Count
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Maintenance", conn);
                    lblTotalMaint.Text = cmd3.ExecuteScalar().ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard Error: " + ex.Message);
            }
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardStats();

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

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

        private void label1_Click(object sender, EventArgs e)
        {
            Maintainance maint = new Maintainance(); // Note the spelling in your project!
            maint.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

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
