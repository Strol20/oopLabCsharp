using System;
using System.Drawing;
using System.Windows.Forms;

namespace oop_lab
{
    public class MyToolWinClass : Form
    {
        private Control[] buttons = new Control[0];
        private string[] hints;
        private string defaultTitle = "Засоби";

        
        public bool ExclusiveToggles { get; set; } = true;

        /// <summary>Кількість кнопок (nx * ny).</summary>
        public int ButtonCount => buttons.Length;

        public MyToolWinClass()
        {
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.WindowsDefaultLocation;
        }

        /// Створює вікно потрібних розмірів з кнопками.
        public void Create(int nx, int ny, int buttonSize,
                           Image[] images = null, string[] hints = null,
                           string title = "Засоби")
        {
            // Перевірка вхідних параметрів
            if (nx <= 0 || ny <= 0 || buttonSize <= 0)
                throw new ArgumentOutOfRangeException(nameof(nx), "nx, ny і buttonSize мають бути > 0");

            // якщо Create викликають повторно, прибираємо старі кнопки
            foreach (Control c in buttons)
            {
                Controls.Remove(c);
                c.Dispose();
            }

            this.hints = hints;
            defaultTitle = title;
            Text = title;

            buttons = new Control[nx * ny];

            
            for (int i = 0; i < buttons.Length; i++)
            {
                int col = i % nx;
                int row = i / nx;

                ButtonBase b;
                if (IsToggleButton(i))
                    b = new CheckBox { Appearance = Appearance.Button };   // кнопка, що фіксується
                else
                    b = new Button();

                b.Size = new Size(buttonSize, buttonSize);
                b.Location = new Point(col * buttonSize, row * buttonSize);
                b.Margin = Padding.Empty;
                b.TabStop = false;
                b.TextAlign = ContentAlignment.MiddleCenter;

                if (images != null && i < images.Length && images[i] != null)
                {
                    b.BackgroundImage = images[i];
                    b.BackgroundImageLayout = ImageLayout.Zoom;
                }
                else
                {
                    b.Text = (i + 1).ToString();   // якщо зображення не задано, показуємо номер
                }

                int index = i;   // копія для лямбд
                // обробники подій
                b.Click += (s, e) => HandleClick(index);
                b.MouseEnter += (s, e) => Text = HintFor(index);
                b.MouseLeave += (s, e) => Text = defaultTitle;

                buttons[i] = b;
                Controls.Add(b);
            }
            ClientSize = new Size(nx * buttonSize, ny * buttonSize);
            ResumeLayout();
        }

        
        // Викликається при натисканні кнопки. Перевизначається у класі-спадкоємці.
        protected virtual void OnToolButtonClick(int index) { }

        // <summary>
        /// Чи є кнопка з номером index такою, що фіксується (режим).
        /// Перевизначається у класі-спадкоємці. Викликати до Create().
        /// </summary>
        protected virtual bool IsToggleButton(int index) => false;

        /// <summary>Чи натиснута (зафіксована) кнопка.</summary>
        public bool IsPressed(int index) =>
            index >= 0 && index < buttons.Length && buttons[index] is CheckBox cb && cb.Checked;

        /// <summary>Програмно зафіксувати/відпустити кнопку.</summary>
        public void SetPressed(int index, bool pressed)
        {
            if (index >= 0 && index < buttons.Length && buttons[index] is CheckBox cb)
                cb.Checked = pressed;
        }

        private void HandleClick(int index)
        {
            if (ExclusiveToggles && buttons[index] is CheckBox cb && cb.Checked)
            {
                for (int j = 0; j < buttons.Length; j++)
                    if (j != index && buttons[j] is CheckBox other)
                        other.Checked = false;
            }
            OnToolButtonClick(index);
        }

        private string HintFor(int index)
        {
            if (hints != null && index < hints.Length && !string.IsNullOrEmpty(hints[index]))
                return hints[index];
            return defaultTitle;
        }

        // Натискання "×" ховає вікно (його можна показати знову через меню).
        // Коли закривається головне вікно (FormOwnerClosing), ToolWin закривається разом з ним.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
            }
            base.OnFormClosing(e);
        }
    }
}
