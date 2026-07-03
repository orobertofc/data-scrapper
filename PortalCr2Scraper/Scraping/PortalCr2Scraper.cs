using Microsoft.Playwright;
using PortalCr2Scraper.Models;

namespace PortalCr2Scraper.Scraping;

public sealed class PortalCr2Scraper(ScraperOptions options)
{
    private readonly DetailsPageScraper _detailsPageScraper = new(options.DownloadDirectory);
    private readonly PaginationNavigator _paginationNavigator = new(options.PageLoadDelayMs);

    public async Task<IReadOnlyList<Licitacao>> ScrapeAsync()
    {
        Directory.CreateDirectory(options.DownloadDirectory);

        using var playwright = await Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new() { Headless = options.Headless });
        var context = await browser.NewContextAsync(new()
        {
            AcceptDownloads = true,
            ViewportSize = new() { Width = options.ViewportWidth, Height = options.ViewportHeight }
        });

        var listingPage = await context.NewPageAsync();
        await listingPage.GotoAsync(options.BaseUrl);
        await listingPage.WaitForSelectorAsync("text=Ordem Seq.");

        var licitacoes = new List<Licitacao>();
        var pageNumber = 1;

        while (true)
        {
            Console.WriteLine($"\n--- Page {pageNumber} ---");

            var rows = await ListingPageExtractor.ExtractRowsAsync(listingPage);
            Console.WriteLine($"Found {rows.Count} items on page {pageNumber}.");

            await DetailsUrlCollector.PopulateDetailsUrlsAsync(listingPage, context, rows);

            var pageItems = rows.Select(row => row.ToLicitacao()).ToList();
            await PopulateDetailsInParallel(context, pageItems);
            licitacoes.AddRange(pageItems);

            if (options.FirstPageOnly)
            {
                Console.WriteLine("\nFirstPageOnly mode: skipping pagination.");
                break;
            }

            if (!await _paginationNavigator.TryGoToNextPageAsync(listingPage))
                break;

            pageNumber++;
        }

        Console.WriteLine($"\nVisited {pageNumber} page(s).");

        Console.WriteLine("\nExtracting zip files...");
        ZipExtractor.ProcessAllZips(options.DownloadDirectory);

        foreach (var licitacao in licitacoes)
        {
            foreach (var doc in licitacao.Documentos.Where(d => d.NomeArquivo.EndsWith(".zip")))
            {
                var folderName = Path.GetFileNameWithoutExtension(doc.NomeArquivo);
                var extractedFiles = ZipExtractor.GetExtractedFiles(options.DownloadDirectory, folderName);
                if (extractedFiles.Count > 0)
                {
                    doc.ArquivosExtraidos = extractedFiles;
                    doc.Url = Path.Combine(options.DownloadDirectory, folderName);
                }
            }
        }

        return licitacoes;
    }

    private async Task PopulateDetailsInParallel(IBrowserContext context, IReadOnlyList<Licitacao> licitacoes)
    {
        await Parallel.ForEachAsync(
            licitacoes,
            new ParallelOptions { MaxDegreeOfParallelism = options.DetailConcurrency },
            async (licitacao, _) => await _detailsPageScraper.PopulateDetailsAsync(context, licitacao));
    }
}
