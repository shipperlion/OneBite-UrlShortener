using UrlShortener.Domain.Entities;

namespace UrlShortener.Models.Profile
{
    public class HistoryViewModel
    {
        public IEnumerable<ShortUrl> Urls { get; set; } = [];

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public bool HasPreviousPage => CurrentPage > 1;
        public bool HasNextPage => CurrentPage < TotalPages;
    }
}
