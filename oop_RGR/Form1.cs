using System;
using System.Net;
using System.Windows.Forms;

namespace oop_lab
{
    public partial class Form1 : Form
    {
        myEditor editor = myEditor.getInstance();
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            editor.paint(sender, e);
        }
        private bool isDrawing = false;
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                editor.MouseDown(e, this);
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && isDrawing)
            {
                if (isDrawing)
                {
                    isDrawing = false;
                    editor.MouseUp(e, this);
                }

            }
        }
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            editor.MouseMove(e, this);
        }



        //Метод для вибору форми малювання і для оновлення стану кнопок та пунктів меню
        private void SelectShape(string shapeName)
        {
            // Встановлюємо шаблон малювання
            editor.SetShape(shapeName);
            currentShape = shapeName;
            SyncTools();

            this.Text = "Графічний редактор - " + shapeName;

            // Оновлюємо галочки на ToolStrip
            if (toolStrip1 != null)
            {
                foreach (ToolStripItem item in toolStrip1.Items)
                {
                    if (item is ToolStripButton btn)
                    {
                        btn.Checked = (btn.Text == shapeName);
                    }
                }
            }
            // Оновлюємо галочки в MenuStrip
            if (objectToolStripMenuItem != null)
            {
                // ТІЛЬКИ objectToolStripMenuItem
                foreach (ToolStripItem item in objectToolStripMenuItem.DropDownItems)
                {
                    if (item is ToolStripMenuItem menuItem)
                    {
                        menuItem.Checked = (menuItem.Text == shapeName);
                    }
                }
            }
        }
        // Спадкоємець немодального вікна ToolWin: тут визначається, що роблять кнопки
        class MyTools : MyToolWinClass
        {
            private readonly Form1 main;

            public MyTools(Form1 main) { this.main = main; }

            // усі кнопки - режими, що фіксуються
            protected override bool IsToggleButton(int index) => true;

            protected override void OnToolButtonClick(int index)
            {
                if (index < shapeNames.Length)
                    main.SelectShape(shapeNames[index]);
            }
        }

        // Порядок збігається з порядком кнопок на toolStrip1
        private static readonly string[] shapeNames =
            { "Крапка", "Лінія", "Прямокутник", "Еліпс", "Відрізок з кружечками", "Куб" };

        private string currentShape = "Крапка";
        private MyTools tools;

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tools == null)
            {
                tools = new MyTools(this);

                // зображення беремо з кнопок toolStrip1 (вони вже є у ресурсах форми)
                Image[] images = {
                    toolStripButton1.Image, toolStripButton2.Image, toolStripButton3.Image,
                    toolStripButton4.Image, toolStripButton5.Image, toolStripButton6.Image
                };

                tools.Create(2, 3, 48, images, shapeNames, "Засоби");   // конфігурація 2x3, кнопки 48 px
                SyncTools();
            }

            if (!tools.Visible)
                tools.Show(this);    // немодально, this = власник
            else
                tools.Activate();
        }

        // Показати у ToolWin, яка фігура зараз вибрана
        private void SyncTools()
        {
            if (tools == null || tools.IsDisposed) return;
            for (int i = 0; i < shapeNames.Length; i++)
                tools.SetPressed(i, shapeNames[i] == currentShape);
        }

        // Обробник кліків кнопок і пунктів меню 
        private void toolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripMenuItem clickedItem)
            {
                SelectShape(clickedItem.Text);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripButton clickedItem)
            {
                SelectShape(clickedItem.Text);
            }
        }
    }
}