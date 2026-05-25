namespace UrlShortener.Models.Urls
{
    public class ShortUrlCardViewModel
    {
        public Guid? Id { get; set; }

        public string ShortUrl { get; set; } = null!;
        public string? OriginalUrl { get; set; }
        public string? FaviconUrl
        {
            get
            {
                if (string.IsNullOrWhiteSpace(OriginalUrl))
                    return null;

                if (!Uri.TryCreate(OriginalUrl, UriKind.Absolute, out var uri))
                    return null;

                return $"https://www.google.com/s2/favicons?domain={uri.Host}&sz=64";
            }
        }
        public DateTime? CreatedAt { get; set; }
        public bool IsActive { get; set; }

        public bool ShowManageActions { get; set; }

        public bool IsPasswordProtected { get; set; }
    }
}
