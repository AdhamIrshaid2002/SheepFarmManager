
using System;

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
