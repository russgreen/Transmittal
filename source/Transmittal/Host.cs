using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Serilog.Context;
using Serilog.Debugging;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Sinks.GoogleAnalytics;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using Transmittal.Library.DataAccess;
using Transmittal.Library.Helpers;
using Transmittal.Library.Services;
using Transmittal.Services;
using Transmittal.ViewModels;

namespace Transmittal;

internal static class Host
{
    private static IHost _host;

    public static void StartHost()
    {
        var logPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Transmittal", "Transmittal_Revit_Log.json");
        var analyticsSettings = Transmittal.Library.Helpers.AnalyticsSettingsLoader.LoadAnalyticsSettings();

#if DEBUG
        logPath = "log.json";
#endif

        var userName = Environment.UserName.Replace("\\", "_").Replace("/", "_");
        var machineName = Environment.MachineName.Replace("\\", "_").Replace("/", "_");
        var cultureInfo = Thread.CurrentThread.CurrentCulture;
        var regionInfo = new RegionInfo(cultureInfo.Name);
        var clientId = ClientIdProvider.GetOrCreateClientId();

        var loggerConfigTransmittal = new LoggerConfiguration()
            .Enrich.FromLogContext()
            .Enrich.WithProperty("UserDomain", userName)
            .Enrich.WithProperty("MachineName", machineName)
            .Enrich.WithProperty("ApplicationVersion", System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString())
            .Enrich.WithProperty("RevitVersion", App.CtrApp.VersionNumber)
            .MinimumLevel.Debug()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
            .WriteTo.Debug(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")

            // Local file - exclude usage tracking logs
            .WriteTo.Logger(l => l
                .Filter.ByExcluding(le => le.Properties.ContainsKey("UsageTracking"))
                .WriteTo.File(new JsonFormatter(), logPath,
                    restrictedToMinimumLevel: LogEventLevel.Warning,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 7));

#if !DEBUG
        //write to google analytics
        loggerConfigTransmittal = loggerConfigTransmittal
            .WriteTo.GoogleAnalytics(opts =>
             {
                 opts.MeasurementId = "##MEASUREMENTID##";
                 opts.ApiSecret = "##APISECRET##";
                 opts.ClientId = clientId;

                 opts.FlushPeriod = TimeSpan.FromSeconds(1.0);
                 opts.BatchSizeLimit = 1;
                 opts.MaxEventsPerRequest = 1;
                 opts.IncludePredicate = e => e.Properties.ContainsKey("UsageTracking");
                 opts.IncludePredicate = e => e.Level == LogEventLevel.Fatal;

                 opts.GlobalParams["app_version"] = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.ToString();
                 opts.GlobalParams["app_country"] = regionInfo.EnglishName;
                 opts.GlobalParams["app_type"] = "Revit Addin";
                 opts.GlobalParams["revit_version"] = App.CtrApp.VersionNumber;

                 opts.CountryId = regionInfo.TwoLetterISORegionName;
             });
#endif

        if (analyticsSettings.EnableAnalytics)
        {
            // Usage tracking enabled, write to specified path
            var usageLogPath = analyticsSettings.AnalyticsPath;

            if (Directory.Exists(usageLogPath))
            {

                var usageLogFilePath = Path.Combine(usageLogPath, $"Transmittal_{userName}_{machineName}_.json");

                loggerConfigTransmittal = loggerConfigTransmittal
                .WriteTo.Logger(l => l
                    .Filter.ByIncludingOnly(le => le.Properties.ContainsKey("UsageTracking"))
                    .WriteTo.Async(a => a.File(new JsonFormatter(), usageLogFilePath,
                        restrictedToMinimumLevel: LogEventLevel.Information,
                        rollingInterval: RollingInterval.Day,
                        retainedFileTimeLimit: TimeSpan.FromDays(60)), 1000));
            }
        }

        Log.Logger = loggerConfigTransmittal.CreateLogger();

        AppDomain.CurrentDomain.UnhandledException += (_, args) =>
        {
            var ex = args.ExceptionObject as Exception;
            if (ex is not null)
            {
                Log.Logger.Fatal(ex, "Unhandled AppDomain exception. IsTerminating={IsTerminating}", args.IsTerminating);
            }
            else
            {
                Log.Logger.Fatal("Unhandled AppDomain exception. IsTerminating={IsTerminating}; Object={ExceptionObject}", args.IsTerminating, args.ExceptionObject);
            }
        };

        _host = Microsoft.Extensions.Hosting.Host
            .CreateDefaultBuilder()
            .UseSerilog()
            .ConfigureServices((_, services) =>
            {
                services.AddSingleton<ISettingsService, SettingsService>();
                services.AddSingleton<IMessageBoxService, MessageBoxService>();

                services.AddTransient<ISettingsServiceRvt, SettingsServiceRvtV2>();
                services.AddTransient<IDataConnection, SQLiteDataAccess>();
                services.AddTransient<IExportPDFService, ExportPDFService>();
                services.AddTransient<IExportDWGService, ExportDWGService>();
                services.AddTransient<IExportDWFService, ExportDWFService>();
                services.AddTransient<IExportFileCheckService, ExportFileCheckService>();
                services.AddTransient<IContactDirectoryService, ContactDirectoryService>();
                services.AddTransient<ITransmittalService, TransmittalService>();
                services.AddTransient<IFileTransferService, FileTransferService>();
                services.AddTransient<IExportXLSXService, ExportXLSXService>();

                services.AddTransient<TransmittalViewModel>();
                services.AddTransient<SettingsViewModel>();
                services.AddTransient<RevisionsViewModel>();
                services.AddTransient<NewRevisionViewModel>();
                services.AddTransient<NewCompanyViewModel>();
                services.AddTransient<NewPersonViewModel>();
                services.AddTransient<StatusViewModel>();
                services.AddTransient<ICallingViewModelFactory, CallingViewModelFactory>();
            })
            .Build();

        _host.Start();
    }

    public static void StartHost(IHost host)
    {
        _host = host;
        host.Start();
    }

    public static void StopHost()
    {
        _host.StopAsync();
        _host.Dispose();
    }

    public static T GetService<T>() where T : class
    {
        return _host.Services.GetService(typeof(T)) as T;
    }
}
