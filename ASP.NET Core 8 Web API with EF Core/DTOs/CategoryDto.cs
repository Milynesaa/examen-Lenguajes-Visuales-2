using System.ComponentModel.DataAnnotations;

namespace LenguajesVisuales.API.DTOs
{
    public class CategoryDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}