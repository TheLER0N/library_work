using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;

namespace LibraryApp.UI
{
    public class RegisterAdminForm : Form
    {
        private readonly TextBox _login = new TextBox { Text = "admin" };
        private readonly TextBox _fullName = new TextBox();
        private readonly TextBox _password = new TextBox();
        private readonly TextBox _confirm = new TextBox();

        public RegisterAdminForm()
        {
            Text = "Первый запуск — создать администратора";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(380, 330);
            Font = new Font("Segoe UI", 9.75f);

            AddField("Логин", _login, 14);
            AddField("ФИО", _fullName, 76);
            _password.UseSystemPasswordChar = true;
            AddField("Пароль (минимум 6 символов)", _password, 138);
            _confirm.UseSystemPasswordChar = true;
            AddField("Повторите пароль", _confirm, 200);

            var btn = new Button { Text = "Создать администратора", Left = 16, Top = 268, Width = 220, Height = 36 };
            var cancel = new Button { Text = "Отмена", Left = 244, Top = 268, Width = 120, Height = 36, Tag = "nav" };
            btn.Click += (s, e) => Create();
            cancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            AcceptButton = btn;
            CancelButton = cancel;
            Controls.AddRange(new Control[] { btn, cancel });
            ThemeManager.Apply(this);
        }

        private void AddField(string title, TextBox box, int top)
        {
            Controls.Add(new Label { Text = title, Left = 16, Top = top, AutoSize = true });
            box.SetBounds(16, top + 22, 348, 26);
            Controls.Add(box);
        }

        private void Create()
        {
            string login = _login.Text.Trim();
            if (login.Length < 3) { Warn("Логин — минимум 3 символа."); _login.Focus(); return; }
            if (string.IsNullOrWhiteSpace(_fullName.Text)) { Warn("Введите ФИО."); _fullName.Focus(); return; }
            if (_password.Text.Length < 6) { Warn("Пароль — минимум 6 символов."); _password.Focus(); return; }
            if (_password.Text != _confirm.Text) { Warn("Пароли не совпадают."); _confirm.Focus(); return; }
            try
            {
                new UserRepository().CreateAdmin(login, _password.Text, _fullName.Text.Trim());
                MessageBox.Show("Администратор создан. Теперь войдите под ним.", "Готово",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex) { Warn(ex.Message); }
        }

        private static void Warn(string text) =>
            MessageBox.Show(text, "Проверка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}