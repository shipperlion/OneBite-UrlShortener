using UrlShortener.Domain.Entities;

namespace UrlShortener.Models.Profile
{
    public class ShortUrlStatisticsViewModel
    {
        public ShortUrl ShortUrl { get; set; } = null!;

        public IEnumerable<UrlClick> Clicks { get; set; } = [];
        public StatisticsPeriod SelectedPeriod { get; set; } = StatisticsPeriod.AllTime;

        public int TotalClicks => ShortUrl.ClickCount;
        public DateTime? LastClickedAt => ShortUrl.LastClickedAt;
        public List<ChartItemViewModel> ClicksByDay { get; set; } = [];

        public List<ChartItemViewModel> Browsers { get; set; } = [];

        public List<ChartItemViewModel> Devices { get; set; } = [];
    }
}
