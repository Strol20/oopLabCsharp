using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace oop_lab
{
    public partial class MyTableForm : Form
    {
        public event Action<int>? RowSelected;
        public event Action<int>? RowDeleted;
        public MyTableForm()
        {
            InitializeComponent();
            dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
            dataGridView1.KeyDown += DataGridView1_KeyDown;
        }
        public void AddObjectRow(string name, int x1, int y1, int x2, int y2)
        {
            dataGridView1.Rows.Add(name, x1, y1, x2, y2);
        }

        // Очищення таблиці (наприклад, при завантаженні нового файлу)
        public void ClearTable()
        {
            dataGridView1.Rows.Clear();
        }
    }
}
