using System.ComponentModel.DataAnnotations;

namespace CompanyAspNetMvcExample.Models
{
    public class Note : Auditable
    {
        [Required]
        [MaxLength(70)]
        public string? Title { get; set; }

        [DataType(DataType.MultilineText)]
        [MaxLength(2048)]
        public string? Text { get; set; }

        [Required]
        public int AuthorId { get; set; } //Foreign key that referenses on Employee

        public virtual Employee? Author { get; set; }

        //public IList<Tag>? Tags { get; set; } = new List<Tag>();

        public virtual IList<NoteTags> NoteTags { get; set; } = new List<NoteTags>();
    }
}
