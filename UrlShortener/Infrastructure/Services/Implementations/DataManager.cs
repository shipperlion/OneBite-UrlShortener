using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Data;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class DataManager : IDataManager
    {
        private readonly AppDbContext _context;
        public IShortUrlRepository ShortUrls { get; }
        public IUrlClickRepository UrlClicks { get; }

        public DataManager(
            AppDbContext context,
            IShortUrlRepository shortUrls,
            IUrlClickRepository urlClicks)
        {
            _context = context;
            ShortUrls = shortUrls;
            UrlClicks = urlClicks;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
