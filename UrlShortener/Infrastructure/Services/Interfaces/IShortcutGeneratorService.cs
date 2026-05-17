using UrlShortener.Domain.Interfaces;

namespace UrlShortener.Infrastructure.Services.Interfaces
{
    public interface IShortcutGeneratorService
    {
        public Task<string> GenerateUniqueAsync();
    }
}
