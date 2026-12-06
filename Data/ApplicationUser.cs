
using Microsoft.AspNetCore.Identity;

namespace sheep.Data
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;

        // البركس المسؤول عنه الموظف
        public int? BarnId { get; set; }

        public sheep.Models.Barn? Barn { get; set; }
    }
}
