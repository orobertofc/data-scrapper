using Microsoft.Playwright;
using PortalCr2Scraper.Models;

namespace PortalCr2Scraper.Scraping;

internal sealed class DetailsPageScraper(string downloadDirectory)
{
    public async Task PopulateDetailsAsync(IBrowserContext context, Licitacao licitacao)
    {
        if (string.IsNullOrWhiteSpace(licitacao.DetalhesUrl))
            return;

        var detailsPage = await context.NewPageAsync();
        try
        {
            await detailsPage.GotoAsync(licitacao.DetalhesUrl, new() { WaitUntil = WaitUntilState.NetworkIdle });

            licitacao.Ano = await ExtractFieldValue(detailsPage, "Ano:");
            licitacao.DataAbertura = await ExtractFieldValue(detailsPage, "Data de Abertura:");
            licitacao.HoraCertame = await ExtractFieldValue(detailsPage, "Hora do Certame:");

            await ExtractDocuments(detailsPage, licitacao);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Warning: Could not extract details for {licitacao.Numero}: {ex.Message}");
        }
        finally
        {
            await detailsPage.CloseAsync();
        }
    }

    private async Task ExtractDocuments(IPage detailsPage, Licitacao licitacao)
    {
        var downloadAllButton = await detailsPage.QuerySelectorAsync("button:has-text('Baixar Documentos')");
        if (downloadAllButton is not null)
        {
            await DownloadAllDocuments(detailsPage, downloadAllButton, licitacao);
            return;
        }

        await DownloadIndividualDocuments(detailsPage, licitacao);
    }

    private async Task DownloadAllDocuments(IPage detailsPage, IElementHandle button, Licitacao licitacao)
    {
        try
        {
            var downloadTask = detailsPage.WaitForDownloadAsync();
            await button.ClickAsync();
            var download = await downloadTask;

            var fileName = $"{FileNameHelper.Sanitize(licitacao.OrdemSequencial)}_{FileNameHelper.Sanitize(licitacao.Numero)}_docs.zip";
            var savePath = Path.Combine(downloadDirectory, fileName);
            await download.SaveAsAsync(savePath);

            licitacao.Documentos.Add(new Documento
            {
                NomeArquivo = fileName,
                Url = savePath,
                Descricao = "All documents"
            });

            Console.WriteLine($"  Downloaded: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Warning: Download failed for {licitacao.Numero}: {ex.Message}");
        }
    }

    private async Task DownloadIndividualDocuments(IPage detailsPage, Licitacao licitacao)
    {
        var docRows = await detailsPage.QuerySelectorAllAsync(".group-item");
        foreach (var docRow in docRows)
        {
            var docText = await docRow.TextContentAsync();
            if (docText?.Contains("Data de Publicação") == true)
                continue;

            var docColumns = await docRow.QuerySelectorAllAsync("> div.bubble-element.Column");
            if (docColumns.Count < 3)
                continue;

            var document = new Documento
            {
                DataPublicacao = (await docColumns[0].TextContentAsync())?.Trim() ?? "",
                Descricao = (await docColumns[1].TextContentAsync())?.Trim() ?? ""
            };

            var fileElement = await docColumns[2].QuerySelectorAsync("div[title]");
            if (fileElement is not null)
            {
                await DownloadIndividualDocument(detailsPage, fileElement, licitacao, document);
            }

            licitacao.Documentos.Add(document);
        }
    }

    private async Task DownloadIndividualDocument(
        IPage detailsPage,
        IElementHandle fileElement,
        Licitacao licitacao,
        Documento document)
    {
        try
        {
            document.NomeArquivo = await fileElement.GetAttributeAsync("title") ?? "";
            var downloadTask = detailsPage.WaitForDownloadAsync();
            await fileElement.ClickAsync();
            var download = await downloadTask;

            var safeFileName = FileNameHelper.Sanitize(
                $"{licitacao.OrdemSequencial}_{licitacao.Numero}_{document.NomeArquivo}");
            var savePath = Path.Combine(downloadDirectory, safeFileName);
            await download.SaveAsAsync(savePath);
            document.Url = savePath;

            Console.WriteLine($"  Downloaded: {document.NomeArquivo}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"  Warning: Could not download {document.NomeArquivo}: {ex.Message}");
        }
    }

    private static async Task<string> ExtractFieldValue(IPage page, string labelText)
    {
        return await page.EvaluateAsync<string>(
            "(label) => { const el = Array.from(document.querySelectorAll('strong')).find(e => e.textContent.includes(label)); return el ? el.parentElement.textContent.replace(label, '').trim() : ''; }",
            labelText) ?? "";
    }
}
