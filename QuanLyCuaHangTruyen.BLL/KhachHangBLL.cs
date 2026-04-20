using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class KhachHangBLL
    {
        KhachHangDAL dal = new KhachHangDAL();

        public DataTable LayTatCa()
        {
            return dal.LayDanhSachKhachHang();
        }

        public bool Them(string hoTen, string sdt, int diem, string hang)
        {
            return dal.ThemKhachHang(hoTen, sdt, diem, hang);
        }

        public bool Sua(int ma, string hoTen, string sdt, int diem, string hang)
        {
            return dal.SuaKhachHang(ma, hoTen, sdt, diem, hang);
        }

        public bool Xoa(int ma)
        {
            return dal.XoaKhachHang(ma);
        }
    }
}