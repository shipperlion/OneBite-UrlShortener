using Microsoft.AspNetCore.Identity;
using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class ShortUrlPasswordService : IShortUrlPasswordService
    {
        private readonly IPasswordHasher<ShortUrl> _passwordHasher;
        private readonly IDataManager _dataManager;

        public ShortUrlPasswordService(
            IPasswordHasher<ShortUrl> passwordHasher,
            IDataManager dataManager)
        {
            _passwordHasher = passwordHasher;
            _dataManager = dataManager;
        }

        public async Task SetPasswordAsync(ShortUrl shortUrl, string password)
        {
            var passwordHash = _passwordHasher.HashPassword(shortUrl, password);

            shortUrl.SetPasswordHash(passwordHash);

            await _dataManager.SaveChangesAsync();
        }

        public async Task RemovePasswordAsync(ShortUrl shortUrl)
        {
            shortUrl.RemovePassword();

            await _dataManager.SaveChangesAsync();
        }

        public bool VerifyPassword(ShortUrl shortUrl, string password)
        {
            if (string.IsNullOrWhiteSpace(shortUrl.PasswordHash))
                return false;

            var result = _passwordHasher.VerifyHashedPassword(
                shortUrl,
                shortUrl.PasswordHash,
                password);

            return result != PasswordVerificationResult.Failed;
        }
    }
}