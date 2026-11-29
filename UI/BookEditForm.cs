using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class BookEditForm : Form
    {
        private readonly Book _book;
        private readonly BookRepository _repo = new BookRepository();
        private readonly TextBox _title = new TextBox { MaxLength = 200 };
        private readonly ComboBox _author = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _genre = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown _year = new NumericUpDown { Minimum = 0, Maximum = 2100 };
        private readonly TextBox _isbn = new TextBox { MaxLength = 20 };
        private readonly NumericUpDown _total = new NumericUpDown { Minimum = 1, Maximum = 1000, Value = 1 };
        private readonly TextBox _cover = new TextBox { MaxLength = 300 };
        private readonly TextBox _description = new TextBox { Multiline = true, ScrollBars = ScrollBars.Vertical };

        // book = null — новая книга; readOnly — просмотр для читателя.
        public BookEditForm(Book book, List<Author> authors, List<Genre> genres, bool readOnly)
        {
            _book = book;
            Text = readOnly ? "Просмотр книги" : book == null ? "Новая книга" : "Изменить книгу";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(460, 560);
            Font = new Font("Segoe UI", 9.75f);

            Field("Название", _title, 14, 428);
            Field("Автор", _author, 70, 428);
            Field("Жанр", _genre, 126, 428);
            Field("Год (0 — не указан)", _year, 182, 120);
            Controls.Add(new Label { Text = "ISBN", Left = 160, Top = 182, AutoSize = true });
            _isbn.SetBounds(160, 204, 284, 26);
            Controls.Add(_isbn);
            Field("Экземпляров всего", _total, 238, 120);
            Field("Обложка (путь, необязательно)", _cover, 294, 340);
            var browse = new Button { Text = "Обзор...", Left = 364, Top = 316, Width = 80, Height = 26, Tag = "nav" };
            browse.Click += (s, e) => PickCover();
            Controls.Add(browse);
            Controls.Add(new Label { Text = "Описание", Left = 16, Top = 350, AutoSize = true });
            _description.SetBounds(16, 372, 428, 120);
            Controls.Add(_description);

            _author.DisplayMember = "FullName"; _author.ValueMember = "Id"; _author.DataSource = authors;
            _genre.DisplayMember = "Name"; _genre.ValueMember = "Id"; _genre.DataSource = genres;

            if (book != null)
            {
                _title.Text = book.Title;
                _author.SelectedValue = book.AuthorId;
                _genre.SelectedValue = book.GenreId;
                _year.Value = book.PublishYear ?? 0;
                _isbn.Text = book.ISBN;
                _total.Value = book.TotalCopies;
                _cover.Text = book.CoverPath;
                _description.Text = book.Description;
                if (!readOnly)
                    Controls.Add(new Label
                    {
                        Left = 160, Top = 260, AutoSize = true,
                        Text = "Выдано на руки: " + (book.TotalCopies - book.AvailableCopies)
                    });
            }

            var save = new Button { Text = "Сохранить", Left = 16, Top = 510, Width = 200, Height = 36 };
            var close = new Button { Text = readOnly ? "Закрыть" : "Отмена", Left = 232, Top = 510, Width = 212, Height = 36, Tag = "nav" };
            save.Click += (s, e) => Save();
            close.Click += (s, e) => DialogResult = DialogResult.Cancel;
            CancelButton = close;

            if (readOnly)
            {
                foreach (Control c in Controls)
                    if (!(c is Button) && !(c is Label)) c.Enabled = false;
                browse.Enabled = false;
                close.SetBounds(16, 510, 428, 36);
            }
            else
            {
                AcceptButton = save;
                Controls.Add(save);
            }
            Controls.Add(close);
            ThemeManager.Apply(this);
        }

        private void Field(string title, Control c, int top, int width)
        {
            Controls.Add(new Label { Text = title, Left = 16, Top = top, AutoSize = true });
            c.SetBounds(16, top + 22, width, 26);
            Controls.Add(c);
        }

        private void PickCover()
        {
            using (var dlg = new OpenFileDialog { Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp|Все файлы|*.*" })
                if (dlg.ShowDialog(this) == DialogResult.OK) _cover.Text = dlg.FileName;
        }

        private void Save()
        {
            string title = _title.Text.Trim();
            if (title.Length == 0) { UiKit.Warn("Введите название книги."); _title.Focus(); return; }
            if (_author.SelectedValue == null || _genre.SelectedValue == null)
            { UiKit.Warn("Выберите автора и жанр."); return; }

            var b = _book ?? new Book();
            b.Title = title;
            b.AuthorId = (int)_author.SelectedValue;
            b.GenreId = (int)_genre.SelectedValue;
            b.PublishYear = _year.Value == 0 ? (int?)null : (int)_year.Value;
            b.ISBN = _isbn.Text.Trim();
            b.TotalCopies = (int)_total.Value;
            b.CoverPath = _cover.Text.Trim();
            b.Description = _description.Text;

            // При изменении TotalCopies доступные пересчитает репозиторий (шаг 2/5).
            if (UiKit.Try(() => { if (_book == null) _repo.Add(b); else _repo.Update(b); }))
                DialogResult = DialogResult.OK;
        }
    }
}