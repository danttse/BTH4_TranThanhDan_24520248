namespace BTH4_24520248_TranThanhDan
{
    partial class BAI06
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
            groupBox1 = new GroupBox();
            StartCopyBtn = new Button();
            toolStrip2 = new ToolStrip();
            toolStripLabel2 = new ToolStripLabel();
            Folder2 = new ToolStripTextBox();
            OpenFolder2 = new ToolStripButton();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            Folder1 = new ToolStripTextBox();
            OpenFolder1 = new ToolStripButton();
            groupBox2 = new GroupBox();
            progressBar = new ProgressBar();
            LabelCopyProcess = new Label();
            groupBox1.SuspendLayout();
            toolStrip2.SuspendLayout();
            toolStrip1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(StartCopyBtn);
            groupBox1.Controls.Add(toolStrip2);
            groupBox1.Controls.Add(toolStrip1);
            groupBox1.Location = new Point(57, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(700, 300);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sao chép tập tin";
            // 
            // StartCopyBtn
            // 
            StartCopyBtn.BackColor = Color.FromArgb(224, 224, 224);
            StartCopyBtn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            StartCopyBtn.Location = new Point(268, 254);
            StartCopyBtn.Name = "StartCopyBtn";
            StartCopyBtn.Size = new Size(200, 40);
            StartCopyBtn.TabIndex = 2;
            StartCopyBtn.Text = "Sao Chép";
            StartCopyBtn.UseVisualStyleBackColor = false;
            // 
            // toolStrip2
            // 
            toolStrip2.AutoSize = false;
            toolStrip2.ImageScalingSize = new Size(20, 20);
            toolStrip2.Items.AddRange(new ToolStripItem[] { toolStripLabel2, Folder2, OpenFolder2 });
            toolStrip2.Location = new Point(3, 123);
            toolStrip2.Name = "toolStrip2";
            toolStrip2.Size = new Size(694, 100);
            toolStrip2.TabIndex = 1;
            toolStrip2.Text = "toolStrip2";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.AutoSize = false;
            toolStripLabel2.Font = new Font("Cambria", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(200, 97);
            toolStripLabel2.Text = "Đường dẫn thư mục đích";
            // 
            // Folder2
            // 
            Folder2.AutoSize = false;
            Folder2.BackColor = Color.FromArgb(224, 224, 224);
            Folder2.Name = "Folder2";
            Folder2.Size = new Size(300, 100);
            // 
            // OpenFolder2
            // 
            OpenFolder2.AutoSize = false;
            OpenFolder2.BackColor = Color.Silver;
            OpenFolder2.DisplayStyle = ToolStripItemDisplayStyle.Text;
            OpenFolder2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OpenFolder2.ForeColor = Color.White;
            OpenFolder2.ImageTransparentColor = Color.Magenta;
            OpenFolder2.Margin = new Padding(10, 1, 0, 2);
            OpenFolder2.Name = "OpenFolder2";
            OpenFolder2.Size = new Size(30, 30);
            OpenFolder2.Text = "...";
            OpenFolder2.TextImageRelation = TextImageRelation.TextBeforeImage;
            // 
            // toolStrip1
            // 
            toolStrip1.AutoSize = false;
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, Folder1, OpenFolder1 });
            toolStrip1.Location = new Point(3, 23);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(694, 100);
            toolStrip1.TabIndex = 0;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.AutoSize = false;
            toolStripLabel1.Font = new Font("Cambria", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(200, 97);
            toolStripLabel1.Text = "Đường dẫn thư mục nguồn";
            // 
            // Folder1
            // 
            Folder1.AutoSize = false;
            Folder1.BackColor = Color.FromArgb(224, 224, 224);
            Folder1.Name = "Folder1";
            Folder1.Size = new Size(300, 100);
            // 
            // OpenFolder1
            // 
            OpenFolder1.AutoSize = false;
            OpenFolder1.BackColor = Color.Silver;
            OpenFolder1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            OpenFolder1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OpenFolder1.ForeColor = Color.White;
            OpenFolder1.ImageTransparentColor = Color.Magenta;
            OpenFolder1.Margin = new Padding(10, 1, 0, 2);
            OpenFolder1.Name = "OpenFolder1";
            OpenFolder1.Size = new Size(30, 30);
            OpenFolder1.Text = "...";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(progressBar);
            groupBox2.Location = new Point(57, 318);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(700, 100);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tiến trình sao chép";
            // 
            // progressBar
            // 
            progressBar.Location = new Point(112, 26);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(500, 40);
            progressBar.TabIndex = 0;
            // 
            // LabelCopyProcess
            // 
            LabelCopyProcess.AutoSize = true;
            LabelCopyProcess.Location = new Point(12, 421);
            LabelCopyProcess.Name = "LabelCopyProcess";
            LabelCopyProcess.Size = new Size(111, 20);
            LabelCopyProcess.TabIndex = 2;
            LabelCopyProcess.Text = "Đang sao chép:";
            // 
            // BAI06
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LabelCopyProcess);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "BAI06";
            Text = "BAI06";
            groupBox1.ResumeLayout(false);
            toolStrip2.ResumeLayout(false);
            toolStrip2.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripTextBox Folder1;
        private ToolStripButton OpenFolder1;
        private GroupBox groupBox2;
        private ToolStrip toolStrip2;
        private ToolStripLabel toolStripLabel2;
        private ToolStripTextBox Folder2;
        private ToolStripButton OpenFolder2;
        private Button StartCopyBtn;
        private ProgressBar progressBar;
        private Label LabelCopyProcess;
    }
}