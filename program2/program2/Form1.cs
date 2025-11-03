namespace program2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            {
                if (txtUsername.Text.Trim() == "admin" && txtPassword.Text == "1234")
                {
                    var dash = new DashboardForm();
                    this.Hide();
                    dash.FormClosed += (s, a) => this.Show();
                    dash.Show();
                }
                else
                {
                    MessageBox.Show("Invalid. Try admin / 1234");
                }
            }
        }
    }
}
    

