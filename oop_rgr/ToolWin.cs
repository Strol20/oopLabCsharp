using System;
using System.Drawing;
using System.Windows.Forms;

namespace oop_lab
{

    public class ToolButton
    {
        public string Hint;      // підказка
        public Image Picture;    // картинка
        public bool IsToggle;    // чи залишається втиснутою

        public ToolButton(string hint, Image picture, bool isToggle)
        {
            Hint = hint;
            Picture = picture;
            IsToggle = isToggle;
        }

        // Що робити при натисканні: визначає спадкоємець
        public virtual void OnClick() { }
    }


    public class MyToolWinClass : Form
    {
        private Control[] buttons = new Control[0]; // усі кнопки вікна

        private string defaultTitle = "Засоби";
        private ToolButton[] toolButtons;

        public MyToolWinClass()
        {
            FormBorderStyle = FormBorderStyle.FixedToolWindow;   // вузький заголовок, розмір не змінюється
            ShowInTaskbar = false;                               // не показувати окремо на панелі завдань
        }

        // nx, ny - скільки кнопок по горизонталі та вертикалі
        // buttonSize - розмір однієї кнопки (квадрат) у пікселях
        // items - масив кнопок, які треба створити
        public void Create(int nx, int ny, int buttonSize, ToolButton[] items)
        {
            // 1. Запам'ятовуємо підказки та заголовок

            this.toolButtons = items;

            this.Text = defaultTitle;

            // 2. Прибираємо старі кнопки (на випадок, якщо Create викликали вдруге)
            Controls.Clear();
            buttons = new Control[toolButtons.Length];

            int i = 0;
            foreach (var toolButton in toolButtons)
            {
                int column = i % nx;   // номер стовпця
                int row = i / nx;      // номер рядка

                // Кнопка інтерфейсу

                ButtonBase button;
                if (toolButton.IsToggle)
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
                button.Tag = toolButton;   // у Tag зберігаємо об'єкт кнопки, щоб знати, яку натиснули


                if (toolButton.Picture != null)
                {
                    button.BackgroundImage = toolButton.Picture;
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
                i++;
            }

            // 4. Розмір вікна точно під усі кнопки
            ClientSize = new Size(nx * buttonSize, ny * buttonSize);
        }


        // Спец метод для встановлення стану кнопки (натиснута/не натиснута)
        public void SetPressed(int index, bool pressed)
        {
            if (index < 0 || index >= buttons.Length) return;

            if (buttons[index] is CheckBox checkBox)
                checkBox.Checked = pressed;
        }

        // Обробники подій кнопок

        private void Button_Click(object sender, EventArgs e)
        {
            Control clickedButton = (Control)sender;
            ToolButton toolButton = (ToolButton)clickedButton.Tag;

            if (toolButton.IsToggle)   // якщо кнопка фіксується, знімаємо інші
            {
                foreach (Control c in buttons)
                    if (c != clickedButton && c is CheckBox checkBox)
                        checkBox.Checked = false;
            }

            toolButton.OnClick();
        }


        // Підказку показуємо у заголовку вікна
        private void Button_MouseEnter(object sender, EventArgs e)
        {
            Text = ((ToolButton)((Control)sender).Tag).Hint;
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
