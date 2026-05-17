using UrlShortener.Domain.Entities;
using UrlShortener.Models.Urls;

namespace UrlShortener.Models.Home
{
    public class HomeViewModel
    {
        public CreateShortUrlViewModel CreateUrl { get; set; } = new();

        public IEnumerable<ShortUrl> LatestUrls { get; set; }
            = Enumerable.Empty<ShortUrl>();
    }
}
