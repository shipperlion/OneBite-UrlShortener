using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Data;

namespace UrlShortener.Infrastructure.Repositories
{
    public class UrlClickRepository : IUrlClickRepository
    {
        private readonly AppDbContext _context;

        public UrlClickRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(UrlClick click)
        {
            await _context.UrlClicks.AddAsync(click);
        }

        public async Task<IEnumerable<UrlClick>> GetByShortUrlAsync(Guid shortUrlId)
        {
            return await _context.UrlClicks
                .Where(x => x.ShortUrlId == shortUrlId)
                .OrderByDescending(x => x.ClickedAt)
                .ToListAsync();
        }

        public async Task<int> CountByShortUrlAsync(Guid shortUrlId)
        {
            return await _context.UrlClicks
                .CountAsync(x => x.ShortUrlId == shortUrlId);
        }
    }
}
