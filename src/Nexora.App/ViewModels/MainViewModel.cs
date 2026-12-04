using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Nexora.Models;
using Nexora.Services;
namespace Nexora.ViewModels;
public sealed class MainViewModel:INotifyPropertyChanged
{
 private readonly ConfigurationService _store=new();
 private readonly WindowsAppearanceService _windows=new();
 private readonly ThemeEngineService _themes=new();
 private DesktopConfiguration _configuration;
 private string _status="Choose Quick Setup or select a profile.";
 private string _selectedProfile="Nexora Apple Glass";
 public event PropertyChangedEventHandler? PropertyChanged;
 public MainViewModel()
 {
  _configuration=_store.Load();
  ProfileNames=_themes.BuiltInThemes.Select(t=>t.Name).ToArray();
  _selectedProfile=ProfileNames.Contains(_configuration.ActiveProfile)?_configuration.ActiveProfile:"Nexora Apple Glass";
  QuickSetupCommand=new RelayCommand(_=>{SelectedProfile="Nexora Apple Glass";LoadSelectedProfile();Apply();});
  LoadProfileCommand=new RelayCommand(_=>LoadSelectedProfile());
  ApplyCustomCommand=new RelayCommand(_=>Apply());
  RestoreCommand=new RelayCommand(_=>Restore());
  SaveCommand=new RelayCommand(_=>{_store.Save(Configuration);Status="Configuration saved locally.";});
 }
 public string[] ProfileNames{get;}
 public string SelectedProfile{get=>_selectedProfile;set{_selectedProfile=value;Changed();}}
 public DesktopConfiguration Configuration{get=>_configuration;set{_configuration=value;Changed();}}
 public string Status{get=>_status;set{_status=value;Changed();}}
 public ICommand QuickSetupCommand{get;}public ICommand LoadProfileCommand{get;}public ICommand ApplyCustomCommand{get;}public ICommand RestoreCommand{get;}public ICommand SaveCommand{get;}
 private void LoadSelectedProfile()
 {
  var theme=_themes.GetBuiltIn(SelectedProfile);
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