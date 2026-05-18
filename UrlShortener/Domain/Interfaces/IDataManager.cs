namespace UrlShortener.Domain.Interfaces
{
    public interface IDataManager
    {
        IShortUrlRepository ShortUrls { get; }
        IUrlClickRepository LinkClicks { get; }

        Task SaveChangesAsync();
    }
}
