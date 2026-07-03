using System.Text.Json;
using Microsoft.Playwright;

namespace PortalCr2Scraper.Scraping;

internal static class ListingPageExtractor
{
    public static async Task<IReadOnlyList<ListingRow>> ExtractRowsAsync(IPage page)
    {
        var jsonRows = await page.EvaluateAsync<string>(@"() => {
            const results = [];
            const items = Array.from(document.querySelectorAll('.group-item'));

            items.forEach((item, groupItemIndex) => {
                const elements = Array.from(item.querySelectorAll('.bubble-element'))
                    .filter(el => el.textContent.trim() !== '' &&
                                  Array.from(el.children).every(c => !c.classList.contains('bubble-element')));
                const values = elements.map(el => el.textContent.trim());

                if (values.includes('Detalhes')) {
                    const lastDetalhes = values.lastIndexOf('Detalhes');
                    if (lastDetalhes >= 8) {
                        const rowValues = values.slice(lastDetalhes - 8, lastDetalhes + 1);
                        if (rowValues[0].includes('Ordem Seq.')) return;

                        results.push({
                            groupItemIndex,
                            ordem: rowValues[0],
                            modalidade: rowValues[1],
                            numero: rowValues[2],
                            objeto: rowValues[3],
                            data_pub: rowValues[4],
                            valor_est: rowValues[5],
                            valor_hom: rowValues[6],
                            situacao: rowValues[7]
                        });
                    }
                }
            });

            return JSON.stringify(results);
        }");

        return JsonSerializer.Deserialize<List<ListingRow>>(jsonRows) ?? [];
    }
}
