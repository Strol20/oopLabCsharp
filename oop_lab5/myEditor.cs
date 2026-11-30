using oop_lab;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace oop_lab
{
    public class myEditor
    {
        // 1. Глобальний статичний об'єкт N21
        // Singeltone
        // Лейзі ініціалізація для забезпечення потокобезпечності
        private static readonly Lazy<myEditor> _instance =
        new Lazy<myEditor>(() => new myEditor());
        private myEditor()
        { }
        public static myEditor getInstance()
        {
            return _instance.Value;

        }

        //Створення підписки-------------
        //Підписка з індексом ----
        public event Action<Shape>? ShapeAdded;



        // Метод для отримання об'єкта Shape за індексом    
        public Shape GetShape(int i)
        {
            return pcshape[i];
        }

        //Кількість фігур у редакторі
        public int Count() { return shapeCount; }



        // 2. Стан редактора
        Point startPoint;
        Point currentPoint;
        bool isDrawing = false; // Чи малюємо зараз лінію чи ні

        private string currentShapePrototype = "DotShape";
        private Shape currentDrawingShape = null;

        private const int N = 122;
        private Shape[] pcshape = new Shape[N];
        private int shapeCount = 0;


        private bool AddShapeToDynamicArray(Shape shape)
        {
            if (shape == null) return false;

            if (shapeCount < N)
            {
                pcshape[shapeCount] = shape;
                shapeCount++;
                return true;
            }
            else
            {
                MessageBox.Show($"Досягнуто максимальний ліміт елементів масиву (N = {N})!",
                                "Помилка",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return false;
            }
        }
        public void MouseDown(MouseEventArgs e, Control canvas)
        {

            isDrawing = true;
            startPoint = e.Location;
            currentPoint = e.Location;
            currentDrawingShape = CreateShapeInstance(currentShapePrototype);
            canvas.Invalidate();
        }

        public void MouseUp(MouseEventArgs e, Control canvas)
        {
            currentPoint = e.Location;

            currentDrawingShape.SetCoordinates(startPoint.X, startPoint.Y, currentPoint.X, currentPoint.Y);

            // TODO: Новий метод для для обмеження динамічного масиву
            AddShapeToDynamicArray(currentDrawingShape);
            ShapeAdded?.Invoke(currentDrawingShape);
            currentDrawingShape = null;
            isDrawing = false;

            canvas.Invalidate();

        }
        public void MouseMove(MouseEventArgs e, Control canvas)
        {
            if (isDrawing)
            {
                currentPoint = e.Location;
                canvas.Invalidate();
            }
        }

        public void SetShape(string shapeName)
        {
            currentShapePrototype = shapeName switch
            {
                "Крапка" => "DotShape",
                "Лінія" => "LineShape",
                "Прямокутник" => "RectangleShape",
                "Еліпс" => "EllipseShape",
                "Відрізок з кружечками" => "LineOOShape",
                "Куб" => "CubeShape",
                _ => "LineShape"
            };
        }

        private Shape CreateShapeInstance(string shapeTemplate)
        {
            return shapeTemplate switch
            {
                "DotShape" => new DotShape(),
                "LineShape" => new LineShape(),
                "RectangleShape" => new RectangleShape(),
                "EllipseShape" => new EllipseShape(),
                "LineOOShape" => new LineOOShape(),
                "CubeShape" => new CubeShape(),
                _ => throw new InvalidOperationException("Unknown shape type"),
            };
        }
        public void RemoveShape(int index)
        {
            if (index >= 0 && index < shapeCount)
            {
                // Звільняємо пам'ять для видаленої фігури
                pcshape[index] = null;
                // Зсуваємо всі елементи після видаленої фігури на одну позицію вліво
                for (int i = index; i < shapeCount - 1; i++)
                {
                    pcshape[i] = pcshape[i + 1];
                }
                // Зменшуємо лічильник кількості фігур
                shapeCount--;
            }
        }

        int _selectedIndex = -1;
        public void SelectShape(int index)
        {
            if (index >= 0 && index < shapeCount)
            {
                _selectedIndex = index;
            }
            else
            {
                _selectedIndex = -1;
            }

        }

        public void paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            for (int i = 0; i < shapeCount; i++)
            {
                if (pcshape[i] != null)
                {
                    if (i == _selectedIndex)
                    {
                        pcshape[i].Draw(g, true);
                    }
                    else
                    {
                        pcshape[i].Draw(g);
                    }
                }
                
            }
            if (isDrawing)
            {
                currentDrawingShape.SetCoordinates(startPoint.X, startPoint.Y, currentPoint.X, currentPoint.Y);
                currentDrawingShape.Draw(g, isDrawing);
            }
        }
    }
}
