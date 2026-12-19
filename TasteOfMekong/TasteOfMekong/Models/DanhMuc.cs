using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TasteOfMekong.Models
{
    [Table("DanhMuc")]
    public class DanhMuc
    {
        [Key]
        public int MaDanhMuc { get; set; }

        [Required]
        [StringLength(150)]
        public string TenDanhMuc { get; set; }

        public string MoTa { get; set; }

        public virtual ICollection<MonAn> MonAns { get; set; }
    }
}