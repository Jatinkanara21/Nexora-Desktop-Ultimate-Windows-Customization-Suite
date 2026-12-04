using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
namespace Nexora.Overlays;
public partial class DesktopDockWindow : Window
{
 public DesktopDockWindow()
 {
  InitializeComponent();
  Loaded += (_, _) => { Left = (SystemParameters.PrimaryScreenWidth - Width) / 2; Top = SystemParameters.PrimaryScreenHeight - Height - 70; };
 }
 private void Launch_Click(object sender, RoutedEventArgs e)
 {
  if (sender is not Button button || button.Tag is not string target) return;
  try
  {
   var start = target switch
   {
    "explorer" => new ProcessStartInfo("explorer.exe"),
    "notepad" => new ProcessStartInfo("notepad.exe"),
    "settings" => new ProcessStartInfo("ms-settings:") { UseShellExecute = true },
    "browser" => new ProcessStartInfo("https://www.google.com") { UseShellExecute = true },
    _ => null
   };
   if (start is not null) Process.Start(start);
  }
  catch (Exception ex) { MessageBox.Show(ex.Message, "NEXORA Dock", MessageBoxButton.OK, MessageBoxImage.Warning); }
 }
}