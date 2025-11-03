namespace Assig2_23011556_043_
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnProgram1 = new Button();
            btnProgram2 = new Button();
            btnProgram3 = new Button();
            btnProgram4 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(214, 32);
            label1.Name = "label1";
            label1.Size = new Size(338, 38);
            label1.TabIndex = 0;
            label1.Text = "Welcome To My Projects";
            // 
            // btnProgram1
            // 
            btnProgram1.Location = new Point(309, 95);
            btnProgram1.Name = "btnProgram1";
            btnProgram1.Size = new Size(112, 34);
            btnProgram1.TabIndex = 1;
            btnProgram1.Text = "LoginForm";
            btnProgram1.UseVisualStyleBackColor = true;
            btnProgram1.Click += btnProgram1_Click;
            // 
            // btnProgram2
            // 
            btnProgram2.Location = new Point(265, 169);
            btnProgram2.Name = "btnProgram2";
            btnProgram2.Size = new Size(210, 34);
            btnProgram2.TabIndex = 2;
            btnProgram2.Text = "StudentManagement";
            btnProgram2.UseVisualStyleBackColor = true;
            btnProgram2.Click += btnProgram2_Click;
            // 
            // btnProgram3
            // 
            btnProgram3.Location = new Point(300, 228);
            btnProgram3.Name = "btnProgram3";
            btnProgram3.Size = new Size(139, 34);
            btnProgram3.TabIndex = 3;
            btnProgram3.Text = "LibraryBook";
            btnProgram3.UseVisualStyleBackColor = true;
            btnProgram3.Click += btnProgram3_Click;
            // 
            // btnProgram4
            // 
            btnProgram4.Location = new Point(265, 302);
            btnProgram4.Name = "btnProgram4";
            btnProgram4.Size = new Size(222, 34);
            btnProgram4.TabIndex = 4;
            btnProgram4.Text = "SimpleCalculator";
            btnProgram4.UseVisualStyleBackColor = true;
            btnProgram4.Click += btnProgram4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.DarkSalmon;
            ClientSize = new Size(800, 450);
            Controls.Add(btnProgram4);
            Controls.Add(btnProgram3);
            Controls.Add(btnProgram2);
            Controls.Add(btnProgram1);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnProgram1;
        private Button btnProgram2;
        private Button btnProgram3;
        private Button btnProgram4;
    }
}
