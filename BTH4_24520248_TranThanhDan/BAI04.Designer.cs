namespace BTH4_24520248_TranThanhDan
{
    partial class BAI04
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
            richTextBox1 = new RichTextBox();
            menuStrip1 = new MenuStrip();
            HeThongMenuItem = new ToolStripMenuItem();
            TaoVanBanItem = new ToolStripMenuItem();
            MoTapTinItem = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripSeparator();
            LuuNoiDungItem = new ToolStripMenuItem();
            ThoatItem = new ToolStripMenuItem();
            DinhDangMenuItem = new ToolStripMenuItem();
            toolStrip1 = new ToolStrip();
            NewFileToolStrip = new ToolStripButton();
            SaveFileToolStrip = new ToolStripButton();
            FontFamilyToolStrip = new ToolStripComboBox();
            FontSizeToolStrip = new ToolStripComboBox();
            BoldStyleToolStrip = new ToolStripButton();
            ItalicToolStrip = new ToolStripButton();
            UnderlineToolStrip = new ToolStripButton();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(1, 81);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(799, 370);
            richTextBox1.TabIndex = 0;
            richTextBox1.Text = "";
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Cyan;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { HeThongMenuItem, DinhDangMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // HeThongMenuItem
            // 
            HeThongMenuItem.DropDownItems.AddRange(new ToolStripItem[] { TaoVanBanItem, MoTapTinItem, toolStripMenuItem2, LuuNoiDungItem, ThoatItem });
            HeThongMenuItem.Name = "HeThongMenuItem";
            HeThongMenuItem.Size = new Size(88, 24);
            HeThongMenuItem.Text = "Hệ Thống";
            // 
            // TaoVanBanItem
            // 
            TaoVanBanItem.Image = Properties.Resources.NewPageIcon;
            TaoVanBanItem.Name = "TaoVanBanItem";
            TaoVanBanItem.ShortcutKeys = Keys.Control | Keys.N;
            TaoVanBanItem.Size = new Size(285, 26);
            TaoVanBanItem.Text = "Tạo văn bản mới";
            // 
            // MoTapTinItem
            // 
            MoTapTinItem.Image = Properties.Resources.OpenFileIcon;
            MoTapTinItem.Name = "MoTapTinItem";
            MoTapTinItem.ShortcutKeys = Keys.Control | Keys.O;
            MoTapTinItem.Size = new Size(285, 26);
            MoTapTinItem.Text = "Mở tập tin ";
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(282, 6);
            // 
            // LuuNoiDungItem
            // 
            LuuNoiDungItem.Image = Properties.Resources.SaveIcon;
            LuuNoiDungItem.Name = "LuuNoiDungItem";
            LuuNoiDungItem.ShortcutKeys = Keys.Control | Keys.S;
            LuuNoiDungItem.Size = new Size(285, 26);
            LuuNoiDungItem.Text = "Lưu nội dung văn bản";
            // 
            // ThoatItem
            // 
            ThoatItem.Name = "ThoatItem";
            ThoatItem.Size = new Size(285, 26);
            ThoatItem.Text = "Thoát";
            // 
            // DinhDangMenuItem
            // 
            DinhDangMenuItem.Name = "DinhDangMenuItem";
            DinhDangMenuItem.Size = new Size(92, 24);
            DinhDangMenuItem.Text = "Định dạng";
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.BackColor = Color.FromArgb(192, 255, 255);
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { NewFileToolStrip, SaveFileToolStrip, FontFamilyToolStrip, FontSizeToolStrip, BoldStyleToolStrip, ItalicToolStrip, UnderlineToolStrip });
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 50);
            toolStrip1.TabIndex = 2;
            toolStrip1.Text = "toolStrip1";
            // 
            // NewFileToolStrip
            // 
            NewFileToolStrip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            NewFileToolStrip.Image = Properties.Resources.NewPageIcon;
            NewFileToolStrip.ImageTransparentColor = Color.Magenta;
            NewFileToolStrip.Name = "NewFileToolStrip";
            NewFileToolStrip.Size = new Size(29, 47);
            NewFileToolStrip.Text = "New File";
            // 
            // SaveFileToolStrip
            // 
            SaveFileToolStrip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            SaveFileToolStrip.Image = Properties.Resources.SaveIcon;
            SaveFileToolStrip.ImageTransparentColor = Color.Magenta;
            SaveFileToolStrip.Name = "SaveFileToolStrip";
            SaveFileToolStrip.Size = new Size(29, 47);
            SaveFileToolStrip.Text = "Save this File";
            // 
            // FontFamilyToolStrip
            // 
            FontFamilyToolStrip.BackColor = Color.FromArgb(128, 255, 255);
            FontFamilyToolStrip.Name = "FontFamilyToolStrip";
            FontFamilyToolStrip.Size = new Size(300, 50);
            // 
            // FontSizeToolStrip
            // 
            FontSizeToolStrip.BackColor = Color.FromArgb(128, 255, 255);
            FontSizeToolStrip.Name = "FontSizeToolStrip";
            FontSizeToolStrip.Size = new Size(121, 50);
            // 
            // BoldStyleToolStrip
            // 
            BoldStyleToolStrip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            BoldStyleToolStrip.Image = Properties.Resources.BoldIcon;
            BoldStyleToolStrip.ImageTransparentColor = Color.Magenta;
            BoldStyleToolStrip.Name = "BoldStyleToolStrip";
            BoldStyleToolStrip.Size = new Size(29, 47);
            BoldStyleToolStrip.Text = "Bold";
            // 
            // ItalicToolStrip
            // 
            ItalicToolStrip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            ItalicToolStrip.Image = Properties.Resources.ItalicIcon;
            ItalicToolStrip.ImageTransparentColor = Color.Magenta;
            ItalicToolStrip.Name = "ItalicToolStrip";
            ItalicToolStrip.Size = new Size(29, 47);
            ItalicToolStrip.Text = "Italic";
            // 
            // UnderlineToolStrip
            // 
            UnderlineToolStrip.DisplayStyle = ToolStripItemDisplayStyle.Image;
            UnderlineToolStrip.Image = Properties.Resources.UnderlineIcon;
            UnderlineToolStrip.ImageTransparentColor = Color.Magenta;
            UnderlineToolStrip.Name = "UnderlineToolStrip";
            UnderlineToolStrip.Size = new Size(29, 47);
            UnderlineToolStrip.Text = "Underline";
            // 
            // BAI04
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(toolStrip1);
            Controls.Add(richTextBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "BAI04";
            Text = "BAI04";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBox1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem HeThongMenuItem;
        private ToolStripMenuItem TaoVanBanItem;
        private ToolStripMenuItem MoTapTinItem;
        private ToolStripSeparator toolStripMenuItem2;
        private ToolStripMenuItem LuuNoiDungItem;
        private ToolStripMenuItem ThoatItem;
        private ToolStripMenuItem DinhDangMenuItem;
        private ToolStrip toolStrip1;
        private ToolStripButton NewFileToolStrip;
        private ToolStripButton SaveFileToolStrip;
        private ToolStripComboBox FontFamilyToolStrip;
        private ToolStripComboBox FontSizeToolStrip;
        private ToolStripButton BoldStyleToolStrip;
        private ToolStripButton ItalicToolStrip;
        private ToolStripButton UnderlineToolStrip;
    }
}