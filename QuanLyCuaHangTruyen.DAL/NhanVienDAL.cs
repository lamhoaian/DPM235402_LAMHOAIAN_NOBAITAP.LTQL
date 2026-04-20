using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class NhanVienDAL
    {
        private DataProvider provider = new DataProvider();


        public DataTable LayTatCaNhanVien()
        {
            return provider.ExecuteQuery("SELECT MaNV, HoTen, TenDangNhap, MatKhau, VaiTro, SoDienThoai FROM NhanVien");
        }

      
        public DataTable CheckLogin(string user, string pass)
        {
            string query = string.Format("SELECT * FROM NhanVien WHERE TenDangNhap = '{0}' AND MatKhau = '{1}'", user, pass);
            return provider.ExecuteQuery(query);
        }

   
        public bool Them(string hoTen, string tenDN, string matKhau, string vaiTro, string sdt)
        {
            string query = string.Format("INSERT INTO NhanVien (HoTen, TenDangNhap, MatKhau, VaiTro, SoDienThoai) VALUES (N'{0}', '{1}', '{2}', N'{3}', '{4}')", hoTen, tenDN, matKhau, vaiTro, sdt);
            provider.ExecuteQuery(query);
            return true;
        }

 
        public bool Sua(int ma, string hoTen, string tenDN, string matKhau, string vaiTro, string sdt)
        {
            string query = string.Format("UPDATE NhanVien SET HoTen = N'{0}', TenDangNhap = '{1}', MatKhau = '{2}', VaiTro = N'{3}', SoDienThoai = '{4}' WHERE MaNV = {5}", hoTen, tenDN, matKhau, vaiTro, sdt, ma);
            provider.ExecuteQuery(query);
            return true;
        }

 
        public bool Xoa(int ma)
        {
            string query = "DELETE FROM NhanVien WHERE MaNV = " + ma;
            provider.ExecuteQuery(query);
            return true;
        }


        public DataTable TimKiem(string tuKhoa)
        {
            string query = string.Format("SELECT * FROM NhanVien WHERE HoTen LIKE N'%{0}%' OR TenDangNhap LIKE '%{0}%'", tuKhoa);
            return provider.ExecuteQuery(query);
        }
    }
}