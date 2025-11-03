using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Program1
{
    public partial class HomePage : Form
    {
        public HomePage()
        {
            InitializeComponent();
        }
        public HomePage(string username) : this()
        {
            username = username;
            // Set welcome text now (controls are initialized by InitializeComponent in this constructor chain)
            lblWelcome.Text = $"Welcome, {username}!";
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"This is  profile (placeholder).", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Settings window (placeholder).", "Settings", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                // Closing HomePage will trigger LoginForm's FormClosed handler to Show() the login form again.
                this.Close();
            }
        }
    }


}

