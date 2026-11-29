using System.Drawing;
using System.Windows.Forms;
using LibraryApp.Properties;

namespace LibraryApp.UI
{
    public static class ThemeManager
    {
        public static bool IsDark { get; set; }

        public static Color BackColor => IsDark ? Color.FromArgb(32, 32, 32) : Color.White;
        public static Color ForeColor => IsDark ? Color.White : Color.Black;
        public static Color PanelColor => IsDark ? Color.FromArgb(45, 45, 48) : Color.FromArgb(240, 240, 240);
        public static Color InputColor => IsDark ? Color.FromArgb(24, 24, 26) : Color.White;
        public static Color AltRowColor => IsDark ? Color.FromArgb(38, 38, 42) : Color.FromArgb(247, 247, 247);
        public static Color HoverColor => IsDark ? Color.FromArgb(62, 62, 66) : Color.FromArgb(228, 228, 228);
        public static Color Accent => Color.FromArgb(0, 120, 215);
        public static Color Danger => Color.FromArgb(200, 50, 40);
        // Цвет текста просроченных строк (используется в LoansForm, шаг 5/5).
        public static Color OverdueColor => IsDark ? Color.FromArgb(255, 99, 71) : Color.FromArgb(200, 0, 0);

        public static void Toggle()
        {
            IsDark = !IsDark;
            Settings.Default.IsDarkTheme = IsDark;
            Settings.Default.Save();
        }

        // Рекурсивно красит всё дерево контролов. Вызывать после Toggle() у корневой формы.
        public static void Apply(Control root)
        {
            if (root == null) return;
            StyleOne(root);
            foreach (Control child in root.Controls) Apply(child);
        }

        private static void StyleOne(Control c)
        {
            if (c is Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                // Tag задаёт стиль: "nav" — серая кнопка меню, "danger" — красная, иначе акцент.
                if (b.Tag as string == "nav")
                {
                    b.BackColor = PanelColor; b.ForeColor = ForeColor;
                    b.FlatAppearance.MouseOverBackColor = HoverColor;
                }
                else if (b.Tag as string == "danger")
                {
                    b.BackColor = Danger; b.ForeColor = Color.White;
                }
                else
                {
                    b.BackColor = Accent; b.ForeColor = Color.White;
                }
                return;
            }
            if (c is DataGridView g)
            {
                // Без этого заголовки останутся системными и не перекрасятся.
                g.EnableHeadersVisualStyles = false;
                g.BackgroundColor = BackColor;
                g.BorderStyle = BorderStyle.None;
                g.GridColor = IsDark ? Color.FromArgb(60, 60, 64) : Color.FromArgb(220, 220, 220);
                g.DefaultCellStyle.BackColor = BackColor;
                g.DefaultCellStyle.ForeColor = ForeColor;
                g.DefaultCellStyle.SelectionBackColor = Accent;
                g.DefaultCellStyle.SelectionForeColor = Color.White;
                g.AlternatingRowsDefaultCellStyle.BackColor = AltRowColor;
                g.ColumnHeadersDefaultCellStyle.BackColor = PanelColor;
                g.ColumnHeadersDefaultCellStyle.ForeColor = ForeColor;
                g.ColumnHeadersDefaultCellStyle.SelectionBackColor = PanelColor;
                g.RowHeadersDefaultCellStyle.BackColor = PanelColor;
                g.RowHeadersDefaultCellStyle.ForeColor = ForeColor;
                return;
            }
            if (c is TextBoxBase || c is ComboBox || c is DateTimePicker || c is NumericUpDown || c is ListBox)
            {
                c.BackColor = InputColor; c.ForeColor = ForeColor; return;
            }
            if (c is Label || c is CheckBox || c is LinkLabel)
            {
                c.BackColor = Color.Transparent; c.ForeColor = ForeColor; return;
            }
            if (c is StatusStrip ss)
            {
                ss.BackColor = PanelColor; ss.ForeColor = ForeColor;
                foreach (ToolStripItem it in ss.Items) { it.BackColor = PanelColor; it.ForeColor = ForeColor; }
                return;
            }
            if (c is Panel)
            {
                c.BackColor = PanelColor; return;
            }
            c.BackColor = BackColor;
            c.ForeColor = ForeColor;
        }
    }
}