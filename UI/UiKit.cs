using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryApp.UI
{
    internal static class UiKit
    {
        public static Label Header(string text) => new Label
        {
            Text = text, Dock = DockStyle.Top, Height = 44,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(12, 0, 0, 0)
        };

        public static FlowLayoutPanel Toolbar() => new FlowLayoutPanel
        {
            Dock = DockStyle.Top, Height = 46, WrapContents = false, Padding = new Padding(12, 6, 12, 0)
        };

        public static Button Btn(string text, string tag = null) =>
            new Button { Text = text, Width = 110, Height = 32, Tag = tag, Margin = new Padding(0, 4, 8, 0) };

        public static DataGridView Grid() => new DataGridView
        {
            Dock = DockStyle.Fill, ReadOnly = true,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false,
            RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AutoGenerateColumns = false
        };

        public static DataGridViewTextBoxColumn Col(string prop, string title, int fill = 100, string format = null)
        {
            var c = new DataGridViewTextBoxColumn { DataPropertyName = prop, HeaderText = title, FillWeight = fill };
            if (format != null) c.DefaultCellStyle.Format = format;
            return c;
        }

        public static T Selected<T>(DataGridView grid) where T : class =>
            grid.CurrentRow?.DataBoundItem as T;

        public static bool Confirm(string question) =>
            MessageBox.Show(question, "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        public static void Warn(string text) =>
            MessageBox.Show(text, "Проверка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Действие с БД: ошибка — в MessageBox, приложение не падает.
        public static bool Try(Action action)
        {
            try { action(); return true; }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Простой диалог ввода одной строки. null = отмена.
        public static string InputBox(string title, string label, string value)
        {
            using (var f = new Form
            {
                Text = title, FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent, MaximizeBox = false, MinimizeBox = false,
                ClientSize = new Size(360, 130), Font = new Font("Segoe UI", 9.75f)
            })
            {
                var box = new TextBox { Left = 12, Top = 34, Width = 336, Text = value ?? "", MaxLength = 80 };
                var ok = new Button { Text = "Сохранить", Left = 12, Top = 76, Width = 160, Height = 32, DialogResult = DialogResult.OK };
                var cancel = new Button { Text = "Отмена", Left = 188, Top = 76, Width = 160, Height = 32, Tag = "nav", DialogResult = DialogResult.Cancel };
                f.Controls.AddRange(new Control[] { new Label { Text = label, Left = 12, Top = 12, AutoSize = true }, box, ok, cancel });
                f.AcceptButton = ok;
                f.CancelButton = cancel;
                ThemeManager.Apply(f);
                return f.ShowDialog() == DialogResult.OK ? box.Text.Trim() : null;
            }
        }
    }
}