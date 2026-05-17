using System.ComponentModel.DataAnnotations;
using UrlShortener.Validation;

namespace UrlShortener.Models.Urls
{
    public class CreateShortUrlViewModel
    {
        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Invalid URL format")]
        [MaxLength(2048)]
        public string OriginalUrl { get; set; } = null!;

        [Display(Name = "Alias (optional)")]
        [MaxLength(20, ErrorMessage = "Alias is too long")]
        [RegularExpression(@"^[a-zA-Z0-9_-]*$", ErrorMessage = "Invalid alias characters")]
        public string? Alias { get; set; }

        [Display(Name = "Expiration Date (optional)")]
        [FutureDate(ErrorMessage = "Expiration must be in the future")]
        public DateTime? ExpiresAt { get; set; }
    }
}
