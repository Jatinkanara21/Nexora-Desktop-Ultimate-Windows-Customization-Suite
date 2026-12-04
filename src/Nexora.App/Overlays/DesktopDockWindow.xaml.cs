using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Nexora.Models;
namespace Nexora.Overlays;
public partial class DesktopDockWindow : Window
{
 private readonly IList<DockShortcut> _shortcuts;
 private readonly Action? _onChanged;
 private Point _dragStart;
 public DesktopDockWindow(IList<DockShortcut>? shortcuts = null, Action? onChanged = null)
 {
  InitializeComponent();
  _shortcuts = shortcuts ?? new List<DockShortcut>();
  _onChanged = onChanged;
  Loaded += (_, _) => { Left = (SystemParameters.PrimaryScreenWidth - Width) / 2; Top = SystemParameters.PrimaryScreenHeight - Height - 70; };
  BuildDock();
 }
 private void BuildDock()
 {
  DockPanel.Children.Clear();
  AddButton("▣  Explorer", "nexora:explorer");
  AddButton("▤  Notepad", "nexora:notepad");
  AddButton("⚙  Settings", "nexora:settings");
  AddButton("🌐  Browser", "nexora:browser");
  foreach (var shortcut in _shortcuts.ToArray()) AddButton(shortcut.Name, shortcut.Target, shortcut);
 }
 private void AddButton(string title, string target, DockShortcut? custom = null)
 {
  var button = new Button
  {
   Content = title, Tag = target, DataContext = custom, Margin = new Thickness(3), Padding = new Thickness(12,9,12,9),
   Background = new SolidColorBrush(Color.FromRgb(38,59,86)), Foreground = Brushes.White, BorderThickness = new Thickness(0),
   MinWidth = 76, ToolTip = custom is null ? title : custom.Target
  };
  button.Click += Launch_Click;
  if (custom is not null)
  {
   button.AllowDrop = true;
   button.PreviewMouseLeftButtonDown += (_, e) => _dragStart = e.GetPosition(button);
   button.PreviewMouseMove += (_, e) =>
   {
    if (e.LeftButton != MouseButtonState.Pressed) return;
    var current = e.GetPosition(button);
    if (Math.Abs(current.X - _dragStart.X) < SystemParameters.MinimumHorizontalDragDistance &&
        Math.Abs(current.Y - _dragStart.Y) < SystemParameters.MinimumVerticalDragDistance) return;
    DragDrop.DoDragDrop(button, custom, DragDropEffects.Move);
   };
   button.DragOver += (_, e) =>
   {
    e.Effects = e.Data.GetDataPresent(typeof(DockShortcut)) ? DragDropEffects.Move : DragDropEffects.None;
    e.Handled = true;
   };
   button.Drop += (_, e) =>
   {
    if (e.Data.GetData(typeof(DockShortcut)) is not DockShortcut dragged || ReferenceEquals(dragged, custom)) return;
    var oldIndex = _shortcuts.IndexOf(dragged);
    var newIndex = _shortcuts.IndexOf(custom);
    if (oldIndex < 0 || newIndex < 0) return;
    _shortcuts.RemoveAt(oldIndex);
    _shortcuts.Insert(newIndex, dragged);
    _onChanged?.Invoke();
    BuildDock();
    e.Handled = true;
   };
   var menu = new ContextMenu();
   var remove = new MenuItem { Header = "Remove shortcut" };
   remove.Click += (_, _) => { _shortcuts.Remove(custom); _onChanged?.Invoke(); BuildDock(); };
   menu.Items.Add(remove);
   button.ContextMenu = menu;
  }
  DockPanel.Children.Add(button);
 }
 private void Launch_Click(object sender, RoutedEventArgs e)
 {
  if (sender is not Button button || button.Tag is not string target) return;
  try
  {
   switch (target)
   {
    case "nexora:explorer": Process.Start(new ProcessStartInfo("explorer.exe") { UseShellExecute = true }); break;
    case "nexora:notepad": Process.Start(new ProcessStartInfo("notepad.exe") { UseShellExecute = true }); break;
    case "nexora:settings": Process.Start(new ProcessStartInfo("ms-settings:") { UseShellExecute = true }); break;
    case "nexora:browser": Process.Start(new ProcessStartInfo("https://www.google.com") { UseShellExecute = true }); break;
    default:
     if (!Path.IsPathFullyQualified(target) || !File.Exists(target) || !string.Equals(Path.GetExtension(target), ".exe", StringComparison.OrdinalIgnoreCase))
      throw new InvalidOperationException("This shortcut is not a valid existing Windows application.");
     Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
     break;
   }
  }
  catch (Exception ex) { MessageBox.Show(ex.Message, "NEXORA Dock", MessageBoxButton.OK, MessageBoxImage.Warning); }
 }
}
