using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class TonKhoBLL
    {
        TonKhoDAL dal = new TonKhoDAL();

        public DataTable LayTonKho()
        {
            return dal.ThongKeTonKho();
        }
    }
}