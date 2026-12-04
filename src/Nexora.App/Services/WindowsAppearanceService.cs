using System.IO;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Nexora.Models;

namespace Nexora.Services;

public sealed class WindowsAppearanceService
{
    private const string Personalize = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
    private const string ExplorerAdvanced = @"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
    private const uint SetWallpaper = 0x0014;
    private const uint UpdateIni = 0x01;
    private const uint SendChange = 0x02;
    private static readonly IntPtr HwndBroadcast = new(0xffff);
    private const uint WmSettingChange = 0x001A;
    private const uint SmtoAbortIfHung = 0x0002;

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SystemParametersInfo(uint action, uint param, string? value, uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "SendMessageTimeoutW")]
    private static extern IntPtr SendMessageTimeout(
        IntPtr hWnd, uint message, IntPtr wParam, string lParam,
        uint flags, uint timeout, out IntPtr result);

    public WindowsSettingsSnapshot Capture()
    {
        var snapshot = new WindowsSettingsSnapshot
        {
            WallpaperPath = ReadString(@"Control Panel\Desktop", "WallPaper")
        };

        snapshot.RegistrySettings.Add(CaptureDword(Personalize, "AppsUseLightTheme"));
        snapshot.RegistrySettings.Add(CaptureDword(Personalize, "SystemUsesLightTheme"));
        snapshot.RegistrySettings.Add(CaptureDword(Personalize, "EnableTransparency"));
        snapshot.RegistrySettings.Add(CaptureDword(ExplorerAdvanced, "TaskbarAl"));
        snapshot.RegistrySettings.Add(CaptureDword(ExplorerAdvanced, "HideFileExt"));
        snapshot.RegistrySettings.Add(CaptureDword(ExplorerAdvanced, "Hidden"));
        snapshot.RegistrySettings.Add(CaptureDword(ExplorerAdvanced, "LaunchTo"));
        snapshot.RegistrySettings.Add(CaptureDword(ExplorerAdvanced, "UseCompactMode"));
        return snapshot;
    }

    public void Apply(DesktopConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration);

        // Persist and verify the per-user registry values before notifying Windows.
        SetDword(Personalize, "AppsUseLightTheme", configuration.DarkMode ? 0 : 1);
        SetDword(Personalize, "SystemUsesLightTheme", configuration.DarkMode ? 0 : 1);
        SetDword(Personalize, "EnableTransparency", configuration.Transparency ? 1 : 0);
        SetDword(ExplorerAdvanced, "TaskbarAl", configuration.CenterTaskbar ? 1 : 0);
        SetDword(ExplorerAdvanced, "HideFileExt", configuration.ShowFileExtensions ? 0 : 1);
        SetDword(ExplorerAdvanced, "Hidden", configuration.ShowHiddenFiles ? 1 : 2);
        SetDword(ExplorerAdvanced, "LaunchTo", configuration.OpenExplorerToThisPC ? 1 : 2);
        SetDword(ExplorerAdvanced, "UseCompactMode", configuration.CompactExplorerView ? 1 : 0);

        string? wallpaper = null;
        if (!string.IsNullOrWhiteSpace(configuration.CustomWallpaperPath) &&
            File.Exists(configuration.CustomWallpaperPath))
        {
            wallpaper = Path.GetFullPath(configuration.CustomWallpaperPath);
        }
        else if (configuration.ApplyGeneratedWallpaper)
        {
            wallpaper = CreateWallpaper();
        }

        if (wallpaper is not null)
            ApplyWallpaper(wallpaper);

        // Registry writes alone do not reliably refresh the Windows shell.
        BroadcastSettingChange(Personalize);
        BroadcastSettingChange(ExplorerAdvanced);
        BroadcastSettingChange("ImmersiveColorSet");
    }

    public void ApplyWallpaper(string path)
    {
        if (!Path.IsPathFullyQualified(path) || !File.Exists(path))
            throw new FileNotFoundException("Wallpaper image was not found.", path);

        if (!SystemParametersInfo(SetWallpaper, 0, path, UpdateIni | SendChange))
        {
            var error = Marshal.GetLastWin32Error();
            throw new InvalidOperationException($"Windows did not accept the wallpaper update (Win32 error {error}).");
        }
    }

    public void Restore(WindowsSettingsSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        foreach (var item in snapshot.RegistrySettings)
        {
            using var key = Registry.CurrentUser.CreateSubKey(item.KeyPath, writable: true)
                ?? throw new InvalidOperationException($"Could not open current-user registry key: {item.KeyPath}");

            if (item.Existed && item.DwordValue.HasValue)
                key.SetValue(item.ValueName, item.DwordValue.Value, RegistryValueKind.DWord);
            else
                key.DeleteValue(item.ValueName, throwOnMissingValue: false);
        }

        if (!string.IsNullOrWhiteSpace(snapshot.WallpaperPath) && File.Exists(snapshot.WallpaperPath))
            ApplyWallpaper(snapshot.WallpaperPath);

        BroadcastSettingChange(Personalize);
        BroadcastSettingChange(ExplorerAdvanced);
        BroadcastSettingChange("ImmersiveColorSet");
    }

    private static void BroadcastSettingChange(string section)
    {
        _ = SendMessageTimeout(
            HwndBroadcast,
            WmSettingChange,
            IntPtr.Zero,
            section,
            SmtoAbortIfHung,
            3000,
            out _);
    }

    private static RegistrySettingSnapshot CaptureDword(string path, string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(path);
        var value = key?.GetValue(name);
        var exists = value is int && key?.GetValueKind(name) == RegistryValueKind.DWord;

        return new RegistrySettingSnapshot
        {
            KeyPath = path,
            ValueName = name,
            Existed = exists,
            DwordValue = exists ? (int)value! : null
        };
    }

    private static string? ReadString(string path, string name)
    {
        using var key = Registry.CurrentUser.OpenSubKey(path);
        return key?.GetValue(name) as string;
    }

    private static void SetDword(string path, string name, int value)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(path, writable: true)
            ?? throw new InvalidOperationException($"Could not open current-user registry key: {path}"))
        {
            key.SetValue(name, value, RegistryValueKind.DWord);
            key.Flush();
        }

        using var verifyKey = Registry.CurrentUser.OpenSubKey(path);
        var actual = verifyKey?.GetValue(name);
        if (actual is not int actualValue || actualValue != value ||
            verifyKey?.GetValueKind(name) != RegistryValueKind.DWord)
        {
            throw new InvalidOperationException(
                $"Windows did not save {name}. Expected DWORD {value}; actual value: {actual ?? "missing"}.");
        }
    }

    private static string CreateWallpaper()
    {
        var dataRoot = Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");
        var root = string.IsNullOrWhiteSpace(dataRoot)
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NexoraOS")
            : Path.GetFullPath(dataRoot);

        var folder = Path.Combine(root, "wallpapers");
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "nexora-apple-glass.png");
        if (File.Exists(file))
            return file;

        const int width = 2560;
        const int height = 1440;
        var visual = new DrawingVisual();
        using (var dc = visual.RenderOpen())
        {
            dc.DrawRectangle(
                new LinearGradientBrush(Color.FromRgb(4, 10, 25), Color.FromRgb(18, 68, 132), 35),
                null,
                new Rect(0, 0, width, height));

            var glow = new RadialGradientBrush();
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(150, 90, 155, 255), 0));
            glow.GradientStops.Add(new GradientStop(Color.FromArgb(0, 20, 75, 170), 1));
            dc.DrawEllipse(glow, null, new Point(1650, 620), 850, 440);

            var orb = new LinearGradientBrush(
                Color.FromArgb(95, 120, 185, 255),
                Color.FromArgb(0, 25, 55, 110),
                45);
            dc.DrawEllipse(
                orb,
                new Pen(new SolidColorBrush(Color.FromArgb(45, 210, 230, 255)), 3),
                new Point(720, 520),
                390,
                390);
        }

        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var stream = File.Create(file);
        encoder.Save(stream);
        return file;
    }
}
