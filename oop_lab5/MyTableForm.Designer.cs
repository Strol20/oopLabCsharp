namespace oop_lab
{
    partial class MyTableForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Shape = new DataGridViewTextBoxColumn();
            x1_cord = new DataGridViewTextBoxColumn();
            x2_cord = new DataGridViewTextBoxColumn();
            y1_cord = new DataGridViewTextBoxColumn();
            y2_cord = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Shape, x1_cord, x2_cord, y1_cord, y2_cord });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Margin = new Padding(4, 4, 4, 4);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1000, 562);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.RowsRemoved += dataGridView1_RowsRemoved;
            // 
            // Shape
            // 
            Shape.HeaderText = "Фігура";
            Shape.MinimumWidth = 8;
            Shape.Name = "Shape";
            Shape.ReadOnly = true;
            Shape.Width = 150;
            // 
            // x1_cord
            // 
            x1_cord.HeaderText = "Початок X";
            x1_cord.MinimumWidth = 8;
            x1_cord.Name = "x1_cord";
            x1_cord.ReadOnly = true;
            x1_cord.Width = 150;
            // 
            // x2_cord
            // 
            x2_cord.HeaderText = "Кінець X";
            x2_cord.MinimumWidth = 8;
            x2_cord.Name = "x2_cord";
            x2_cord.ReadOnly = true;
            x2_cord.Width = 150;
            // 
            // y1_cord
            // 
            y1_cord.HeaderText = "Початок Y";
            y1_cord.MinimumWidth = 8;
            y1_cord.Name = "y1_cord";
            y1_cord.ReadOnly = true;
            y1_cord.Width = 150;
            // 
            // y2_cord
            // 
            y2_cord.HeaderText = "Кінець Y";
            y2_cord.MinimumWidth = 8;
            y2_cord.Name = "y2_cord";
            y2_cord.ReadOnly = true;
            y2_cord.Width = 150;
            // 
            // MyTableForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 562);
            Controls.Add(dataGridView1);
            Margin = new Padding(4, 4, 4, 4);
            Name = "MyTableForm";
            Text = "MyTableForm";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Shape;
        private DataGridViewTextBoxColumn x1_cord;
        private DataGridViewTextBoxColumn x2_cord;
        private DataGridViewTextBoxColumn y1_cord;
        private DataGridViewTextBoxColumn y2_cord;
    }
}