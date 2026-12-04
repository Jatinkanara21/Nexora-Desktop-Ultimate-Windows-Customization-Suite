using System.IO;
using System.Windows;

namespace Nexora;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        // Portable builds keep all Nexora data beside the executable.
        var executableName = Path.GetFileName(Environment.ProcessPath ?? string.Empty);
        if (executableName.Equals("NexoraOS-Portable.exe", StringComparison.OrdinalIgnoreCase))
        {
            var portableData = Path.Combine(AppContext.BaseDirectory, "PortableData");
            Environment.SetEnvironmentVariable("NEXORA_DATA_DIR", portableData);
        }

        base.OnStartup(e);
        var window = new MainWindow();
        MainWindow = window;
        window.Show();
    }
}