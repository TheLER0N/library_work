using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibraryApp.Models;
using LibraryApp.Security;

namespace LibraryApp.Data
{
    public class UserRepository
    {
        private const string SelectAll =
            "SELECT Id, Login, PasswordHash, Salt, Role, FullName, Phone, Email, CreatedAt FROM Users";

        // Первый запуск: если пользователей нет — программа откроет RegisterAdminForm.
        public bool HasUsers()
        {
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Users", c))
                return (int)cmd.ExecuteScalar() > 0;
        }

        // Возвращает пользователя при верном пароле, иначе null.
        public User Authenticate(string login, string password)
        {
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(SelectAll + " WHERE Login = @login", c))
            {
                cmd.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    var u = Map(r);
                    return PasswordHasher.Verify(password, u.PasswordHash, u.Salt) ? u : null;
                }
            }
        }

        public List<User> GetReaders()
        {
            var list = new List<User>();
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(SelectAll + " WHERE Role = 'Reader' ORDER BY FullName", c))
            using (var r = cmd.ExecuteReader())
                while (r.Read()) list.Add(Map(r));
            return list;
        }

        public int CreateAdmin(string login, string password, string fullName)
            => Insert(login, password, fullName, null, null, "Admin");

        public int AddReader(string login, string password, string fullName, string phone, string email)
            => Insert(login, password, fullName, phone, email, "Reader");

        private int Insert(string login, string password, string fullName, string phone, string email, string role)
        {
            string hash = PasswordHasher.Hash(password, out string salt);
            const string sql = @"INSERT INTO Users(Login, PasswordHash, Salt, Role, FullName, Phone, Email)
                                 VALUES(@login, @hash, @salt, @role, @name, @phone, @email);
                                 SELECT CAST(SCOPE_IDENTITY() AS int);";
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = login;
                cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 128).Value = hash;
                cmd.Parameters.Add("@salt", SqlDbType.NVarChar, 64).Value = salt;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 20).Value = role;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = fullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = Row.Val(phone);
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = Row.Val(email);
                try { return (int)cmd.ExecuteScalar(); }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                { throw new InvalidOperationException("Логин уже занят.", ex); }
            }
        }

        // newPassword = null/пусто — пароль не меняется.
        public void Update(User u, string newPassword = null)
        {
            bool changePwd = !string.IsNullOrEmpty(newPassword);
            // Склеиваются только константные фрагменты SQL; данные — исключительно через параметры.
            string sql = "UPDATE Users SET Login=@login, FullName=@name, Phone=@phone, Email=@email" +
                         (changePwd ? ", PasswordHash=@hash, Salt=@salt" : "") + " WHERE Id=@id";
            using (var c = Db.CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = u.Id;
                cmd.Parameters.Add("@login", SqlDbType.NVarChar, 50).Value = u.Login;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 150).Value = u.FullName;
                cmd.Parameters.Add("@phone", SqlDbType.NVarChar, 30).Value = Row.Val(u.Phone);
                cmd.Parameters.Add("@email", SqlDbType.NVarChar, 100).Value = Row.Val(u.Email);
                if (changePwd)
                {
                    string hash = PasswordHasher.Hash(newPassword, out string salt);
                    cmd.Parameters.Add("@hash", SqlDbType.NVarChar, 128).Value = hash;
                    cmd.Parameters.Add("@salt", SqlDbType.NVarChar, 64).Value = salt;
                }
                try { cmd.ExecuteNonQuery(); }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                { throw new InvalidOperationException("Логин уже занят.", ex); }
            }
        }

        public void Delete(int id)
        {
            using (var c = Db.CreateConnection())
            {
                using (var check = new SqlCommand("SELECT COUNT(1) FROM Loans WHERE UserId=@id", c))
                {
                    check.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    if ((int)check.ExecuteScalar() > 0)
                        throw new InvalidOperationException(
                            "Нельзя удалить читателя: за ним числятся выдачи (включая историю).");
                }
                using (var cmd = new SqlCommand("DELETE FROM Users WHERE Id=@id", c))
                {
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    try { cmd.ExecuteNonQuery(); }
                    catch (SqlException ex) when (ex.Number == 547)
                    { throw new InvalidOperationException("Запись используется другими таблицами.", ex); }
                }
            }
        }

        private static User Map(SqlDataReader r) => new User
        {
            Id = Row.Int(r, "Id"),
            Login = Row.Str(r, "Login"),
            PasswordHash = Row.Str(r, "PasswordHash"),
            Salt = Row.Str(r, "Salt"),
            Role = Row.Str(r, "Role"),
            FullName = Row.Str(r, "FullName"),
            Phone = Row.Str(r, "Phone"),
            Email = Row.Str(r, "Email"),
            CreatedAt = Row.Date(r, "CreatedAt")
        };
    }
}