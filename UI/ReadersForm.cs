using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class ReadersForm : Form
    {
        private readonly UserRepository _repo = new UserRepository();
        private readonly DataGridView _grid = UiKit.Grid();

        public ReadersForm()
        {
            Text = "Читатели";
            Font = new Font("Segoe UI", 9.75f);
            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                UiKit.Col("FullName", "ФИО", 180),
                UiKit.Col("Login", "Логин", 100),
                UiKit.Col("Phone", "Телефон", 100),
                UiKit.Col("Email", "Email", 140),
                UiKit.Col("CreatedAt", "Зарегистрирован", 90, "dd.MM.yyyy")
            });
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditReader(); };

            var bar = UiKit.Toolbar();
            var add = UiKit.Btn("Добавить");
            var edit = UiKit.Btn("Изменить", "nav");
            var del = UiKit.Btn("Удалить", "danger");
            var refresh = UiKit.Btn("Обновить", "nav");
            add.Click += (s, e) => AddReader();
            edit.Click += (s, e) => EditReader();
            del.Click += (s, e) => DeleteReader();
            refresh.Click += (s, e) => LoadData();
            bar.Controls.AddRange(new Control[] { add, edit, del, refresh });

            Controls.Add(_grid);
            Controls.Add(bar);
            Controls.Add(UiKit.Header("Читатели"));
            ThemeManager.Apply(this);
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); LoadData(); }

        private void LoadData() =>
            UiKit.Try(() => _grid.DataSource = new BindingList<User>(_repo.GetReaders()));

        private void AddReader()
        {
            var u = new User();
            string pwd;
            if (!ShowEditor(u, "Новый читатель", true, out pwd)) return;
            if (UiKit.Try(() => _repo.AddReader(u.Login, pwd, u.FullName, u.Phone, u.Email))) LoadData();
        }

        private void EditReader()
        {
            var u = UiKit.Selected<User>(_grid);
            if (u == null) { UiKit.Warn("Выберите читателя."); return; }
            string pwd;
            if (!ShowEditor(u, "Изменить читателя", false, out pwd)) return;
            if (UiKit.Try(() => _repo.Update(u, pwd))) LoadData();
        }

        private void DeleteReader()
        {
            var u = UiKit.Selected<User>(_grid);
            if (u == null) { UiKit.Warn("Выберите читателя."); return; }
            if (UiKit.Confirm("Удалить читателя «" + u.FullName + "»?") && UiKit.Try(() => _repo.Delete(u.Id)))
                LoadData();
        }

        // isNew: пароль обязателен. При изменении: пустой пароль = не менять.
        private bool ShowEditor(User u, string title, bool isNew, out string password)
        {
            string newPwd = null; // out-параметр в лямбде захватить нельзя — используем локальную.
            using (var f = new Form
            {
                Text = title, FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false,
                ClientSize = new Size(400, 380), Font = new Font("Segoe UI", 9.75f)
            })
            {
                var name = new TextBox { Text = u.FullName ?? "", MaxLength = 150 };
                name.SetBounds(12, 34, 376, 26);
                var login = new TextBox { Text = u.Login ?? "", MaxLength = 50 };
                login.SetBounds(12, 90, 376, 26);
                var phone = new TextBox { Text = u.Phone ?? "", MaxLength = 30 };
                phone.SetBounds(12, 146, 376, 26);
                var email = new TextBox { Text = u.Email ?? "", MaxLength = 100 };
                email.SetBounds(12, 202, 376, 26);
                var pwd = new TextBox { UseSystemPasswordChar = true };
                pwd.SetBounds(12, 258, 376, 26);

                var ok = new Button { Text = "Сохранить", Left = 12, Top = 330, Width = 180, Height = 34 };
                var cancel = new Button { Text = "Отмена", Left = 208, Top = 330, Width = 180, Height = 34, Tag = "nav", DialogResult = DialogResult.Cancel };
                ok.Click += (s, e) =>
                {
                    if (name.Text.Trim().Length == 0) { UiKit.Warn("Введите ФИО."); return; }
                    if (login.Text.Trim().Length < 3) { UiKit.Warn("Логин — минимум 3 символа."); return; }
                    if (isNew && pwd.Text.Length < 6) { UiKit.Warn("Пароль — минимум 6 символов."); return; }
                    if (!isNew && pwd.Text.Length > 0 && pwd.Text.Length < 6)
                    { UiKit.Warn("Новый пароль — минимум 6 символов."); return; }
                    u.FullName = name.Text.Trim();
                    u.Login = login.Text.Trim();
                    u.Phone = phone.Text.Trim();
                    u.Email = email.Text.Trim();
                    newPwd = pwd.Text.Length > 0 ? pwd.Text : null;
                    f.DialogResult = DialogResult.OK;
                };
                f.Controls.AddRange(new Control[]
                {
                    new Label { Text = "ФИО", Left = 12, Top = 12, AutoSize = true }, name,
                    new Label { Text = "Логин", Left = 12, Top = 68, AutoSize = true }, login,
                    new Label { Text = "Телефон", Left = 12, Top = 124, AutoSize = true }, phone,
                    new Label { Text = "Email", Left = 12, Top = 180, AutoSize = true }, email,
                    new Label { Text = "Пароль", Left = 12, Top = 236, AutoSize = true }, pwd,
                    new Label
                    {
                        Left = 12, Top = 288, AutoSize = true, MaximumSize = new Size(376, 0),
                        Text = isNew ? "Пароль — минимум 6 символов."
                                     : "Пароль: пусто — не менять, иначе минимум 6 символов."
                    },
                    ok, cancel
                });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                ThemeManager.Apply(f);
                bool result = f.ShowDialog(this) == DialogResult.OK;
                password = newPwd;
                return result;
            }
        }
    }
}