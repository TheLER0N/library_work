using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class GenreRepository
    {
        public List<Genre> GetAll()
        {
            var list = new List<Genre>();
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("SELECT Id, Name FROM Genres ORDER BY Name", c))
            using (var r = cmd.ExecuteReader())
                while (r.Read())
                    list.Add(new Genre { Id = Row.Int(r, "Id"), Name = Row.Str(r, "Name") });
            return list;
        }

        public int Add(Genre g)
        {
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("INSERT INTO Genres(Name) VALUES(@name); SELECT CAST(SCOPE_IDENTITY() AS int);", c))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = g.Name;
                try { return (int)cmd.ExecuteScalar(); }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                { throw new InvalidOperationException("Жанр с таким названием уже существует.", ex); }
            }
        }

        public void Update(Genre g)
        {
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("UPDATE Genres SET Name=@name WHERE Id=@id", c))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 80).Value = g.Name;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = g.Id;
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                { throw new InvalidOperationException("Жанр с таким названием уже существует.", ex); }
            }
        }

        public void Delete(int id)
        {
            using (var c = Db.CreateConnection())
            {
                using (var check = new SqlCommand("SELECT COUNT(1) FROM Books WHERE GenreId=@id", c))
                {
                    check.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    if ((int)check.ExecuteScalar() > 0)
                        throw new InvalidOperationException("Нельзя удалить жанр: к нему привязаны книги.");
                }
                using (var cmd = new SqlCommand("DELETE FROM Genres WHERE Id=@id", c))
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