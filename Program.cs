using MorningSavers.Forms;
using MorningSavers.Services;
using MorningSavers.Utilities;

namespace MorningSavers;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        if (args.Contains("--layout-test", StringComparer.OrdinalIgnoreCase))
        {
            Environment.Exit(LayoutTestRunner.Run());
            return;
        }

        StartupLogger.Log("Program started");

        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, args) =>
        {
            StartupLogger.LogException("Application.ThreadException", args.Exception);
            ShowStartupFailure(args.Exception);
        };
        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            if (args.ExceptionObject is Exception exception)
            {
                StartupLogger.LogException("AppDomain.CurrentDomain.UnhandledException", exception);
                ShowStartupFailure(exception);
            }
            else
            {
                StartupLogger.Log($"AppDomain.CurrentDomain.UnhandledException: {args.ExceptionObject}");
            }
        };

        try
        {
            StartupLogger.Log("ApplicationConfiguration.Initialize started");
            ApplicationConfiguration.Initialize();
            StartupLogger.Log("ApplicationConfiguration.Initialize completed");

            StartupLogger.Log("DataService creation started");
            var dataService = new DataService();
            dataService.Initialize();
            StartupLogger.Log("DataService.Initialize completed");

            var settings = dataService.Settings;
            if (!settings.StartupPromptAnswered)
            {
                StartupLogger.Log("Startup auto-start prompt displayed");
                var result = MessageBox.Show(
                    "Start automatically when Windows starts?",
                    "Morning SAVERS",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                settings.StartWithWindows = result == DialogResult.Yes;
                settings.StartupPromptAnswered = true;
                StartupService.SetStartWithWindows(settings.StartWithWindows);
                dataService.SaveSettings();
                StartupLogger.Log($"Startup auto-start prompt answered: {settings.StartWithWindows}");
            }

            StartupLogger.Log("MainForm creation started");
            var mainForm = new MainForm(dataService);
            StartupLogger.Log("Application.Run starting");
            Application.Run(mainForm);
            StartupLogger.Log("Application.Run exited normally");
        }
        catch (Exception exception)
        {
            StartupLogger.LogException("Fatal startup exception", exception);
            ShowStartupFailure(exception);
        }
    }

    private static void ShowStartupFailure(Exception exception)
    {
        try
        {
            MessageBox.Show(
                $"{exception}{Environment.NewLine}{Environment.NewLine}Log file:{Environment.NewLine}{StartupLogger.LogFilePath}",
                "Morning SAVERS startup failed",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        catch
        {
            // If MessageBox itself is unavailable, the startup.log still contains the failure.
        }
    }
}
