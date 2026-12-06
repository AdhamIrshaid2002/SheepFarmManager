
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class ExpensePayment
    {
        public int Id { get; set; }

        // المصروف الذي تتبعه هذه الدفعة
        [Required]
        [Display(Name = "المصروف")]
        public int FarmExpenseId { get; set; }

        public FarmExpense? FarmExpense { get; set; }

        // قيمة المبلغ المدفوع فعليًا
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "المبلغ المدفوع")]
        public decimal Amount { get; set; }

        // تاريخ ووقت الدفع
        [Required]
        [Display(Name = "تاريخ ووقت الدفع")]
        public DateTime PaidAt { get; set; } = DateTime.Now;

        // طريقة الدفع
        [Required]
        [StringLength(30)]
        [Display(Name = "طريقة الدفع")]
        public string PaymentMethod { get; set; } = "نقدًا";

        // رقم مرجع الحوالة أو الإيصال
        [StringLength(100)]
        [Display(Name = "رقم المرجع")]
        public string? ReferenceNumber { get; set; }

        // ملاحظات إضافية
        [StringLength(300)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
