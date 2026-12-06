using System;
using System.Drawing;
using System.Windows.Forms;

namespace oop_lab
{
    public class MyToolWinClass : Form
    {
        private Control[] buttons = new Control[0]; // усі кнопки вікна
        private string[] hints; 
        private string defaultTitle = "Засоби";

        public MyToolWinClass()
        {
            FormBorderStyle = FormBorderStyle.FixedToolWindow;   // вузький заголовок, розмір не змінюється
            ShowInTaskbar = false;                               // не показувати окремо на панелі завдань
        }

        // nx, ny - скільки кнопок по горизонталі та вертикалі
        // buttonSize - розмір однієї кнопки (квадрат) у пікселях
        // images - масив картінок кнопок, hints - масив текстів підказки (будь-який з масивів може бути null)
        public void Create(int nx, int ny, int buttonSize, Image[] images, string[] hints, string title = "Засоби")
        {
            // 1. Запам'ятовуємо підказки та заголовок
            this.hints = hints;
            defaultTitle = title;
            Text = title;

            // 2. Прибираємо старі кнопки (на випадок, якщо Create викликали вдруге)
            Controls.Clear();
            buttons = new Control[nx * ny];

            // 3. Створюємо кнопки по одній
            for (int i = 0; i < buttons.Length; i++)
            {
                int column = i % nx;   // номер стовпця
                int row = i / nx;      // номер рядка

                // Кнопка 
                ButtonBase button;
                if (IsToggleButton(i))
                {
                    CheckBox checkBox = new CheckBox();
                    checkBox.Appearance = Appearance.Button;   // CheckBox, що виглядає як кнопка
                    button = checkBox;
                }
                else
                {
                    button = new Button();
                }

                button.Size = new Size(buttonSize, buttonSize);
                button.Location = new Point(column * buttonSize, row * buttonSize);
                button.TabStop = false;
                button.Tag = i;   // у Tag зберігаємо номер кнопки, щоб знати, яку натиснули

                // Картинка на кнопці (або номер, якщо картинки немає)
                if (images != null && i < images.Length && images[i] != null)
                {
                    button.BackgroundImage = images[i];
                    button.BackgroundImageLayout = ImageLayout.Zoom;
                }
                else
                {
                    button.Text = (i + 1).ToString();
                }

                // Події кнопки
                button.Click += Button_Click;
                button.MouseEnter += Button_MouseEnter;
                button.MouseLeave += Button_MouseLeave;

                buttons[i] = button;
                Controls.Add(button);
            }

            // 4. Розмір вікна точно під усі кнопки
            ClientSize = new Size(nx * buttonSize, ny * buttonSize);
        }

        // ---------- Методи для перевизначення у спадкоємці ----------

        // Що робити, коли натиснули кнопку з номером index
        protected virtual void OnToolButtonClick(int index)
        {
        }

        // Чи кнопка з номером index є режимом (залишається натиснутою)
        protected virtual bool IsToggleButton(int index)
        {
            return false;
        }

        // Спец метод для встановлення стану кнопки (натиснута/не натиснута)
        // На випадок, якщо є ще щось окрім менюшки
        public void SetPressed(int index, bool pressed)
        {
            if (index < 0 || index >= buttons.Length) return;

            if (buttons[index] is CheckBox checkBox)
                checkBox.Checked = pressed;
        }

        // Обробники подій кнопок

        private void Button_Click(object sender, EventArgs e)
        {
            int index = (int)((Control)sender).Tag;
                for (int i = 0; i < buttons.Length; i++)
                {
                    if (i != index&& buttons[i] is CheckBox checkBox)
                        SetPressed(i, false);
                }
            OnToolButtonClick(index);
        }
        // Підказку показуємо у заголовку вікна
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            
            int index = (int)((Control)sender).Tag;

            if (hints != null && index < hints.Length)
                Text = hints[index];
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            Text = defaultTitle;
        }

        // Хрестик не закриває вікно, а ховає його, щоб його можна було показати знову.
        // Коли закривається головна форма, ToolWin закривається разом з нею.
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
