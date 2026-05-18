namespace UrlShortener.Infrastructure.Configurations
{
    public class AppConfig
    {
        public DatabaseConfig Database { get; set; } = new();
        public string ProjectName { get; set; } = "OneBite";
    }

    public class DatabaseConfig
    {
        public ConnectionStringsConfig ConnectionStrings { get; set; } = new();
    }

    public class ConnectionStringsConfig
    {
        public string DefaultConnection {  get; set; } = string.Empty;
    }
}