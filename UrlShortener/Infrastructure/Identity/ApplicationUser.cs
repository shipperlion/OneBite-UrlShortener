using Microsoft.AspNetCore.Identity;
using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Identity
{
    // TODO: write ef mapping for ApplicationUser
    public class ApplicationUser: IdentityUser
    {
        public const int MaxNameLength = 50;
        public string? FirstName { get; private set; }
        public string? LastName { get; private set; }


        public bool IsDeleted { get; private set; }

        public ICollection<ShortUrl> ShortUrls { get; set; } 
            = new List<ShortUrl>();

        public void Delete()
        {
            IsDeleted = true;
        }
    }
}
