using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class TruyenTranhDAL
    {
      
        private readonly DataProvider provider = new DataProvider();

      
        public DataTable LayDanhSachTruyen()
        {
           
            string query = "SELECT * FROM TruyenTranh";

       
            return provider.ExecuteQuery(query);
        }

        public bool ThemTruyen(string ten, int tap, string tacGia, string nxb, int maLoai, decimal giaBan)
        {
            string query = string.Format("INSERT INTO TruyenTranh (TenTruyen, Tap, TacGia, NhaXuatBan, MaTheLoai, GiaBan, SoLuongTon) " +
                           "VALUES (N'{0}', {1}, N'{2}', N'{3}', {4}, {5}, 0)", ten, tap, tacGia, nxb, maLoai, giaBan);
            DataTable result = provider.ExecuteQuery(query);
            return true; 
        }


        public bool SuaTruyen(int ma, string ten, int tap, string tacGia, string nxb, int maLoai, decimal giaBan)
        {
            string query = string.Format("UPDATE TruyenTranh SET TenTruyen = N'{0}', Tap = {1}, TacGia = N'{2}', " +
                           "NhaXuatBan = N'{3}', MaTheLoai = {4}, GiaBan = {5} WHERE MaTruyen = {6}",
                           ten, tap, tacGia, nxb, maLoai, giaBan, ma);
            provider.ExecuteQuery(query);
            return true;
        }


        public bool XoaTruyen(int ma)
        {
            string query = "DELETE FROM TruyenTranh WHERE MaTruyen = " + ma;
            provider.ExecuteQuery(query);
            return true;
        }
        public DataTable TimKiemTruyen(string tuKhoa)
        {
            string query = string.Format("SELECT * FROM TruyenTranh WHERE TenTruyen LIKE N'%{0}%'", tuKhoa);
            return provider.ExecuteQuery(query);
        }
    }
}