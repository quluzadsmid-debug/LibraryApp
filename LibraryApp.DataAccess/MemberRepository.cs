using System.Collections.Generic;
using System.Data.SqlClient;
using LibraryApp.Entities;

namespace LibraryApp.DataAccess
{
    public class MemberRepository
    {
        public List<Member> GetAll()
        {
            var list = new List<Member>();
            using (var conn = DbHelper.GetConnection())
            {
                var cmd = new SqlCommand("SELECT Id, FullName, Email FROM Members", conn);
                conn.Open();
                var dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Member { Id = (int)dr["Id"], FullName = dr["FullName"].ToString(), Email = dr["Email"].ToString() });
                }
            }
            return list;
        }
    }
}