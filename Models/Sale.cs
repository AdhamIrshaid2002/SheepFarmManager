
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class Sale
    {
        public int Id { get; set; }

        // رقم فاتورة البيع
        [Required]
        [StringLength(50)]
        [Display(Name = "رقم الفاتورة")]
        public string InvoiceNumber { get; set; } = string.Empty;

        // اسم الزبون
        [StringLength(150)]
        [Display(Name = "اسم الزبون")]
        public string? CustomerName { get; set; }

        // رقم هاتف الزبون
        [StringLength(30)]
        [Display(Name = "رقم الهاتف")]
        public string? CustomerPhone { get; set; }

        // تاريخ ووقت إنشاء الفاتورة
        [Display(Name = "تاريخ البيع")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // مجموع الفاتورة
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "إجمالي الفاتورة")]
        public decimal TotalAmount { get; set; }

        // ملاحظات إضافية
        [StringLength(500)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        // البركس الذي تمت فيه عملية البيع
        [Required]
        [Display(Name = "البركس")]
        public int BarnId { get; set; }

        public Barn? Barn { get; set; }

        // أصناف فاتورة البيع
        public ICollection<SaleItem> Items { get; set; }
            = new List<SaleItem>();
    }
}
