
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class SalePayment
    {
        public int Id { get; set; }

        // فاتورة البيع التي تتبع لها الدفعة
        [Required]
        [Display(Name = "فاتورة البيع")]
        public int SaleId { get; set; }

        public Sale? Sale { get; set; }

        // قيمة المبلغ المقبوض فعليًا
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "المبلغ المقبوض")]
        public decimal Amount { get; set; }

        // تاريخ ووقت قبض المبلغ
        [Required]
        [Display(Name = "تاريخ ووقت القبض")]
        public DateTime PaidAt { get; set; } = DateTime.Now;

        // طريقة القبض: نقدًا أو تحويل أو غير ذلك
        [Required]
        [StringLength(30)]
        [Display(Name = "طريقة الدفع")]
        public string PaymentMethod { get; set; } = "نقدًا";

        // رقم مرجع التحويل أو الإيصال إن وجد
        [StringLength(100)]
        [Display(Name = "رقم المرجع")]
        public string? ReferenceNumber { get; set; }

        // ملاحظات
        [StringLength(300)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
