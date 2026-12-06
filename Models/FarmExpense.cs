
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class FarmExpense
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "نوع المصروف مطلوب")]
        [StringLength(50)]
        [Display(Name = "نوع المصروف")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "عنوان المصروف مطلوب")]
        [StringLength(150)]
        [Display(Name = "عنوان المصروف")]
        public string Title { get; set; } = string.Empty;

        [StringLength(150)]
        [Display(Name = "اسم المورّد أو الجهة")]
        public string? Supplier { get; set; }

        [StringLength(100)]
        [Display(Name = "رقم الفاتورة")]
        public string? InvoiceNumber { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0.01", "999999999")]
        [Display(Name = "قيمة الفاتورة")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Range(typeof(decimal), "0", "999999999")]
        [Display(Name = "المبلغ المدفوع")]
        public decimal PaidAmount { get; set; } = 0;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الفاتورة")]
        public DateTime ExpenseDate { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "تاريخ الاستحقاق")]
        public DateTime? DueDate { get; set; }

        [StringLength(500)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }

        // البركس المرتبط بالمصروف
        [Display(Name = "البركس")]
        public int? BarnId { get; set; }

        public Barn? Barn { get; set; }

        [NotMapped]
        [Display(Name = "المبلغ المتبقي")]
        public decimal RemainingAmount => Amount - PaidAmount;

        [NotMapped]
        [Display(Name = "حالة الدفع")]
        public string PaymentStatus
        {
            get
            {
                if (PaidAmount >= Amount)
                    return "مدفوع";

                if (PaidAmount > 0)
                    return "مدفوع جزئيًا";

                return "غير مدفوع";
            }
        }
    }
}
