using Microsoft.VisualBasic.ApplicationServices;
using System.Diagnostics;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Assig2_23011556_043_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProgram1_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Users\HP\source\repos\Program1\Program1\bin\Debug\net8.0-windows\Program1.exe");
        }

        private void btnProgram2_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Users\HP\source\repos\program2\program2\bin\Debug\net8.0-windows\program2.exe");
        }

        private void btnProgram3_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Users\HP\source\repos\program3\program3\bin\Debug\net8.0-windows\program3.exe");

        }

        private void btnProgram4_Click(object sender, EventArgs e)
        {
            Process.Start(@"C:\Users\HP\source\repos\program4\program4\bin\Debug\net8.0-windows\program4.exe");
            
        }
    }
}
