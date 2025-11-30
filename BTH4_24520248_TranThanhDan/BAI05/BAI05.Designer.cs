namespace BTH4_24520248_TranThanhDan
{
    partial class BAI05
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
            Table = new DataGridView();
            menuStrip1 = new MenuStrip();
            chứcNăngToolStripMenuItem = new ToolStripMenuItem();
            ThemMoiToolStripMenuItem = new ToolStripMenuItem();
            ThoatToolStripMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            AddButton = new ToolStripButton();
            toolStripLabel1 = new ToolStripLabel();
            SeachBox = new ToolStripTextBox();
            toolStripLabel2 = new ToolStripLabel();
            toolStripLabel3 = new ToolStripLabel();
            ((System.ComponentModel.ISupportInitialize)Table).BeginInit();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // Table
            // 
            Table.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Table.BackgroundColor = Color.FromArgb(255, 255, 192);
            Table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Table.Location = new Point(26, 96);
            Table.Name = "Table";
            Table.RowHeadersWidth = 51;
            Table.Size = new Size(741, 329);
            Table.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(255, 128, 0);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { chứcNăngToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // chứcNăngToolStripMenuItem
            // 
            chứcNăngToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ThemMoiToolStripMenuItem, ThoatToolStripMenuItem });
            chứcNăngToolStripMenuItem.Name = "chứcNăngToolStripMenuItem";
            chứcNăngToolStripMenuItem.Size = new Size(96, 24);
            chứcNăngToolStripMenuItem.Text = "Chức Năng";
            // 
            // ThemMoiToolStripMenuItem
            // 
            ThemMoiToolStripMenuItem.Image = Properties.Resources.AddPersonIcon;
            ThemMoiToolStripMenuItem.Name = "ThemMoiToolStripMenuItem";
            ThemMoiToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            ThemMoiToolStripMenuItem.Size = new Size(212, 26);
            ThemMoiToolStripMenuItem.Text = "Thêm Mới";
            // 
            // ThoatToolStripMenuItem
            // 
            ThoatToolStripMenuItem.Name = "ThoatToolStripMenuItem";
            ThoatToolStripMenuItem.Size = new Size(212, 26);
            ThoatToolStripMenuItem.Text = "Thoát";
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.BackColor = Color.Yellow;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { AddButton, toolStripLabel1, SeachBox, toolStripLabel2, toolStripLabel3 });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 65);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // AddButton
            // 
            AddButton.AutoSize = false;
            AddButton.DisplayStyle = ToolStripItemDisplayStyle.Image;
            AddButton.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AddButton.Image = Properties.Resources.Addperson_2_;
            AddButton.ImageTransparentColor = Color.Magenta;
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(50, 50);
            AddButton.Text = "Add New Student";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(76, 62);
            toolStripLabel1.Text = "Thêm Mới";
            // 
            // SeachBox
            // 
            SeachBox.BackColor = Color.FromArgb(255, 255, 192);
            SeachBox.Margin = new Padding(100, 0, 1, 0);
            SeachBox.Name = "SeachBox";
            SeachBox.Size = new Size(300, 65);
            SeachBox.TextBoxTextAlign = HorizontalAlignment.Right;
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(0, 62);
            // 
            // toolStripLabel3
            // 
            toolStripLabel3.Name = "toolStripLabel3";
            toolStripLabel3.Size = new Size(129, 62);
            toolStripLabel3.Text = "Tìm kiếm theo tên";
            // 
            // BAI05
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(Table);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "BAI05";
            Text = "BAI05";
            ((System.ComponentModel.ISupportInitialize)Table).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView Table;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem chứcNăngToolStripMenuItem;
        private ToolStripMenuItem ThemMoiToolStripMenuItem;
        private ToolStripMenuItem ThoatToolStripMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton AddButton;
        private ToolStripLabel toolStripLabel1;
        private ToolStripTextBox SeachBox;
        private ToolStripLabel toolStripLabel2;
        private ToolStripLabel toolStripLabel3;
    }
}