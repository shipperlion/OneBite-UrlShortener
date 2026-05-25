using UrlShortener.Domain.Common;

namespace UrlShortener.Domain.Entities
{
    public class UrlClick : EntityBase
    {
        public const int MaxUserAgentLength = 500;
        public const int MaxBrowserLength = 50;
        public const int MaxDeviceTypeLength = 50;

        public Guid ShortUrlId { get; private set; }
        public ShortUrl ShortUrl { get; private set; } = null!;

        public DateTime ClickedAt { get; private set; }

        public string? UserAgent { get; private set; }
        public string? Browser { get; private set; } = null!;
        public string? DeviceType { get; private set; } = null!;

        private UrlClick() { }

        public UrlClick(
            Guid shortUrlId,
            string? userAgent,
            string browser,
            string deviceType)
        {
            ShortUrlId = shortUrlId;
            ClickedAt = DateTime.UtcNow;

            UserAgent = string.IsNullOrWhiteSpace(userAgent)
                ? null
                : userAgent.Length > MaxUserAgentLength
                    ? userAgent[..MaxUserAgentLength]
                    : userAgent;

            Browser = browser;
            DeviceType = deviceType;
        }
    }
}
