using Microsoft.EntityFrameworkCore;
using Moq;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Services.Implementations;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Models.Home;
using UrlShortener.Models.Urls;

namespace UrlShortener.Tests.Services
{
    public class ShortUrlCreationServiceTests
    {
        private readonly Mock<IDataManager> _dataManagerMock = new();
        private readonly Mock<IShortUrlRepository> _shortUrlRepositoryMock = new();
        private readonly Mock<IUrlClickRepository> _urlClickRepositoryMock = new();
        private readonly Mock<IShortcutGeneratorService> _shortcutGeneratorMock = new();

        public ShortUrlCreationServiceTests()
        {
            _dataManagerMock
                .Setup(x => x.ShortUrls)
                .Returns(_shortUrlRepositoryMock.Object);

            _dataManagerMock
                .Setup(x => x.UrlClicks)
                .Returns(_urlClickRepositoryMock.Object);
        }

        [Fact]
        public async Task CreateAsync_WithFreeAlias_CreatesShortUrl()
        {
            var service = CreateService();

            var model = new ShortUrlViewModel
            {
                OriginalUrl = "https://example.com",
                Alias = "custom1"
            };

            _shortUrlRepositoryMock
                .Setup(x => x.ShortcutExistsAsync("custom1"))
                .ReturnsAsync(false);

            var result = await service.CreateAsync(model, "user-id");

            Assert.True(result.Succeeded);
            Assert.NotNull(result.ShortUrl);
            Assert.Equal("custom1", result.ShortUrl!.Shortcut);

            _shortUrlRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ShortUrl>()),
                Times.Once);

            _dataManagerMock.Verify(
                x => x.SaveChangesAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WithTakenAlias_ReturnsFailure()
        {
            var service = CreateService();

            var model = new ShortUrlViewModel
            {
                OriginalUrl = "https://example.com",
                Alias = "taken1"
            };

            _shortUrlRepositoryMock
                .Setup(x => x.ShortcutExistsAsync("taken1"))
                .ReturnsAsync(true);

            var result = await service.CreateAsync(model, "user-id");

            Assert.False(result.Succeeded);
            Assert.Equal(
                $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                result.Field);
            Assert.Equal("This alias is already taken", result.ErrorMessage);

            _shortUrlRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<ShortUrl>()),
                Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WithoutAlias_UsesGeneratedShortcut()
        {
            var service = CreateService();

            var model = new ShortUrlViewModel
            {
                OriginalUrl = "https://example.com"
            };

            _shortcutGeneratorMock
                .Setup(x => x.GenerateUniqueAsync())
                .ReturnsAsync("gen123");

            var result = await service.CreateAsync(model, "user-id");

            Assert.True(result.Succeeded);
            Assert.NotNull(result.ShortUrl);
            Assert.Equal("gen123", result.ShortUrl!.Shortcut);
        }

        [Fact]
        public async Task CreateAsync_WithInvalidExpiration_ReturnsFailure()
        {
            var service = CreateService();

            var model = new ShortUrlViewModel
            {
                OriginalUrl = "https://example.com",
                Alias = "valid1",
                ExpiresAt = DateTime.UtcNow.AddDays(-1)
            };

            _shortUrlRepositoryMock
                .Setup(x => x.ShortcutExistsAsync("valid1"))
                .ReturnsAsync(false);

            var result = await service.CreateAsync(model, "user-id");

            Assert.False(result.Succeeded);
            Assert.Equal(
                $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.ExpiresAt)}",
                result.Field);
        }

        [Fact]
        public async Task CreateAsync_WithAliasAndDbUpdateException_ReturnsAliasTakenFailure()
        {
            var service = CreateService();

            var model = new ShortUrlViewModel
            {
                OriginalUrl = "https://example.com",
                Alias = "custom1"
            };

            _shortUrlRepositoryMock
                .Setup(x => x.ShortcutExistsAsync("custom1"))
                .ReturnsAsync(false);

            _dataManagerMock
                .Setup(x => x.SaveChangesAsync())
                .ThrowsAsync(new DbUpdateException());

            var result = await service.CreateAsync(model, "user-id");

            Assert.False(result.Succeeded);
            Assert.Equal("This alias is already taken", result.ErrorMessage);
        }

        private ShortUrlCreationService CreateService()
        {
            return new ShortUrlCreationService(
                _dataManagerMock.Object,
                _shortcutGeneratorMock.Object);
        }
    }
}