using System;
using System.Data;
using QuanLyCuaHangTruyen.DAL;

namespace QuanLyCuaHangTruyen.BLL
{
    public class BaoCaoBLL
    {
        BaoCaoDAL dal = new BaoCaoDAL();

        public DataTable LayDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            return dal.ThongKeDoanhThu(tuNgay, denNgay);
        }
    }
}