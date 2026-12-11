using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class LoanRepository
    {
        public void Add(Loan loan)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "INSERT INTO Loans (BookId, MemberId, LoanDate, ReturnDate) VALUES (@BookId, @MemberId, @LoanDate, NULL)";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@BookId", loan.BookId);
                cmd.Parameters.AddWithValue("@MemberId", loan.MemberId);
                cmd.Parameters.AddWithValue("@LoanDate", DateTime.Now);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void ReturnBook(int loanId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                string sql = "UPDATE Loans SET ReturnDate = @ReturnDate WHERE Id = @Id";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ReturnDate", DateTime.Now);
                cmd.Parameters.AddWithValue("@Id", loanId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool IsBookOnLoan(int bookId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Loans WHERE BookId = @BookId AND ReturnDate IS NULL", conn);
                cmd.Parameters.AddWithValue("@BookId", bookId);
                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        public int GetActiveLoanCountByMember(int memberId)
        {
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Loans WHERE MemberId = @MemberId AND ReturnDate IS NULL", conn);
                cmd.Parameters.AddWithValue("@MemberId", memberId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<Loan> GetActiveLoans()
        {
            var list = new List<Loan>();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT l.Id, l.BookId, l.MemberId, l.LoanDate, b.Title AS BookTitle, m.FullName AS MemberName
                               FROM Loans l INNER JOIN Books b ON l.BookId = b.Id INNER JOIN Members m ON l.MemberId = m.Id
                               WHERE l.ReturnDate IS NULL";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Loan
                    {
                        Id = (int)dr["Id"],
                        BookId = (int)dr["BookId"],
                        MemberId = (int)dr["MemberId"],
                        LoanDate = (DateTime)dr["LoanDate"],
                        BookTitle = dr["BookTitle"].ToString(),
                        MemberName = dr["MemberName"].ToString()
                    });
                }
            }
            return list;
        }
    }
}