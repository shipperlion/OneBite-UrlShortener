namespace UrlShortener.Domain.Exceptions
{
    public class InvalidExpirationException : DomainException
    {
        public InvalidExpirationException(string message) : base(message) { }
    }
}
