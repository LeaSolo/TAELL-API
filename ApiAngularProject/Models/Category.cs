using System.ComponentModel.DataAnnotations;

namespace ApiAngularProject.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        public ICollection<Gift> Gifts { get; set; } = new List<Gift>();
    }
}

