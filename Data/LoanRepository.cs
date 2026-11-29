using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class LoanRepository
    {
        public List<Loan> GetAll() => Query(null);

        public List<Loan> GetByUser(int userId) => Query(userId);

        private List<Loan> Query(int? userId)
        {
            // Фильтр — константный фрагмент, значение идёт параметром.
            string sql = @"SELECT l.Id, l.BookId, l.UserId, l.LoanDate, l.DueDate, l.ReturnDate, l.Status,
                                  b.Title AS BookTitle, u.FullName AS ReaderName
                           FROM Loans l
                           JOIN Books b ON b.Id = l.BookId
                           JOIN Users u ON u.Id = l.UserId" +
                         (userId.HasValue ? " WHERE l.UserId = @userId" : "") +
                         " ORDER BY CASE WHEN l.ReturnDate IS NULL THEN 0 ELSE 1 END, l.DueDate";
            var list = new List<Loan>();
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                if (userId.HasValue)
                    cmd.Parameters.Add("@userId", SqlDbType.Int).Value = userId.Value;
                using (var r = cmd.ExecuteReader())
                    while (r.Read())
                        list.Add(new Loan
                        {
                            Id = Row.Int(r, "Id"),
                            BookId = Row.Int(r, "BookId"),
                            UserId = Row.Int(r, "UserId"),
                            LoanDate = Row.Date(r, "LoanDate"),
                            DueDate = Row.Date(r, "DueDate"),
                            ReturnDate = Row.DateOrNull(r, "ReturnDate"),
                            Status = Row.Str(r, "Status"),
                            BookTitle = Row.Str(r, "BookTitle"),
                            ReaderName = Row.Str(r, "ReaderName")
                        });
            }
            return list;
        }

        public void Lend(int bookId, int userId, DateTime dueDate)
        {
            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException("Срок возврата не может быть в прошлом.");

            using (var c = Db.CreateConnection())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    // Условие AvailableCopies > 0 прямо в UPDATE: при гонке двух выдач
                    // вторая получит 0 строк и откатится — остаток не уйдёт в минус.
                    using (var cmd = new SqlCommand(
                        "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE Id=@id AND AvailableCopies > 0", c, tx))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = bookId;
                        if (cmd.ExecuteNonQuery() == 0)
                            throw new InvalidOperationException("Нет доступных экземпляров этой книги.");
                    }
                    using (var cmd = new SqlCommand(
                        "INSERT INTO Loans(BookId, UserId, DueDate) VALUES(@book, @user, @due)", c, tx))
                    {
                        cmd.Parameters.Add("@book", SqlDbType.Int).Value = bookId;
                        cmd.Parameters.Add("@user", SqlDbType.Int).Value = userId;
                        cmd.Parameters.Add("@due", SqlDbType.DateTime).Value = dueDate;
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }

        public void Return(int loanId)
        {
            using (var c = Db.CreateConnection())
            using (var tx = c.BeginTransaction())
            {
                try
                {
                    int bookId;
                    // OUTPUT вернёт BookId только если выдача ещё активна (ReturnDate IS NULL):
                    // повторный возврат получит null и откатится.
                    using (var cmd = new SqlCommand(
                        @"UPDATE Loans SET ReturnDate = GETDATE(), Status = N'Возвращена'
                          OUTPUT INSERTED.BookId
                          WHERE Id = @id AND ReturnDate IS NULL", c, tx))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = loanId;
                        object result = cmd.ExecuteScalar();
                        if (result == null)
                            throw new InvalidOperationException("Выдача не найдена или книга уже возвращена.");
                        bookId = (int)result;
                    }
                    using (var cmd = new SqlCommand(
                        "UPDATE Books SET AvailableCopies = AvailableCopies + 1 WHERE Id=@id", c, tx))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = bookId;
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }
}