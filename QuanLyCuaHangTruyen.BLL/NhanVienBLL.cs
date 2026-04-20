using System;
using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class NhanVienBLL
    {
        NhanVienDAL dal = new NhanVienDAL();

        public DataTable LayTatCa() => dal.LayTatCaNhanVien();

        public bool KiemTraDangNhap(string user, string pass)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass)) return false;
            return dal.CheckLogin(user, pass).Rows.Count > 0;
        }

        public string LayVaiTro(string user, string pass)
        {
            DataTable dt = dal.CheckLogin(user, pass);
            return dt.Rows.Count > 0 ? dt.Rows[0]["VaiTro"].ToString() : "";
        }

        public bool Them(string hoTen, string tenDN, string matKhau, string vaiTro, string sdt)
        {
            return dal.Them(hoTen, tenDN, matKhau, vaiTro, sdt);
        }

        public bool Sua(int ma, string hoTen, string tenDN, string matKhau, string vaiTro, string sdt)
        {
            return dal.Sua(ma, hoTen, tenDN, matKhau, vaiTro, sdt);
        }

        public bool Xoa(int ma) => dal.Xoa(ma);

        public DataTable TimKiem(string tuKhoa) => dal.TimKiem(tuKhoa);
    }
}