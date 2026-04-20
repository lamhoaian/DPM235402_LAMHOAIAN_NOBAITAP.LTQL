using System;
using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class HoaDonBLL
    {
        HoaDonDAL dal = new HoaDonDAL();

  
        public bool ThanhToan(int maKH, int maNV, decimal tongTien, DataTable dtGioHang)
        {
                int maHD = dal.LuuHoaDon(maKH, maNV, tongTien);

            if (maHD != -1)
            {
                
                foreach (DataRow row in dtGioHang.Rows)
                {
                    int maTruyen = Convert.ToInt32(row["MaTruyen"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    decimal donGia = Convert.ToDecimal(row["DonGia"]);

                   
                    dal.LuuChiTietHoaDon(maHD, maTruyen, soLuong, donGia);
                }
                return true; 
            }
            return false; 
        }
    }
}