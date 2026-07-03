using System.Text.Encodings.Web;
using System.Text.Json;
using PortalCr2Scraper.Scraping;

Console.WriteLine("Starting Portal CR2 Scraper...");

var firstPageOnly = args.Contains("--first-page");
var options = new ScraperOptions { FirstPageOnly = firstPageOnly };
Console.WriteLine($"Downloads: {options.DownloadDirectory}");
Console.WriteLine($"Output: {options.OutputFile}");
if (firstPageOnly)
    Console.WriteLine("Mode: First page only (test)");

var scraper = new PortalCr2Scraper.Scraping.PortalCr2Scraper(options);
var licitacoes = await scraper.ScrapeAsync();

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

var json = JsonSerializer.Serialize(licitacoes, jsonOptions);
await File.WriteAllTextAsync(options.OutputFile, json);

Console.WriteLine($"\nScraping completed. {licitacoes.Count} licitações found.");
