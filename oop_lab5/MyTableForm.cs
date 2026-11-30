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
        ///Підписка
        /// <summary>
        ///
        /// </summary>
        /// 

        public event Action? TableInitialized;
        public event Action<int>? RowSelected;
        public event Action<int>? RowDeleted;

        
        public MyTableForm()
        {
            InitializeComponent();
            var editor = myEditor.getInstance();
        }

        public void AddRow(string name, int x1, int y1, int x2, int y2)
        {
            dataGridView1.Rows.Add(name, x1, y1, x2, y2);
        }
        public void ClearRows()
        {
            dataGridView1.Rows.Clear();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            base.OnFormClosing(e);
        }
    }
}
