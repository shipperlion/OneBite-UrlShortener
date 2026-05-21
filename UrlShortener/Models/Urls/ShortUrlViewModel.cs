using System.ComponentModel.DataAnnotations;
using UrlShortener.Models.Validation;

namespace UrlShortener.Models.Urls
{
    public class ShortUrlViewModel
    {
        [Required(ErrorMessage = "URL is required")]
        [Url(ErrorMessage = "Invalid URL format")]
        [MaxLength(2048)]
        public string OriginalUrl { get; set; } = null!;

        [Display(Name = "Alias (optional)")]
        [MaxLength(20, ErrorMessage = "Alias must contain at most 20 characters")]
        [MinLength(4, ErrorMessage = "Alias must contain at least 4 characters")]
        [RegularExpression(@"^[a-zA-Z0-9_-]*$", ErrorMessage = "Alias can only contain Latin letters and numbers")]
        public string? Alias { get; set; }

        [Display(Name = "Expiration Date (optional)")]
        [FutureDate(ErrorMessage = "Expiration must be in the future")]
        public DateTime? ExpiresAt { get; set; }
    }
}
