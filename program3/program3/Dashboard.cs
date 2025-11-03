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
    public partial class Dashboard : Form
    { 
        
        private List<Book> books;

        public Dashboard()
        {
            InitializeComponent();
        }

        public   Dashboard(List<Book> initialBooks)
        {
            InitializeComponent();
            books = initialBooks ?? new List<Book>();
            // Setup DataGridView columns (if not configured in Designer)
            SetupGrid();
            RefreshGrid();
        }
        private void SetupGrid()
        {
            // If you set columns in Designer, skip this. Otherwise:
            if (dgvBooks.Columns.Count == 0)
            {
                dgvBooks.AutoGenerateColumns = false;
                dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvBooks.MultiSelect = false;
                dgvBooks.AllowUserToAddRows = false;

                dgvBooks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Title", HeaderText = "Title", DataPropertyName = "Title" });
                dgvBooks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Author", HeaderText = "Author", DataPropertyName = "Author" });
                dgvBooks.Columns.Add(new DataGridViewTextBoxColumn { Name = "Available", HeaderText = "Available", DataPropertyName = "Available" });
                dgvBooks.Columns.Add(new DataGridViewTextBoxColumn { Name = "BorrowedBy", HeaderText = "Borrowed By", DataPropertyName = "BorrowedBy" });
                dgvBooks.Columns.Add(new DataGridViewTextBoxColumn { Name = "BorrowedDate", HeaderText = "Borrowed Date", DataPropertyName = "BorrowedDate" });
            }
        }

        // Refresh the grid with all books or a specific list
        private void RefreshGrid(IEnumerable<Book> source = null)
        {
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = (source ?? books).Select(b => new
            {
                b.Title,
                b.Author,
                Available = b.Available ? "Yes" : "No",
                BorrowedBy = string.IsNullOrEmpty(b.BorrowedBy) ? "-" : b.BorrowedBy,
                BorrowedDate = b.BorrowedDate?.ToString("yyyy-MM-dd") ?? "-"
            }).ToList();

            lblInfo.Text = $"Total books: {books.Count} | Available: {books.Count(b => b.Available)} | Borrowed: {books.Count(b => !b.Available)}";
        }
        


        private void btnAddBook_Click(object sender, EventArgs e)
        {
            // Open AddBookForm and pass reference to add new book
            AddBookForm addForm = new AddBookForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                // New book returned via properties
                Book newBook = new Book
                {
                    Title = addForm.BookTitle,
                    Author = addForm.BookAuthor
                };
                books.Add(newBook);
                RefreshGrid();
            }
        }




        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            var available = books.Where(b => b.Available).ToList();
            if (available.Count == 0)
            {
                MessageBox.Show("No available books to borrow.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BorrowBookForm borrowForm = new BorrowBookForm(available);
            if (borrowForm.ShowDialog() == DialogResult.OK)
            {
                // borrowForm returns selected book title and borrower name
                string selectedTitle = borrowForm.SelectedBookTitle;
                string borrower = borrowForm.BorrowerName;

                var book = books.FirstOrDefault(b => b.Title == selectedTitle && b.Available);
                if (book != null)
                {
                    book.Available = false;
                    book.BorrowedBy = borrower;
                    book.BorrowedDate = DateTime.Now;
                    RefreshGrid();
                    MessageBox.Show($"\"{book.Title}\" borrowed by {borrower}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }




        private void btnViewBorrowed_Click(object sender, EventArgs e)
        {
            var borrowed = books.Where(b => !b.Available).ToList();
            if (borrowed.Count == 0)
            {
                MessageBox.Show("No borrowed books.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RefreshGrid(borrowed);
        }
    }


}

