using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models.Urls
{
    public class EnterUrlPasswordViewModel
    {
        public string Shortcut { get; set; } = null!;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; } = null!;
    }
}
