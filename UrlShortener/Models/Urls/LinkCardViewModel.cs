namespace UrlShortener.Models.Urls
{
    public class LinkCardViewModel
    {
        public Guid? Id { get; set; }

        public string ShortLink { get; set; } = null!;
        public string? OriginalUrl { get; set; }

        public DateTime? CreatedAt { get; set; }
        public bool? IsActive { get; set; }

        public bool ShowManageActions { get; set; }
    }
}
