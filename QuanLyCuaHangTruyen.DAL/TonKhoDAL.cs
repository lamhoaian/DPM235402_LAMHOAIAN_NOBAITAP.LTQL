using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class TonKhoDAL
    {
        private DataProvider provider = new DataProvider();

        
        public DataTable ThongKeTonKho()
        {
            string query = "SELECT MaTruyen, TenTruyen, Tap, TacGia, NhaXuatBan, SoLuongTon FROM TruyenTranh ORDER BY SoLuongTon ASC";
            return provider.ExecuteQuery(query);
        }
    }
}