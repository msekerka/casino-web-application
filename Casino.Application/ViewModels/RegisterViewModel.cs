using System.ComponentModel.DataAnnotations;

namespace Casino.Application.ViewModels
{
    public class RegisterViewModel
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Hesla se neschodují")]
        public string? RepeatedPassword { get; set; }
    }
}
