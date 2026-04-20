using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class KhachHangDAL
    {
        private DataProvider provider = new DataProvider();

        public DataTable LayDanhSachKhachHang()
        {
            return provider.ExecuteQuery("SELECT * FROM KhachHang");
        }

        public bool ThemKhachHang(string hoTen, string sdt, int diem, string hang)
        {
            string query = string.Format("INSERT INTO KhachHang (HoTen, SoDienThoai, DiemTichLuy, HangThanhVien) VALUES (N'{0}', '{1}', {2}, N'{3}')", hoTen, sdt, diem, hang);
            provider.ExecuteQuery(query);
            return true;
        }

        public bool SuaKhachHang(int ma, string hoTen, string sdt, int diem, string hang)
        {
            string query = string.Format("UPDATE KhachHang SET HoTen = N'{0}', SoDienThoai = '{1}', DiemTichLuy = {2}, HangThanhVien = N'{3}' WHERE MaKH = {4}", hoTen, sdt, diem, hang, ma);
            provider.ExecuteQuery(query);
            return true;
        }

        public bool XoaKhachHang(int ma)
        {
            string query = "DELETE FROM KhachHang WHERE MaKH = " + ma;
            provider.ExecuteQuery(query);
            return true;
        }
    }
}