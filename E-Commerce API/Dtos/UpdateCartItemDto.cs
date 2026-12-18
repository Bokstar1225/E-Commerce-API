using System.ComponentModel.DataAnnotations;

namespace E_Commerce_API.Dtos
{
    public class UpdateCartItemDto
    {
        [Range(1, 100)]
        public int Quantity { get; set; }
    }
}
