using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHA_QLTK.DAL.Models
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [MaxLength(10)]
        public string STK { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string TenNH { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,0)")]
        public decimal SoDuDauKy { get; set; }

        public ICollection<GiaoDich> GiaoDiches { get; set; } = new List<GiaoDich>();
    }
}
