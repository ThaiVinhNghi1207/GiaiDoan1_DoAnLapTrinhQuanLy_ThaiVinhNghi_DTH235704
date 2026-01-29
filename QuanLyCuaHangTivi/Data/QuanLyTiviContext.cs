using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QuanLyCuaHangTivi.Data
{
    public class QuanLyTiviContext : DbContext
    {
        public DbSet<LoaiTivi> LoaiTivi { get; set; }
        public DbSet<HangSanXuat> HangSanXuat { get; set; }
        public DbSet<Tivi> Tivi { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }
        public DbSet<KhuyenMai> KhuyenMai { get; set; }
        public DbSet<HoaDonBan> HoaDonBan { get; set; }
        public DbSet<ChiTietBan> ChiTietBan { get; set; }
        public DbSet<HoaDonNhap> HoaDonNhap { get; set; }
        public DbSet<ChiTietNhap> ChiTietNhap { get; set; }
        public DbSet<PhieuBaoHanh> PhieuBaoHanh { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Đảm bảo tên ConnectionString khớp với file App.config
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QuanLyCuaHangTiviConnection"].ConnectionString);
        }
    }
}