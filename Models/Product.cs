
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(150)]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "تصنيف المنتج مطلوب")]
        [StringLength(50)]
        [Display(Name = "تصنيف المنتج")]
        public string Category { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "وحدة القياس")]
        public string Unit { get; set; } = "قطعة";

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "تكلفة الوحدة")]
        public decimal CostPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "سعر البيع")]
        public decimal SellingPrice { get; set; }

        // البركس الذي يتبع له المنتج
        [Required]
        public int BarnId { get; set; }

        public Barn? Barn { get; set; }

        // كمية المنتج المتوفرة في البركس
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "الكمية المتوفرة")]
        public decimal QuantityInStock { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        [StringLength(500)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
