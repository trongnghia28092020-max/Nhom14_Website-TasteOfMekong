namespace TasteOfMekong.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BinhLuan",
                c => new
                    {
                        MaBinhLuan = c.Int(nullable: false, identity: true),
                        MaTaiKhoan = c.Int(nullable: false),
                        MaMonAn = c.Int(nullable: false),
                        NoiDung = c.String(nullable: false),
                        NgayBinhLuan = c.DateTime(nullable: false),
                        TrangThai = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.MaBinhLuan)
                .ForeignKey("dbo.MonAn", t => t.MaMonAn, cascadeDelete: true)
                .ForeignKey("dbo.TaiKhoan", t => t.MaTaiKhoan, cascadeDelete: true)
                .Index(t => t.MaTaiKhoan)
                .Index(t => t.MaMonAn);
            
            CreateTable(
                "dbo.MonAn",
                c => new
                    {
                        MaMonAn = c.Int(nullable: false, identity: true),
                        TenMonAn = c.String(nullable: false, maxLength: 200),
                        MoTa = c.String(),
                        HinhAnh = c.String(maxLength: 255),
                        ThoiGianNau = c.Int(),
                        DoKho = c.String(maxLength: 50),
                        MaDanhMuc = c.Int(nullable: false),
                        MaDiaPhuong = c.Int(nullable: false),
                        NgayDang = c.DateTime(nullable: false),
                        TrangThai = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.MaMonAn)
                .ForeignKey("dbo.DanhMuc", t => t.MaDanhMuc, cascadeDelete: true)
                .ForeignKey("dbo.DiaPhuong", t => t.MaDiaPhuong, cascadeDelete: true)
                .Index(t => t.MaDanhMuc)
                .Index(t => t.MaDiaPhuong);
            
            CreateTable(
                "dbo.CongThuc",
                c => new
                    {
                        MaCongThuc = c.Int(nullable: false, identity: true),
                        MaMonAn = c.Int(nullable: false),
                        BuocSo = c.Int(nullable: false),
                        TieuDeBuoc = c.String(maxLength: 200),
                        MoTaBuoc = c.String(nullable: false),
                        HinhAnhBuoc = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.MaCongThuc)
                .ForeignKey("dbo.MonAn", t => t.MaMonAn, cascadeDelete: true)
                .Index(t => t.MaMonAn);
            
            CreateTable(
                "dbo.ChiTietNguyenLieu",
                c => new
                    {
                        MaChiTiet = c.Int(nullable: false, identity: true),
                        MaMonAn = c.Int(nullable: false),
                        MaNguyenLieu = c.Int(nullable: false),
                        SoLuong = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.MaChiTiet)
                .ForeignKey("dbo.MonAn", t => t.MaMonAn, cascadeDelete: true)
                .ForeignKey("dbo.NguyenLieu", t => t.MaNguyenLieu, cascadeDelete: true)
                .Index(t => t.MaMonAn)
                .Index(t => t.MaNguyenLieu);
            
            CreateTable(
                "dbo.NguyenLieu",
                c => new
                    {
                        MaNguyenLieu = c.Int(nullable: false, identity: true),
                        TenNguyenLieu = c.String(nullable: false, maxLength: 150),
                        DonViTinh = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.MaNguyenLieu);
            
            CreateTable(
                "dbo.DanhGia",
                c => new
                    {
                        MaDanhGia = c.Int(nullable: false, identity: true),
                        MaTaiKhoan = c.Int(nullable: false),
                        MaMonAn = c.Int(nullable: false),
                        SoSao = c.Int(nullable: false),
                        NhanXet = c.String(),
                        NgayDanhGia = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaDanhGia)
                .ForeignKey("dbo.MonAn", t => t.MaMonAn, cascadeDelete: true)
                .ForeignKey("dbo.TaiKhoan", t => t.MaTaiKhoan, cascadeDelete: true)
                .Index(t => t.MaTaiKhoan)
                .Index(t => t.MaMonAn);
            
            CreateTable(
                "dbo.TaiKhoan",
                c => new
                    {
                        MaTaiKhoan = c.Int(nullable: false, identity: true),
                        HoTen = c.String(nullable: false, maxLength: 100),
                        Email = c.String(nullable: false, maxLength: 150),
                        MatKhau = c.String(nullable: false, maxLength: 255),
                        VaiTro = c.String(nullable: false, maxLength: 20),
                        TrangThai = c.Boolean(nullable: false),
                        NgayTao = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaTaiKhoan);
            
            CreateTable(
                "dbo.YeuThich",
                c => new
                    {
                        MaYeuThich = c.Int(nullable: false, identity: true),
                        MaTaiKhoan = c.Int(nullable: false),
                        MaMonAn = c.Int(nullable: false),
                        NgayLuu = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.MaYeuThich)
                .ForeignKey("dbo.MonAn", t => t.MaMonAn, cascadeDelete: true)
                .ForeignKey("dbo.TaiKhoan", t => t.MaTaiKhoan, cascadeDelete: true)
                .Index(t => t.MaTaiKhoan)
                .Index(t => t.MaMonAn);
            
            CreateTable(
                "dbo.DanhMuc",
                c => new
                    {
                        MaDanhMuc = c.Int(nullable: false, identity: true),
                        TenDanhMuc = c.String(nullable: false, maxLength: 150),
                        MoTa = c.String(),
                    })
                .PrimaryKey(t => t.MaDanhMuc);
            
            CreateTable(
                "dbo.DiaPhuong",
                c => new
                    {
                        MaDiaPhuong = c.Int(nullable: false, identity: true),
                        TenDiaPhuong = c.String(nullable: false, maxLength: 150),
                        MoTa = c.String(),
                        HinhAnh = c.String(maxLength: 255),
                    })
                .PrimaryKey(t => t.MaDiaPhuong);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MonAn", "MaDiaPhuong", "dbo.DiaPhuong");
            DropForeignKey("dbo.MonAn", "MaDanhMuc", "dbo.DanhMuc");
            DropForeignKey("dbo.YeuThich", "MaTaiKhoan", "dbo.TaiKhoan");
            DropForeignKey("dbo.YeuThich", "MaMonAn", "dbo.MonAn");
            DropForeignKey("dbo.DanhGia", "MaTaiKhoan", "dbo.TaiKhoan");
            DropForeignKey("dbo.BinhLuan", "MaTaiKhoan", "dbo.TaiKhoan");
            DropForeignKey("dbo.DanhGia", "MaMonAn", "dbo.MonAn");
            DropForeignKey("dbo.ChiTietNguyenLieu", "MaNguyenLieu", "dbo.NguyenLieu");
            DropForeignKey("dbo.ChiTietNguyenLieu", "MaMonAn", "dbo.MonAn");
            DropForeignKey("dbo.CongThuc", "MaMonAn", "dbo.MonAn");
            DropForeignKey("dbo.BinhLuan", "MaMonAn", "dbo.MonAn");
            DropIndex("dbo.YeuThich", new[] { "MaMonAn" });
            DropIndex("dbo.YeuThich", new[] { "MaTaiKhoan" });
            DropIndex("dbo.DanhGia", new[] { "MaMonAn" });
            DropIndex("dbo.DanhGia", new[] { "MaTaiKhoan" });
            DropIndex("dbo.ChiTietNguyenLieu", new[] { "MaNguyenLieu" });
            DropIndex("dbo.ChiTietNguyenLieu", new[] { "MaMonAn" });
            DropIndex("dbo.CongThuc", new[] { "MaMonAn" });
            DropIndex("dbo.MonAn", new[] { "MaDiaPhuong" });
            DropIndex("dbo.MonAn", new[] { "MaDanhMuc" });
            DropIndex("dbo.BinhLuan", new[] { "MaMonAn" });
            DropIndex("dbo.BinhLuan", new[] { "MaTaiKhoan" });
            DropTable("dbo.DiaPhuong");
            DropTable("dbo.DanhMuc");
            DropTable("dbo.YeuThich");
            DropTable("dbo.TaiKhoan");
            DropTable("dbo.DanhGia");
            DropTable("dbo.NguyenLieu");
            DropTable("dbo.ChiTietNguyenLieu");
            DropTable("dbo.CongThuc");
            DropTable("dbo.MonAn");
            DropTable("dbo.BinhLuan");
        }
    }
}
