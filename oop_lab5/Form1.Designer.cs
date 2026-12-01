namespace oop_lab
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            objectToolStripMenuItem = new ToolStripMenuItem();
            pointToolStripMenuItem = new ToolStripMenuItem();
            lineToolStripMenuItem = new ToolStripMenuItem();
            regectalesToolStripMenuItem = new ToolStripMenuItem();
            elipseToolStripMenuItem = new ToolStripMenuItem();
            lineWithCircleToolStripMenuItem = new ToolStripMenuItem();
            кубToolStripMenuItem = new ToolStripMenuItem();
            tableToolStripMenuItem = new ToolStripMenuItem();
            fileToolStripMenuItem1 = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            tipsToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            toolStripButton1 = new ToolStripButton();
            toolStripButton2 = new ToolStripButton();
            toolStripButton3 = new ToolStripButton();
            toolStripButton4 = new ToolStripButton();
            toolStripButton5 = new ToolStripButton();
            toolStripButton6 = new ToolStripButton();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, objectToolStripMenuItem, tableToolStripMenuItem, fileToolStripMenuItem1, tipsToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(69, 29);
            fileToolStripMenuItem.Text = "Файл";
            // 
            // objectToolStripMenuItem
            // 
            objectToolStripMenuItem.Checked = true;
            objectToolStripMenuItem.CheckState = CheckState.Checked;
            objectToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pointToolStripMenuItem, lineToolStripMenuItem, regectalesToolStripMenuItem, elipseToolStripMenuItem, lineWithCircleToolStripMenuItem, кубToolStripMenuItem });
            objectToolStripMenuItem.Name = "objectToolStripMenuItem";
            objectToolStripMenuItem.Size = new Size(90, 29);
            objectToolStripMenuItem.Text = "Об'єкти";
            // 
            // pointToolStripMenuItem
            // 
            pointToolStripMenuItem.CheckOnClick = true;
            pointToolStripMenuItem.Name = "pointToolStripMenuItem";
            pointToolStripMenuItem.Size = new Size(301, 34);
            pointToolStripMenuItem.Text = "Крапка";
            pointToolStripMenuItem.ToolTipText = "Малює чорну крапку";
            pointToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // lineToolStripMenuItem
            // 
            lineToolStripMenuItem.CheckOnClick = true;
            lineToolStripMenuItem.Name = "lineToolStripMenuItem";
            lineToolStripMenuItem.Size = new Size(301, 34);
            lineToolStripMenuItem.Text = "Лінія";
            lineToolStripMenuItem.ToolTipText = "Малює чорну лінію";
            lineToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // regectalesToolStripMenuItem
            // 
            regectalesToolStripMenuItem.CheckOnClick = true;
            regectalesToolStripMenuItem.Name = "regectalesToolStripMenuItem";
            regectalesToolStripMenuItem.Size = new Size(301, 34);
            regectalesToolStripMenuItem.Text = "Прямокутник";
            regectalesToolStripMenuItem.ToolTipText = "Малює оранжевий прямокутник";
            regectalesToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // elipseToolStripMenuItem
            // 
            elipseToolStripMenuItem.CheckOnClick = true;
            elipseToolStripMenuItem.Name = "elipseToolStripMenuItem";
            elipseToolStripMenuItem.Size = new Size(301, 34);
            elipseToolStripMenuItem.Text = "Еліпс";
            elipseToolStripMenuItem.ToolTipText = "Малює пустий, синій еліпс";
            elipseToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // lineWithCircleToolStripMenuItem
            // 
            lineWithCircleToolStripMenuItem.CheckOnClick = true;
            lineWithCircleToolStripMenuItem.Name = "lineWithCircleToolStripMenuItem";
            lineWithCircleToolStripMenuItem.Size = new Size(301, 34);
            lineWithCircleToolStripMenuItem.Text = "Відрізок з кружечками";
            lineWithCircleToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // кубToolStripMenuItem
            // 
            кубToolStripMenuItem.CheckOnClick = true;
            кубToolStripMenuItem.Name = "кубToolStripMenuItem";
            кубToolStripMenuItem.Size = new Size(301, 34);
            кубToolStripMenuItem.Text = "Куб";
            кубToolStripMenuItem.Click += toolStripMenuItem_Click;
            // 
            // tableToolStripMenuItem
            // 
            tableToolStripMenuItem.Name = "tableToolStripMenuItem";
            tableToolStripMenuItem.Size = new Size(95, 29);
            tableToolStripMenuItem.Text = "Таблиця";
            tableToolStripMenuItem.Click += tableToolStripMenuItem_Click;
            // 
            // fileToolStripMenuItem1
            // 
            fileToolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { saveToolStripMenuItem, openToolStripMenuItem });
            fileToolStripMenuItem1.Name = "fileToolStripMenuItem1";
            fileToolStripMenuItem1.Size = new Size(54, 29);
            fileToolStripMenuItem1.Text = "File";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(270, 34);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(270, 34);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // tipsToolStripMenuItem
            // 
            tipsToolStripMenuItem.Name = "tipsToolStripMenuItem";
            tipsToolStripMenuItem.Size = new Size(93, 29);
            tipsToolStripMenuItem.Text = "Довідка";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripButton1, toolStripButton2, toolStripButton3, toolStripButton4, toolStripButton5, toolStripButton6 });
            toolStrip1.Location = new Point(0, 33);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 29);
            toolStrip1.TabIndex = 1;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripButton1
            // 
            toolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton1.Image = (Image)resources.GetObject("toolStripButton1.Image");
            toolStripButton1.ImageTransparentColor = Color.Magenta;
            toolStripButton1.Name = "toolStripButton1";
            toolStripButton1.Size = new Size(34, 24);
            toolStripButton1.Text = "Крапка";
            toolStripButton1.Click += toolStripButton1_Click;
            // 
            // toolStripButton2
            // 
            toolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton2.Image = (Image)resources.GetObject("toolStripButton2.Image");
            toolStripButton2.ImageTransparentColor = Color.Magenta;
            toolStripButton2.Name = "toolStripButton2";
            toolStripButton2.Size = new Size(34, 24);
            toolStripButton2.Text = "Лінія";
            toolStripButton2.Click += toolStripButton1_Click;
            // 
            // toolStripButton3
            // 
            toolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton3.Image = (Image)resources.GetObject("toolStripButton3.Image");
            toolStripButton3.ImageTransparentColor = Color.Magenta;
            toolStripButton3.Name = "toolStripButton3";
            toolStripButton3.Size = new Size(34, 24);
            toolStripButton3.Text = "Прямокутник";
            toolStripButton3.Click += toolStripButton1_Click;
            // 
            // toolStripButton4
            // 
            toolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton4.Image = (Image)resources.GetObject("toolStripButton4.Image");
            toolStripButton4.ImageTransparentColor = Color.Magenta;
            toolStripButton4.Name = "toolStripButton4";
            toolStripButton4.Size = new Size(34, 24);
            toolStripButton4.Text = "Еліпс";
            toolStripButton4.Click += toolStripButton1_Click;
            // 
            // toolStripButton5
            // 
            toolStripButton5.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton5.Image = (Image)resources.GetObject("toolStripButton5.Image");
            toolStripButton5.ImageTransparentColor = Color.Magenta;
            toolStripButton5.Name = "toolStripButton5";
            toolStripButton5.Size = new Size(34, 24);
            toolStripButton5.Text = "Відрізок з кружечками";
            toolStripButton5.Click += toolStripButton1_Click;
            // 
            // toolStripButton6
            // 
            toolStripButton6.DisplayStyle = ToolStripItemDisplayStyle.Image;
            toolStripButton6.Image = (Image)resources.GetObject("toolStripButton6.Image");
            toolStripButton6.ImageTransparentColor = Color.Magenta;
            toolStripButton6.Name = "toolStripButton6";
            toolStripButton6.Size = new Size(34, 24);
            toolStripButton6.Text = "Куб";
            toolStripButton6.Click += toolStripButton1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            Paint += Form1_Paint;
            MouseDown += Form1_MouseDown;
            MouseMove += Form1_MouseMove;
            MouseUp += Form1_MouseUp;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem objectToolStripMenuItem;
        private ToolStripMenuItem pointToolStripMenuItem;
        private ToolStripMenuItem lineToolStripMenuItem;
        private ToolStripMenuItem regectalesToolStripMenuItem;
        private ToolStripMenuItem elipseToolStripMenuItem;
        private ToolStripMenuItem tipsToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton toolStripButton1;
        private ToolStripButton toolStripButton2;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton4;
        private ToolStripMenuItem lineWithCircleToolStripMenuItem;
        private ToolStripMenuItem кубToolStripMenuItem;
        private ToolStripButton toolStripButton5;
        private ToolStripButton toolStripButton6;
        private ToolStripMenuItem tableToolStripMenuItem;
        private ToolStripMenuItem fileToolStripMenuItem1;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
    }
}
