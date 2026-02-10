using ApiAngularProject.Models;
using System.ComponentModel.DataAnnotations;
namespace ApiAngularProject.DTO
{
    public class DonorDto
    {

        public class CraeteDonorsDto
        {


            [Required]
            [MaxLength(100)]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            [MaxLength(200)]
            public string Email { get; set; }

            [Required]
            [Phone]
            [MaxLength(15)]
            public string Phone { get; set; }


            public List<Gift> Gifts { get; set; } = new();
        }


        public class UpdateDonorDto
        {
            [Required]
            public int Id { get; set; }
            
            [MaxLength(100)]
            public string Name { get; set; }
            [EmailAddress]
            [MaxLength(200)]
            public string Email { get; set; }

            [Phone]
            [MaxLength(15)]
            public string Phone { get; set; }
        }

        public class DonorResponseDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Email { get; set; }
            public string Phone { get; set; }
            public ICollection<GiftDto> Gifts { get; set; } = new List<GiftDto>();
        }
    }
}
