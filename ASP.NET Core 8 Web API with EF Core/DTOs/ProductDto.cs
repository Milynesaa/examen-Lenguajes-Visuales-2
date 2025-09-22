using System.ComponentModel.DataAnnotations;

namespace LenguajesVisuales.API.DTOs
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = "";

        public string Description { get; set; } = "";

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string ImageUrl { get; set; } = "";

        [Required]
        public int CategoryId { get; set; }

        public string CategoryName { get; set; } = "";
    }
}