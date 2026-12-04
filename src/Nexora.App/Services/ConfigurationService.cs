using System.IO;
using System.Text.Json;
using Nexora.Models;
namespace Nexora.Services;
public sealed class ConfigurationService
{
 private readonly JsonSerializerOptions _json=new(){WriteIndented=true};
 public string RootPath{get;}=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"NexoraOS");
 private string ConfigPath=>Path.Combine(RootPath,"config.json");
 private string BackupPath=>Path.Combine(RootPath,"backups","original-windows.json");
 public DesktopConfiguration Load()
 {
  Directory.CreateDirectory(RootPath);
  if(!File.Exists(ConfigPath))return new DesktopConfiguration();
  try{return JsonSerializer.Deserialize<DesktopConfiguration>(File.ReadAllText(ConfigPath),_json)??new();}
  catch{File.Copy(ConfigPath,ConfigPath+".corrupt-"+DateTime.Now.ToString("yyyyMMdd-HHmmss"),true);return new();}
 }
 public void Save(DesktopConfiguration c)
 {
  Directory.CreateDirectory(RootPath);var temp=ConfigPath+".tmp";
  File.WriteAllText(temp,JsonSerializer.Serialize(c,_json));File.Move(temp,ConfigPath,true);
 }
 public void SaveOriginal(WindowsSettingsSnapshot s)
 {
  Directory.CreateDirectory(Path.GetDirectoryName(BackupPath)!);
  if(!File.Exists(BackupPath))File.WriteAllText(BackupPath,JsonSerializer.Serialize(s,_json));
 }
 public WindowsSettingsSnapshot? LoadOriginal()=>File.Exists(BackupPath)?JsonSerializer.Deserialize<WindowsSettingsSnapshot>(File.ReadAllText(BackupPath),_json):null;
}