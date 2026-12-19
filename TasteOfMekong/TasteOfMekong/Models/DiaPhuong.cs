using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("DiaPhuong")]
    public class DiaPhuong
    {
        [Key]
        public int MaDiaPhuong { get; set; }

        [Required]
        [StringLength(150)]
        public string TenDiaPhuong { get; set; }

        public string MoTa { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }

        public virtual ICollection<MonAn> MonAns { get; set; }
    }
}