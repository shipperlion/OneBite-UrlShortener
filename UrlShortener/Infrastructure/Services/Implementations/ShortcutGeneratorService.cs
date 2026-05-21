using System.Security.Cryptography;
using UrlShortener.Domain.Interfaces;
using UrlShortener.Infrastructure.Services.Interfaces;

namespace UrlShortener.Infrastructure.Services.Implementations
{
    public class ShortcutGeneratorService : IShortcutGeneratorService
    {
        private const string Alphabet =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

        private readonly Random _random = new();
        private readonly IShortUrlRepository _repo;

        public ShortcutGeneratorService(IShortUrlRepository repo)
        {
            _repo = repo;
        }


        public async Task<string> GenerateUniqueAsync()
        {
            const int maxAttempts = 100;

            for (int i = 0; i < maxAttempts; i++)
            {
                var code = Generate();

                if (!await _repo.ShortcutExistsAsync(code))
                    return code;
            }

            throw new Exception("Failed to generate unique shortcut");
        }

        private string Generate(int length = 8)
        {
            var chars = new char[length];

            for (int i = 0; i < length; i++)
            {
                var index = RandomNumberGenerator.GetInt32(Alphabet.Length);
                chars[i] = Alphabet[index];
            }

            return new string(chars);
        }
    }
}
