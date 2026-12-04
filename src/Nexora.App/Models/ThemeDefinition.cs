namespace Nexora.Models;
public sealed class ThemeDefinition
{
 public int SchemaVersion { get; set; } = 1;
 public string Name { get; set; } = "Nexora Apple Glass";
 public string Description { get; set; } = "";
 public string Background { get; set; } = "#0C111B";
 public string Surface { get; set; } = "#17243A";
 public string Accent { get; set; } = "#5B9BFF";
 public string Foreground { get; set; } = "#F3F7FF";
 public bool DarkMode { get; set; } = true;
 public bool Transparency { get; set; } = true;
 public bool CenterTaskbar { get; set; } = true;
 public bool UseGeneratedWallpaper { get; set; } = true;
}