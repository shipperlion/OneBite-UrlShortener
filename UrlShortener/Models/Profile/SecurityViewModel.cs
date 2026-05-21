namespace UrlShortener.Models.Profile
{
    public class SecurityViewModel
    {
        public ChangePasswordViewModel ChangePassword { get; set; } = new();

        public DeleteAccountViewModel DeleteAccount { get; set; } = new();
    }
}