namespace PortalCr2Scraper.Scraping;

internal static class WorkspacePaths
{
    public static string RootDirectory { get; } = FindRootDirectory();

    private static string FindRootDirectory()
    {
        foreach (var startDirectory in GetCandidateStartDirectories())
        {
            var directory = new DirectoryInfo(startDirectory);
            while (directory is not null)
            {
                if (File.Exists(Path.Combine(directory.FullName, "data_extractor.sln")))
                    return directory.FullName;

                directory = directory.Parent;
            }
        }

        return Directory.GetCurrentDirectory();
    }

    private static IEnumerable<string> GetCandidateStartDirectories()
    {
        yield return AppContext.BaseDirectory;
        yield return Directory.GetCurrentDirectory();
    }
}
