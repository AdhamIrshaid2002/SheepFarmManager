
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace sheep.Models
{
    public class SheepVaccination
    {
        public int Id { get; set; }

        [Required]
        public int SheepId { get; set; }

        public Sheep? Sheep { get; set; }

        [Required(ErrorMessage = "اسم اللقاح مطلوب")]
        [StringLength(150)]
        [Display(Name = "اسم اللقاح")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "تاريخ إعطاء اللقاح مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ إعطاء اللقاح")]
        public DateTime AdministeredDate { get; set; } = DateTime.Today;

        [StringLength(500)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }
}
