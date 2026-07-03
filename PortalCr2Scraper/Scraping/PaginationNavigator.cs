using Microsoft.Playwright;

namespace PortalCr2Scraper.Scraping;

internal sealed class PaginationNavigator(int pageLoadDelayMs)
{
    public async Task<bool> TryGoToNextPageAsync(IPage page)
    {
        var currentTableSignature = await GetTableSignature(page);
        if (string.IsNullOrWhiteSpace(currentTableSignature))
            return false;

        var clicked = await page.EvaluateAsync<bool>(@"() => {
            const isVisible = (el) => {
                const style = window.getComputedStyle(el);
                const rect = el.getBoundingClientRect();
                return style.display !== 'none'
                    && style.visibility !== 'hidden'
                    && style.pointerEvents !== 'none'
                    && Number(style.opacity || '1') > 0.35
                    && rect.width > 0
                    && rect.height > 0;
            };

            const clickableFor = (icon) =>
                icon.closest('button, a, .clickable-element, .bubble-element.Group') ?? icon;

            const numericPageItems = Array.from(document.querySelectorAll('.group-item'))
                .filter((el) => /^\d+$/.test(el.textContent.trim()) && isVisible(el))
                .map((el) => {
                    const rect = el.getBoundingClientRect();
                    const activeChild = Array.from(el.querySelectorAll('*')).find((child) => {
                        const childStyle = window.getComputedStyle(child);
                        return childStyle.color === 'rgb(255, 255, 255)'
                            || childStyle.backgroundColor === 'rgb(11, 11, 97)';
                    });

                    return {
                        el,
                        rect,
                        pageNumber: Number(el.textContent.trim()),
                        isActive: Boolean(activeChild)
                    };
                })
                .sort((a, b) => a.rect.top - b.rect.top || a.rect.left - b.rect.left);

            const currentPage = numericPageItems.find((item) => item.isActive);
            if (currentPage) {
                const nextPage = numericPageItems.find((item) => item.pageNumber === currentPage.pageNumber + 1);
                if (!nextPage) return false;

                const target = nextPage.el.querySelector('.clickable-element') ?? nextPage.el;
                target.click();
                return true;
            }

            const uniqueByPosition = new Map();
            for (const icon of document.querySelectorAll('.fa-angle-right, .fa-chevron-right, .bubble-element.Icon.fa-angle-right, .bubble-element.Icon.fa-chevron-right')) {
                const target = clickableFor(icon);
                if (!isVisible(icon) || !isVisible(target)) continue;

                const rect = target.getBoundingClientRect();
                const key = `${Math.round(rect.left)}:${Math.round(rect.top)}:${Math.round(rect.width)}:${Math.round(rect.height)}`;
                if (!uniqueByPosition.has(key)) {
                    uniqueByPosition.set(key, { target, rect });
                }
            }

            const candidates = Array.from(uniqueByPosition.values())
                .sort((a, b) => a.rect.top - b.rect.top || a.rect.left - b.rect.left);

            if (candidates.length === 0) return false;

            candidates[0].target.click();
            return true;
        }");

        if (!clicked)
            return false;

        try
        {
            await page.WaitForFunctionAsync(
                @"(previousSignature) => {
                    const rows = Array.from(document.querySelectorAll('.group-item'))
                        .map(row => row.textContent.trim())
                        .filter(text => text.includes('Detalhes') && !text.startsWith('Ordem Seq.'));

                    const signature = rows.slice(0, 5).join('|');
                    return signature && signature !== previousSignature;
                }",
                currentTableSignature,
                new() { Timeout = 10000 });
        }
        catch (TimeoutException)
        {
            return false;
        }

        await page.WaitForTimeoutAsync(pageLoadDelayMs);
        return true;
    }

    private static async Task<string> GetTableSignature(IPage page)
    {
        return await page.EvaluateAsync<string>(@"() => {
            const rows = Array.from(document.querySelectorAll('.group-item'))
                .map(row => row.textContent.trim())
                .filter(text => text.includes('Detalhes') && !text.startsWith('Ordem Seq.'));

            return rows.slice(0, 5).join('|');
        }") ?? "";
    }
}
