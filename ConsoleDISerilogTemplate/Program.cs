using ConsoleDISerilogTemplate.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
using System;
using System.IO;
using System.Threading.Tasks;

namespace ConsoleDISerilogTemplate
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = new ConfigurationBuilder();
            BuildConfig(builder);
            var config = builder.Build();
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(config)
                .Enrich.FromLogContext()
                .CreateLogger();

            Log.Logger.Information("Application Starting");

            var host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.ConfigureHttpClientDefaults(opts => opts.AddStandardResilienceHandler());
                    services.AddHttpClient();
                    services.AddTransient<ApiService>();
                    services.AddHostedService<MyApplication>();
                    services.AddHostedService<LongRunningService>();
                }).UseSerilog()
                .Build();
            
                try
                {
                    await host.RunAsync();
                }
                catch (Exception ex)
                {
                    Log.Fatal(ex, $"ERROR: {ex.Message}");
                }
                finally
                {
                    Log.CloseAndFlush();
                }
        }

        static void BuildConfig(IConfigurationBuilder builder)
        {
            Environment.CurrentDirectory = AppContext.BaseDirectory;
            builder.SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production"}.json", optional: true)
                .AddEnvironmentVariables()
                .AddUserSecrets<Program>();
        }
    }
}
