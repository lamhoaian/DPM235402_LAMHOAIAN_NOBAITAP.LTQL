using System;
using System.Data;

namespace QuanLyCuaHangTruyen.DAL
{
    public class BaoCaoDAL
    {
        private DataProvider provider = new DataProvider();

      
        public DataTable ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            
            string query = string.Format(
                "SELECT HD.MaHD, HD.NgayLap, NV.HoTen AS TenNhanVien, KH.HoTen AS TenKhachHang, HD.TongTien " +
                "FROM HoaDon HD " +
                "LEFT JOIN NhanVien NV ON HD.MaNV = NV.MaNV " +
                "LEFT JOIN KhachHang KH ON HD.MaKH = KH.MaKH " +
                "WHERE CAST(HD.NgayLap AS DATE) >= '{0}' AND CAST(HD.NgayLap AS DATE) <= '{1}'",
                tuNgay.ToString("yyyy-MM-dd"), denNgay.ToString("yyyy-MM-dd"));

            return provider.ExecuteQuery(query);
        }
    }
}