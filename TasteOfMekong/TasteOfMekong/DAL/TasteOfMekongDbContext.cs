using System.Data.Entity;
using TasteOfMekong.Models;

namespace TasteOfMekong.DAL
{
    public class TasteOfMekongDbContext : DbContext
    {
        public TasteOfMekongDbContext() : base("name=TasteOfMekongDbContext")
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<MonAn> MonAns { get; set; }
        public DbSet<DanhMuc> DanhMucs { get; set; }
        public DbSet<DiaPhuong> DiaPhuongs { get; set; }
        public DbSet<NguyenLieu> NguyenLieus { get; set; }
        public DbSet<CongThuc> CongThucs { get; set; }
        public DbSet<ChiTietNguyenLieu> ChiTietNguyenLieus { get; set; }
        public DbSet<YeuThich> YeuThichs { get; set; }
        public DbSet<BinhLuan> BinhLuans { get; set; }
        public DbSet<DanhGia> DanhGias { get; set; }
    }
}