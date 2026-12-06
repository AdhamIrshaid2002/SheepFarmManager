
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class SaleItem
    {
        public int Id { get; set; }

        // الفاتورة التي يتبع لها الصنف
        [Required]
        public int SaleId { get; set; }

        public Sale? Sale { get; set; }

        // الخروف المباع، ويكون فارغًا إذا كان الصنف منتجًا
        [Display(Name = "الخروف")]
        public int? SheepId { get; set; }

        public Sheep? Sheep { get; set; }

        // المنتج المباع، ويكون فارغًا إذا كان الصنف خروفًا
        [Display(Name = "المنتج")]
        public int? ProductId { get; set; }

        public Product? Product { get; set; }

        // الكمية المباعة
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "الكمية")]
        public decimal Quantity { get; set; } = 1;

        // سعر بيع الوحدة وقت البيع
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "سعر الوحدة")]
        public decimal UnitPrice { get; set; }

        // تكلفة الوحدة وقت البيع لحساب الربح لاحقًا
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "تكلفة الوحدة")]
        public decimal UnitCost { get; set; }

        // إجمالي هذا الصنف داخل الفاتورة
        [NotMapped]
        [Display(Name = "الإجمالي")]
        public decimal LineTotal => Quantity * UnitPrice;
    }
}
