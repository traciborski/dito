using System.Runtime.InteropServices;

namespace Dito.Windows;

internal sealed class StartupShortcut(string directory, string executable)
{
    private readonly string _path = Path.Combine(directory, "Dito.lnk");

    public bool IsEnabled => File.Exists(_path);

    public void SetEnabled(bool enabled)
    {
        if (!enabled)
        {
            File.Delete(_path);
            return;
        }

        Directory.CreateDirectory(directory);
        var type = Type.GetTypeFromProgID("WScript.Shell", throwOnError: true)!;
        dynamic shell = Activator.CreateInstance(type)!;
        try
        {
            dynamic shortcut = shell.CreateShortcut(_path);
            try
            {
                shortcut.TargetPath = executable;
                shortcut.WorkingDirectory = Path.GetDirectoryName(executable)!;
                shortcut.Save();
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

    public static StartupShortcut? ForCurrentUser()
    {
        var directory = Environment.GetFolderPath(
            Environment.SpecialFolder.Startup, Environment.SpecialFolderOption.DoNotVerify);
        var executable = Environment.ProcessPath;
        return directory.Length == 0 || executable is null
            ? null
            : new StartupShortcut(directory, executable);
    }
}
