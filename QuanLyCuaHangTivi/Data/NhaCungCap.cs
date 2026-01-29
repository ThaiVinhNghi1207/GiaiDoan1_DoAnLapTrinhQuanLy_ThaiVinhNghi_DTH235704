using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class NhaCungCap
    {
        public int ID { get; set; }
        public string TenNhaCungCap { get; set; }
        public string? DiaChi { get; set; }
        public string? DienThoai { get; set; }

        public virtual ObservableCollectionListSource<HoaDonNhap> HoaDonNhap { get; } = new();
    }
}