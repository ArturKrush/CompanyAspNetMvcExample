using System.ComponentModel.DataAnnotations;

namespace CompanyAspNetMvcExample.Models
{
    public class NoteTags
    {
        [Required]
        public int NoteId { get; set; }

        [Required]
        public int TagId { get; set; }

        public virtual Note? Note { get; set; }

        public virtual Tag? Tag { get; set; }
    }
}
