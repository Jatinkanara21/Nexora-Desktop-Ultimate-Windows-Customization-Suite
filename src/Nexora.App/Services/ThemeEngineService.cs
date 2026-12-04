using System.IO;
using System.Text.Json;
using Nexora.Models;
namespace Nexora.Services;
public sealed class ThemeEngineService
{
 private readonly JsonSerializerOptions _json=new(){WriteIndented=true,PropertyNameCaseInsensitive=true};
 private readonly string _folder=Path.Combine(GetDataRoot(),"themes");
 private static string GetDataRoot(){var path=Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");return string.IsNullOrWhiteSpace(path)?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),"NexoraOS"):Path.GetFullPath(path);}
 public IReadOnlyList<ThemeDefinition> BuiltInThemes { get; } =
 [
  new(){Name="Nexora Apple Glass",Description="Midnight glass with a blue accent.",Background="#0C111B",Surface="#17243A",Accent="#5B9BFF",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="iPhone 17 Pro",Description="Deep black surfaces and titanium blue.",Background="#080A0F",Surface="#171B24",Accent="#8AA9D6",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="macOS Sequoia",Description="Dark desktop with calm blue surfaces.",Background="#111827",Surface="#1D2A3B",Accent="#6EA8FE",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="macOS Sonoma",Description="Soft midnight gradient and violet accent.",Background="#151020",Surface="#261D38",Accent="#B49AFF",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="Liquid Glass",Description="Cool translucent surfaces.",Background="#0B1825",Surface="#20364B",Accent="#78D7F5",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="AMOLED Black",Description="Near-black interface for OLED displays.",Background="#000000",Surface="#0A0A0A",Accent="#4C9AFF",DarkMode=true,Transparency=false,CenterTaskbar=true,UseGeneratedWallpaper=false},
  new(){Name="Minimal White",Description="Bright, clean Windows appearance.",Background="#F4F6FA",Surface="#FFFFFF",Accent="#2878D0",Foreground="#182235",DarkMode=false,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=false},
  new(){Name="Cyberpunk",Description="Neon cyan and violet on deep black.",Background="#090713",Surface="#1B1230",Accent="#00E5FF",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=true},
  new(){Name="Windows 11 Fluent",Description="A familiar Windows-inspired blue theme.",Background="#101820",Surface="#1A2A3A",Accent="#0078D4",DarkMode=true,Transparency=true,CenterTaskbar=true,UseGeneratedWallpaper=false}
 ];
 public ThemeEngineService(){Directory.CreateDirectory(_folder);}
 public ThemeDefinition? GetBuiltIn(string name)=>BuiltInThemes.FirstOrDefault(x=>x.Name.Equals(name,StringComparison.OrdinalIgnoreCase));
 public void SaveCustom(ThemeDefinition theme)
 {
  if(theme.SchemaVersion!=1)throw new InvalidOperationException("Unsupported theme schema version.");
  var safe=new string(theme.Name.Where(c=>char.IsLetterOrDigit(c)||c is ' ' or '-' or '_').ToArray()).Trim();
  if(string.IsNullOrWhiteSpace(safe))throw new InvalidOperationException("Theme name is required.");
  var path=Path.Combine(_folder,safe+".json");
  File.WriteAllText(path,JsonSerializer.Serialize(theme,_json));
 }
 public IReadOnlyList<ThemeDefinition> LoadCustom()
 {
  Directory.CreateDirectory(_folder);var result=new List<ThemeDefinition>();
  foreach(var path in Directory.EnumerateFiles(_folder,"*.json"))
   try{var item=JsonSerializer.Deserialize<ThemeDefinition>(File.ReadAllText(path),_json);if(item?.SchemaVersion==1)result.Add(item);}catch{}
  return result;
 }
 public void Export(ThemeDefinition theme,string destination)=>File.WriteAllText(destination,JsonSerializer.Serialize(theme,_json));
 public ThemeDefinition Import(string source)
 {
  var item=JsonSerializer.Deserialize<ThemeDefinition>(File.ReadAllText(source),_json)??throw new InvalidDataException("Invalid theme file.");
  if(item.SchemaVersion!=1||string.IsNullOrWhiteSpace(item.Name))throw new InvalidDataException("Unsupported or incomplete theme.");
  return item;
 }
}