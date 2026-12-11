using System;
using System.Collections.Generic;
using LibraryApp.DataAccess;
using LibraryApp.Entities;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly LoanRepository _loanRepo = new LoanRepository();
        private readonly BookRepository _bookRepo = new BookRepository();
        private readonly MemberRepository _memberRepo = new MemberRepository();

        public List<Book> GetAllBooks() => _bookRepo.GetAll();
        public List<Member> GetAllMembers() => _memberRepo.GetAll();
        public List<Loan> GetActiveLoans() => _loanRepo.GetActiveLoans();

        public void BorrowBook(int bookId, int memberId)
        {
            if (_loanRepo.IsBookOnLoan(bookId))
                throw new Exception("Bu kitab artıq icarədədir!");

            if (_loanRepo.GetActiveLoanCountByMember(memberId) >= 3)
                throw new Exception("Üzv eyni anda 3-dən çox kitab ala bilməz!");

            _loanRepo.Add(new Loan { BookId = bookId, MemberId = memberId });
        }

        public void ReturnBook(int loanId) => _loanRepo.ReturnBook(loanId);
    }
}