using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models.Profile
{
    public class ProfileViewModel
    {
        [Display(Name = "First name")]
        [MaxLength(50, ErrorMessage = "First name cannot be longer than 50 characters")]
        [RegularExpression(@"^[A-Za-zА-Яа-яІіЇїЄєҐґ'\-\s]*$",
            ErrorMessage = "First name can contain only letters, apostrophes, hyphens and spaces")]
        public string? FirstName { get; set; } = null!;

        [Display(Name = "Last name")]
        [MaxLength(50, ErrorMessage = "Last name cannot be longer than 50 characters")]
        [RegularExpression(@"^[A-Za-zА-Яа-яІіЇїЄєҐґ'\-\s]*$",
            ErrorMessage = "Last name can contain only letters, apostrophes, hyphens and spaces")]
        public string? LastName { get; set; } = null!;

        public string? Email { get; set; } = null!;

        public DateTime CreatedAt { get; set; }
    }
}