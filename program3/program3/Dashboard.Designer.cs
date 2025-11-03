namespace program3
{
    partial class Dashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvBooks = new DataGridView();
            btnAddBook = new Button();
            btnBorrowBook = new Button();
            btnViewBorrowed = new Button();
            lblInfo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // dgvBooks
            // 
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(197, 12);
            dgvBooks.Name = "dgvBooks";
            dgvBooks.RowHeadersWidth = 62;
            dgvBooks.Size = new Size(360, 225);
            dgvBooks.TabIndex = 0;
            // 
            // btnAddBook
            // 
            btnAddBook.BackColor = Color.RosyBrown;
            btnAddBook.Location = new Point(94, 288);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(112, 34);
            btnAddBook.TabIndex = 1;
            btnAddBook.Text = "AddBook";
            btnAddBook.UseVisualStyleBackColor = false;
            btnAddBook.Click += btnAddBook_Click;
            // 
            // btnBorrowBook
            // 
            btnBorrowBook.BackColor = Color.Salmon;
            btnBorrowBook.Location = new Point(304, 288);
            btnBorrowBook.Name = "btnBorrowBook";
            btnBorrowBook.Size = new Size(132, 34);
            btnBorrowBook.TabIndex = 2;
            btnBorrowBook.Text = "BorrowBook";
            btnBorrowBook.UseVisualStyleBackColor = false;
            btnBorrowBook.Click += btnBorrowBook_Click;
            // 
            // btnViewBorrowed
            // 
            btnViewBorrowed.BackColor = Color.IndianRed;
            btnViewBorrowed.Location = new Point(504, 288);
            btnViewBorrowed.Name = "btnViewBorrowed";
            btnViewBorrowed.Size = new Size(184, 34);
            btnViewBorrowed.TabIndex = 3;
            btnViewBorrowed.Text = "ViewBorrowedBooks";
            btnViewBorrowed.UseVisualStyleBackColor = false;
            btnViewBorrowed.Click += btnViewBorrowed_Click;
            // 
            // lblInfo
            // 
            lblInfo.AutoSize = true;
            lblInfo.Location = new Point(728, 293);
            lblInfo.Name = "lblInfo";
            lblInfo.Size = new Size(43, 25);
            lblInfo.TabIndex = 4;
            lblInfo.Text = "info";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblInfo);
            Controls.Add(btnViewBorrowed);
            Controls.Add(btnBorrowBook);
            Controls.Add(btnAddBook);
            Controls.Add(dgvBooks);
            Name = "Dashboard";
            Text = "Dashboard";
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvBooks;
        private Button btnAddBook;
        private Button btnBorrowBook;
        private Button btnViewBorrowed;
        private Label lblInfo;
    }
}