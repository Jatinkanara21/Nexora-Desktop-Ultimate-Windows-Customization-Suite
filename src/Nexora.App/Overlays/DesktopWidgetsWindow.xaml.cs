using System.Windows;
using System.Windows.Threading;
namespace Nexora.Overlays;
public partial class DesktopWidgetsWindow : Window
{
 private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
 private readonly DateTime _started = DateTime.Now - TimeSpan.FromMilliseconds(Environment.TickCount64);
 public DesktopWidgetsWindow()
 {
  InitializeComponent();
  Loaded += (_, _) => { Left = SystemParameters.PrimaryScreenWidth - Width - 24; Top = 110; UpdateWidgets(); _timer.Start(); };
  Closed += (_, _) => _timer.Stop();
  _timer.Tick += (_, _) => UpdateWidgets();
 }
 private void UpdateWidgets()
 {
  var now = DateTime.Now;
  ClockText.Text = now.ToString("HH:mm:ss");
  DateText.Text = now.ToString("dddd, dd MMMM yyyy");
  SystemText.Text = $"{Environment.OSVersion} • {Environment.ProcessorCount} logical processors";
  var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
  UptimeText.Text = $"Uptime: {(int)uptime.TotalDays}d {uptime.Hours}h {uptime.Minutes}m";
 }
}