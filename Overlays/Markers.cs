using WindowsTweakingFramework.Drawing;

namespace ClemWin;

internal static class Markers
{
    internal static Action<DrawContext, int, int> Create(Windows windows, WhiteList whitelist)
    {
        List<(Bounds Bounds, bool Included)> visible = [];
        foreach (var (window, bounds) in windows.Snapshot())
        {
            if (!visible.Any(other => bounds.IntersectsWith(other.Bounds)))
                visible.Add((bounds, whitelist.InWhitelist(window)));
        }
        var names = whitelist.GetWhitelist().Select(w => $"[{w.ProcessName}] {w.Title}").DefaultIfEmpty("Empty").ToArray();
        return (area, left, top) =>
        {
            foreach (var (bounds, included) in visible)
            {
                if (bounds.Screen.Name != area.Monitor.Id) continue;
                var space = bounds.ToDesktop();
                float x = (space.X + space.Width - left) / area.Scale - 65;
                float y = (space.Y + space.Height - top) / area.Scale - 65;
                area.Ellipse(x, y, 50, 50, included ? Colors.White : Colors.Black);
            }
            if (!area.Monitor.IsMain) return;
            float width = Math.Min(540, area.Width - 48);
            int rows = Math.Min(names.Length, Math.Max(1, (int)((area.Height - 160) / 32)));
            float height = 88 + 32 * rows, right = area.Width - 32;
            float start = Math.Max(16, area.Height - height - 160);
            area.Rectangle(right - width, start, width, height,
                Gradient.Linear(new(8, 51, 69), new(54, 0, 0)), cornerRadius: 20);
            area.Text("Whitelist", new(right - width + 16, start + 8, width - 32, 32),
                20, Colors.White, new(Weight: 700), Alignment.Right);
            for (int i = 0; i < rows; i++)
                area.Text(names[i], new(right - width + 16, start + 42 + i * 32, width - 32, 32),
                    17, Colors.White, alignment: Alignment.Right);
            area.Text("Ctrl + Shift + Enter to toggle, Ctrl + Alt + Enter to clear",
                new(right - width + 16, start + height - 40, width - 32, 30),
                14, Colors.White, new(Italic: true), Alignment.Right);
        };
    }
}
