using System.ComponentModel.DataAnnotations;

namespace CompanyAspNetMvcExample.Models
{
    public abstract class Auditable
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}
