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
 private const string Personalize=@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";
 private const string ExplorerAdvanced=@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced";
 private const uint SetWallpaper=0x0014,UpdateIni=0x01,SendChange=0x02;
 [DllImport("user32.dll",CharSet=CharSet.Unicode,SetLastError=true)]
 private static extern bool SystemParametersInfo(uint action,uint param,string? value,uint flags);
 public WindowsSettingsSnapshot Capture()
 {
  var s=new WindowsSettingsSnapshot{WallpaperPath=ReadString(@"Control Panel\Desktop","WallPaper")};
  s.RegistrySettings.Add(CaptureDword(Personalize,"AppsUseLightTheme"));
  s.RegistrySettings.Add(CaptureDword(Personalize,"SystemUsesLightTheme"));
  s.RegistrySettings.Add(CaptureDword(Personalize,"EnableTransparency"));
  s.RegistrySettings.Add(CaptureDword(ExplorerAdvanced,"TaskbarAl"));
  s.RegistrySettings.Add(CaptureDword(ExplorerAdvanced,"HideFileExt"));
  s.RegistrySettings.Add(CaptureDword(ExplorerAdvanced,"Hidden"));
  s.RegistrySettings.Add(CaptureDword(ExplorerAdvanced,"LaunchTo"));
  s.RegistrySettings.Add(CaptureDword(ExplorerAdvanced,"UseCompactMode"));return s;
 }
 public void Apply(DesktopConfiguration c)
 {
  SetDword(Personalize,"AppsUseLightTheme",c.DarkMode?0:1);
  SetDword(Personalize,"SystemUsesLightTheme",c.DarkMode?0:1);
  SetDword(Personalize,"EnableTransparency",c.Transparency?1:0);
  SetDword(ExplorerAdvanced,"TaskbarAl",c.CenterTaskbar?1:0);
  SetDword(ExplorerAdvanced,"HideFileExt",c.ShowFileExtensions?0:1);
  SetDword(ExplorerAdvanced,"Hidden",c.ShowHiddenFiles?1:2);
  SetDword(ExplorerAdvanced,"LaunchTo",c.OpenExplorerToThisPC?1:2);
  SetDword(ExplorerAdvanced,"UseCompactMode",c.CompactExplorerView?1:0);
  var wallpaper = !string.IsNullOrWhiteSpace(c.CustomWallpaperPath) && File.Exists(c.CustomWallpaperPath) ? c.CustomWallpaperPath : c.ApplyGeneratedWallpaper ? CreateWallpaper() : null;
  if(wallpaper is not null && !SystemParametersInfo(SetWallpaper,0,wallpaper,UpdateIni|SendChange))
   throw new InvalidOperationException("Windows did not accept the wallpaper update.");
 }
 public void ApplyWallpaper(string path)
 {
  if(!Path.IsPathFullyQualified(path)||!File.Exists(path))throw new FileNotFoundException("Wallpaper image was not found.",path);
  if(!SystemParametersInfo(SetWallpaper,0,path,UpdateIni|SendChange))throw new InvalidOperationException("Windows did not accept the wallpaper update.");
 }
 public void Restore(WindowsSettingsSnapshot s)
 {
  foreach(var item in s.RegistrySettings)
  {
   using var key=Registry.CurrentUser.CreateSubKey(item.KeyPath,true);if(key is null)continue;
   if(item.Existed&&item.DwordValue.HasValue)key.SetValue(item.ValueName,item.DwordValue.Value,RegistryValueKind.DWord);
   else key.DeleteValue(item.ValueName,false);
  }
  if(!string.IsNullOrWhiteSpace(s.WallpaperPath))SystemParametersInfo(SetWallpaper,0,s.WallpaperPath,UpdateIni|SendChange);
 }
 private static RegistrySettingSnapshot CaptureDword(string path,string name)
 {
  using var key=Registry.CurrentUser.OpenSubKey(path);var value=key?.GetValue(name);
  var exists=value is int&&key?.GetValueKind(name)==RegistryValueKind.DWord;
  return new RegistrySettingSnapshot{KeyPath=path,ValueName=name,Existed=exists,DwordValue=exists?(int)value!:null};
 }
 private static string? ReadString(string path,string name){using var k=Registry.CurrentUser.OpenSubKey(path);return k?.GetValue(name) as string;}
 private static void SetDword(string path,string name,int value)
 {
  using var k=Registry.CurrentUser.CreateSubKey(path,true)??throw new InvalidOperationException("Could not open current-user personalization settings.");
  k.SetValue(name,value,RegistryValueKind.DWord);
 }
 private static string CreateWallpaper()
 {
  var dataRoot=Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");
  var root=string.IsNullOrWhiteSpace(dataRoot)?Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NexoraOS"):Path.GetFullPath(dataRoot);
  var folder=Path.Combine(root,"wallpapers");
  Directory.CreateDirectory(folder);var file=Path.Combine(folder,"nexora-apple-glass.png");if(File.Exists(file))return file;
  const int w=2560,h=1440;var visual=new DrawingVisual();
  using(var dc=visual.RenderOpen())
  {
   dc.DrawRectangle(new LinearGradientBrush(Color.FromRgb(4,10,25),Color.FromRgb(18,68,132),35),null,new Rect(0,0,w,h));
   var glow=new RadialGradientBrush();glow.GradientStops.Add(new GradientStop(Color.FromArgb(150,90,155,255),0));glow.GradientStops.Add(new GradientStop(Color.FromArgb(0,20,75,170),1));
   dc.DrawEllipse(glow,null,new Point(1650,620),850,440);
   var orb=new LinearGradientBrush(Color.FromArgb(95,120,185,255),Color.FromArgb(0,25,55,110),45);
   dc.DrawEllipse(orb,new Pen(new SolidColorBrush(Color.FromArgb(45,210,230,255)),3),new Point(720,520),390,390);
  }
  var bmp=new RenderTargetBitmap(w,h,96,96,PixelFormats.Pbgra32);bmp.Render(visual);
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(bmp));using var stream=File.Create(file);enc.Save(stream);return file;
 }
}