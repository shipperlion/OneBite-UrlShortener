using UrlShortener.Domain.Entities;
using UrlShortener.Models.Urls;

namespace UrlShortener.Models.Home
{
    public class HomeViewModel
    {
        public ShortUrlViewModel CreateUrl { get; set; } = new();

        public IEnumerable<ShortUrl> LatestUrls { get; set; }
            = Enumerable.Empty<ShortUrl>();

        public ShortUrl? LastCreatedUrl { get; set; }
    }
}
