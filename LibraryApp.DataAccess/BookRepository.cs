using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class BookRepository
    {
        public List<Book> GetAll()
        {
            var list = new List<Book>();
            using (var conn = DbHelper.GetConnection())
            {
                string sql = @"SELECT b.Id, b.Title, b.AuthorId, b.PublishYear, a.FullName AS AuthorName,
                               CASE WHEN EXISTS (SELECT 1 FROM Loans l WHERE l.BookId = b.Id AND l.ReturnDate IS NULL) 
                                    THEN N'İcarədədir' ELSE N'Mövcuddur' END AS Status
                               FROM Books b INNER JOIN Authors a ON b.AuthorId = a.Id";
                var cmd = new SqlCommand(sql, conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Book
                    {
                        Id = (int)dr["Id"],
                        Title = dr["Title"].ToString(),
                        AuthorId = (int)dr["AuthorId"],
                        PublishYear = (int)dr["PublishYear"],
                        AuthorName = dr["AuthorName"].ToString(),
                        Status = dr["Status"].ToString()
                    });
                }
            }
            return list;
        }
    }
}