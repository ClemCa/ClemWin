using System.Diagnostics;
using WindowsTweakingFramework;
using WindowsTweakingFramework.Windows;

namespace ClemWin;

[Plugin("clemca.clemwin", Name = "ClemWin", Version = "2.0.0", Permissions = PluginPermissions.Desktop)]
public sealed class ClemWinPlugin : DesktopPlugin
{
    public override void Initialize()
    {
        var whitelist = new WhiteList();
        var windows = new Windows(whitelist, () => Applications, () => Displays);
        whitelist.OnWhitelistUpdated += () =>
        {
            if (!whitelist.WhiteListMode) { HideOverlay(); return; }
            ShowOverlay(Markers.Create(windows, whitelist), TimeSpan.FromSeconds(2));
        };

        foreach (int slot in Enumerable.Range(0, 10))
        {
            Keyboard.Hotkey(Key.Numpad0 + slot, () => windows.SaveLayout(slot), Modifiers.Win | Modifiers.Alt);
            Keyboard.Hotkey(Key.Numpad0 + slot, () => windows.RestoreLayout(slot), Modifiers.Win | Modifiers.Ctrl);
        }
        void ToggleWhitelist() => windows.WhitelistToggle(ForegroundWindow);
        Keyboard.Hotkey(Key.Enter, ToggleWhitelist, Modifiers.Ctrl | Modifiers.Shift);
        Keyboard.Hotkey(Key.Enter, ToggleWhitelist, Modifiers.Win);
        Keyboard.Hotkey(Key.Enter, windows.ClearWhitelist, Modifiers.Ctrl | Modifiers.Alt);
        Keyboard.Hotkey(Key.K, ToggleSearch, Modifiers.Win);
        Keyboard.Hotkey(Key.K, ToggleSearch, Modifiers.Win | Modifiers.Shift);
        Keyboard.Hotkey(Key.K, ToggleSearch, Modifiers.Win | Modifiers.Ctrl);
        void ToggleSearch() => TogglePalette(Search.Create(ForegroundWindow, Applications), Search.Theme);

        TrayIcon("ClemWin Window Manager", "ClemWin.logo.png", () =>
        [
            new MenuEntry("Search (Win + [Shift / Ctrl] + K)", ToggleSearch),
            new MenuEntry("Open Folder", OpenStorageFolder),
            new MenuEntry("Exit", Disable),
        ], OpenStorageFolder);
    }

    private static void OpenStorageFolder() =>
        Process.Start(new ProcessStartInfo(Storage.GetStoragePath()) { UseShellExecute = true })?.Dispose();
}
