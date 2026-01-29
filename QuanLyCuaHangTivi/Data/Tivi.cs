using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class Tivi
    {
        

        public int ID { get; set; }
        public string TenTivi { get; set; }
        public string KichThuocManHinh { get; set; } // VD: 55 inch
        public string DoPhanGiai { get; set; }       // VD: 4K UHD
        public int DonGiaBan { get; set; }
        public int DonGiaNhap { get; set; }
        public int SoLuongTon { get; set; }
        public string HinhAnh { get; set; }

        // Khóa ngoại
        public int LoaiTiviID { get; set; }
        public int HangSanXuatID { get; set; }
        public int NhaCungCapID { get; set; }

        // Liên kết
        public virtual LoaiTivi LoaiTivi { get; set; } = null!;
        public virtual HangSanXuat HangSanXuat { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual ObservableCollectionListSource<ChiTietBan> ChiTietBan { get; } = new();
        public virtual ObservableCollectionListSource<ChiTietNhap> ChiTietNhap { get; } = new();
        public virtual ObservableCollectionListSource<PhieuBaoHanh> PhieuBaoHanh { get; } = new();
        // Phải khai báo đúng tên Class "NhaCungCap"
        
    }
}