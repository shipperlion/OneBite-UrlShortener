namespace UrlShortener.Domain.Exceptions
{
    public class InvalidShortcutException : DomainException
    {
        public InvalidShortcutException(string message) : base(message) { }
    }
}
