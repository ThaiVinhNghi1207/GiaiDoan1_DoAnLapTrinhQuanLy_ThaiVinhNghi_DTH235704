using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class PhieuBaoHanh
    {
        public int ID { get; set; }
        public string SerialNumber { get; set; } // Số serial cụ thể của máy
        public DateTime NgayKichHoat { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThai { get; set; } // VD: Còn hạn, Đã hết hạn

        public int TiviID { get; set; }
        public int KhachHangID { get; set; }

        public virtual Tivi Tivi { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;
    }
}