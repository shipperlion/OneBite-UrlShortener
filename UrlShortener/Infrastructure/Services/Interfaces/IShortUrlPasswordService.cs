using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IShortUrlPasswordService
    {
        Task SetPasswordAsync(ShortUrl shortUrl, string password);

        Task RemovePasswordAsync(ShortUrl shortUrl);

        bool VerifyPassword(ShortUrl shortUrl, string password);
    }
}