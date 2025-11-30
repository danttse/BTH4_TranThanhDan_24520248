namespace BTH4_24520248_TranThanhDan;

partial class AddIn4_Bai05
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
        label1 = new Label();
        label2 = new Label();
        label3 = new Label();
        label4 = new Label();
        label5 = new Label();
        MaSVBox = new TextBox();
        TenSVBox = new TextBox();
        DiemTBBox = new TextBox();
        DSKhoa = new ComboBox();
        buttonClose = new Button();
        buttonACAdd = new Button();
        SuspendLayout();
        // 
        // label1
        // 
        label1.BackColor = Color.FromArgb(255, 128, 128);
        label1.Font = new Font("Times New Roman", 28.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label1.ForeColor = Color.FromArgb(255, 255, 128);
        label1.Location = new Point(1, 9);
        label1.Name = "label1";
        label1.Size = new Size(800, 60);
        label1.TabIndex = 0;
        label1.Text = "THÊM SINH VIÊN";
        label1.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // label2
        // 
        label2.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
        label2.Location = new Point(108, 125);
        label2.Name = "label2";
        label2.Size = new Size(250, 40);
        label2.TabIndex = 1;
        label2.Text = "Mã số Sinh viên";
        label2.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label3
        // 
        label3.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
        label3.Location = new Point(108, 182);
        label3.Name = "label3";
        label3.Size = new Size(250, 40);
        label3.TabIndex = 2;
        label3.Text = "Tên Sinh viên";
        label3.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label4
        // 
        label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
        label4.Location = new Point(108, 235);
        label4.Name = "label4";
        label4.Size = new Size(250, 40);
        label4.TabIndex = 3;
        label4.Text = "Khoa";
        label4.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // label5
        // 
        label5.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold);
        label5.Location = new Point(108, 290);
        label5.Name = "label5";
        label5.Size = new Size(250, 40);
        label5.TabIndex = 4;
        label5.Text = "Điểm Trung bình";
        label5.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // MaSVBox
        // 
        MaSVBox.Location = new Point(364, 136);
        MaSVBox.Name = "MaSVBox";
        MaSVBox.Size = new Size(300, 27);
        MaSVBox.TabIndex = 5;
        // 
        // TenSVBox
        // 
        TenSVBox.Location = new Point(364, 193);
        TenSVBox.Name = "TenSVBox";
        TenSVBox.Size = new Size(300, 27);
        TenSVBox.TabIndex = 6;
        // 
        // DiemTBBox
        // 
        DiemTBBox.Location = new Point(364, 301);
        DiemTBBox.Name = "DiemTBBox";
        DiemTBBox.Size = new Size(300, 27);
        DiemTBBox.TabIndex = 7;
        // 
        // DSKhoa
        // 
        DSKhoa.FormattingEnabled = true;
        DSKhoa.Location = new Point(364, 246);
        DSKhoa.Name = "DSKhoa";
        DSKhoa.Size = new Size(300, 28);
        DSKhoa.TabIndex = 8;
        // 
        // buttonClose
        // 
        buttonClose.BackColor = Color.FromArgb(255, 255, 128);
        buttonClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        buttonClose.ForeColor = Color.Black;
        buttonClose.Location = new Point(566, 372);
        buttonClose.Name = "buttonClose";
        buttonClose.Size = new Size(100, 45);
        buttonClose.TabIndex = 9;
        buttonClose.Text = "Thoát";
        buttonClose.UseVisualStyleBackColor = false;
        // 
        // buttonACAdd
        // 
        buttonACAdd.BackColor = Color.FromArgb(255, 255, 128);
        buttonACAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        buttonACAdd.ForeColor = Color.Black;
        buttonACAdd.Location = new Point(447, 372);
        buttonACAdd.Name = "buttonACAdd";
        buttonACAdd.Size = new Size(100, 45);
        buttonACAdd.TabIndex = 10;
        buttonACAdd.Text = "Thêm";
        buttonACAdd.UseVisualStyleBackColor = false;
        // 
        // AddIn4_Bai05
        // 
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(255, 192, 192);
        ClientSize = new Size(800, 450);
        Controls.Add(buttonACAdd);
        Controls.Add(buttonClose);
        Controls.Add(DSKhoa);
        Controls.Add(DiemTBBox);
        Controls.Add(TenSVBox);
        Controls.Add(MaSVBox);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Name = "AddIn4_Bai05";
        Text = "Thêm Sinh Viên";
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label label1;
    private Label label2;
    private Label label3;
    private Label label4;
    private Label label5;
    private TextBox MaSVBox;
    private TextBox TenSVBox;
    private TextBox DiemTBBox;
    private ComboBox DSKhoa;
    private Button buttonClose;
    private Button buttonACAdd;
}