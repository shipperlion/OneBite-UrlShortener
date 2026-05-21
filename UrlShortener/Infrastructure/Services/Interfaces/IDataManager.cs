using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IDataManager
    {
        IShortUrlRepository ShortUrls { get; }
        IUrlClickRepository UrlClicks { get; }

        Task SaveChangesAsync();
    }
}
