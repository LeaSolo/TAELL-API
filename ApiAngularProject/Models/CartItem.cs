using System.ComponentModel.DataAnnotations;

namespace ApiAngularProject.Models
{
    public class CartItem
    {

        [Key]
        public int Id { get; set; }
        [Required]
        public int CartId { get; set; }
        public Cart Cart { get; set; } = null!;
        [Required]
        public int GiftId { get; set; }
        public Gift Gift { get; set; } = null!;

        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; } = 1;
        [Required]
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
