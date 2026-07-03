using Microsoft.Playwright;

namespace PortalCr2Scraper.Scraping;

internal static class DetailsUrlCollector
{
    public static async Task PopulateDetailsUrlsAsync(
        IPage listingPage,
        IBrowserContext context,
        IReadOnlyList<ListingRow> rows)
    {
        foreach (var row in rows)
        {
            var licitacao = row.ToLicitacao();
            Console.WriteLine($"Processing: [{licitacao.OrdemSequencial}] {licitacao.Modalidade} {licitacao.Numero}");

            var detailsPage = await TryOpenDetailsPageAsync(listingPage, context, row);
            if (detailsPage is null)
            {
                Console.WriteLine($"  Warning: Details button not found for {licitacao.Numero}");
                continue;
            }

            try
            {
                await detailsPage.WaitForLoadStateAsync(LoadState.NetworkIdle);
                row.DetailsUrl = detailsPage.Url;
            }
            finally
            {
                await detailsPage.CloseAsync();
            }
        }
    }

    private static async Task<IPage?> TryOpenDetailsPageAsync(
        IPage listingPage,
        IBrowserContext context,
        ListingRow row)
    {
        try
        {
            var item = listingPage.Locator(".group-item").Nth(row.GroupItemIndex);
            var detailsButton = item.Locator("button:has-text('Detalhes'), .bubble-element.Button:has-text('Detalhes'), .clickable-element:has-text('Detalhes')").Last;

            if (await detailsButton.CountAsync() == 0)
                return null;

            var newPageTask = context.WaitForPageAsync(new() { Timeout = 10000 });
            await detailsButton.ClickAsync();
            return await newPageTask;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Warning: Could not open details for {row.Numero}: {ex.Message}");
            return null;
        }
    }
}
