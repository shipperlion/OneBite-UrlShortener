using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IUrlClickService
    {
        Task RegisterClickAsync(ShortUrl shortUrl, string? userAgent);
    }
}