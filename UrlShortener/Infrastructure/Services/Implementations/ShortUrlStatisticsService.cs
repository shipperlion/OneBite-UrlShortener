using UrlShortener.Domain.Entities;
using UrlShortener.Infrastructure.Services.Interfaces;
using UrlShortener.Models.Profile;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class ShortUrlStatisticsService : IShortUrlStatisticsService
    {
        public ShortUrlStatisticsViewModel BuildStatisticsViewModel(
            ShortUrl shortUrl,
            IEnumerable<UrlClick> clicks,
            StatisticsPeriod period)
        {
            var filteredClicks = ApplyPeriodFilter(clicks, period).ToList();

            return new ShortUrlStatisticsViewModel
            {
                ShortUrl = shortUrl,
                Clicks = filteredClicks,
                SelectedPeriod = period,

                ClicksByDay = filteredClicks
                    .GroupBy(x => x.ClickedAt.Date)
                    .OrderBy(x => x.Key)
                    .Select(g => new ChartItemViewModel
                    {
                        Label = g.Key.ToString("yyyy-MM-dd"),
                        Count = g.Count()
                    })
                    .ToList(),

                Browsers = filteredClicks
                    .GroupBy(x => x.Browser ?? "Unknown")
                    .OrderByDescending(g => g.Count())
                    .Select(g => new ChartItemViewModel
                    {
                        Label = g.Key,
                        Count = g.Count()
                    })
                    .ToList(),

                Devices = filteredClicks
                    .GroupBy(x => x.DeviceType ?? "Unknown")
                    .OrderByDescending(g => g.Count())
                    .Select(g => new ChartItemViewModel
                    {
                        Label = g.Key,
                        Count = g.Count()
                    })
                    .ToList()
            };
        }

        private static IEnumerable<UrlClick> ApplyPeriodFilter(
            IEnumerable<UrlClick> clicks,
            StatisticsPeriod period)
        {
            var fromDate = GetStartDate(period);

            if (!fromDate.HasValue)
                return clicks;

            return clicks.Where(x => x.ClickedAt >= fromDate.Value);
        }

        private static DateTime? GetStartDate(StatisticsPeriod period)
        {
            var now = DateTime.UtcNow;

            return period switch
            {
                StatisticsPeriod.Day => now.AddDays(-1),
                StatisticsPeriod.ThreeDays => now.AddDays(-3),
                StatisticsPeriod.Week => now.AddDays(-7),
                StatisticsPeriod.Month => now.AddMonths(-1),
                StatisticsPeriod.ThreeMonths => now.AddMonths(-3),
                StatisticsPeriod.SixMonths => now.AddMonths(-6),
                StatisticsPeriod.Year => now.AddYears(-1),
                StatisticsPeriod.AllTime => null,
                _ => null
            };
        }
    }
}