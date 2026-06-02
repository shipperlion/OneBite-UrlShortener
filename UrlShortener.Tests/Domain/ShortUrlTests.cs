using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;

namespace UrlShortener.Tests.Domain
{
    public class ShortUrlTests
    {
        [Fact]
        public void Constructor_WithValidData_CreatesActiveShortUrl()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            Assert.Equal("https://example.com", shortUrl.OriginalUrl);
            Assert.Equal("abc123", shortUrl.Shortcut);
            Assert.Equal("user-id", shortUrl.UserId);
            Assert.True(shortUrl.IsActive);
            Assert.Equal(0, shortUrl.ClickCount);
        }

        [Fact]
        public void Constructor_WithEmptyShortcut_ThrowsInvalidShortcutException()
        {
            Assert.Throws<InvalidShortcutException>(() =>
                new ShortUrl("https://example.com", ""));
        }

        [Fact]
        public void Constructor_WithTooShortShortcut_ThrowsInvalidShortcutException()
        {
            Assert.Throws<InvalidShortcutException>(() =>
                new ShortUrl("https://example.com", "abc"));
        }

        [Fact]
        public void Constructor_WithInvalidShortcutCharacters_ThrowsInvalidShortcutException()
        {
            Assert.Throws<InvalidShortcutException>(() =>
                new ShortUrl("https://example.com", "abc!123"));
        }

        [Fact]
        public void Constructor_WithPastExpiration_ThrowsInvalidExpirationException()
        {
            Assert.Throws<InvalidExpirationException>(() =>
                new ShortUrl(
                    "https://example.com",
                    "abc123",
                    "user-id",
                    DateTime.UtcNow.AddDays(-1)));
        }

        [Fact]
        public void Constructor_ForGuestUser_SetsDefaultExpiration()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123");

            Assert.NotNull(shortUrl.ExpiresAt);
            Assert.True(shortUrl.ExpiresAt > DateTime.UtcNow);
        }

        [Fact]
        public void Constructor_ForAuthenticatedUser_DoesNotSetDefaultExpiration()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            Assert.Null(shortUrl.ExpiresAt);
        }

        [Fact]
        public void Deactivate_SetsIsActiveToFalse()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            shortUrl.Deactivate();

            Assert.False(shortUrl.IsActive);
        }

        [Fact]
        public void Activate_SetsIsActiveToTrue()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            shortUrl.Deactivate();
            shortUrl.Activate();

            Assert.True(shortUrl.IsActive);
        }

        [Fact]
        public void RegisterClick_IncrementsClickCountAndSetsLastClickedAt()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            shortUrl.RegisterClick();

            Assert.Equal(1, shortUrl.ClickCount);
            Assert.NotNull(shortUrl.LastClickedAt);
        }

        [Fact]
        public void SetPasswordHash_WithValidHash_SetsPasswordHash()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            shortUrl.SetPasswordHash("hashed-password");

            Assert.Equal("hashed-password", shortUrl.PasswordHash);
            Assert.True(shortUrl.HasPassword);
        }

        [Fact]
        public void SetPasswordHash_WithEmptyHash_ThrowsArgumentException()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            Assert.Throws<ArgumentException>(() =>
                shortUrl.SetPasswordHash(""));
        }

        [Fact]
        public void RemovePassword_ClearsPasswordHash()
        {
            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            shortUrl.SetPasswordHash("hashed-password");
            shortUrl.RemovePassword();

            Assert.Null(shortUrl.PasswordHash);
            Assert.False(shortUrl.HasPassword);
        }
    }
}