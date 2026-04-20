using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class NhapKhoDAL
    {
        private DataProvider provider = new DataProvider();


        public int LuuPhieuNhap(int maNV, decimal tongTien)
        {
            string query = string.Format("INSERT INTO PhieuNhap (NgayNhap, MaNV, TongTienNhap) VALUES (GETDATE(), {0}, {1}); SELECT SCOPE_IDENTITY();", maNV, tongTien);
            DataTable dt = provider.ExecuteQuery(query);
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            return -1;
        }

     
        public void LuuChiTietPhieuNhap(int maPhieu, int maTruyen, int soLuong, decimal giaNhap)
        {
            
            string query = string.Format("INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaTruyen, SoLuong, GiaNhap) VALUES ({0}, {1}, {2}, {3})", maPhieu, maTruyen, soLuong, giaNhap);
            provider.ExecuteQuery(query);

          
        }
    }
}