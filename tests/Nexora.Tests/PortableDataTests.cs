using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Nexora.Models;
using Nexora.Services;

namespace Nexora.Tests;

[TestClass]
[DoNotParallelize]
public sealed class PortableDataTests
{
    [TestMethod]
    public void ConfigurationAndCustomThemesUsePortableDataRoot()
    {
        var previous = Environment.GetEnvironmentVariable("NEXORA_DATA_DIR");
        var root = Path.Combine(Path.GetTempPath(), "NexoraTests", Guid.NewGuid().ToString("N"));
        try
        {
            Environment.SetEnvironmentVariable("NEXORA_DATA_DIR", root);

            var store = new ConfigurationService();
            var configuration = new DesktopConfiguration { ActiveProfile = "Portable Test Profile" };
            store.Save(configuration);

            Assert.AreEqual(Path.GetFullPath(root), store.RootPath);
            Assert.IsTrue(File.Exists(Path.Combine(root, "config.json")));
            Assert.AreEqual("Portable Test Profile", store.Load().ActiveProfile);

            var themes = new ThemeEngineService();
            themes.SaveCustom(new ThemeDefinition { Name = "Portable Test Theme", SchemaVersion = 1 });
            Assert.IsTrue(File.Exists(Path.Combine(root, "themes", "Portable Test Theme.json")));
            Assert.AreEqual("Portable Test Theme", themes.LoadCustom().Single().Name);
        }
        finally
        {
            Environment.SetEnvironmentVariable("NEXORA_DATA_DIR", previous);
            try { if (Directory.Exists(root)) Directory.Delete(root, true); } catch { }
        }
    }
}