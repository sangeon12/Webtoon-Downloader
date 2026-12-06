using Avalonia;
using System;
using System.IO;

namespace Webtoon_Downloader;

sealed class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var browserPath = Path.Combine(
            AppContext.BaseDirectory,
            "browsers"
        );

        if (Directory.Exists(browserPath))
        {
            Environment.SetEnvironmentVariable(
                "PLAYWRIGHT_BROWSERS_PATH",
                browserPath
            );
        }

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}