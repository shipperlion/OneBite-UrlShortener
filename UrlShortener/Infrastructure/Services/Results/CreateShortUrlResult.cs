using UrlShortener.Domain.Entities;

namespace UrlShortener.Infrastructure.Services.Results
{
    public class CreateShortUrlResult
    {
        public bool Succeeded { get; init; }

        public ShortUrl? ShortUrl { get; init; }

        public string? Field { get; init; }

        public string? ErrorMessage { get; init; }

        public static CreateShortUrlResult Success(ShortUrl shortUrl)
            => new()
            {
                Succeeded = true,
                ShortUrl = shortUrl
            };

        public static CreateShortUrlResult Failure(string field, string message)
            => new()
            {
                Succeeded = false,
                Field = field,
                ErrorMessage = message
            };
    }
}