using Microsoft.AspNetCore.Identity;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Identity
{
    public class ApplicationUser: IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool IsDeleted { get; private set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public string TimeZone { get; set; } = "UTC";
        public ICollection<ShortUrl> ShortUrls { get; set; } 
            = new List<ShortUrl>();

        public void Delete()
        {
            IsDeleted = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateProfile(string? firstName, string? lastName)
        {
            FirstName = firstName;
            LastName = lastName;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
