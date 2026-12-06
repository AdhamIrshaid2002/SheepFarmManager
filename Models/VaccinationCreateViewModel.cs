
using System;
using System.ComponentModel.DataAnnotations;

namespace sheep.Models
{
    public class VaccinationCreateViewModel
    {
        [Required(ErrorMessage = "يرجى اختيار الخروف")]
        [Display(Name = "الخروف")]
        public int SheepId { get; set; }

        [Required(ErrorMessage = "اسم اللقاح مطلوب")]
        [StringLength(150)]
        [Display(Name = "اسم اللقاح")]
        public string VaccineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "تاريخ إعطاء اللقاح مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ إعطاء اللقاح")]
        public DateTime? AdministeredDate { get; set; } = DateTime.Today;

        [StringLength(500)]
        [Display(Name = "ملاحظات")]
        public string? Notes { get; set; }
    }

    namespace sheep.Models
    {
        public class VaccinationListViewModel
        {
            public int Id { get; set; }

            public int SheepId { get; set; }

            public string TagNumber { get; set; } = string.Empty;

            public string? SheepName { get; set; }

            public string VaccineName { get; set; } = string.Empty;

            public DateTime AdministeredDate { get; set; }

            public string? Notes { get; set; }
        }
    }

}
