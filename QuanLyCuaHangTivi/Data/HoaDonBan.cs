using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HoaDonBan
    {
        public int ID { get; set; }
        public DateTime NgayLap { get; set; }
        public string? GhiChu { get; set; }

        public int NhanVienID { get; set; }
        public int KhachHangID { get; set; }
        public int? KhuyenMaiID { get; set; } // Có thể null nếu không áp dụng KM

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual KhuyenMai? KhuyenMai { get; set; }

        public virtual ObservableCollectionListSource<ChiTietBan> ChiTietBan { get; } = new();
    }
}