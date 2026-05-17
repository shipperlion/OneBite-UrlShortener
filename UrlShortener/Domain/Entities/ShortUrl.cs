using System.Text.RegularExpressions;
using UrlShortener.Domain.Common;
using UrlShortener.Infrastructure.Identity;

namespace UrlShortener.Domain.Entities
{
    public class ShortUrl : EntityBase
    {
        public const int MaxOriginalUrlLength = 2048;
        public const int MaxShortcutLength = 20;
        public const int MinShortcutLength = 4;

        public string OriginalUrl { get; private set; } = null!;
        public string Shortcut { get; private set; } = null!;

        public bool IsActive { get; private set; }
        public DateTime? ExpiresAt { get; private set; }

        public string? UserId { get; private set; }
        public ApplicationUser? User { get; private set; }

        private ShortUrl() { }

        public ShortUrl(
            string originalUrl,
            string shortcut,
            string? userId = null,
            DateTime? expiresAt = null)
        {
            ValidateOriginalUrl(originalUrl);
            ValidateShortcut(shortcut);
            ValidateExpiration(expiresAt);

            OriginalUrl = originalUrl;
            Shortcut = shortcut;
            UserId = userId;

            ExpiresAt = expiresAt
                ?? (userId is null
                ? DateTime.UtcNow.AddDays(7)
                : null);

            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdateTimestamp();
        }

        public void Activate()
        {
            IsActive = true;
            UpdateTimestamp();
        }

        public void UpdateShortcut(string shortcut)
        {
            ValidateShortcut(shortcut);

            Shortcut = shortcut;
            UpdateTimestamp();
        }

        public void SetExpiration(DateTime? expirationDate)
        {
            ValidateExpiration(expirationDate);

            ExpiresAt = expirationDate;
            UpdateTimestamp();
        }

        public bool IsExpired()
        {
            return ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
        }

        private static void ValidateOriginalUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new ArgumentException("URL cannot be empty.");

            if (url.Length > MaxOriginalUrlLength)
                throw new ArgumentException("URL is too long.");

            if (!Uri.TryCreate(url, UriKind.Absolute, out _))
                throw new ArgumentException("Invalid URL format.");
        }

        private static void ValidateShortcut(string shortcut)
        {
            if (string.IsNullOrWhiteSpace(shortcut))
                throw new ArgumentException("Shortcut cannot be empty.");

            if(shortcut.Length < MinShortcutLength ||
               shortcut.Length > MaxShortcutLength)
                throw new ArgumentException("Invalid shortcut length.");

            if (!Regex.IsMatch(shortcut, @"^[a-zA-Z0-9_-]+$"))
                throw new ArgumentException("Shortcut contains invalid characters.");
        }

        private static void ValidateExpiration(DateTime? expirationDate)
        {
            if (expirationDate.HasValue &&
                expirationDate.Value <= DateTime.UtcNow)
                throw new ArgumentException("Expiration must be in the future.");
        }
    }
}
