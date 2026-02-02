using System.ComponentModel.DataAnnotations;

namespace CompanyAspNetMvcExample.Models
{
    public class Tag : Auditable
    {
        private string _name = string.Empty;

        [Required]
        [MaxLength(40)]
        public string? Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tag name can not be emptyand must start from # symbol.", nameof(Name));
                }

                // Видалення зайвих пробілів
                string cleanValue = value.Trim();

                // Якщо хештега немає, то він додається
                if (!cleanValue.StartsWith("#"))
                {
                    _name = "#" + cleanValue;
                }
                else
                {
                    _name = cleanValue;
                }
            }
        }

        //public IList<Note>? Notes { get; set; } = new List<Note>();

        public virtual IList<NoteTags> NoteTags { get; set; } = new List<NoteTags>();
    }
}
