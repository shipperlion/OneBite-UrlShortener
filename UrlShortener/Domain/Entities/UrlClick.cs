using UrlShortener.Domain.Common;

namespace UrlShortener.Domain.Entities
{
    public class UrlClick : EntityBase
    {
        public Guid ShortUrlId { get; private set; }
        public ShortUrl ShortUrl { get; private set; } = null!;

        public DateTime ClickedAt { get; private set; }

        private UrlClick() { }

        public UrlClick(
            Guid shortUrlId)
        {
            ShortUrlId = shortUrlId;
            ClickedAt = DateTime.UtcNow;
        }
    }
}
