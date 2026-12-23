using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHA_QLTK.DAL.Models
{
    [Table("GiaoDich")]
    public class GiaoDich
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public int SoTien { get; set; }

        [MaxLength(255)]
        public string? NoiDung { get; set; }

        [Required]
        [MaxLength(10)]
        public string STK { get; set; } = string.Empty;

        [ForeignKey(nameof(STK))]
        public TaiKhoan? TaiKhoan { get; set; }
    }
}
