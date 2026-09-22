using System.ComponentModel.DataAnnotations;

namespace Catalog.API.Models
{
    public class Product
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero.")]
        public decimal Price { get; set; }

        public string ImageFile { get; set; } = string.Empty;

        public string Category { get; set; } = string.Empty;
    }
}
