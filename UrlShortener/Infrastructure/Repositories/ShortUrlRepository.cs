using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Data;

namespace UrlShortener.Infrastructure.Repositories
{
    public class ShortUrlRepository: IShortUrlRepository
    {
        private readonly AppDbContext _context;

        public ShortUrlRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ShortUrl?> GetByIdAsync(Guid id)
        {
            return await _context.ShortUrls
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ShortUrl?> GetByShortcutAsync(string shortcut)
        {
            return await _context.ShortUrls
                .FirstOrDefaultAsync(x => x.Shortcut == shortcut);
        }

        public async Task<IEnumerable<ShortUrl>> GetAllByUserAsync(string userId)
        {
            return await _context.ShortUrls
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(ShortUrl shortUrl)
        {
            await _context.ShortUrls.AddAsync(shortUrl);
        }

        public Task UpdateAsync(ShortUrl shortUrl)
        {
            _context.ShortUrls.Update(shortUrl);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(ShortUrl shortUrl)
        {
            _context.ShortUrls.Remove(shortUrl);
            return Task.CompletedTask;
        }

        public async Task<bool> ShortcutExistsAsync(string shortcut)
        {
            return await _context.ShortUrls
                .AnyAsync(x => x.Shortcut == shortcut);
        }

        public async Task<IEnumerable<ShortUrl>> GetLatestAsync(int count)
        {
            return await _context.ShortUrls
                .OrderByDescending(x => x.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShortUrl>> GetLatestByUserAsync(
            string userId,
            int count)
        {
            return await _context.ShortUrls
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<ShortUrl>> GetByUserPagedAsync(
            string userId,
            int page,
            int pageSize)
        {
            return await _context.ShortUrls
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> CountByUserAsync(string userId)
        {
            return await _context.ShortUrls
                .CountAsync(x => x.UserId == userId);
        }
    }
}
