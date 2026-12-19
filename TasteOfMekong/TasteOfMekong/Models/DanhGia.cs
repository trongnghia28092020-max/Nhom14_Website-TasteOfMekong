using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("DanhGia")]
    public class DanhGia
    {
        [Key]
        public int MaDanhGia { get; set; }

        [Required]
        public int MaTaiKhoan { get; set; }

        [ForeignKey("MaTaiKhoan")]
        public virtual TaiKhoan TaiKhoan { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn MonAn { get; set; }

        [Required]
        [Range(1, 5)]
        public int SoSao { get; set; }

        public string NhanXet { get; set; }

        public DateTime NgayDanhGia { get; set; } = DateTime.Now;
    }
}