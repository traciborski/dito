using System.Runtime.InteropServices;
using Dito.Windows;

namespace Dito.Tests;

public sealed class StartupShortcutTests
{
    [Fact]
    public async Task OptInCreatesAWindowsShortcutToTheCurrentExecutableAndOptOutRemovesIt()
    {
        var directory = Directory.CreateTempSubdirectory("Dito startup test ");
        var link = Path.Combine(directory.FullName, "Dito.lnk");
        var unrelated = Path.Combine(directory.FullName, "Other.lnk");
        try
        {
            File.WriteAllText(unrelated, "leave this alone");
            await WinFormsTest.RunAsync(() =>
            {
                var executable = Environment.ProcessPath!;
                var startup = new StartupShortcut(directory.FullName, executable);

                Assert.False(startup.IsEnabled);
                startup.SetEnabled(true);
                Assert.True(startup.IsEnabled);
                Assert.Equal(executable, ReadShortcutTarget(link));

                startup.SetEnabled(false);
                Assert.False(startup.IsEnabled);
                Assert.Equal("leave this alone", File.ReadAllText(unrelated));
                return Task.CompletedTask;
            });
        }
        finally
        {
            File.Delete(link);
            File.Delete(unrelated);
            directory.Delete();
        }
    }

    private static string ReadShortcutTarget(string path)
    {
        var type = Type.GetTypeFromProgID("WScript.Shell", throwOnError: true)!;
        dynamic shell = Activator.CreateInstance(type)!;
        try
        {
            dynamic shortcut = shell.CreateShortcut(path);
            try
            {
                return shortcut.TargetPath;
            }
            finally
            {
                Marshal.ReleaseComObject(shortcut);
            }
        }
        finally
        {
            Marshal.ReleaseComObject(shell);
        }
    }
}
