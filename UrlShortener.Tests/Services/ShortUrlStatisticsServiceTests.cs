using Moq;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Services.Implementations;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Tests.Services
{
    public class UrlClickServiceTests
    {
        private readonly Mock<IDataManager> _dataManagerMock = new();
        private readonly Mock<IShortUrlRepository> _shortUrlRepositoryMock = new();
        private readonly Mock<IUrlClickRepository> _urlClickRepositoryMock = new();

        public UrlClickServiceTests()
        {
            _dataManagerMock
                .Setup(x => x.ShortUrls)
                .Returns(_shortUrlRepositoryMock.Object);

            _dataManagerMock
                .Setup(x => x.UrlClicks)
                .Returns(_urlClickRepositoryMock.Object);
        }

        [Fact]
        public async Task RegisterClickAsync_IncrementsShortUrlClickCount()
        {
            var service = CreateService();

            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            await service.RegisterClickAsync(
                shortUrl,
                "Mozilla/5.0 Chrome/120.0");

            Assert.Equal(1, shortUrl.ClickCount);
            Assert.NotNull(shortUrl.LastClickedAt);
        }

        [Fact]
        public async Task RegisterClickAsync_AddsUrlClick()
        {
            var service = CreateService();

            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            await service.RegisterClickAsync(
                shortUrl,
                "Mozilla/5.0 Chrome/120.0");

            _urlClickRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<UrlClick>()),
                Times.Once);

            _dataManagerMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Theory]
        [InlineData("Mozilla/5.0 Chrome/120.0", "Chrome")]
        [InlineData("Mozilla/5.0 Firefox/120.0", "Firefox")]
        [InlineData("Mozilla/5.0 Edg/120.0", "Edge")]
        [InlineData("Mozilla/5.0 Safari/605.1.15", "Safari")]
        [InlineData("OPR/90.0", "Opera")]
        public async Task RegisterClickAsync_DetectsBrowser(
            string userAgent,
            string expectedBrowser)
        {
            UrlClick? capturedClick = null;

            _urlClickRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<UrlClick>()))
                .Callback<UrlClick>(click => capturedClick = click)
                .Returns(Task.CompletedTask);

            var service = CreateService();

            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            await service.RegisterClickAsync(shortUrl, userAgent);

            Assert.NotNull(capturedClick);
            Assert.Equal(expectedBrowser, capturedClick!.Browser);
        }

        [Theory]
        [InlineData("Mozilla/5.0 Windows NT Chrome/120.0", "Desktop")]
        [InlineData("Mozilla/5.0 iPhone Mobile Safari/605.1.15", "Mobile")]
        [InlineData("Mozilla/5.0 Android Mobile Chrome/120.0", "Mobile")]
        [InlineData("Mozilla/5.0 iPad Safari/605.1.15", "Tablet")]
        public async Task RegisterClickAsync_DetectsDeviceType(
            string userAgent,
            string expectedDeviceType)
        {
            UrlClick? capturedClick = null;

            _urlClickRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<UrlClick>()))
                .Callback<UrlClick>(click => capturedClick = click)
                .Returns(Task.CompletedTask);

            var service = CreateService();

            var shortUrl = new ShortUrl(
                "https://example.com",
                "abc123",
                "user-id");

            await service.RegisterClickAsync(shortUrl, userAgent);

            Assert.NotNull(capturedClick);
            Assert.Equal(expectedDeviceType, capturedClick!.DeviceType);
        }

        private UrlClickService CreateService()
        {
            return new UrlClickService(_dataManagerMock.Object);
        }
    }
}