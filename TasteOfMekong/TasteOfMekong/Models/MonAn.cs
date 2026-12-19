using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("MonAn")]
    public class MonAn
    {
        [Key]
        public int MaMonAn { get; set; }

        [Required]
        [StringLength(200)]
        public string TenMonAn { get; set; }

        public string MoTa { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }

        public int? ThoiGianNau { get; set; }

        [StringLength(50)]
        public string DoKho { get; set; }

        [Required]
        public int MaDanhMuc { get; set; }

        [ForeignKey("MaDanhMuc")]
        public virtual DanhMuc DanhMuc { get; set; }

        [Required]
        public int MaDiaPhuong { get; set; }

        [ForeignKey("MaDiaPhuong")]
        public virtual DiaPhuong DiaPhuong { get; set; }

        public DateTime NgayDang { get; set; } = DateTime.Now;

        public bool TrangThai { get; set; } = true;

        public virtual ICollection<CongThuc> CongThucs { get; set; }
        public virtual ICollection<ChiTietNguyenLieu> ChiTietNguyenLieus { get; set; }
        public virtual ICollection<YeuThich> YeuThichs { get; set; }
        public virtual ICollection<BinhLuan> BinhLuans { get; set; }
        public virtual ICollection<DanhGia> DanhGias { get; set; }
    }
}