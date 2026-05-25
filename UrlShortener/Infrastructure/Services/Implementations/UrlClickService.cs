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

        public async Task RegisterClickAsync(ShortUrl shortUrl, string? userAgent)
        {
            shortUrl.RegisterClick();

            var browser = DetectBrowser(userAgent);
            var deviceType = DetectDeviceType(userAgent);

            var click = new UrlClick(
                shortUrl.Id,
                userAgent,
                browser,
                deviceType);

            await _dataManager.UrlClicks.AddAsync(click);
            await _dataManager.SaveChangesAsync();
        }

        private static string DetectBrowser(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return "Unknown";

            var value = userAgent.ToLowerInvariant();

            if (value.Contains("edg/"))
                return "Edge";

            if (value.Contains("opr/") || value.Contains("opera"))
                return "Opera";

            if (value.Contains("chrome") && !value.Contains("edg/") && !value.Contains("opr/"))
                return "Chrome";

            if (value.Contains("firefox"))
                return "Firefox";

            if (value.Contains("safari") && !value.Contains("chrome"))
                return "Safari";

            return "Other";
        }

        private static string DetectDeviceType(string? userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent))
                return "Unknown";

            var value = userAgent.ToLowerInvariant();

            if (value.Contains("mobile") ||
                value.Contains("android") ||
                value.Contains("iphone"))
            {
                return "Mobile";
            }

            if (value.Contains("ipad") ||
                value.Contains("tablet"))
            {
                return "Tablet";
            }

            return "Desktop";
        }
    }
}