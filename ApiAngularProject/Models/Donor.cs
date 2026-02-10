using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApiAngularProject.Models
{
    public class Donor
    {


       
        [Key]
        
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]

        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; }

        [Required]
        [Phone]
        [MaxLength(15)]
        public string Phone { get; set; }

        [Required]
        public ICollection<Gift> Gifts { get; set; } = new List<Gift>();
    }
}
