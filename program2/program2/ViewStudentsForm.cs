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
    public partial class ViewStudentsForm : Form
    {
        public ViewStudentsForm()
        {
            InitializeComponent();
        }

       

        private void ViewStudentsForm_Load(object sender, EventArgs e)
        {
            dgvStudents.DataSource = StudentRepository.Students;
        }
        private void dgvStudents_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // if Delete button clicked
            if (e.RowIndex >= 0 && dgvStudents.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                int id = (int)dgvStudents.Rows[e.RowIndex].Cells["colId"].Value;
                if (MessageBox.Show("Delete this student?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    StudentRepository.Delete(id);
                }
            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            
        }




        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
