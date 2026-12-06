
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class StockMovement
    {
        public int Id { get; set; }

        // المنتج الذي تحرك مخزونه
        [Required]
        [Display(Name = "المنتج")]
        public int ProductId { get; set; }

        public Product? Product { get; set; }

        // نوع الحركة: شراء، بيع، أو تعديل مخزون
        [Required]
        [StringLength(30)]
        [Display(Name = "نوع الحركة")]
        public string MovementType { get; set; } = string.Empty;

        // الكمية الداخلة أو الخارجة
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "الكمية")]
        public decimal Quantity { get; set; }

        // تكلفة الوحدة وقت تسجيل الحركة
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "تكلفة الوحدة")]
        public decimal UnitCost { get; set; }

        // تاريخ ووقت الحركة
        [Display(Name = "تاريخ الحركة")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // رقم فاتورة الشراء أو البيع، إن وجد
        [StringLength(50)]
        [Display(Name = "رقم المرجع")]
        public string? ReferenceNumber { get; set; }

        // سبب الحركة أو ملاحظات
        [StringLength(300)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        // البركس الذي تمت فيه الحركة
        [Required]
        [Display(Name = "البركس")]
        public int BarnId { get; set; }

        public Barn? Barn { get; set; }
    }
}
