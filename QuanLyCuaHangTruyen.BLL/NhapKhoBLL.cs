using System;
using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class NhapKhoBLL
    {
        NhapKhoDAL dal = new NhapKhoDAL();

        public bool LuuNhapKho(int maNV, decimal tongTien, DataTable dtGioHang)
        {
         
            int maPhieu = dal.LuuPhieuNhap(maNV, tongTien);

            if (maPhieu != -1)
            {
              
                foreach (DataRow row in dtGioHang.Rows)
                {
                    int maTruyen = Convert.ToInt32(row["MaTruyen"]);
                    int soLuong = Convert.ToInt32(row["SoLuong"]);
                    decimal giaNhap = Convert.ToDecimal(row["GiaNhap"]);

                    dal.LuuChiTietPhieuNhap(maPhieu, maTruyen, soLuong, giaNhap);
                }
                return true;
            }
            return false;
        }
    }
}