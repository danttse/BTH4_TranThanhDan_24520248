using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_24520248_TranThanhDan;

public partial class AddIn4_Bai05 : Form
{
    public AddIn4_Bai05()
    {
        InitializeComponent();
        List<string> list = new List<string>();
        list=LienKetCSDL.LayThongTinKhoa();
        for (int i = 0; i < list.Count; i++)
        {
            DSKhoa.Items.Add(list[i]);
        }    
        buttonACAdd.Click += ButtonACAdd_Click;
        buttonClose.Click += (_,_) => this.Close();
    }

    private void ButtonACAdd_Click(object? sender, EventArgs e)
    {
        var mainscreen = this.Owner as BAI05;
        if (MaSVBox.Text.Trim().Length > 0 && TenSVBox.Text.Trim().Length > 0 && DSKhoa.Text.Length > 0 && DiemTBBox.Text.Length > 0)
        {
            if (float.TryParse(DiemTBBox.Text.Trim(),out float diem))
            {
                mainscreen.AddAStudent(new SinhVien()
                {
                    MaSV = MaSVBox.Text.Trim(),
                    TenSV = TenSVBox.Text.Trim(),
                    Khoa = DSKhoa.Text,
                    DiemTB = diem
                });
                this.Close();
                return;
            } else
            {
                MessageBox.Show("Điểm trung bình không hợp lệ!");
                return;
            }    
        }
        MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
    }
}
