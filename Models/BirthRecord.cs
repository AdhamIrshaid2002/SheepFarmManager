
using System;
using System.ComponentModel.DataAnnotations;
using sheep.Models;

namespace sheep.Models
{
    public class BirthRecord
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int MotherSheepId { get; set; }

        public Sheep? MotherSheep { get; set; }

        [Required]
        public int BarnId { get; set; }

        public Barn? Barn { get; set; }

        [Required(ErrorMessage = "يرجى تحديد تاريخ الولادة")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "يرجى إدخال عدد المواليد")]
        [Range(1, 10, ErrorMessage = "عدد المواليد يجب أن يكون من 1 إلى 10")]
        public int NumberOfLambs { get; set; } = 1;

        [StringLength(500, ErrorMessage = "الملاحظات يجب ألا تتجاوز 500 حرف")]
        public string? Notes { get; set; }
    }
}
