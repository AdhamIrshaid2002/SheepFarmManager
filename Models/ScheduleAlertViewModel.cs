
using System;

namespace sheep.Models
{
    public class ScheduleAlertViewModel
    {
        public int SheepId { get; set; }

        public string TagNumber { get; set; } = string.Empty;

        public string? SheepName { get; set; }

        public string AlertType { get; set; } = string.Empty;

        public DateTime DueDate { get; set; }

        public int DaysRemaining =>
            (DueDate.Date - DateTime.Today).Days;

        public string Status
        {
            get
            {
                if (DaysRemaining < 0)
                    return "متأخر";

                if (DaysRemaining == 0)
                    return "مستحق اليوم";

                if (DaysRemaining <= 7)
                    return "قريب";

                return "قادم";
            }
        }
    }
}
