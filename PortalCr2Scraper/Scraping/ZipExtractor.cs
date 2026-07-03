using System.IO.Compression;
using System.Net;

namespace PortalCr2Scraper.Scraping;

internal static class ZipExtractor
{
    private static readonly HashSet<string> ProcessedZips = new(StringComparer.OrdinalIgnoreCase);

    public static void ProcessAllZips(string downloadDirectory)
    {
        var zipFiles = Directory.GetFiles(downloadDirectory, "*.zip");
        foreach (var zipPath in zipFiles)
        {
            if (!ProcessedZips.Add(zipPath))
                continue;

            var fileName = Path.GetFileNameWithoutExtension(zipPath);
            var extractDir = Path.Combine(downloadDirectory, fileName);

            try
            {
                Console.WriteLine($"  Extracting: {Path.GetFileName(zipPath)}");
                ZipFile.ExtractToDirectory(zipPath, extractDir, overwriteFiles: true);
                File.Delete(zipPath);
                Console.WriteLine($"  Extracted to: {fileName}/");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  Warning: Failed to extract {Path.GetFileName(zipPath)}: {ex.Message}");
            }
        }
    }

    public static List<string> GetExtractedFiles(string downloadDirectory, string licitacaoId)
    {
        var folder = Path.Combine(downloadDirectory, licitacaoId);
        if (!Directory.Exists(folder))
            return [];

        return Directory.GetFiles(folder, "*", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(downloadDirectory, f))
            .Select(f => WebUtility.UrlDecode(f) ?? f)
            .ToList();
    }
}
