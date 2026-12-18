using System.ComponentModel.DataAnnotations;

namespace E_Commerce_API.Models
{
    public class User
    {
       
        public Guid UserId { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password {  get; set; } = string.Empty;

        public Cart? Cart { get; set; }
    }
}
