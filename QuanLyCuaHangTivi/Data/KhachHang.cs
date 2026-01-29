using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class KhachHang
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }

        public virtual ObservableCollectionListSource<HoaDonBan> HoaDonBan { get; } = new();
        public virtual ObservableCollectionListSource<PhieuBaoHanh> PhieuBaoHanh { get; } = new();
    }
}
