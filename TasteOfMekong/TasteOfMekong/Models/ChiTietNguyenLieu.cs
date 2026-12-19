using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("ChiTietNguyenLieu")]
    public class ChiTietNguyenLieu
    {
        [Key]
        public int MaChiTiet { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn MonAn { get; set; }

        [Required]
        public int MaNguyenLieu { get; set; }

        [ForeignKey("MaNguyenLieu")]
        public virtual NguyenLieu NguyenLieu { get; set; }

        [Column(TypeName = "decimal")]
        public decimal SoLuong { get; set; }
    }
}