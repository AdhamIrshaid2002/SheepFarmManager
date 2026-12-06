
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class Sheep
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "الرقم التعريفي للخروف مطلوب")]
        [StringLength(50)]
        public string TagNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Name { get; set; }

        [Required(ErrorMessage = "يرجى تحديد جنس الخروف")]
        [StringLength(20)]
        public string Gender { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PurchaseDate { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(0, 999999999)]
        public decimal PurchasePrice { get; set; }
        // هل تم بيع الخروف؟
        [Display(Name = "تم البيع")]
        public bool IsSold { get; set; } = false;

        // تاريخ بيع الخروف
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ البيع")]
        public DateTime? SaleDate { get; set; }

        public bool IsPregnant { get; set; } = false;

        [DataType(DataType.Date)]
        public DateTime? PregnancyStartDate { get; set; }

        [StringLength(50)]
        public string HealthStatus { get; set; } = "سليم";

        [StringLength(500)]
        public string? Notes { get; set; }

        // البركس الذي يملك هذا الخروف
        public int? BarnId { get; set; }

        public Barn? Barn { get; set; }
    }
}
