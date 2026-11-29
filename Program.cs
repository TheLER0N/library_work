using System;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using LibraryApp.Data;
using LibraryApp.Models;
using LibraryApp.Properties;
using LibraryApp.UI;

namespace LibraryApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Непойманные ошибки UI — в MessageBox, а не падение процесса.
            Application.ThreadException += (s, e) =>
                MessageBox.Show(e.Exception.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

            var culture = new CultureInfo("ru-RU");
            culture.DateTimeFormat.ShortDatePattern = "dd.MM.yyyy";
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            ThemeManager.IsDark = Settings.Default.IsDarkTheme;

            try
            {
                // Первый запуск: пользователей нет — предлагаем создать администратора.
                if (!new UserRepository().HasUsers())
                    using (var reg = new RegisterAdminForm())
                        if (reg.ShowDialog() != DialogResult.OK) return;

                User user;
                using (var login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK) return;
                    user = login.AuthenticatedUser;
                }
                Application.Run(new MainForm(user));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось запустить приложение.\n" + ex.Message +
                    "\n\nПроверь: выполнен ли Database\\LibraryDb.sql и верна ли строка подключения в App.config.",
                    "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}