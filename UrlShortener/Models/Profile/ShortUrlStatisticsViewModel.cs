using UrlShortener.Domain.Entities;

namespace UrlShortener.Models.Profile
{
    public class ShortUrlStatisticsViewModel
    {
        public ShortUrl ShortUrl { get; set; } = null!;

        public IEnumerable<UrlClick> Clicks { get; set; } = [];
        public DateTime? SelectedDate { get; set; }

        public int TotalClicks => ShortUrl.ClickCount;
        public DateTime? LastClickedAt => ShortUrl.LastClickedAt;
    }
}
