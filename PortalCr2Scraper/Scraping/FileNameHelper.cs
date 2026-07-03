namespace PortalCr2Scraper.Scraping;

internal static class FileNameHelper
{
    public static string Sanitize(string value)
    {
        var sanitized = string.Join("_", value.Split(Path.GetInvalidFileNameChars()));
        return string.IsNullOrWhiteSpace(sanitized) ? "sem_numero" : sanitized;
    }
}
