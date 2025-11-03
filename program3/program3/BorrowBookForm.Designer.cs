namespace program3
{
    partial class BorrowBookForm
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
            label1 = new Label();
            lstAvailableBooks = new ListBox();
            label2 = new Label();
            txtBorrower = new TextBox();
            btnBorrow = new Button();
            btnCancelBorrow = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 33);
            label1.Name = "label1";
            label1.Size = new Size(190, 25);
            label1.TabIndex = 0;
            label1.Text = "Select book to borrow";
            // 
            // lstAvailableBooks
            // 
            lstAvailableBooks.FormattingEnabled = true;
            lstAvailableBooks.ItemHeight = 25;
            lstAvailableBooks.Location = new Point(287, 24);
            lstAvailableBooks.Name = "lstAvailableBooks";
            lstAvailableBooks.Size = new Size(180, 129);
            lstAvailableBooks.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 191);
            label2.Name = "label2";
            label2.Size = new Size(136, 25);
            label2.TabIndex = 2;
            label2.Text = "Borrower Name";
            // 
            // txtBorrower
            // 
            txtBorrower.Location = new Point(297, 191);
            txtBorrower.Name = "txtBorrower";
            txtBorrower.Size = new Size(150, 31);
            txtBorrower.TabIndex = 3;
            // 
            // btnBorrow
            // 
            btnBorrow.Location = new Point(204, 284);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(112, 34);
            btnBorrow.TabIndex = 4;
            btnBorrow.Text = "Borrow";
            btnBorrow.UseVisualStyleBackColor = true;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // btnCancelBorrow
            // 
            btnCancelBorrow.Location = new Point(442, 273);
            btnCancelBorrow.Name = "btnCancelBorrow";
            btnCancelBorrow.Size = new Size(112, 34);
            btnCancelBorrow.TabIndex = 5;
            btnCancelBorrow.Text = "Cancel";
            btnCancelBorrow.UseVisualStyleBackColor = true;
            btnCancelBorrow.Click += btnCancelBorrow_Click;
            // 
            // BorrowBookForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCancelBorrow);
            Controls.Add(btnBorrow);
            Controls.Add(txtBorrower);
            Controls.Add(label2);
            Controls.Add(lstAvailableBooks);
            Controls.Add(label1);
            Name = "BorrowBookForm";
            Text = "BorrowBookForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox lstAvailableBooks;
        private Label label2;
        private TextBox txtBorrower;
        private Button btnBorrow;
        private Button btnCancelBorrow;
    }
}