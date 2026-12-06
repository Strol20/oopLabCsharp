using System;
using System.Net;
using System.Windows.Forms;
using System.Drawing;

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

        //Всі фігури
        private static readonly string[] shapeNames =
            { "Крапка", "Лінія", "Прямокутник", "Еліпс", "Відрізок з кружечками", "Куб" };

        // Їх фото
        private static readonly string[] shapeImageFiles =
            { "dot.png", "line.png", "regectales.png", "elipse.png", "link.png", "box.png" };

        // Завантажує зображення, вбудоване в exe (папка images, Build Action = Embedded resource)
        private static Image LoadImage(string fileName)
        {
            var asm = typeof(Form1).Assembly;
            foreach (string name in asm.GetManifestResourceNames())
            {
                if (name.EndsWith("." + fileName, StringComparison.OrdinalIgnoreCase))
                {
                    using Stream s = asm.GetManifestResourceStream(name);
                    using Bitmap tmp = new Bitmap(s);
                    return new Bitmap(tmp);   // копія, що не залежить від потоку
                }
            }
            return null;   // ToolWin у такому разі покаже номер кнопки
        }

        private string currentShape = "Крапка";
        private MyTools tools;

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (tools == null || tools.IsDisposed)
            {
                tools = new MyTools(this);
                // зображення беремо з папки images (вбудовані в exe)
                Image[] images = new Image[shapeImageFiles.Length];
                for (int i = 0; i < images.Length; i++)
                    images[i] = LoadImage(shapeImageFiles[i]);
                tools.Create(2, 3, 48, images, shapeNames);   // конфігурація 2x3, кнопки 48 px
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
    }
}