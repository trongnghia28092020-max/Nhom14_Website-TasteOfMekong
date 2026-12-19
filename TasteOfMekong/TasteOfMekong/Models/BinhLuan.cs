using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("BinhLuan")]
    public class BinhLuan
    {
        [Key]
        public int MaBinhLuan { get; set; }

        [Required]
        public int MaTaiKhoan { get; set; }

        [ForeignKey("MaTaiKhoan")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn MonAn { get; set; }

        [Required]
        public string NoiDung { get; set; }

        public DateTime NgayBinhLuan { get; set; } = DateTime.Now;

        public bool TrangThai { get; set; } = true;
    }
}