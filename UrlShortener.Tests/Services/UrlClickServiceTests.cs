using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Implementations;
using UrlShortener.Models.Profile;

namespace UrlShortener.Tests.Services
{
    public class ShortUrlStatisticsServiceTests
    {
        [Fact]
        public void BuildStatisticsViewModel_WithAllTime_ReturnsAllClicks()
        {
            var service = new ShortUrlStatisticsService();
            var shortUrl = CreateShortUrl();

            var clicks = new List<UrlClick>
            {
                new(shortUrl.Id, "Chrome UA", "Chrome", "Desktop"),
                new(shortUrl.Id, "Firefox UA", "Firefox", "Mobile")
            };

            var model = service.BuildStatisticsViewModel(
                shortUrl,
                clicks,
                StatisticsPeriod.AllTime);

            Assert.Equal(2, model.Clicks.Count());
        }

        [Fact]
        public void BuildStatisticsViewModel_GroupsBrowsersCorrectly()
        {
            var service = new ShortUrlStatisticsService();
            var shortUrl = CreateShortUrl();

            var clicks = new List<UrlClick>
            {
                new(shortUrl.Id, "Chrome UA", "Chrome", "Desktop"),
                new(shortUrl.Id, "Chrome UA", "Chrome", "Mobile"),
                new(shortUrl.Id, "Firefox UA", "Firefox", "Desktop")
            };

            var model = service.BuildStatisticsViewModel(
                shortUrl,
                clicks,
                StatisticsPeriod.AllTime);

            Assert.Contains(model.Browsers,
                x => x.Label == "Chrome" && x.Count == 2);

            Assert.Contains(model.Browsers,
                x => x.Label == "Firefox" && x.Count == 1);
        }

        [Fact]
        public void BuildStatisticsViewModel_GroupsDevicesCorrectly()
        {
            var service = new ShortUrlStatisticsService();
            var shortUrl = CreateShortUrl();

            var clicks = new List<UrlClick>
            {
                new(shortUrl.Id, "Chrome UA", "Chrome", "Desktop"),
                new(shortUrl.Id, "Chrome UA", "Chrome", "Desktop"),
                new(shortUrl.Id, "Safari UA", "Safari", "Mobile")
            };

            var model = service.BuildStatisticsViewModel(
                shortUrl,
                clicks,
                StatisticsPeriod.AllTime);

            Assert.Contains(model.Devices,
                x => x.Label == "Desktop" && x.Count == 2);

            Assert.Contains(model.Devices,
                x => x.Label == "Mobile" && x.Count == 1);
        }

        [Fact]
        public void BuildStatisticsViewModel_GroupsClicksByDayCorrectly()
        {
            var service = new ShortUrlStatisticsService();
            var shortUrl = CreateShortUrl();

            var clicks = new List<UrlClick>
            {
                new(shortUrl.Id, "Chrome UA", "Chrome", "Desktop"),
                new(shortUrl.Id, "Firefox UA", "Firefox", "Mobile")
            };

            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");

            var model = service.BuildStatisticsViewModel(
                shortUrl,
                clicks,
                StatisticsPeriod.AllTime);

            Assert.Contains(model.ClicksByDay,
                x => x.Label == today && x.Count == 2);
        }

        [Fact]
        public void BuildStatisticsViewModel_WithUnknownBrowser_GroupsAsUnknown()
        {
            var service = new ShortUrlStatisticsService();
            var shortUrl = CreateShortUrl();

            var click = new UrlClick(
                shortUrl.Id,
                "Unknown UA",
                browser: null!,
                deviceType: "Desktop");

            var model = service.BuildStatisticsViewModel(
                shortUrl,
                new[] { click },
                StatisticsPeriod.AllTime);

            Assert.Contains(model.Browsers,
                x => x.Label == "Unknown" && x.Count == 1);
        }

        private static ShortUrl CreateShortUrl()
        {
            return new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");
        }
    }
}