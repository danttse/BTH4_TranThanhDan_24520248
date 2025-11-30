namespace BTH4_24520248_TranThanhDan
{
    partial class BAI02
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
            Tilte1 = new Label();
            ClockBox = new Label();
            SuspendLayout();
            // 
            // Tilte1
            // 
            Tilte1.AutoSize = true;
            Tilte1.BackColor = Color.FromArgb(255, 255, 192);
            Tilte1.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Tilte1.Location = new Point(301, 141);
            Tilte1.Name = "Tilte1";
            Tilte1.Size = new Size(213, 46);
            Tilte1.TabIndex = 0;
            Tilte1.Text = "BÂY GIỜ LÀ:";
            // 
            // ClockBox
            // 
            ClockBox.Anchor = AnchorStyles.None;
            ClockBox.Font = new Font("Segoe UI Light", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ClockBox.Location = new Point(12, 250);
            ClockBox.Name = "ClockBox";
            ClockBox.Size = new Size(776, 41);
            ClockBox.TabIndex = 1;
            ClockBox.Text = "label1";
            ClockBox.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // BAI02
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 255, 192);
            ClientSize = new Size(800, 450);
            Controls.Add(ClockBox);
            Controls.Add(Tilte1);
            Name = "BAI02";
            Text = "BAI02";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Tilte1;
        private Label ClockBox;
    }
}