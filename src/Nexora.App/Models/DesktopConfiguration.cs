namespace Nexora.Models;
public sealed class DesktopConfiguration
{
 public int SchemaVersion { get; set; } = 1;
 public string ActiveProfile { get; set; } = "Nexora Apple Glass";
 public bool DarkMode { get; set; } = true;
 public bool CenterTaskbar { get; set; } = true;
 public bool Transparency { get; set; } = true;
 public bool ShowFileExtensions { get; set; } = true;
 public bool ShowHiddenFiles { get; set; }
 public bool OpenExplorerToThisPC { get; set; } = true;
 public bool CompactExplorerView { get; set; }
 public bool ApplyGeneratedWallpaper { get; set; } = true;
 public string AccentColor { get; set; } = "#5B9BFF";
 public string? CustomWallpaperPath { get; set; }
 public List<DockShortcut> DockShortcuts { get; set; } = [];
 public List<string> WallpaperPlaylistPaths { get; set; } = [];
 public bool WallpaperSlideshowEnabled { get; set; }
 public int WallpaperSlideshowIntervalMinutes { get; set; } = 30;
}
public sealed class WindowsSettingsSnapshot
{
 public int SchemaVersion { get; set; } = 1;
 public DateTimeOffset CapturedAt { get; set; } = DateTimeOffset.UtcNow;
 public string? WallpaperPath { get; set; }
 public List<RegistrySettingSnapshot> RegistrySettings { get; set; } = [];
}
public sealed class RegistrySettingSnapshot
{
 public string KeyPath { get; set; } = "";
 public string ValueName { get; set; } = "";
 public bool Existed { get; set; }
 public int? DwordValue { get; set; }
}