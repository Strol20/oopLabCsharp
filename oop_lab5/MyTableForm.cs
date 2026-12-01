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
            Clear();
            TableInitialized?.Invoke();


        }

        public void Clear()
        {
            dataGridView1.Rows.Clear();
        }

        public void AddRow(string name, int x1, int y1, int x2, int y2)
        {
            dataGridView1.Rows.Add(name, x1, y1, x2, y2);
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

        private int _lastClickedRow = -1;
        //SelectRow
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dataGridView1.Rows[e.RowIndex].IsNewRow)
            {
                if (_lastClickedRow == e.RowIndex)
                {
                    _lastClickedRow = -1;
                    dataGridView1.ClearSelection();
                    dataGridView1.CurrentCell = null;
                    RowSelected?.Invoke(-1);
                }
                else
                {
                    _lastClickedRow = e.RowIndex;
                    RowSelected?.Invoke(e.RowIndex);
                }
            }
        }
        //DeleteRow
        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (e.RowIndex >= 0 )
            {
                RowDeleted?.Invoke(e.RowIndex);
            }
        }
    }
}
