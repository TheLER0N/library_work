using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp.UI
{
    public class SettingsForm : Form
    {
        private readonly Label _themeLabel = new Label { AutoSize = true, Margin = new Padding(0, 0, 0, 10) };

        public SettingsForm()
        {
            Text = "Настройки";
            Font = new Font("Segoe UI", 9.75f);

            var header = new Label
            {
                Text = "Настройки", Dock = DockStyle.Top, Height = 44,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0)
            };
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown,
                WrapContents = false, Padding = new Padding(12)
            };
            var btn = new Button { Text = "Переключить тему", Width = 200, Height = 36, Margin = new Padding(0, 0, 0, 10) };
            btn.Click += (s, e) =>
            {
                ThemeManager.Toggle();
                UpdateThemeLabel();
                // Перекрасить всё главное окно, а не только эту страницу.
                (FindForm() as MainForm)?.RefreshThemeUi();
            };
            panel.Controls.Add(_themeLabel);
            panel.Controls.Add(btn);
            panel.Controls.Add(new Label
            {
                AutoSize = true,
                Text = "Тема сохраняется автоматически и восстановится при следующем запуске."
            });

            Controls.Add(panel);
            Controls.Add(header);
            UpdateThemeLabel();
            ThemeManager.Apply(this);
        }

        private void UpdateThemeLabel() =>
            _themeLabel.Text = "Текущая тема: " + (ThemeManager.IsDark ? "тёмная" : "светлая");
    }
}