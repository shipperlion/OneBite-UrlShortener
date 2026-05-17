using UrlShortener.Domain.Entities;

namespace UrlShortener.Domain.Interfaces
{
    public interface IShortUrlRepository
    {
        Task<ShortUrl?> GetByIdAsync(Guid id);
        Task<ShortUrl?> GetByShortcutAsync(string shortcut);
        Task<IEnumerable<ShortUrl>> GetAllByUserAsync(string userId);
        Task<IEnumerable<ShortUrl>> GetLatestAsync(int count);
        Task<IEnumerable<ShortUrl>> GetLatestByUserAsync(string userId, int count);
        Task AddAsync(ShortUrl shortUrl);
        Task UpdateAsync(ShortUrl shortUrl);
        Task DeleteAsync(ShortUrl shortUrl);
        Task<bool> ShortcutExistsAsync(string shortcut);
    }
}
