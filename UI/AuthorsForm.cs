using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class AuthorsForm : Form
    {
        private readonly AuthorRepository _repo = new AuthorRepository();
        private readonly DataGridView _grid = UiKit.Grid();

        public AuthorsForm()
        {
            Text = "Авторы";
            Font = new Font("Segoe UI", 9.75f);
            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                UiKit.Col("FullName", "ФИО", 200),
                UiKit.Col("Bio", "Биография", 350)
            });
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditAuthor(); };

            var bar = UiKit.Toolbar();
            var add = UiKit.Btn("Добавить");
            var edit = UiKit.Btn("Изменить", "nav");
            var del = UiKit.Btn("Удалить", "danger");
            var refresh = UiKit.Btn("Обновить", "nav");
            add.Click += (s, e) => AddAuthor();
            edit.Click += (s, e) => EditAuthor();
            del.Click += (s, e) => DeleteAuthor();
            refresh.Click += (s, e) => LoadData();
            bar.Controls.AddRange(new Control[] { add, edit, del, refresh });

            Controls.Add(_grid);
            Controls.Add(bar);
            Controls.Add(UiKit.Header("Авторы"));
            ThemeManager.Apply(this);
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); LoadData(); }

        private void LoadData() =>
            UiKit.Try(() => _grid.DataSource = new BindingList<Author>(_repo.GetAll()));

        private void AddAuthor()
        {
            var a = new Author();
            if (ShowEditor(a, "Новый автор") && UiKit.Try(() => _repo.Add(a))) LoadData();
        }

        private void EditAuthor()
        {
            var a = UiKit.Selected<Author>(_grid);
            if (a == null) { UiKit.Warn("Выберите автора."); return; }
            if (ShowEditor(a, "Изменить автора") && UiKit.Try(() => _repo.Update(a))) LoadData();
        }

        private void DeleteAuthor()
        {
            var a = UiKit.Selected<Author>(_grid);
            if (a == null) { UiKit.Warn("Выберите автора."); return; }
            if (UiKit.Confirm("Удалить автора «" + a.FullName + "»?") && UiKit.Try(() => _repo.Delete(a.Id)))
                LoadData();
        }

        private bool ShowEditor(Author a, string title)
        {
            using (var f = new Form
            {
                Text = title, FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false,
                ClientSize = new Size(420, 330), Font = new Font("Segoe UI", 9.75f)
            })
            {
                var name = new TextBox { Text = a.FullName ?? "", MaxLength = 150 };
                name.SetBounds(12, 34, 396, 26);
                var bio = new TextBox { Text = a.Bio ?? "", Multiline = true, ScrollBars = ScrollBars.Vertical };
                bio.SetBounds(12, 90, 396, 180);
                var ok = new Button { Text = "Сохранить", Left = 12, Top = 284, Width = 190, Height = 34 };
                var cancel = new Button { Text = "Отмена", Left = 218, Top = 284, Width = 190, Height = 34, Tag = "nav", DialogResult = DialogResult.Cancel };
                ok.Click += (s, e) =>
                {
                    if (name.Text.Trim().Length == 0) { UiKit.Warn("Введите ФИО автора."); return; }
                    a.FullName = name.Text.Trim();
                    a.Bio = bio.Text;
                    f.DialogResult = DialogResult.OK;
                };
                f.Controls.AddRange(new Control[]
                {
                    new Label { Text = "ФИО", Left = 12, Top = 12, AutoSize = true }, name,
                    new Label { Text = "Биография", Left = 12, Top = 68, AutoSize = true }, bio,
                    ok, cancel
                });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                ThemeManager.Apply(f);
                return f.ShowDialog(this) == DialogResult.OK;
            }
        }
    }
}