using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class BookRepository
    {
        public List<Book> GetAll()
        {
            const string sql = @"SELECT b.Id, b.Title, b.AuthorId, b.GenreId, b.PublishYear, b.ISBN,
                                        b.Description, b.CoverPath, b.TotalCopies, b.AvailableCopies, b.CreatedAt,
                                        a.FullName AS AuthorName, g.Name AS GenreName
                                 FROM Books b
                                 JOIN Authors a ON a.Id = b.AuthorId
                                 JOIN Genres g ON g.Id = b.GenreId
                                 ORDER BY b.Title";
            var list = new List<Book>();
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(Map(r));
            return list;
        }

        public int Add(Book b)
        {
            if (b.TotalCopies < 1)
                throw new ArgumentException("Общее число экземпляров — минимум 1.");
            const string sql = @"INSERT INTO Books(Title, AuthorId, GenreId, PublishYear, ISBN, Description, CoverPath, TotalCopies, AvailableCopies)
                                 VALUES(@title, @author, @genre, @year, @isbn, @descr, @cover, @total, @total);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                Fill(cmd, b);
                // Новая книга: все экземпляры доступны.
                cmd.Parameters.Add("@total", SqlDbType.Int).Value = b.TotalCopies;
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Book b)
        {
            if (b.TotalCopies < 1)
                throw new ArgumentException("Общее число экземпляров — минимум 1.");
            // Available пересчитывается в самом UPDATE: выданные экземпляры (Total - Available)
            // сохраняются. Условие WHERE не даст уменьшить Total ниже числа выданных.
            const string sql = @"UPDATE Books SET Title=@title, AuthorId=@author, GenreId=@genre,
                                        PublishYear=@year, ISBN=@isbn, Description=@descr, CoverPath=@cover,
                                        TotalCopies=@total,
                                        AvailableCopies = @total - (TotalCopies - AvailableCopies)
                                 WHERE Id=@id AND (TotalCopies - AvailableCopies) <= @total";
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                Fill(cmd, b);
                cmd.Parameters.Add("@total", SqlDbType.Int).Value = b.TotalCopies;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = b.Id;
                if (cmd.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException(
                        "Нельзя уменьшить общее число экземпляров: часть книг выдана на руки.");
            }
        }

        public void Delete(int id)
        {
            using (var c = Db.CreateConnection())
            {
                using (var check = new SqlCommand("SELECT COUNT(1) FROM Loans WHERE BookId=@id", c))
                {
                    check.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    if ((int)check.ExecuteScalar() > 0)
                        throw new InvalidOperationException(
                            "Нельзя удалить книгу: по ней есть записи о выдачах (включая историю).");
                }
                using (var cmd = new SqlCommand("DELETE FROM Books WHERE Id=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    try { cmd.ExecuteNonQuery(); }
                    catch (SqlException ex) when (ex.Number == 547)
                    { throw new InvalidOperationException("Запись используется другими таблицами.", ex); }
                }
            }
        }

        // Общие параметры для INSERT и UPDATE.
        private static void Fill(SqlCommand cmd, Book b)
        {
            cmd.Parameters.Add("@title", SqlDbType.NVarChar, 200).Value = b.Title;
            cmd.Parameters.Add("@author", SqlDbType.Int).Value = b.AuthorId;
            cmd.Parameters.Add("@genre", SqlDbType.Int).Value = b.GenreId;
            cmd.Parameters.Add("@year", SqlDbType.Int).Value = Row.Val(b.PublishYear);
            cmd.Parameters.Add("@isbn", SqlDbType.NVarChar, 20).Value = Row.Val(b.ISBN);
            cmd.Parameters.Add("@descr", SqlDbType.NVarChar, -1).Value = Row.Val(b.Description); // -1 = MAX
            cmd.Parameters.Add("@cover", SqlDbType.NVarChar, 300).Value = Row.Val(b.CoverPath);
        }

        private static Book Map(SqlDataReader r) => new Book
        {
            Id = Row.Int(r, "Id"),
            Title = Row.Str(r, "Title"),
            AuthorId = Row.Int(r, "AuthorId"),
            GenreId = Row.Int(r, "GenreId"),
            PublishYear = Row.IntOrNull(r, "PublishYear"),
            ISBN = Row.Str(r, "ISBN"),
            Description = Row.Str(r, "Description"),
            CoverPath = Row.Str(r, "CoverPath"),
            TotalCopies = Row.Int(r, "TotalCopies"),
            AvailableCopies = Row.Int(r, "AvailableCopies"),
            CreatedAt = Row.Date(r, "CreatedAt"),
            AuthorName = Row.Str(r, "AuthorName"),
            GenreName = Row.Str(r, "GenreName")
        };
    }
}