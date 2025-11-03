using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace program4
{
    public partial class CalculatorForm : Form
    {

        private string username;
        private List<string> history = new List<string>();

        public CalculatorForm(string user)
        {
            InitializeComponent();
            username = user;
            this.Text = $"Calculator - {username}";
        }
        public CalculatorForm()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double result = num1 * num2;
            MessageBox.Show($"Result: {result}");
            history.Add($"{num1} * {num2} = {result}");
        }



        private void btnAdd_Click(object sender, EventArgs e)
        {
            
                double num1 = double.Parse(txtNum1.Text);
                double num2 = double.Parse(txtNum2.Text);
                double result = num1 + num2;
                MessageBox.Show($"Result: {result}");
                history.Add($"{num1} + {num2} = {result}");

            }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            if (num2 == 0)
            {
                MessageBox.Show("Cannot divide by zero!");
                return;
            }
            double result = num1 / num2;
            MessageBox.Show($"Result: {result}");
            history.Add($"{num1} / {num2} = {result}");
        }



        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoryForm historyForm = new HistoryForm(history);
            historyForm.Show();
        }



        private void btnSubtract_Click(object sender, EventArgs e)
        {
            double num1 = double.Parse(txtNum1.Text);
            double num2 = double.Parse(txtNum2.Text);
            double result = num1 - num2;
            MessageBox.Show($"Result: {result}");
            history.Add($"{num1} - {num2} = {result}");
        }


    }
}
