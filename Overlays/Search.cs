using System.Diagnostics;
using WindowsTweakingFramework;
using WindowsTweakingFramework.Drawing;
using WindowsTweakingFramework.Windows;

namespace ClemWin;

internal static class Search
{
    internal static readonly PaletteTheme Theme = PaletteTheme.Default.Unstyled()
        .Backdrop(new(0, 0, 0, 128))
        .SearchBox(.4f, .2f, Gradient.Linear(Colors.Black, new(54, 0, 0), 5), new("Arial"), 48, radius: .3f)
        .Logo(typeof(Search).Assembly.GetManifestResourceStream("ClemWin.logo.png")!, .25f)
        .Results(Gradient.Linear(new(8, 51, 69), new(54, 0, 0), -20), new("Arial", 700), 21, 30, gap: .1f)
        .TextColors(Colors.White, new(255, 221, 87), new Color(255, 255, 255, 70))
        with { Title = "ClemWin", TabToConfirm = true };

    internal static string ProcessName(ApplicationWindow window) =>
        Path.GetFileNameWithoutExtension(window.Executable) ?? window.ProcessId.ToString();

    internal static Func<string, IReadOnlyList<MenuEntry>> Create(nint foreground, IReadOnlyList<ApplicationWindow> windows)
    {
        // Topmost windows can precede the active one. Fall back to Z order for shell surfaces.
        if (!windows.Any(w => w.Handle == foreground))
            foreground = windows.FirstOrDefault()?.Handle ?? 0;
        var candidates = windows.Select(window =>
        {
            string path = window.Executable ?? "";
            string name = Path.GetFileNameWithoutExtension(path);
            if (name.Length == 0) name = window.ProcessId.ToString();
            var entry = new MenuEntry($"[{name}] {window.Title}", "Switch", () => window.Activate())
                { Id = window.Handle.ToString() };
            return (entry, name, window.Title, path, active: window.Handle == foreground);
        }).ToArray();
        var products = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        return query =>
        {
            if (query.Length == 0)
                return candidates.OrderBy(c => c.active).Select(c => c.entry).ToArray();
            return candidates.Select(c =>
            {
                int score = 5 * Searcher.ScoreSearch(c.name, query) + 4 * Searcher.ScoreSearch(c.Title, query)
                    + 3 * Searcher.ScoreSearch(Product(c.path), query) + Searcher.ScoreSearch(c.path, query);
                return (c.entry, score: c.active ? score / 2 : score);
            }).Where(c => c.score > 0).OrderByDescending(c => c.score).Select(c => c.entry).ToArray();
        };

        string Product(string path)
        {
            if (products.TryGetValue(path, out var product)) return product;
            try { product = path.Length == 0 ? "" : FileVersionInfo.GetVersionInfo(path).ProductName ?? ""; }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.ComponentModel.Win32Exception)
            { product = ""; }
            return products[path] = product;
        }
    }
}
