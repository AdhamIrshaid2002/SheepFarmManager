
using System;
using System.ComponentModel.DataAnnotations;

namespace sheep.Models
{
    public class PregnancySheepViewModel
    {
        public int Id { get; set; }

        public string TagNumber { get; set; } = string.Empty;

        public string? Name { get; set; }

        public bool IsPregnant { get; set; }

        public DateTime? PregnancyStartDate { get; set; }

        // موعد لقاح تثبيت الحمل بعد 90 يومًا
        public DateTime? ExpectedVaccineDate =>
            IsPregnant && PregnancyStartDate.HasValue
                ? PregnancyStartDate.Value.Date.AddDays(90)
                : null;

        // موعد الولادة المتوقع بعد 150 يومًا
        public DateTime? ExpectedBirthDate =>
            IsPregnant && PregnancyStartDate.HasValue
                ? PregnancyStartDate.Value.Date.AddDays(150)
                : null;

        // الأيام المتبقية للقاح
        public int? VaccineDaysRemaining =>
            ExpectedVaccineDate.HasValue
                ? (ExpectedVaccineDate.Value.Date - DateTime.Today).Days
                : null;

        // الأيام المتبقية للولادة
        public int? DaysRemaining =>
            ExpectedBirthDate.HasValue
                ? (ExpectedBirthDate.Value.Date - DateTime.Today).Days
                : null;
    }

    public class PregnancyEditViewModel
    {
        public int Id { get; set; }

        public string TagNumber { get; set; } = string.Empty;

        public string? Name { get; set; }

        public bool IsPregnant { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PregnancyStartDate { get; set; }
    }
}
