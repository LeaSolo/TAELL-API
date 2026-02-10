using System.ComponentModel.DataAnnotations;
namespace ApiAngularProject.Models
{
    public class User
    {
        public enum Role
        {
            user,
           manager
       
        }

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
        [MaxLength(256)]
        public string PasswordHash { get; set; }

        [Required]
        [MaxLength(20)]

        public Role RoleUser { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public ICollection<Purchase> Purchases { get; set; }=new List<Purchase>();


    }
}
