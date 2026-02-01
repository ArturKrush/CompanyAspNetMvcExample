using System.ComponentModel.DataAnnotations;

namespace CompanyAspNetMvcExample.Models
{
    public class Employee : Auditable
    {
        [Required]
        [Display(Name = "Employee Name")]
        public string? Name { get; set; }

        public int Age { get; set; }

        [DataType(DataType.MultilineText)]
        public string? Address { get; set; }

        public virtual ICollection<Note> Notes { get; set; } = new List<Note>();
    }
}