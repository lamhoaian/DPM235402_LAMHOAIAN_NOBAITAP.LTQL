using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class TruyenTranhBLL
    {
        TruyenTranhDAL dal = new TruyenTranhDAL();

        public DataTable LayTatCaTruyen()
        {

            return dal.LayDanhSachTruyen();
        }
        public string ThemTruyen(string ten, int tap, string tacGia, string nxb, int maLoai, decimal giaBan)
        {
            if (string.IsNullOrEmpty(ten)) return "Tên truyện không được để trống!";
            if (giaBan < 0) return "Giá bán không hợp lệ!";

            if (dal.ThemTruyen(ten, tap, tacGia, nxb, maLoai, giaBan))
                return "Thêm thành công!";
            return "Thêm thất bại!";
        }

        public string SuaTruyen(int ma, string ten, int tap, string tacGia, string nxb, int maLoai, decimal giaBan)
        {
            if (dal.SuaTruyen(ma, ten, tap, tacGia, nxb, maLoai, giaBan))
                return "Cập nhật thành công!";
            return "Cập nhật thất bại!";
        }
        public bool XoaTruyen(int ma)
        {
            return dal.XoaTruyen(ma);
        }

      
        public DataTable TimKiemTruyen(string tuKhoa)
        {
            return dal.TimKiemTruyen(tuKhoa);
        }
    }
}
