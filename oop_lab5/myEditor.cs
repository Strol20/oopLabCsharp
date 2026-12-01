using oop_lab;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
                // Очищення останнього елемента при видаленні
                pcshape[shapeCount - 1] = null;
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

        public void Save(string path)
        {
            using var writer = new StreamWriter(path, false, System.Text.Encoding.UTF8);
            for (int i = 0; i < shapeCount; i++)
            {
                if (pcshape[i] != null)
                    writer.WriteLine(pcshape[i].Serialize());
            }
        }

        // Завантаження з файлу. Спочатку весь файл розбирається, і лише якщо
        // помилок немає, поточні фігури замінюються. Повертає кількість фігур.
        public int Load(string filename)
        {
            if (!File.Exists(filename))
            {
                MessageBox.Show("Файл не знайдено!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return shapeCount;
            }

            var loadedShapes = new List<Shape>();
            string[] lines = File.ReadAllLines(filename, System.Text.Encoding.UTF8);

            for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
            {
                string line = lines[lineIndex];
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 5 ||
                    !int.TryParse(parts[1], out int x1) ||
                    !int.TryParse(parts[2], out int y1) ||
                    !int.TryParse(parts[3], out int x2) ||
                    !int.TryParse(parts[4], out int y2))
                {
                    MessageBox.Show($"Помилка формату у рядку {lineIndex + 1}. Завантаження скасовано.",
                                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return shapeCount;
                }

                if (loadedShapes.Count >= N)
                {
                    MessageBox.Show($"У файлі більше фігур, ніж дозволяє ліміт масиву (N = {N})!",
                                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return shapeCount;
                }

                try
                {
                    // Використовуємо вже існуючий у класі метод
                    Shape shape = CreateShapeInstance(parts[0]);
                    shape.SetCoordinates(x1, y1, x2, y2);
                    loadedShapes.Add(shape);
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show($"Невідомий тип фігури '{parts[0]}' у рядку {lineIndex + 1}. Завантаження скасовано.",
                                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return shapeCount;
                }
            }

            // Якщо весь файл розібрано без помилок — очищаємо старий масив і записуємо нові дані
            Array.Clear(pcshape, 0, shapeCount);
            shapeCount = 0;
            _selectedIndex = -1;

            foreach (var shape in loadedShapes)
            {
                if (AddShapeToDynamicArray(shape))
                {
                    ShapeAdded?.Invoke(shape);
                }
            }

            return shapeCount;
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
