using System.ComponentModel.DataAnnotations;

namespace UrlShortener.Validation
{
    public class FutureDateAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is null) return true;

            if (value is DateTime date)
                return date > DateTime.UtcNow;

            return false;
        }
    }
}
