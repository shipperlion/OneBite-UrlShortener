using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class UrlClickService : IUrlClickService
    {
        private readonly IDataManager _dataManager;

        public UrlClickService(IDataManager dataManager)
        {
            _dataManager = dataManager;
        }

        public async Task RegisterClickAsync(ShortUrl shortUrl)
        {
            shortUrl.RegisterClick();

            var click = new UrlClick(shortUrl.Id);

            await _dataManager.UrlClicks.AddAsync(click);
            await _dataManager.SaveChangesAsync();
        }
    }
}