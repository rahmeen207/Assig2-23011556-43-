namespace program3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text.Trim();
            string pass = txtPassword.Text;

            if (user.Equals("admin", StringComparison.OrdinalIgnoreCase) && pass == "1234")
            {
                // Create initial book list (or could be empty)
                var books = new System.Collections.Generic.List<Book>
                {
                    new Book { Title = "C# Basics", Author = "A. Author" },
                    new Book { Title = "Algorithms", Author = "B. Writer" },
                    new Book { Title = "Database Systems", Author = "C. Smith" }
                };

                Dashboard dash = new Dashboard(books);
                dash.FormClosed += (s, args) => this.Show();
                this.Hide();
                dash.Show();
            }
            else
            {
                MessageBox.Show("Invalid credentials. Use admin / 1234", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtUsername.Focus();
            }
        }
    }


}

