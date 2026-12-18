using System.ComponentModel.DataAnnotations;

namespace E_Commerce_API.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        public string ProductName { get; set; }

        [Required]
        public string ProductDescription { get; set; }

        [Required, Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than zero")]
        public decimal ProductPrice { get; set; }
    }
}
