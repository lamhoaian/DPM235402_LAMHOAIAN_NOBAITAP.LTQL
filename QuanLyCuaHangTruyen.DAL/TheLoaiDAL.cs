using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class TheLoaiDAL
    {
        private DataProvider provider = new DataProvider();

        public DataTable LayDanhSachTheLoai()
        {
            return provider.ExecuteQuery("SELECT * FROM TheLoai");
        }

        public bool ThemTheLoai(string ten)
        {
            string query = string.Format("INSERT INTO TheLoai (TenTheLoai) VALUES (N'{0}')", ten);
            provider.ExecuteQuery(query);
            return true;
        }

        public bool SuaTheLoai(int ma, string ten)
        {
            string query = string.Format("UPDATE TheLoai SET TenTheLoai = N'{0}' WHERE MaTheLoai = {1}", ten, ma);
            provider.ExecuteQuery(query);
            return true;
        }

        public bool XoaTheLoai(int ma)
        {
            string query = "DELETE FROM TheLoai WHERE MaTheLoai = " + ma;
            provider.ExecuteQuery(query);
            return true;
        }
    }
}