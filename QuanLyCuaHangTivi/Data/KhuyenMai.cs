using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class KhuyenMai
    {
        public int ID { get; set; }
        public string TenChuongTrinh { get; set; }
        public int PhanTramGiam { get; set; } // Ví dụ: 10 = 10%
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public virtual ObservableCollectionListSource<HoaDonBan> HoaDonBan { get; } = new();
    }
}
