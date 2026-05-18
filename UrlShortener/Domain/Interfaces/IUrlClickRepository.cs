using UrlShortener.Domain.Entities;

namespace UrlShortener.Domain.Interfaces
{
    public interface IUrlClickRepository
    {
        Task AddAsync(UrlClick click);

        Task<IEnumerable<UrlClick>> GetByShortUrlAsync(Guid shortUrlId);

        Task<int> CountByShortUrlAsync(Guid shortUrlId);
    }
}
