using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace program2
{
    public partial class AddStudentForm : Form
    {
        public AddStudentForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name)) { MessageBox.Show("Enter name"); return; }

            if (!int.TryParse(txtAge.Text.Trim(), out int age) || age <= 0)
            { MessageBox.Show("Enter valid age"); return; }

            string cls = txtClass.Text.Trim();
            if (string.IsNullOrEmpty(cls)) { MessageBox.Show("Enter class"); return; }

            StudentRepository.Add(name, age, cls);
            MessageBox.Show("Saved!");
            txtName.Clear(); txtAge.Clear(); txtClass.Clear();
        }
    }
}

        
    

