using System.IO;
using System.Text.Json;
using Nexora.Models;

namespace Nexora.Services;

public sealed class ConfigurationService
{
    private readonly JsonSerializerOptions _json = new() { WriteIndented = true };

    public string RootPath
    {
        get
        {
            var overridePath = Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");
            return string.IsNullOrWhiteSpace(overridePath)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NexoraOS")
                : Path.GetFullPath(overridePath);
        }
    }

    private string ConfigPath => Path.Combine(RootPath, "config.json");
    private string BackupPath => Path.Combine(RootPath, "backups", "original-windows.json");

    public DesktopConfiguration Load()
    {
        Directory.CreateDirectory(RootPath);
        if (!File.Exists(ConfigPath)) return new DesktopConfiguration();
        try { return JsonSerializer.Deserialize<DesktopConfiguration>(File.ReadAllText(ConfigPath), _json) ?? new(); }
        catch
        {
            File.Copy(ConfigPath, ConfigPath + ".corrupt-" + DateTime.Now.ToString("yyyyMMdd-HHmmss"), true);
            return new();
        }
    }

    public void Save(DesktopConfiguration c)
    {
        Directory.CreateDirectory(RootPath);
        var temp = ConfigPath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(c, _json));
        File.Move(temp, ConfigPath, true);
    }

    public void SaveOriginal(WindowsSettingsSnapshot s)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(BackupPath)!);
        WindowsSettingsSnapshot target;
        if (File.Exists(BackupPath))
        {
            try { target = JsonSerializer.Deserialize<WindowsSettingsSnapshot>(File.ReadAllText(BackupPath), _json) ?? s; }
            catch { target = s; }
            foreach (var item in s.RegistrySettings)
                if (!target.RegistrySettings.Any(x => x.KeyPath.Equals(item.KeyPath, StringComparison.OrdinalIgnoreCase) && x.ValueName.Equals(item.ValueName, StringComparison.OrdinalIgnoreCase)))
                    target.RegistrySettings.Add(item);
            if (string.IsNullOrWhiteSpace(target.WallpaperPath)) target.WallpaperPath = s.WallpaperPath;
        }
        else target = s;
        File.WriteAllText(BackupPath, JsonSerializer.Serialize(target, _json));
    }

    public WindowsSettingsSnapshot? LoadOriginal() =>
        File.Exists(BackupPath) ? JsonSerializer.Deserialize<WindowsSettingsSnapshot>(File.ReadAllText(BackupPath), _json) : null;
}