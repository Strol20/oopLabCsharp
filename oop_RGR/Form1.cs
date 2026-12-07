using System;
using System.Net;
using System.Windows.Forms;
using System.Drawing;
using oop_labRgr.Properties;

namespace oop_lab
{
    public partial class Form1 : Form
    {
        myEditor editor = myEditor.getInstance();
        private ToolButton[] toolButtons;
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            toolButtons = new ToolButton[]
            {
            new ShapeButton(this, "Крапка", Resources.dot),
            new ShapeButton(this, "Лінія", Resources.line),
            new ShapeButton(this, "Прямокутник", Resources.regectales),
            new ShapeButton(this, "Еліпс", Resources.elipse),
            new ShapeButton(this, "Відрізок з кружечками", Resources.link),
            new ShapeButton(this, "Куб", Resources.box),
            //new ClearButton(null, Resources.clear)
            };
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
        // Параметри кнопок інструментів, що показуються у вікні ToolWin

        class ShapeButton : ToolButton
        {
            private Form1 main;
            public string ShapeName;

            public ShapeButton(Form1 main, string shapeName, Image picture)
                : base(shapeName, picture, true)
            {
                this.main = main;
                ShapeName = shapeName;
            }

            public override void OnClick()
            {
                main.SelectShape(ShapeName);
            }
        }

        class ClearButton : ToolButton
        {
            private Form1 main;

            public ClearButton(Form1 main, Image picture) : base("Очистити полотно", picture, false)
            {
                this.main = main;
            }

            public override void OnClick()
            {
                //main.ClearCanvas();
            }
        }
        // Об'єкти кнопок інструментів



        class MyTools : MyToolWinClass
        {
            private readonly Form1 main;

            public MyTools(Form1 main) { this.main = main; }

            // усі кнопки - режими, що фіксуються
            protected override bool IsToggleButton(int index) => true;

            //protected override void OnToolButtonClick(int index)
            //{
            //    if (index < shapeNames.Length)
            //        main.SelectShape(shapeNames[index]);
            //}
        }

        //Всі фігури
        /// <summary>
        /// Окремий обект кнопка з усім 
        /// </summary>
        private static readonly string[] shapeNames =
            { "Крапка", "Лінія", "Прямокутник", "Еліпс", "Відрізок з кружечками", "Куб" };


        // Завантажує зображення, вбудоване в властивість Resources (Resources.resx)

        private string currentShape = "Крапка";
        private MyTools tools;

        private void toolsToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (tools == null || tools.IsDisposed)
            {
                tools = new MyTools(this);
                // зображення збережене в властивості Resources (Resources.resx)
                tools.Create(2, 3, 48, toolButtons);//images, shapeNames);   // конфігурація 2x3, розмір 48 px
                tools.StartPosition = FormStartPosition.Manual;
                tools.Location = new Point(this.Left - 100, this.Top + 50);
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
            for (int i = 0; i < toolButtons.Length; i++)
                tools.SetPressed(i, toolButtons[i].ShapeName == currentShape);
        }
    }
}