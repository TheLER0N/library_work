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
    public class LoansForm : Form
    {
        private readonly User _user;
        private readonly LoanRepository _loans = new LoanRepository();
        private readonly BookRepository _books = new BookRepository();
        private readonly UserRepository _users = new UserRepository();
        private readonly DataGridView _grid = UiKit.Grid();
        private readonly CheckBox _activeOnly = new CheckBox { Text = "Только активные", AutoSize = true, Checked = true };
        private readonly Label _count = new Label { AutoSize = true };
        private List<Loan> _all = new List<Loan>();

        public LoansForm(User user)
        {
            _user = user;
            Text = user.IsAdmin ? "Выдачи" : "Мои выдачи";
            Font = new Font("Segoe UI", 9.75f);

            _grid.Columns.AddRange(new DataGridViewColumn[]
            {
                UiKit.Col("BookTitle", "Книга", 220),
                UiKit.Col("ReaderName", "Читатель", 160),
                UiKit.Col("LoanDate", "Выдана", 80, "dd.MM.yyyy"),
                UiKit.Col("DueDate", "Вернуть до", 80, "dd.MM.yyyy"),
                UiKit.Col("ReturnDate", "Возвращена", 80, "dd.MM.yyyy"),
                UiKit.Col("DisplayStatus", "Статус", 90)
            });
            // Читателю колонка "Читатель" (индекс 1) не нужна — это всегда он сам.
            _grid.Columns[1].Visible = _user.IsAdmin;

            // Просрочка вычисляется на лету (Loan.IsOverdue) и красится при каждой отрисовке,
            // поэтому цвет корректен и после смены темы.
            _grid.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                var loan = _grid.Rows[e.RowIndex].DataBoundItem as Loan;
                if (loan != null && loan.IsOverdue)
                    e.CellStyle.ForeColor = ThemeManager.OverdueColor;
            };
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && _user.IsAdmin) ReturnBook(); };

            var bar = UiKit.Toolbar();
            if (_user.IsAdmin)
            {
                var lend = UiKit.Btn("Выдать книгу");
                lend.Width = 130;
                var ret = UiKit.Btn("Вернуть", "nav");
                lend.Click += (s, e) => LendBook();
                ret.Click += (s, e) => ReturnBook();
                bar.Controls.Add(lend);
                bar.Controls.Add(ret);
            }
            var refresh = UiKit.Btn("Обновить", "nav");
            refresh.Width = 100;
            refresh.Click += (s, e) => LoadData();
            _activeOnly.Margin = new Padding(0, 11, 12, 0);
            _activeOnly.CheckedChanged += (s, e) => ApplyFilter();
            _count.Margin = new Padding(8, 12, 0, 0);
            bar.Controls.Add(refresh);
            bar.Controls.Add(_activeOnly);
            bar.Controls.Add(_count);

            Controls.Add(_grid);
            Controls.Add(bar);
            Controls.Add(UiKit.Header(user.IsAdmin ? "Выдачи книг" : "Мои выдачи"));
            ThemeManager.Apply(this);
        }

        protected override void OnLoad(EventArgs e) { base.OnLoad(e); LoadData(); }

        private void LoadData()
        {
            UiKit.Try(() =>
            {
                // Читатель получает только свои выдачи — фильтр на уровне репозитория.
                _all = _user.IsAdmin ? _loans.GetAll() : _loans.GetByUser(_user.Id);
                ApplyFilter();
            });
        }

        private void ApplyFilter()
        {
            var list = _activeOnly.Checked ? _all.Where(l => l.ReturnDate == null).ToList() : _all;
            _grid.DataSource = new BindingList<Loan>(list);
            _count.Text = "Записей: " + list.Count;
        }

        private void ReturnBook()
        {
            var loan = UiKit.Selected<Loan>(_grid);
            if (loan == null) { UiKit.Warn("Выберите выдачу в таблице."); return; }
            if (loan.ReturnDate != null) { UiKit.Warn("Эта книга уже возвращена."); return; }
            if (!UiKit.Confirm("Принять возврат «" + loan.BookTitle + "» от " + loan.ReaderName + "?")) return;
            if (UiKit.Try(() => _loans.Return(loan.Id))) LoadData();
        }

        private void LendBook()
        {
            UiKit.Try(() =>
            {
                var books = _books.GetAll().Where(b => b.AvailableCopies > 0).ToList();
                var readers = _users.GetReaders();
                if (books.Count == 0) { UiKit.Warn("Нет книг с доступными экземплярами."); return; }
                if (readers.Count == 0) { UiKit.Warn("Сначала добавьте читателя в разделе «Читатели»."); return; }

                using (var f = new Form
                {
                    Text = "Выдача книги", FormBorderStyle = FormBorderStyle.FixedDialog,
                    StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false,
                    ClientSize = new Size(440, 260), Font = new Font("Segoe UI", 9.75f)
                })
                {
                    var cmbBook = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                    cmbBook.SetBounds(12, 34, 416, 26);
                    foreach (var b in books)
                        cmbBook.Items.Add(new Pick { Id = b.Id, Text = b.Title + " — доступно: " + b.AvailableCopies });
                    cmbBook.SelectedIndex = 0;

                    var cmbReader = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
                    cmbReader.SetBounds(12, 90, 416, 26);
                    foreach (var u in readers)
                        cmbReader.Items.Add(new Pick { Id = u.Id, Text = u.FullName + " (" + u.Login + ")" });
                    cmbReader.SelectedIndex = 0;

                    // MinDate не даёт выбрать прошлую дату; +14 дней — по ТЗ.
                    var due = new DateTimePicker
                    {
                        Format = DateTimePickerFormat.Short,
                        MinDate = DateTime.Today,
                        Value = DateTime.Today.AddDays(14)
                    };
                    due.SetBounds(12, 146, 200, 26);

                    var ok = new Button { Text = "Выдать", Left = 12, Top = 210, Width = 200, Height = 34 };
                    var cancel = new Button { Text = "Отмена", Left = 228, Top = 210, Width = 200, Height = 34, Tag = "nav", DialogResult = DialogResult.Cancel };
                    ok.Click += (s, e) => f.DialogResult = DialogResult.OK;
                    f.Controls.AddRange(new Control[]
                    {
                        new Label { Text = "Книга", Left = 12, Top = 12, AutoSize = true }, cmbBook,
                        new Label { Text = "Читатель", Left = 12, Top = 68, AutoSize = true }, cmbReader,
                        new Label { Text = "Вернуть до", Left = 12, Top = 124, AutoSize = true }, due,
                        new Label { Text = "По умолчанию — 14 дней.", Left = 228, Top = 150, AutoSize = true },
                        ok, cancel
                    });
                    f.AcceptButton = ok;
                    f.CancelButton = cancel;
                    ThemeManager.Apply(f);
                    if (f.ShowDialog(this) != DialogResult.OK) return;

                    int bookId = ((Pick)cmbBook.SelectedItem).Id;
                    int userId = ((Pick)cmbReader.SelectedItem).Id;
                    if (UiKit.Try(() => _loans.Lend(bookId, userId, due.Value.Date))) LoadData();
                }
            });
        }

        // Элемент комбобокса: Id для БД, Text для показа.
        private class Pick
        {
            public int Id { get; set; }
            public string Text { get; set; }
            public override string ToString() => Text;
        }
    }
}