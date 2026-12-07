using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace hyxutil;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        DispatcherUnhandledException += OnDispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        TaskScheduler.UnobservedTaskException += (_, args) =>
        {
            WriteLog("Unobserved task exception", args.Exception);
            args.SetObserved();
        };

        base.OnStartup(e);

        try
        {
            var window = new MainWindow();
            MainWindow = window;
            window.Show();
        }
        catch (Exception ex)
        {
            WriteLog("Fatal application startup exception", ex);
            MessageBox.Show(
                "hyxutil could not start.\n\n" + ex +
                "\n\nA diagnostic log was saved to:\n" + GetLogPath(),
                "hyxutil - Startup Failure",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(-1);
        }
    }

    private void OnDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        WriteLog("Unhandled UI exception", e.Exception);
        MessageBox.Show(
            "An unexpected error occurred:\n\n" + e.Exception.Message +
            "\n\nFull details were saved to:\n" + GetLogPath(),
            "hyxutil - Unexpected Error",
            MessageBoxButton.OK,
            MessageBoxImage.Error);
        e.Handled = true;
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            WriteLog("Unhandled process exception", ex);
        else
            WriteLog("Unhandled process exception", new Exception(e.ExceptionObject?.ToString()));
    }

    internal static string GetLogPath()
    {
        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "hyxutil", "Logs");
        Directory.CreateDirectory(folder);
        return Path.Combine(folder, "startup.log");
    }

    internal static void WriteLog(string heading, Exception ex)
    {
        try
        {
            File.AppendAllText(
                GetLogPath(),
                $"[{DateTimeOffset.Now:O}] {heading}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch { }
    }
}
