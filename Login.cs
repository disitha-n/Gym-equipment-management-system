using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GymEquipmentTracker
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Simple Hardcoded Login for Viva 
            if (txtUsername.Text == "Admin" && txtPassword.Text == "Admin")
            {
                // This opens your Equipment Management form
                Equipment_Management obj = new Equipment_Management();
                obj.Show();
                this.Hide();
            }
            else
            {
                // Error message if they type the wrong thing
                MessageBox.Show("Invalid Login. Please use Admin/Admin.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clears the text from the username and password fields
            txtUsername.Text = "";
            txtPassword.Text = "";

            // Puts the focus back on the username field for easy re-entry
            txtUsername.Focus();
        }

        private void label5_Click(object sender, EventArgs e)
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