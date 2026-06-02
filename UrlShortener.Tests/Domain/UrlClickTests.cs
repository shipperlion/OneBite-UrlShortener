using UrlShortener.Domain.Entities;

namespace UrlShortener.Tests.Domain
{
    public class UrlClickTests
    {
        [Fact]
        public void Constructor_WithValidData_CreatesUrlClick()
        {
            var shortUrlId = Guid.NewGuid();

            var click = new UrlClick(
                shortUrlId,
                "Mozilla/5.0",
                "Chrome",
                "Desktop");

            Assert.Equal(shortUrlId, click.ShortUrlId);
            Assert.Equal("Mozilla/5.0", click.UserAgent);
            Assert.Equal("Chrome", click.Browser);
            Assert.Equal("Desktop", click.DeviceType);
            Assert.True(click.ClickedAt <= DateTime.UtcNow);
        }

        [Fact]
        public void Constructor_WithEmptyUserAgent_SetsUserAgentToNull()
        {
            var click = new UrlClick(
                Guid.NewGuid(),
                "",
                "Unknown",
                "Unknown");

            Assert.Null(click.UserAgent);
        }

        [Fact]
        public void Constructor_WithTooLongUserAgent_TruncatesUserAgent()
        {
            var longUserAgent = new string('a', UrlClick.MaxUserAgentLength + 100);

            var click = new UrlClick(
                Guid.NewGuid(),
                longUserAgent,
                "Other",
                "Desktop");

            Assert.NotNull(click.UserAgent);
            Assert.Equal(UrlClick.MaxUserAgentLength, click.UserAgent!.Length);
        }
    }
}