using System.ComponentModel.DataAnnotations;
namespace ApiAngularProject.Models
{
    public class Purchase
    {
        [Key]
        public int Id { get; set; }

        [Required]
            public int CartId { get; set; }
            public Cart Cart { get; set; } = null!;

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        [Required]
        public int UserId { get; set; }
        public User User { get; set; }


    }

}


