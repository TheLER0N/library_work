using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class GenresForm : Form
    {
        private readonly GenreRepository _repo = new GenreRepository();
        private readonly DataGridView _grid = UiKit.Grid();

        public GenresForm()
        {
            Text = "Жанры";
            Font = new Font("Segoe UI", 9.75f);
            _grid.Columns.Add(UiKit.Col("Name", "Название"));
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditGenre(); };

            var bar = UiKit.Toolbar();
            var add = UiKit.Btn("Добавить");
            var edit = UiKit.Btn("Изменить", "nav");
            var del = UiKit.Btn("Удалить", "danger");
            var refresh = UiKit.Btn("Обновить", "nav");
            add.Click += (s, e) => AddGenre();
            edit.Click += (s, e) => EditGenre();
            del.Click += (s, e) => DeleteGenre();
            refresh.Click += (s, e) => LoadData();
            bar.Controls.AddRange(new Control[] { add, edit, del, refresh });

            Controls.Add(_grid);
            Controls.Add(bar);
            Controls.Add(UiKit.Header("Жанры"));
            ThemeManager.Apply(this);
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); LoadData(); }

        private void LoadData() =>
            UiKit.Try(() => _grid.DataSource = new BindingList<Genre>(_repo.GetAll()));

        private void AddGenre()
        {
            string name = UiKit.InputBox("Новый жанр", "Название жанра", null);
            if (name == null) return;
            if (name.Length == 0) { UiKit.Warn("Введите название жанра."); return; }
            if (UiKit.Try(() => _repo.Add(new Genre { Name = name }))) LoadData();
        }

        private void EditGenre()
        {
            var g = UiKit.Selected<Genre>(_grid);
            if (g == null) { UiKit.Warn("Выберите жанр."); return; }
            string name = UiKit.InputBox("Изменить жанр", "Название жанра", g.Name);
            if (name == null) return;
            if (name.Length == 0) { UiKit.Warn("Введите название жанра."); return; }
            if (UiKit.Try(() => { g.Name = name; _repo.Update(g); })) LoadData();
        }

        private void DeleteGenre()
        {
            var g = UiKit.Selected<Genre>(_grid);
            if (g == null) { UiKit.Warn("Выберите жанр."); return; }
            if (UiKit.Confirm("Удалить жанр «" + g.Name + "»?") && UiKit.Try(() => _repo.Delete(g.Id)))
                LoadData();
        }
    }
}