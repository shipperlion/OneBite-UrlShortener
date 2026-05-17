namespace UrlShortener.Domain.Interfaces
{
    public interface IDataManager
    {
        IShortUrlRepository ShortUrls { get; }

        Task SaveChangesAsync();
    }
}
