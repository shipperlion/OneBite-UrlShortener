using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Models.Profile
{
    public class DeleteAccountViewModel
    {
        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Current password")]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Confirmation phrase is required")]
        [Display(Name = "Confirmation phrase")]
        [Compare(nameof(ExpectedPhrase),
            ErrorMessage = "Confirmation phrase is incorrect")]
        public string ConfirmationPhrase { get; set; } = null!;

        public string ExpectedPhrase { get; set; } = "I want to delete my account";
    }
}
