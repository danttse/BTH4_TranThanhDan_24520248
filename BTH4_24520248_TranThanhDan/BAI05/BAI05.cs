using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTH4_24520248_TranThanhDan
{
    public partial class BAI05 : Form
    {
        List <SinhVien> SinhViens = new List <SinhVien> ();
        List <SinhVien> DSHienthi= new List <SinhVien> ();
        string keyword="";
        public BAI05()
        {
            InitializeComponent();
            SinhViens = LienKetCSDL.LayThongTinSV();
            UpdateTable();
            CreateTable();
            ThemMoiToolStripMenuItem.Click += ThemMoi;
            AddButton.Click  += ThemMoi;
            ThoatToolStripMenuItem.Click += (_, _) => Close();
            SeachBox.TextChanged += SeachBox_TextChanged;
        }
        private void SeachBox_TextChanged(object? sender, EventArgs e)
        {
            UpdateTable();
        }

        void CreateTable()
        {
            Table.Columns["MaSV"].HeaderText = "Mã Số SV";
            Table.Columns["TenSV"].HeaderText = "Tên sinh viên";
            Table.Columns["DiemTB"].HeaderText = "Điểm TB";
            Table.Columns["STT"].HeaderText = "Số TT";
        }
        void UpdateTable()
        {
            keyword = SeachBox.Text.ToLower().Trim();
            DSHienthi.Clear();
            Table.DataSource = null;
            int i = 1;
            foreach (SinhVien sinhVien in SinhViens)
            {
                if (sinhVien.TenSV.ToLower().Contains(keyword))
                {
                    sinhVien.STT = i; i++;
                    DSHienthi.Add(sinhVien);
                }
            }
            Table.DataSource = DSHienthi;
        }
        void ThemMoi(object sender, EventArgs e)
        {
            AddIn4_Bai05 addIn4_Bai05 = new AddIn4_Bai05();
            addIn4_Bai05.Owner = this;
            addIn4_Bai05.Show();
        }
        public void AddAStudent(SinhVien student)
        {
            foreach (SinhVien sv in SinhViens)
            {
                if (sv.MaSV == student.MaSV)
                {
                    sv.TenSV = student.TenSV;
                    sv.Khoa= student.Khoa;
                    sv.DiemTB= student.DiemTB;
                    LienKetCSDL.CapNhatSV(sv);
                    SinhViens = LienKetCSDL.LayThongTinSV();
                    UpdateTable();
                    return;
                }
            }
            LienKetCSDL.ThemSV(student);
            SinhViens = LienKetCSDL.LayThongTinSV();
            UpdateTable();
        }
    }
    public class SinhVien
    {
        public int STT { get; set; }
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public float DiemTB { get; set; }
    }
}
