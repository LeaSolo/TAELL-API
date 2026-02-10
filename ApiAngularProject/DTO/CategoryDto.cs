using System.ComponentModel.DataAnnotations;

namespace ApiAngularProject.DTO
{
    public class CategoryDto
    {
        [Required]
       public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
    }

    public class CreateCategoryDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }
    }
    public class UpdateCategoryDto
    {
        [Required]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Name { get; set; }
    }
}
