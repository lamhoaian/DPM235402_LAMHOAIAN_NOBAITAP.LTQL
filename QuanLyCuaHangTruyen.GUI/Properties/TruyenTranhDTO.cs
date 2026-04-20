using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangTruyen.DTO__Data_Transfer_Object_
{
    public class TruyenTranhDTO
    {
        public int MaTruyen { get; set; }
        public string TenTruyen { get; set; }
        public int? Tap { get; set; }
        public string TacGia { get; set; }
        public string NhaXuatBan { get; set; }
        public int MaTheLoai { get; set; }
        public decimal GiaBan { get; set; }
        public int SoLuongTon { get; set; }
    }
}