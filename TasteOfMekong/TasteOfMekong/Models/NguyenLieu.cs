using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("NguyenLieu")]
    public class NguyenLieu
    {
        [Key]
        public int MaNguyenLieu { get; set; }

        [Required]
        [StringLength(150)]
        public string TenNguyenLieu { get; set; }

        [StringLength(50)]
        public string DonViTinh { get; set; }

        public virtual ICollection<ChiTietNguyenLieu> ChiTietNguyenLieus { get; set; }
    }
}