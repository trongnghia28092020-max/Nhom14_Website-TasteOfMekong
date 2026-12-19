using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("CongThuc")]
    public class CongThuc
    {
        [Key]
        public int MaCongThuc { get; set; }

        [Required]
        public int MaMonAn { get; set; }

        [ForeignKey("MaMonAn")]
        public virtual MonAn MonAn { get; set; }

        [Required]
        public int BuocSo { get; set; }

        [StringLength(200)]
        public string TieuDeBuoc { get; set; }

        [Required]
        public string MoTaBuoc { get; set; }

        [StringLength(255)]
        public string HinhAnhBuoc { get; set; }
    }
}