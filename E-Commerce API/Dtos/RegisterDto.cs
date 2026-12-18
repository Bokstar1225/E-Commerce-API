using System.ComponentModel.DataAnnotations;

namespace E_Commerce_API.Dtos
{
    public class RegisterDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Surname { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(8, ErrorMessage = "Password is to short 8 characters required"),
         RegularExpression(
        @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{8,}$",
        ErrorMessage = "Password must include an uppercase letter, a lowercase letter, a number, and a special character."
    )]
        public string Password { get; set; } = string.Empty;
    }
}
