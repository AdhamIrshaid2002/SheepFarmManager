
using System.ComponentModel.DataAnnotations;
using sheep.Data;

namespace sheep.Models
{
    public class Barn
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم البركس مطلوب")]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        // الموظف المسؤول عن هذا البركس
        public ApplicationUser? Employee { get; set; }

        // الأغنام التابعة لهذا البركس
        public ICollection<Sheep> Sheep { get; set; }
            = new List<Sheep>();
    }
}