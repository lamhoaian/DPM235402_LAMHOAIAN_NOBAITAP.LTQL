using System;
using System.Data;
using System.Globalization;

namespace QuanLyCuaHangTruyen.DAL
{
    public class HoaDonDAL
    {
        private DataProvider provider = new DataProvider();

       
        public int LuuHoaDon(int maKH, int maNV, decimal tongTien)
        {
           
            string strMaKH = (maKH > 0) ? maKH.ToString() : "NULL";

            
            string strTongTien = tongTien.ToString(CultureInfo.InvariantCulture);

            
            string query = string.Format("INSERT INTO HoaDon (NgayLap, MaNV, MaKH, TongTien) VALUES (GETDATE(), {0}, {1}, {2}); SELECT SCOPE_IDENTITY();", maNV, strMaKH, strTongTien);

            DataTable dt = provider.ExecuteQuery(query);
            if (dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(dt.Rows[0][0]); 
            }
            return -1;
        }

       
        public void LuuChiTietHoaDon(int maHD, int maTruyen, int soLuong, decimal donGia)
        {
           
            string strDonGia = donGia.ToString(CultureInfo.InvariantCulture);

            string queryInsert = string.Format("INSERT INTO ChiTietHoaDon (MaHD, MaTruyen, SoLuong, DonGia) VALUES ({0}, {1}, {2}, {3})", maHD, maTruyen, soLuong, strDonGia);
            provider.ExecuteQuery(queryInsert);

           
        }
    }
}