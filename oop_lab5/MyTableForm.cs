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
        public event Action<int>? RowSelected;
        public event Action<int>? RowDeleted;

        
        public MyTableForm()
        {
            InitializeComponent();
            var editor = myEditor.getInstance();
        }

        public void AddRow(int index, Shape shape)
        {
            dataGridView1.Rows.Add(shape.Name, shape.X1, shape.X2, shape.Y1, shape.Y2);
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
