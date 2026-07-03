namespace PortalCr2Scraper.Scraping;

public sealed class ScraperOptions
{
    public const string DefaultBaseUrl = "https://www.portalcr2.com.br/licitacoes/licitacoes-cm-itamarandiba";

    public string BaseUrl { get; init; } = DefaultBaseUrl;
    public string DownloadDirectory { get; init; } = Path.Combine(WorkspacePaths.RootDirectory, "downloads");
    public string OutputFile { get; init; } = Path.Combine(WorkspacePaths.RootDirectory, "licitacoes.json");
    public bool Headless { get; init; } = true;
    public bool FirstPageOnly { get; init; }
    public int DetailConcurrency { get; init; } = 3;
    public int ViewportWidth { get; init; } = 1920;
    public int ViewportHeight { get; init; } = 1080;
    public int PageLoadDelayMs { get; init; } = 3000;

    public static ScraperOptions Default { get; } = new();
}
