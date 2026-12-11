using System;
using System.Windows.Forms;
using LibraryApp.Business;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        private readonly LoanService _loanService = new LoanService();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            cmbMembers.DataSource = _loanService.GetAllMembers();
            cmbMembers.DisplayMember = "FullName";
            cmbMembers.ValueMember = "Id";

            var books = _loanService.GetAllBooks();
            cmbBooks.DataSource = books;
            cmbBooks.DisplayMember = "Title";
            cmbBooks.ValueMember = "Id";

            dgvBooks.DataSource = books;
            if (dgvBooks.Columns["AuthorId"] != null)
                dgvBooks.Columns["AuthorId"].Visible = false;

            dgvActiveLoans.DataSource = _loanService.GetActiveLoans();
            if (dgvActiveLoans.Columns["BookId"] != null)
                dgvActiveLoans.Columns["BookId"].Visible = false;
            if (dgvActiveLoans.Columns["MemberId"] != null)
                dgvActiveLoans.Columns["MemberId"].Visible = false;
            if (dgvActiveLoans.Columns["ReturnDate"] != null)
                dgvActiveLoans.Columns["ReturnDate"].Visible = false;
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                _loanService.BorrowBook((int)cmbBooks.SelectedValue, (int)cmbMembers.SelectedValue);
                MessageBox.Show("Kitab icarəyə verildi!");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvActiveLoans.CurrentRow == null) return;
            int loanId = (int)dgvActiveLoans.CurrentRow.Cells["Id"].Value;
            _loanService.ReturnBook(loanId);
            MessageBox.Show("Kitab qaytarıldı!");
            LoadData();
        }
    }
}