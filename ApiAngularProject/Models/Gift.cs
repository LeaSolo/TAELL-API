using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ApiAngularProject.Models
{
    public class Gift
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        public int CategoryId { get; set; }
        public Category? Category { get; set; } 
        [Required]
        public int DonorId { get; set; }
        public Donor? Donor { get; set; }

        [Required]
        [Range(0.01,1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TicketPrice { get; set; }


        public int? WinnerId { get; set; }
        public User? Winner { get; set; }

        [MaxLength(1000)]
        public string? ImageUrl { get; set; }

        public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
    }
}
