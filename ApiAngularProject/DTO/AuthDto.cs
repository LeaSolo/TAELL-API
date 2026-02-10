using System.ComponentModel.DataAnnotations;

namespace ApiAngularProject.DTO
{
    public class LoginRequestDto
    {
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [MaxLength(100)]
        public string PasswordHash { get; set; } = string.Empty;
    }

    public class LoginResponseDto
    {
        [Required]
        public string Token { get; set; } = string.Empty;
        [Required]
        public string TokenType { get; set; } = "Bearer";
        [Range(1,int.MaxValue)]
        public int ExpiresIn { get; set; }

        [Required]
        public UserResponsDto User { get; set; } = null!;
       
    }
    public class UserCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [Required]
        [Phone]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        //public string Role { get; set; } = "user";
        [Required]
        [MinLength(6)]
        [MaxLength(100)]
        public string Password { get; set; } = string.Empty;


    }
    public class UserResponsDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Role { get; set; } = "user";
    }




}
