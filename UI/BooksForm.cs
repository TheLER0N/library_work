using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class BooksForm : Form
    {
        private readonly User _user;
        private readonly BookRepository _repo = new BookRepository();
        private readonly GenreRepository _genres = new GenreRepository();
        private readonly DataGridView _grid = UiKit.Grid();
        private readonly TextBox _search = new TextBox { Width = 180 };
        private readonly ComboBox _genre = new ComboBox { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly CheckBox _available = new CheckBox { Text = "В наличии", AutoSize = true };
        private readonly Label _count = new Label { AutoSize = true };
        private List<Book> _all = new List<Book>();

        public BooksForm(User user)
        {
            _user = user;
            Text = "Каталог книг";
            Font = new Font("Segoe UI", 9.75f);

            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                UiKit.Col("Title", "Название", 220),
                UiKit.Col("AuthorName", "Автор", 160),
                UiKit.Col("GenreName", "Жанр", 100),
                UiKit.Col("PublishYear", "Год", 55),
                UiKit.Col("ISBN", "ISBN", 100),
                UiKit.Col("AvailableCopies", "Доступно", 70),
                UiKit.Col("TotalCopies", "Всего", 55)
            });
            // Админ: двойной клик = редактирование. Читатель: просмотр.
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenEditor(!_user.IsAdmin); };

            var filters = UiKit.Toolbar();
            _search.Margin = new Padding(0, 8, 8, 0);
            _genre.Margin = new Padding(0, 8, 8, 0);
            _available.Margin = new Padding(0, 11, 12, 0);
            _count.Margin = new Padding(8, 12, 0, 0);
            var refresh = UiKit.Btn("Обновить", "nav");
            refresh.Width = 100;
            refresh.Click += (s, e) => LoadData();
            filters.Controls.Add(_search);
            filters.Controls.Add(_genre);
            filters.Controls.Add(_available);
            filters.Controls.Add(refresh);
            filters.Controls.Add(_count);

            _search.TextChanged += (s, e) => ApplyFilter();
            _genre.SelectedIndexChanged += (s, e) => ApplyFilter();
            _available.CheckedChanged += (s, e) => ApplyFilter();

            Controls.Add(_grid);
            if (_user.IsAdmin)
            {
                var buttons = UiKit.Toolbar();
                var add = UiKit.Btn("Добавить");
                var edit = UiKit.Btn("Изменить", "nav");
                var del = UiKit.Btn("Удалить", "danger");
                add.Click += (s, e) => AddBook();
                edit.Click += (s, e) => OpenEditor(false);
                del.Click += (s, e) => DeleteBook();
                buttons.Controls.Add(add);
                buttons.Controls.Add(edit);
                buttons.Controls.Add(del);
                Controls.Add(buttons);
            }
            Controls.Add(UiKit.Header("Каталог книг"));
            ThemeManager.Apply(this);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadData();
        }

        private void LoadData()
        {
            UiKit.Try(() =>
            {
                _all = _repo.GetAll();
                // Жанры в комбо: текущий выбор сохраняем при обновлении.
                string selected = _genre.SelectedItem as string;
                _genre.Items.Clear();
                _genre.Items.Add("Все жанры");
                foreach (var g in _genres.GetAll()) _genre.Items.Add(g.Name);
                _genre.SelectedItem = selected != null && _genre.Items.Contains(selected) ? selected : "Все жанры";
                ApplyFilter();
            });
        }

        // Фильтр в памяти: БД не дёргается на каждый символ поиска.
        private void ApplyFilter()
        {
            string q = _search.Text.Trim();
            string genre = _genre.SelectedIndex > 0 ? _genre.SelectedItem as string : null;
            var list = _all.Where(b =>
                (q.Length == 0 || Contains(b.Title, q) || Contains(b.AuthorName, q)) &&
                (genre == null || b.GenreName == genre) &&
                (!_available.Checked || b.AvailableCopies > 0)).ToList();
            _grid.DataSource = new BindingList<Book>(list);
            _count.Text = "Найдено: " + list.Count;
        }

        private static bool Contains(string source, string q) =>
            source != null && source.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

        private void AddBook()
        {
            UiKit.Try(() =>
            {
                var authors = new AuthorRepository().GetAll();
                var genres = _genres.GetAll();
                if (authors.Count == 0 || genres.Count == 0)
                { UiKit.Warn("Сначала добавьте хотя бы одного автора и один жанр."); return; }
                using (var dlg = new BookEditForm(null, authors, genres, false))
                    if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            });
        }

        private void OpenEditor(bool readOnly)
        {
            var book = UiKit.Selected<Book>(_grid);
            if (book == null) { UiKit.Warn("Выберите книгу в таблице."); return; }
            UiKit.Try(() =>
            {
                using (var dlg = new BookEditForm(book, new AuthorRepository().GetAll(), _genres.GetAll(), readOnly))
                    if (dlg.ShowDialog(this) == DialogResult.OK) LoadData();
            });
        }

        private void DeleteBook()
        {
            var book = UiKit.Selected<Book>(_grid);
            if (book == null) { UiKit.Warn("Выберите книгу в таблице."); return; }
            if (!UiKit.Confirm("Удалить книгу «" + book.Title + "»?")) return;
            if (UiKit.Try(() => _repo.Delete(book.Id))) LoadData();
        }
    }
}