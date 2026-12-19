using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("YeuThich")]
    public class YeuThich
    {
        [Key]
        public int MaYeuThich { get; set; }

        [Required]
        public int MaTaiKhoan { get; set; }

        [ForeignKey("MaTaiKhoan")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn MonAn { get; set; }

        public DateTime NgayLuu { get; set; } = DateTime.Now;
    }
}