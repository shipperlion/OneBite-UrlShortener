using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models.Urls
{
    public class ShortUrlPasswordViewModel
    {
        public Guid ShortUrlId { get; set; }

        public string Shortcut { get; set; } = null!;

        public string ShortUrl { get; set; } = null!;

        public bool HasPassword { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [MinLength(4, ErrorMessage = "Password must contain at least 4 characters")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Password confirmation is required")]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = null!;
    }
}