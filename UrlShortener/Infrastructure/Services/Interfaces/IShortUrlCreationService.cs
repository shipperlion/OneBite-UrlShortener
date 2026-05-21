using UrlShortener.Infrastructure.Services.Results;
using UrlShortener.Models.Urls;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IShortUrlCreationService
    {
        Task<CreateShortUrlResult> CreateAsync(
            ShortUrlViewModel model,
            string? userId);
    }
}