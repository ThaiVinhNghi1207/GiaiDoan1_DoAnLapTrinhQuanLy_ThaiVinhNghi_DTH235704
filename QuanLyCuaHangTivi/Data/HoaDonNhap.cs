using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HoaDonNhap
    {
        public int ID { get; set; }
        public DateTime NgayNhap { get; set; }
        public string? GhiChu { get; set; }

        public int NhanVienID { get; set; }
        public int NhaCungCapID { get; set; }

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;

        public virtual ObservableCollectionListSource<ChiTietNhap> ChiTietNhap { get; } = new();
    }
}