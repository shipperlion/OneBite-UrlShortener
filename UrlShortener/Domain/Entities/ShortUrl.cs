using System.Text.RegularExpressions;
using UrlShortener.Domain.Common;
using UrlShortener.Infrastructure.Identity;
using UrlShortener.Domain.Exceptions;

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
        public int ClickCount { get; private set; }
        public DateTime? LastClickedAt { get; private set; }

        public string? PasswordHash { get; private set; }
        public bool HasPassword =>
            !string.IsNullOrWhiteSpace(PasswordHash);

        private ShortUrl() { }

        public ShortUrl(
            string originalUrl,
            string shortcut,
            string? userId = null,
            DateTime? expiresAt = null)
        {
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

        private static void ValidateShortcut(string shortcut)
        {
            if (string.IsNullOrWhiteSpace(shortcut))
                throw new InvalidShortcutException("Shortcut cannot be empty.");

            if (shortcut.Length < MinShortcutLength ||
               shortcut.Length > MaxShortcutLength)
                throw new InvalidShortcutException("Invalid shortcut length.");

            if (!Regex.IsMatch(shortcut, @"^[a-zA-Z0-9_-]+$"))
                throw new InvalidShortcutException("Shortcut contains invalid characters.");
        }

        private static void ValidateExpiration(DateTime? expirationDate)
        {
            if (expirationDate.HasValue &&
                expirationDate.Value <= DateTime.UtcNow)
                throw new InvalidExpirationException("Expiration must be in the future.");
        }

        public void RegisterClick()
        {
            ClickCount++;
            LastClickedAt = DateTime.UtcNow;
            UpdateTimestamp();
        }

        public void SetPasswordHash(string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Password hash cannot be empty.");

            PasswordHash = passwordHash;
            UpdateTimestamp();
        }

        public void RemovePassword()
        {
            PasswordHash = null;
            UpdateTimestamp();
        }
    }
}
