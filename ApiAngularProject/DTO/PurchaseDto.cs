using System.ComponentModel.DataAnnotations;

namespace ApiAngularProject.DTO
{
    public class CreatePurchaseDto
    {
        [Required]
        public int CartId { get; set; }

        [Required]
        public int UserId { get; set; }
    }

    public class PurchaseResponseDto
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }

        public int CartId { get; set; }

        public decimal TotalPrice { get; set; }
    }


    public class PurchaseItemDto
    {
        public int GiftId { get; set; }
        public string GiftName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
