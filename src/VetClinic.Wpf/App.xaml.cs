using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace VetClinic.Wpf;

public partial class App : Application
{
    public static IHost? AppHost { get; private set; }
    private Process? _apiProcess;

    public App()
    {
        AppHost = Host.CreateDefaultBuilder()
            .ConfigureServices((hostContext, services) =>
            {
                services.AddSingleton<MainWindow>();
            })
            .ConfigureLogging(logging =>
            {
                logging.ClearProviders();

                logging.AddSimpleConsole(options =>
                {
                    options.SingleLine = true;
                    options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
                });

                logging.AddDebug();

                string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "app_log.txt");
                logging.AddProvider(new FileLoggerProvider(logPath));
            })
            .Build();
    }

    protected override async void OnStartup(StartupEventArgs e)
    {

        await AppHost!.StartAsync();
        var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
        base.OnStartup(e);
    }

    protected override async void OnExit(ExitEventArgs e)
    {
        // Останавливаем фоновый API при закрытии окна WPF
        if (_apiProcess != null && !_apiProcess.HasExited)
        {
            _apiProcess.Kill(entireProcessTree: true);
            _apiProcess.Dispose();
        }

        await AppHost!.StopAsync();
        base.OnExit(e);
    }
}
