using UrlShortener.Domain.Entities;
using UrlShortener.Models.Profile;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IShortUrlStatisticsService
    {
        ShortUrlStatisticsViewModel BuildStatisticsViewModel(
            ShortUrl shortUrl,
            IEnumerable<UrlClick> clicks,
            StatisticsPeriod period);
    }
}