using ApiAngularProject.Models;
using System.ComponentModel.DataAnnotations;
namespace ApiAngularProject.DTO
{

    
    public class GiftCreateDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public int DonorId { get; set; }
        [Required]
        [Range(0.01, 1000000)]
        public decimal TicketPrice { get; set; }
        [MaxLength(1000)]
        public string? ImageUrl { get; set; }  
    }



    public class GiftUpdateDto
    {
        [Required]
        public int Id { get; set; }
        [MaxLength(200)]
        public string? Name { get; set; }
        public int? CategoryId { get; set; }
        public int? DonorId { get; set; }
        [Range(0.01, 1000000)]
        public decimal? TicketPrice { get; set; }
        public string? ImageUrl { get; set; }
        public int? WinnerId { get; set; }
    }
    public class GiftDto
    {
        public int Id { get; set; }
        [MaxLength(200)]
        public string Name { get; set; }
        public int CategoryId { get; set; }

        public Category Category { get; set; }
        public int DonorId { get; set; }
        [Range(0.01, 1000000)]
        public decimal TicketPrice { get; set; }
        public string? ImageUrl { get; set; }
        public int? WinnerId { get; set; }
    }


    public class GiftResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Donor Donor { get; set; }
        public decimal TicketPrice { get; set; }
        public string? ImageUrl { get; set; }
        public User Winner { get; set; }

        public int? WinnerId { get; set; }
    }

}
