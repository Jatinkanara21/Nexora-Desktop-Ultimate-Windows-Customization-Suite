namespace Nexora.Models;
public sealed class DockShortcut
{
 public string Id { get; set; } = Guid.NewGuid().ToString("N");
 public string Name { get; set; } = "Application";
 public string Target { get; set; } = "";
}