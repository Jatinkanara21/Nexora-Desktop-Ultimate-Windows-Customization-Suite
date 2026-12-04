using System.IO;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Microsoft.Win32;
using Nexora.Models;
using Nexora.Services;
using Nexora.Overlays;
namespace Nexora.ViewModels;
public sealed class MainViewModel:INotifyPropertyChanged
{
 private readonly ConfigurationService _store=new();
 private readonly WindowsAppearanceService _windows=new();
 private readonly ThemeEngineService _themes=new();
 private readonly BackupRestoreService _backup=new();
 private DynamicIslandWindow? _island;
 private DesktopDockWindow? _dock;
 private DesktopWidgetsWindow? _widgets;
 private readonly DispatcherTimer _wallpaperTimer;
 private int _wallpaperIndex=-1;
 private DesktopConfiguration _configuration;
 private string _status="Choose Quick Setup or select a profile.";
 private string _selectedProfile="Nexora Apple Glass";
 public event PropertyChangedEventHandler? PropertyChanged;
 public MainViewModel()
 {
  _configuration=_store.Load();
  _wallpaperTimer=new DispatcherTimer();
  _wallpaperTimer.Tick+=(_,_)=>AdvanceWallpaper();
  if(_configuration.WallpaperSlideshowEnabled&&_configuration.WallpaperPlaylistPaths.Count>1) StartWallpaperSlideshow();
  ProfileNames=_themes.BuiltInThemes.Concat(_themes.LoadCustom()).Select(t=>t.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
  _selectedProfile=ProfileNames.Contains(_configuration.ActiveProfile)?_configuration.ActiveProfile:"Nexora Apple Glass";
  QuickSetupCommand=new RelayCommand(_=>{SelectedProfile="Nexora Apple Glass";LoadSelectedProfile();Apply();});
  LoadProfileCommand=new RelayCommand(_=>LoadSelectedProfile());
  ApplyCustomCommand=new RelayCommand(_=>Apply());
  RestoreCommand=new RelayCommand(_=>Restore());
  SaveCommand=new RelayCommand(_=>{_store.Save(Configuration);Status="Configuration saved locally.";});
  ShowIslandCommand=new RelayCommand(_=>{_island ??= new DynamicIslandWindow();_island.Closed += (_,_)=>_island=null;_island.Show();_island.Activate();});
  ShowDockCommand=new RelayCommand(_=>{_dock ??= new DesktopDockWindow(Configuration.DockShortcuts,()=>_store.Save(Configuration));_dock.Closed += (_,_)=>_dock=null;_dock.Show();_dock.Activate();});
  AddDockShortcutCommand=new RelayCommand(_=>AddDockShortcut());
  ShowWidgetsCommand=new RelayCommand(_=>{_widgets ??= new DesktopWidgetsWindow();_widgets.Closed += (_,_)=>_widgets=null;_widgets.Show();_widgets.Activate();});
  ChooseWallpaperCommand=new RelayCommand(_=>ChooseWallpaper());
  AddWallpaperPlaylistCommand=new RelayCommand(_=>AddWallpaperPlaylist());
  StartWallpaperSlideshowCommand=new RelayCommand(_=>StartWallpaperSlideshow());
  StopWallpaperSlideshowCommand=new RelayCommand(_=>StopWallpaperSlideshow());
  ExportBackupCommand=new RelayCommand(_=>ExportBackup());
  ImportBackupCommand=new RelayCommand(_=>ImportBackup());
  ExportThemeCommand=new RelayCommand(_=>ExportSelectedTheme());
  ImportThemeCommand=new RelayCommand(_=>ImportTheme());
 }
 public string[] ProfileNames{get; private set;}
 public string SelectedProfile{get=>_selectedProfile;set{_selectedProfile=value;Changed();}}
 public DesktopConfiguration Configuration{get=>_configuration;set{_configuration=value;Changed();}}
 public string Status{get=>_status;set{_status=value;Changed();}}
 public ICommand QuickSetupCommand{get;} public ICommand LoadProfileCommand{get;} public ICommand ApplyCustomCommand{get;} public ICommand RestoreCommand{get;} public ICommand SaveCommand{get;}
 public ICommand ShowIslandCommand{get;} public ICommand ShowDockCommand{get;} public ICommand AddDockShortcutCommand{get;} public ICommand ShowWidgetsCommand{get;} public ICommand ChooseWallpaperCommand{get;} public ICommand AddWallpaperPlaylistCommand{get;} public ICommand StartWallpaperSlideshowCommand{get;} public ICommand StopWallpaperSlideshowCommand{get;} public ICommand ExportBackupCommand{get;} public ICommand ImportBackupCommand{get;} public ICommand ExportThemeCommand{get;} public ICommand ImportThemeCommand{get;}
 private void AddDockShortcut()
 {
  var dialog=new OpenFileDialog{Title="Add an application to the NEXORA dock",Filter="Windows applications (*.exe)|*.exe",CheckFileExists=true};
  if(dialog.ShowDialog()!=true)return;
  var target=Path.GetFullPath(dialog.FileName);
  if(!File.Exists(target)||!string.Equals(Path.GetExtension(target),".exe",StringComparison.OrdinalIgnoreCase))
  {
   Status="Choose an existing .exe application file.";
   return;
  }
  if(Configuration.DockShortcuts.Any(s=>string.Equals(s.Target,target,StringComparison.OrdinalIgnoreCase)))
  {
   Status="That application is already in your dock.";
   return;
  }
  Configuration.DockShortcuts.Add(new DockShortcut{Name=Path.GetFileNameWithoutExtension(target),Target=target});
  _store.Save(Configuration);
  _dock?.Close();
  _dock=null;
  Status="Application shortcut saved. Reopen the dock to see it.";
  Changed(nameof(Configuration));
 }
 private void AddWallpaperPlaylist()
 {
  var dialog=new OpenFileDialog{Title="Add images to wallpaper slideshow",Filter="Wallpaper images|*.png;*.jpg;*.jpeg;*.bmp",Multiselect=true,CheckFileExists=true};
  if(dialog.ShowDialog()!=true)return;
  foreach(var file in dialog.FileNames)
  {
   var path=Path.GetFullPath(file);
   if(File.Exists(path)&&!Configuration.WallpaperPlaylistPaths.Contains(path,StringComparer.OrdinalIgnoreCase))Configuration.WallpaperPlaylistPaths.Add(path);
  }
  _store.Save(Configuration);
  Status=$"Wallpaper playlist contains {Configuration.WallpaperPlaylistPaths.Count} image(s). Add at least two to start slideshow.";
  Changed(nameof(Configuration));
 }
 private void StartWallpaperSlideshow()
 {
  var valid=Configuration.WallpaperPlaylistPaths.Where(File.Exists).ToList();
  if(valid.Count<2){Status="Add at least two existing wallpaper images before starting the slideshow.";return;}
  var minutes=Math.Clamp(Configuration.WallpaperSlideshowIntervalMinutes,1,1440);
  Configuration.WallpaperSlideshowIntervalMinutes=minutes;
  Configuration.WallpaperSlideshowEnabled=true;
  _wallpaperTimer.Interval=TimeSpan.FromMinutes(minutes);
  _wallpaperIndex=-1;
  _wallpaperTimer.Start();
  AdvanceWallpaper();
  _store.Save(Configuration);
  Status=$"Wallpaper slideshow started. Images change every {minutes} minute(s).";
 }
 private void StopWallpaperSlideshow()
 {
  _wallpaperTimer.Stop();
  Configuration.WallpaperSlideshowEnabled=false;
  _store.Save(Configuration);
  Status="Wallpaper slideshow stopped.";
 }
 private void AdvanceWallpaper()
 {
  var valid=Configuration.WallpaperPlaylistPaths.Where(File.Exists).ToList();
  if(valid.Count==0){StopWallpaperSlideshow();Status="Slideshow stopped because no playlist images are available.";return;}
  _wallpaperIndex=(_wallpaperIndex+1)%valid.Count;
  try
  {
   _windows.ApplyWallpaper(valid[_wallpaperIndex]);
   Configuration.CustomWallpaperPath=valid[_wallpaperIndex];
   Configuration.ApplyGeneratedWallpaper=false;
   _store.Save(Configuration);
  }
  catch(Exception ex){Status="Wallpaper slideshow error: "+ex.Message;StopWallpaperSlideshow();}
 }
 private void ChooseWallpaper()
 {
  var dialog=new OpenFileDialog{Title="Choose desktop wallpaper",Filter="Images|*.png;*.jpg;*.jpeg;*.bmp"};
  if(dialog.ShowDialog()!=true)return;
  Configuration.CustomWallpaperPath=dialog.FileName;
  Configuration.ApplyGeneratedWallpaper=false;
  try{_windows.Apply(Configuration);_store.Save(Configuration);Status="Custom wallpaper applied and saved.";Changed(nameof(Configuration));}
  catch(Exception ex){Status="Wallpaper update failed: "+ex.Message;}
 }
 private void ExportSelectedTheme()
 {
  var theme=_themes.GetBuiltIn(SelectedProfile) ?? _themes.LoadCustom().FirstOrDefault(t=>t.Name.Equals(SelectedProfile,StringComparison.OrdinalIgnoreCase));
  if(theme is null){Status="Select a valid theme to export.";return;}
  var dialog=new SaveFileDialog{Title="Export NEXORA theme",Filter="NEXORA theme (*.json)|*.json",FileName=theme.Name.Replace(' ','-')+".json"};
  if(dialog.ShowDialog()!=true)return;
  try{_themes.Export(theme,dialog.FileName);Status="Theme exported: "+dialog.FileName;}
  catch(Exception ex){Status="Theme export failed: "+ex.Message;}
 }
 private void ImportTheme()
 {
  var dialog=new OpenFileDialog{Title="Import NEXORA theme",Filter="NEXORA theme (*.json)|*.json",CheckFileExists=true};
  if(dialog.ShowDialog()!=true)return;
  try
  {
   var theme=_themes.Import(dialog.FileName);
   _themes.SaveCustom(theme);
   ProfileNames=_themes.BuiltInThemes.Concat(_themes.LoadCustom()).Select(t=>t.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
   SelectedProfile=theme.Name;
   Status="Theme imported. Choose Load profile to review it, then Apply profile to use its supported settings.";
  }
  catch(Exception ex){Status="Theme import failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA theme import",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
 private void ExportBackup()
 {
  var dialog=new SaveFileDialog{Title="Export NEXORA backup",Filter="NEXORA backup (*.nexora)|*.nexora",FileName="Nexora-Backup-"+DateTime.Now.ToString("yyyyMMdd")+".nexora"};
  if(dialog.ShowDialog()!=true)return;
  try{var path=_backup.CreateBackup(dialog.FileName,Configuration,_store.LoadOriginal());Status="Backup exported: "+path;}
  catch(Exception ex){Status="Backup export failed: "+ex.Message;}
 }
 private void ImportBackup()
 {
  var dialog=new OpenFileDialog{Title="Import NEXORA backup",Filter="NEXORA backup (*.nexora;*.zip)|*.nexora;*.zip"};
  if(dialog.ShowDialog()!=true)return;
  try
  {
   var data=_backup.ReadBackup(dialog.FileName);
   Configuration=data.Configuration;_store.Save(Configuration);
   if(data.Original is not null)_store.SaveOriginal(data.Original);
   SelectedProfile=Configuration.ActiveProfile;
   Status="Backup imported. Settings were loaded but not applied to Windows. Choose Apply when ready.";
  }
  catch(Exception ex){Status="Backup import failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA backup error",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
 private void LoadSelectedProfile()
 {
  var theme=_themes.GetBuiltIn(SelectedProfile) ?? _themes.LoadCustom().FirstOrDefault(t=>t.Name.Equals(SelectedProfile,StringComparison.OrdinalIgnoreCase));
  if(theme is null){Status="Selected theme was not found.";return;}
  Configuration.ActiveProfile=theme.Name;
  Configuration.DarkMode=theme.DarkMode;
  Configuration.Transparency=theme.Transparency;
  Configuration.CenterTaskbar=theme.CenterTaskbar;
  Configuration.ApplyGeneratedWallpaper=theme.UseGeneratedWallpaper;
  Configuration.AccentColor=theme.Accent;
  Changed(nameof(Configuration));
  Status=$"{theme.Name} loaded. Review the selected options, then choose Apply.";
 }
 private void Apply()
 {
  try
  {
   var snapshot=_windows.Capture();_store.SaveOriginal(snapshot);
   _windows.Apply(Configuration);_store.Save(Configuration);
   Status=$"{Configuration.ActiveProfile} applied. Some shell preferences may need sign-out or Explorer refresh.";
  }
  catch(Exception ex){Status="Apply failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA setup error",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
 private void Restore()
 {
  try
  {
   var snapshot=_store.LoadOriginal();
   if(snapshot is null){Status="No original settings backup found. Apply a profile first.";return;}
   _windows.Restore(snapshot);
   Configuration=new DesktopConfiguration{ActiveProfile="Original Windows settings",DarkMode=false,ApplyGeneratedWallpaper=false};
   _store.Save(Configuration);Status="Restored the Windows settings captured before the first NEXORA apply.";
  }
  catch(Exception ex){Status="Restore failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA restore error",MessageBoxButton.OK,MessageBoxImage.Error);}
 }
 private void Changed([CallerMemberName]string? name=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
}
public sealed class RelayCommand:ICommand
{
 private readonly Action<object?> _action;
 public RelayCommand(Action<object?> action)=>_action=action;
 public event EventHandler? CanExecuteChanged;
 public bool CanExecute(object? parameter)=>true;
 public void Execute(object? parameter)=>_action(parameter);
}