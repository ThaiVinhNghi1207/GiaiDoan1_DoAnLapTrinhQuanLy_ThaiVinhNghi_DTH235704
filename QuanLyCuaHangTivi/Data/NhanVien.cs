using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class NhanVien
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public bool QuyenQuanLy { get; set; } // True: Admin, False: Nhân viên
        public string? DienThoai { get; set; }

        public virtual ObservableCollectionListSource<HoaDonBan> HoaDonBan { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonNhap> HoaDonNhap { get; } = new();
    }
}
