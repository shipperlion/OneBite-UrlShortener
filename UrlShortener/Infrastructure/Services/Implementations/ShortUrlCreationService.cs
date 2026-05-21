using Microsoft.EntityFrameworkCore;
using UrlShortener.Domain.Entities;
using UrlShortener.Domain.Exceptions;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Infrastructure.Services.Results;
using UrlShortener.Models.Home;
using UrlShortener.Models.Urls;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class ShortUrlCreationService : IShortUrlCreationService
    {
        private readonly IDataManager _dataManager;
        private readonly IShortcutGeneratorService _shortcutGenerator;

        public ShortUrlCreationService(
            IDataManager dataManager,
            IShortcutGeneratorService shortcutGenerator)
        {
            _dataManager = dataManager;
            _shortcutGenerator = shortcutGenerator;
        }

        public async Task<CreateShortUrlResult> CreateAsync(
            ShortUrlViewModel model,
            string? userId)
        {
            if (!string.IsNullOrWhiteSpace(model.Alias) &&
                await _dataManager.ShortUrls.ShortcutExistsAsync(model.Alias))
            {
                return CreateShortUrlResult.Failure(
                    $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                    "This alias is already taken");
            }

            const int maxRetries = 10;

            for (int i = 0; i < maxRetries; i++)
            {
                try
                {
                    var shortcut = string.IsNullOrWhiteSpace(model.Alias)
                        ? await _shortcutGenerator.GenerateUniqueAsync()
                        : model.Alias;

                    var shortUrl = new ShortUrl(
                        model.OriginalUrl,
                        shortcut,
                        userId,
                        model.ExpiresAt);

                    await _dataManager.ShortUrls.AddAsync(shortUrl);
                    await _dataManager.SaveChangesAsync();

                    return CreateShortUrlResult.Success(shortUrl);
                }
                catch (DbUpdateException)
                {
                    if (!string.IsNullOrWhiteSpace(model.Alias))
                    {
                        return CreateShortUrlResult.Failure(
                            $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                            "This alias is already taken");
                    }
                }
                catch (InvalidExpirationException ex)
                {
                    return CreateShortUrlResult.Failure(
                        $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.ExpiresAt)}",
                        ex.Message);
                }
                catch (InvalidShortcutException ex)
                {
                    return CreateShortUrlResult.Failure(
                        $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                        ex.Message);
                }
            }

            return CreateShortUrlResult.Failure(
                $"{nameof(HomeViewModel.CreateUrl)}.{nameof(model.Alias)}",
                "Could not generate unique short link. Try again.");
        }
    }
}