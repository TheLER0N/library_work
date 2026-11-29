using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Models;

namespace LibraryApp.UI
{
    public class MainForm : Form
    {
        private readonly User _user;
        private readonly Panel _host = new Panel();
        private readonly Button _themeButton = new Button();
        private Form _current;

        public MainForm(User user)
        {
            _user = user;
            Text = "Библиотека книг";
            ClientSize = new Size(1100, 680);
            MinimumSize = new Size(900, 560);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.75f);

            _host.Dock = DockStyle.Fill;

            var nav = new Panel { Dock = DockStyle.Left, Width = 200, Padding = new Padding(8) };
            var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false };
            _themeButton.Dock = DockStyle.Bottom;
            _themeButton.Height = 38;
            _themeButton.Tag = "nav";
            _themeButton.Click += (s, e) => { ThemeManager.Toggle(); RefreshThemeUi(); };
            nav.Controls.Add(flow);
            nav.Controls.Add(_themeButton);

            // Разделы читателя урезаны: каталог (только чтение), свои выдачи, настройки.
            AddNav(flow, "Каталог", () => new BooksForm(_user));
            AddNav(flow, _user.IsAdmin ? "Выдачи" : "Мои выдачи", () => new LoansForm(_user));
            if (_user.IsAdmin)
            {
                AddNav(flow, "Авторы", () => new AuthorsForm());
                AddNav(flow, "Жанры", () => new GenresForm());
                AddNav(flow, "Читатели", () => new ReadersForm());
            }
            AddNav(flow, "Настройки", () => new SettingsForm());

            var status = new StatusStrip();
            status.Items.Add(new ToolStripStatusLabel("Пользователь: " + _user.FullName + " (" + _user.Login + ")"));
            status.Items.Add(new ToolStripStatusLabel("    Роль: " + (_user.IsAdmin ? "Администратор" : "Читатель")));

            // Порядок важен: Fill добавляется первым, чтобы меню и статусбар заняли свои края.
            Controls.Add(_host);
            Controls.Add(nav);
            Controls.Add(status);

            RefreshThemeUi();
            OpenPage(new BooksForm(_user));
        }

        private void AddNav(FlowLayoutPanel flow, string title, Func<Form> factory)
        {
            var b = new Button
            {
                Text = title, Width = 176, Height = 38, Tag = "nav",
                TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(0, 0, 0, 4)
            };
            b.Click += (s, e) => OpenPage(factory());
            flow.Controls.Add(b);
        }

        // Формы живут внутри панели: не модальные, тема применяется ко всему дереву сразу.
        private void OpenPage(Form page)
        {
            if (_current != null)
            {
                _host.Controls.Remove(_current);
                _current.Dispose();
            }
            _current = page;
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;
            _host.Controls.Add(page);
            page.Show();
            ThemeManager.Apply(this);
        }

        // Вызывается и из SettingsForm после переключения темы.
        public void RefreshThemeUi()
        {
            _themeButton.Text = ThemeManager.IsDark ? "Светлая тема" : "Тёмная тема";
            ThemeManager.Apply(this);
        }
    }
}