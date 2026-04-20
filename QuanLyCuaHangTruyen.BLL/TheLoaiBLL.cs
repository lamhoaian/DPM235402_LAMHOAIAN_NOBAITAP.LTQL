using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class TheLoaiBLL
    {
        TheLoaiDAL dal = new TheLoaiDAL();

        public DataTable LayTatCa()
        {
            return dal.LayDanhSachTheLoai();
        }

        public bool Them(string ten)
        {
            return dal.ThemTheLoai(ten);
        }

        public bool Sua(int ma, string ten)
        {
            return dal.SuaTheLoai(ma, ten);
        }

        public bool Xoa(int ma)
        {
            return dal.XoaTheLoai(ma);
        }
    }
}