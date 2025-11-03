namespace Program1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username.Equals("admin", StringComparison.OrdinalIgnoreCase) && password == "1234")
            {
                // Open HomePage and pass username
                HomePage home = new HomePage(username);

                // When HomePage closes (on logout), show the LoginForm again
                home.FormClosed += (s, args) =>
                {
                    // Optional: clear password and username if you want
                    txtPassword.Clear();
                    txtUsername.Clear();
                    this.Show();
                };

                this.Hide();
                home.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }


}

