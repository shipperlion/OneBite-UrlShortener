using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Data;

namespace UrlShortener.Infrastructure.Repositories
{
    public class DataManager : IDataManager
    {
        private readonly AppDbContext _context;
        public IShortUrlRepository ShortUrls { get; }

        public DataManager(
            AppDbContext context,
            IShortUrlRepository shortUrls)
        {
            _context = context;
            ShortUrls = shortUrls;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
