using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class AuthorRepository
    {
        public List<Author> GetAll()
        {
            var list = new List<Author>();
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("SELECT Id, FullName, Bio FROM Authors ORDER BY FullName", c))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Author { Id = Row.Int(r, "Id"), FullName = Row.Str(r, "FullName"), Bio = Row.Str(r, "Bio") });
            return list;
        }

        public int Add(Author a)
        {
            const string sql = "INSERT INTO Authors(FullName, Bio) VALUES(@name, @bio); SELECT CAST(SCOPE_IDENTITY() AS int);";
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = a.FullName;
                cmd.Parameters.Add("@bio", SqlDbType.NVarChar, -1).Value = Row.Val(a.Bio);
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Author a)
        {
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE Authors SET FullName=@name, Bio=@bio WHERE Id=@id", c))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = a.FullName;
                cmd.Parameters.Add("@bio", SqlDbType.NVarChar, -1).Value = Row.Val(a.Bio);
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = a.Id;
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var c = Db.CreateConnection())
            {
                using (var check = new SqlCommand("SELECT COUNT(1) FROM Books WHERE AuthorId=@id", c))
                {
                    check.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    if ((int)check.ExecuteScalar() > 0)
                        throw new InvalidOperationException("Нельзя удалить автора: у него есть книги в каталоге.");
                }
                using (var cmd = new SqlCommand("DELETE FROM Authors WHERE Id=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    try { cmd.ExecuteNonQuery(); }
                    catch (SqlException ex) when (ex.Number == 547)
                    { throw new InvalidOperationException("Запись используется другими таблицами.", ex); }
                }
            }
        }
    }
}