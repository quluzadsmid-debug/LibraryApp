namespace LibraryApp.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbMembers = new System.Windows.Forms.ComboBox();
            this.cmbBooks = new System.Windows.Forms.ComboBox();
            this.btnBorrow = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.dgvActiveLoans = new System.Windows.Forms.DataGridView();
            this.lblMember = new System.Windows.Forms.Label();
            this.lblBook = new System.Windows.Forms.Label();
            this.lblAllBooks = new System.Windows.Forms.Label();
            this.lblLoans = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).BeginInit();
            this.SuspendLayout();

            // lblMember
            this.lblMember.AutoSize = true;
            this.lblMember.Location = new System.Drawing.Point(20, 15);
            this.lblMember.Name = "lblMember";
            this.lblMember.Size = new System.Drawing.Size(34, 13);
            this.lblMember.Text = "Üzv:";

            // cmbMembers
            this.cmbMembers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMembers.Location = new System.Drawing.Point(20, 35);
            this.cmbMembers.Name = "cmbMembers";
            this.cmbMembers.Size = new System.Drawing.Size(200, 21);

            // lblBook
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(240, 15);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(37, 13);
            this.lblBook.Text = "Kitab:";

            // cmbBooks
            this.cmbBooks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBooks.Location = new System.Drawing.Point(240, 35);
            this.cmbBooks.Name = "cmbBooks";
            this.cmbBooks.Size = new System.Drawing.Size(200, 21);

            // btnBorrow
            this.btnBorrow.Location = new System.Drawing.Point(460, 33);
            this.btnBorrow.Name = "btnBorrow";
            this.btnBorrow.Size = new System.Drawing.Size(120, 25);
            this.btnBorrow.Text = "İcarəyə Ver";
            this.btnBorrow.UseVisualStyleBackColor = true;
            this.btnBorrow.Click += new System.EventHandler(this.btnBorrow_Click);

            // btnReturn
            this.btnReturn.Location = new System.Drawing.Point(600, 33);
            this.btnReturn.Name = "btnReturn";
            this.btnReturn.Size = new System.Drawing.Size(150, 25);
            this.btnReturn.Text = "Seçilmiş Kitabı Qaytar";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            // lblAllBooks
            this.lblAllBooks.AutoSize = true;
            this.lblAllBooks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblAllBooks.Location = new System.Drawing.Point(20, 75);
            this.lblAllBooks.Name = "lblAllBooks";
            this.lblAllBooks.Size = new System.Drawing.Size(115, 15);
            this.lblAllBooks.Text = "Kitabların Siyahısı";

            // dgvBooks
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.Location = new System.Drawing.Point(20, 95);
            this.dgvBooks.Name = "dgvBooks";
            this.dgvBooks.ReadOnly = true;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.Size = new System.Drawing.Size(730, 170);

            // lblLoans
            this.lblLoans.AutoSize = true;
            this.lblLoans.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lblLoans.Location = new System.Drawing.Point(20, 280);
            this.lblLoans.Name = "lblLoans";
            this.lblLoans.Size = new System.Drawing.Size(96, 15);
            this.lblLoans.Text = "Aktiv İcarələr";

            // dgvActiveLoans
            this.dgvActiveLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvActiveLoans.Location = new System.Drawing.Point(20, 300);
            this.dgvActiveLoans.Name = "dgvActiveLoans";
            this.dgvActiveLoans.ReadOnly = true;
            this.dgvActiveLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActiveLoans.Size = new System.Drawing.Size(730, 170);

            // Form1
            this.ClientSize = new System.Drawing.Size(770, 490);
            this.Controls.Add(this.lblMember);
            this.Controls.Add(this.cmbMembers);
            this.Controls.Add(this.lblBook);
            this.Controls.Add(this.cmbBooks);
            this.Controls.Add(this.btnBorrow);
            this.Controls.Add(this.btnReturn);
            this.Controls.Add(this.lblAllBooks);
            this.Controls.Add(this.dgvBooks);
            this.Controls.Add(this.lblLoans);
            this.Controls.Add(this.dgvActiveLoans);
            this.Name = "Form1";
            this.Text = "Kitabxana İdarəetmə Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActiveLoans)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.ComboBox cmbMembers;
        private System.Windows.Forms.ComboBox cmbBooks;
        private System.Windows.Forms.Button btnBorrow;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.DataGridView dgvActiveLoans;
        private System.Windows.Forms.Label lblMember;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.Label lblAllBooks;
        private System.Windows.Forms.Label lblLoans;
    }
}