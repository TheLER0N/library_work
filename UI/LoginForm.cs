using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class LoginForm : Form
    {
        private readonly TextBox _login = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly UserRepository _repo = new UserRepository();

        public User AuthenticatedUser { get; private set; }

        public LoginForm()
        {
            Text = "Вход — Библиотека";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(340, 200);
            Font = new Font("Segoe UI", 9.75f);

            Controls.Add(new Label { Text = "Логин", Left = 16, Top = 18, AutoSize = true });
            _login.SetBounds(16, 40, 308, 26);
            Controls.Add(new Label { Text = "Пароль", Left = 16, Top = 76, AutoSize = true });
            _password.SetBounds(16, 98, 308, 26);
            _password.UseSystemPasswordChar = true;

            var btnOk = new Button { Text = "Войти", Left = 16, Top = 144, Width = 150, Height = 34 };
            var btnCancel = new Button { Text = "Выход", Left = 174, Top = 144, Width = 150, Height = 34, Tag = "nav" };
            btnOk.Click += (s, e) => TryLogin();
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            AcceptButton = btnOk;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] { _login, _password, btnOk, btnCancel });
            ThemeManager.Apply(this);
        }

        private void TryLogin()
        {
            if (string.IsNullOrWhiteSpace(_login.Text) || string.IsNullOrEmpty(_password.Text))
            {
                MessageBox.Show("Введите логин и пароль.", "Проверка ввода",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                var user = _repo.Authenticate(_login.Text.Trim(), _password.Text);
                if (user == null)
                {
                    MessageBox.Show("Неверный логин или пароль.", "Вход",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _password.SelectAll();
                    _password.Focus();
                    return;
                }
                AuthenticatedUser = user;
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка БД: " + ex.Message, "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}