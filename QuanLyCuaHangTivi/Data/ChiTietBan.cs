using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class ChiTietBan
    {
        public int ID { get; set; }
        public int HoaDonBanID { get; set; }
        public int TiviID { get; set; }
        public int SoLuong { get; set; }
        public int DonGiaBan { get; set; } // Lưu lại giá tại thời điểm bán

        public virtual HoaDonBan HoaDonBan { get; set; } = null!;
        public virtual Tivi Tivi { get; set; } = null!;
    }
}