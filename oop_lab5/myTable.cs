//using oop_lab;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace oop_lab
//{
//    internal class myTable
//    {
//            private MyTableForm _tableForm;
//            public myTable(MyTableForm tableForm)
//            {
//                _tableForm = tableForm;
//                _tableForm.RowSelected += OnRowSelected;
//                _tableForm.RowDeleted += OnRowDeleted;
//            }
//            private void OnRowSelected(int index)
//            {
//                // Логіка для обробки вибору рядка
//                // Наприклад, можна виділити відповідну фігуру на формі
//                var editor = myEditor.getInstance();
//                if (index >= 0 && index < editor.Count)
//                {
//                    var shape = editor.GetShape(index);
//                    // Виконати дії з виділенням shape на формі
//                }
//            }
//        private void OnRowDeleted(int index)
//        {
//            // Логіка для обробки видалення рядка
//            var editor = myEditor.getInstance();
//            if (index >= 0 && index < editor.Count)
//            {
//                // Видалити фігуру з редактора
//                // Реалізуйте метод видалення у myEditor, якщо його ще немає
//                // editor.RemoveShape(index);
//            }
//        }
//     }
//}
