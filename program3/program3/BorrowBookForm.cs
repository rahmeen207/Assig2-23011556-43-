using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace program3
{
    public partial class BorrowBookForm : Form
    {
        private List<Book> availableBooks;


        public string SelectedBookTitle { get; private set; }
        public string BorrowerName { get; private set; }

        public BorrowBookForm()
        {
            InitializeComponent();
        }

        public BorrowBookForm(List<Book> availableBooks)
        {
            InitializeComponent();
            this.availableBooks = availableBooks ?? new List<Book>();
            // populate listbox
            lstAvailableBooks.Items.Clear();
            foreach (var b in availableBooks)
            {
                lstAvailableBooks.Items.Add($"{b.Title} - {b.Author}");
            }
            if (lstAvailableBooks.Items.Count > 0)
                lstAvailableBooks.SelectedIndex = 0;
        }
        

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (lstAvailableBooks.SelectedItem == null)
            {
                MessageBox.Show("Select a book.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selected = lstAvailableBooks.SelectedItem.ToString();
            string title = selected.Split(new[] { " - " }, StringSplitOptions.None)[0].Trim();
            string borrower = txtBorrower.Text.Trim();

            if (string.IsNullOrEmpty(borrower))
            {
                MessageBox.Show("Enter borrower name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBorrower.Focus();
                return;
            }

            SelectedBookTitle = title;
            BorrowerName = borrower;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelBorrow_Click(object sender, EventArgs e)
        {
            
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
    }
}
