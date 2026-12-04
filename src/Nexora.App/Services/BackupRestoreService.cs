using System.IO;
using System.IO.Compression;
using System.Text.Json;
using Nexora.Models;
namespace Nexora.Services;
public sealed class BackupRestoreService
{
 private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
 private readonly string _root = GetDataRoot();
 private static string GetDataRoot(){var path=Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");return string.IsNullOrWhiteSpace(path)?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"NexoraOS"):Path.GetFullPath(path);}
 public string CreateBackup(string destinationPath, DesktopConfiguration configuration, WindowsSettingsSnapshot? original)
 {
  if (string.IsNullOrWhiteSpace(destinationPath)) throw new ArgumentException("Choose a backup file path.", nameof(destinationPath));
  var folder = Path.Combine(Path.GetTempPath(), "NexoraBackup-" + Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(folder);
  try
  {
   File.WriteAllText(Path.Combine(folder, "configuration.json"), JsonSerializer.Serialize(configuration, JsonOptions));
   if (original is not null) File.WriteAllText(Path.Combine(folder, "original-windows-settings.json"), JsonSerializer.Serialize(original, JsonOptions));
   File.WriteAllText(Path.Combine(folder, "backup-info.json"), JsonSerializer.Serialize(new { Product = "NEXORA OS", SchemaVersion = 1, CreatedAt = DateTimeOffset.UtcNow }, JsonOptions));
   var full = Path.GetFullPath(destinationPath);
   Directory.CreateDirectory(Path.GetDirectoryName(full)!);
   if (File.Exists(full)) File.Delete(full);
   ZipFile.CreateFromDirectory(folder, full, CompressionLevel.Optimal, false);
   return full;
  }
  finally { try { Directory.Delete(folder, true); } catch { } }
 }
 public (DesktopConfiguration Configuration, WindowsSettingsSnapshot? Original) ReadBackup(string archivePath)
 {
  if (!File.Exists(archivePath)) throw new FileNotFoundException("Backup archive was not found.", archivePath);
  var temp = Path.Combine(Path.GetTempPath(), "NexoraRestore-" + Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(temp);
  try
  {
   using (var archive = ZipFile.OpenRead(archivePath))
   {
    foreach (var entry in archive.Entries)
    {
     var name = entry.FullName.Replace('\\', '/');
     if (name.StartsWith('/') || name.Split('/').Any(part => part == "..")) throw new InvalidDataException("Backup contains an unsafe file path.");
    }
    archive.ExtractToDirectory(temp);
   }
   var configPath = Path.Combine(temp, "configuration.json");
   if (!File.Exists(configPath)) throw new InvalidDataException("This is not a valid NEXORA backup.");
   var config = JsonSerializer.Deserialize<DesktopConfiguration>(File.ReadAllText(configPath)) ?? throw new InvalidDataException("Configuration data is empty.");
   if (config.SchemaVersion != 1) throw new InvalidDataException("This backup version is not supported.");
   var originalPath = Path.Combine(temp, "original-windows-settings.json");
   var original = File.Exists(originalPath) ? JsonSerializer.Deserialize<WindowsSettingsSnapshot>(File.ReadAllText(originalPath)) : null;
   return (config, original);
  }
  finally { try { Directory.Delete(temp, true); } catch { } }
 }
}