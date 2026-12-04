using System.Windows;
using System.Windows.Threading;
namespace Nexora.Overlays;
public partial class DynamicIslandWindow : Window
{
 private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
 public DynamicIslandWindow()
 {
  InitializeComponent();
  Loaded += (_, _) => { Left = (SystemParameters.PrimaryScreenWidth - Width) / 2; Top = 12; UpdateClock(); _timer.Start(); };
  Closed += (_, _) => _timer.Stop();
  _timer.Tick += (_, _) => UpdateClock();
 }
 private void UpdateClock()
 {
  var now = DateTime.Now;
  TimeText.Text = now.ToString("HH:mm");
  DateText.Text = now.ToString("dddd, dd MMMM");
 }
}