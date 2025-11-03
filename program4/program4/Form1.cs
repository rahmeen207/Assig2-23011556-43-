namespace program4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        
            {
                string username = txtUsername.Text;
                string password = txtPassword.Text;

                if (username == "admin" && password == "1234")
                {
                    CalculatorForm calcForm = new CalculatorForm(username); // pass username
                    calcForm.Show();
                    this.Hide(); // hide login form
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password!");
                }
            }
        }
    }

