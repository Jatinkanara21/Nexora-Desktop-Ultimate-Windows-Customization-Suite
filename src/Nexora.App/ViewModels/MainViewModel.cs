using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using Nexora.Models;
using Nexora.Services;
namespace Nexora.ViewModels;
public sealed class MainViewModel:INotifyPropertyChanged
{
 private readonly ConfigurationService _store=new();private readonly WindowsAppearanceService _windows=new();
 private DesktopConfiguration _configuration;private string _status="Choose Quick Setup or customize the profile before applying.";
 public event PropertyChangedEventHandler? PropertyChanged;
 public MainViewModel()
 {
  _configuration=_store.Load();
  QuickSetupCommand=new RelayCommand(_=>{Configuration=new DesktopConfiguration();Apply();});
  ApplyCustomCommand=new RelayCommand(_=>Apply());
  RestoreCommand=new RelayCommand(_=>Restore());
  SaveCommand=new RelayCommand(_=>{_store.Save(Configuration);Status="Configuration saved locally.";});
 }
 public DesktopConfiguration Configuration{get=>_configuration;set{_configuration=value;Changed();}}
 public string Status{get=>_status;set{_status=value;Changed();}}
 public ICommand QuickSetupCommand{get;}public ICommand ApplyCustomCommand{get;}public ICommand RestoreCommand{get;}public ICommand SaveCommand{get;}
 private void Apply()
 {
  try{var snapshot=_windows.Capture();_store.SaveOriginal(snapshot);_windows.Apply(Configuration);_store.Save(Configuration);Status="Apple Glass settings applied. Some shell changes may need sign-out to refresh.";}
  catch(Exception ex){Status="Apply failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA setup error",MessageBoxButton.OK,MessageBoxImage.Warning);}
 }
 private void Restore()
 {
  try{var snapshot=_store.LoadOriginal();if(snapshot is null){Status="No original settings backup found. Apply a profile first.";return;}
   _windows.Restore(snapshot);Configuration=new DesktopConfiguration{ActiveProfile="Original Windows settings",DarkMode=false,ApplyGeneratedWallpaper=false};_store.Save(Configuration);
   Status="Restored the Windows settings captured before the first NEXORA apply.";
  }catch(Exception ex){Status="Restore failed: "+ex.Message;MessageBox.Show(ex.Message,"NEXORA restore error",MessageBoxButton.OK,MessageBoxImage.Error);}
 }
 private void Changed([CallerMemberName]string? name=null)=>PropertyChanged?.Invoke(this,new PropertyChangedEventArgs(name));
}
public sealed class RelayCommand(Action<object?> action):ICommand
{
 public event EventHandler? CanExecuteChanged;public bool CanExecute(object? p)=>true;public void Execute(object? p)=>action(p);
}