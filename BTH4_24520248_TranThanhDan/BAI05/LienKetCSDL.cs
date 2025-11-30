using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH4_24520248_TranThanhDan;

internal class LienKetCSDL
{
    static string connectionString =
    @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=QuanLySinhVien_TH4_LTTQ;Integrated Security=True;";
    public static List<SinhVien> LayThongTinSV()
    {
        List <SinhVien> dssv=new List<SinhVien>();
        string lenh = "SELECT MaSV,TenSV,Khoa.TenKhoa,DiemTB FROM SinhVien JOIN Khoa ON SinhVien.MaKhoa=Khoa.MaKhoa";
        using (SqlConnection sql = new SqlConnection(connectionString))
        {
            sql.Open();
            SqlCommand cmd=new SqlCommand(lenh,sql);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                SinhVien sv = new SinhVien()
                {
                    MaSV = dr["MaSV"].ToString(),
                    TenSV = dr["TenSV"].ToString(),
                    Khoa = dr["TenKhoa"].ToString(),
                    DiemTB = float.Parse(dr["DiemTB"].ToString())
                };
                dssv.Add(sv);
            }
        } 
        return dssv;
    }
    public static void ThemSV(SinhVien sv)
    {
        string makhoa;
        switch (sv.Khoa)
        {
            case "Khoa Công nghệ Phần mềm":
                makhoa = "CNPM";
                break;
            case "Khoa Khoa học Máy tính":
                makhoa = "KHMT";
                break;
            case "Kỹ thuật Máy tính":
                makhoa = "KTMT";
                break;
            case "Khoa Hệ thống Thông tin":
                makhoa = "HTTT";
                break;
            case "Khoa MMT & Truyền thông":
                makhoa = "MMT";
                break;
            default:
                makhoa = "KHKTTT";
                break;
        }    
        string lenh = "INSERT INTO SinhVien (MaSV, TenSV, MaKhoa, DiemTB) VALUES(@MaSV, @TenSV, @MaKhoa, @DiemTB)";
        using (SqlConnection sql = new SqlConnection(connectionString))
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand(lenh, sql);
            cmd.Parameters.AddWithValue("@MaSV", sv.MaSV);
            cmd.Parameters.AddWithValue("@TenSV", sv.TenSV);
            cmd.Parameters.AddWithValue("@MaKhoa", makhoa);
            cmd.Parameters.AddWithValue("@DiemTB", sv.DiemTB);
            cmd.ExecuteNonQuery();
        }
    }
    public static List<string> LayThongTinKhoa()
    {
        List <string> dskhoa=new List<string>();
        string lenh = "SELECT TenKhoa FROM Khoa";
        using (SqlConnection sql = new SqlConnection(connectionString))
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand(lenh, sql);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                string tenkhoa = dr["TenKhoa"].ToString();
                dskhoa.Add(tenkhoa);
            }
        }
        return dskhoa;
    }
    public static void CapNhatSV(SinhVien sv)
    {
        string makhoa;
        switch (sv.Khoa)
        {
            case "Khoa Công nghệ Phần mềm":
                makhoa = "CNPM";
                break;
            case "Khoa Khoa học Máy tính":
                makhoa = "KHMT";
                break;
            case "Kỹ thuật Máy tính":
                makhoa = "KTMT";
                break;
            case "Khoa Hệ thống Thông tin":
                makhoa = "HTTT";
                break;
            case "Khoa MMT & Truyền thông":
                makhoa = "MMT";
                break;
            default:
                makhoa = "KHKTTT";
                break;
        }
        string lenh = "UPDATE SinhVien SET TenSV = @TenSV, MaKhoa = @MaKhoa, DiemTB = @DiemTB WHERE MaSV = @MaSV";
        using (SqlConnection sql = new SqlConnection(connectionString))
        {
            sql.Open();
            SqlCommand cmd = new SqlCommand(lenh, sql);
            cmd.Parameters.AddWithValue("@MaSV", sv.MaSV);
            cmd.Parameters.AddWithValue("@TenSV", sv.TenSV);
            cmd.Parameters.AddWithValue("@MaKhoa", makhoa);
            cmd.Parameters.AddWithValue("@DiemTB", sv.DiemTB);
            cmd.ExecuteNonQuery();
        }
    }
}
