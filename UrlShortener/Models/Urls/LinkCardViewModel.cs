namespace UrlShortener.Models.Urls
{
    public class LinkCardViewModel
    {
        public string ShortLink { get; set; } = null!;
        public string? OriginalUrl { get; set; }
    }
}
