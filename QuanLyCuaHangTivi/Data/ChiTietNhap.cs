using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class ChiTietNhap
    {
        public int ID { get; set; }
        public int HoaDonNhapID { get; set; }
        public int TiviID { get; set; }
        public int SoLuong { get; set; }
        public int DonGiaNhap { get; set; }

        public virtual HoaDonNhap HoaDonNhap { get; set; } = null!;
        public virtual Tivi Tivi { get; set; } = null!;
    }
}