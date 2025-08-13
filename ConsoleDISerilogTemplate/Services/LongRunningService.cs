using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace ConsoleDISerilogTemplate.Services;

public class LongRunningService : BackgroundService
{
    private readonly ILogger<LongRunningService> _logger;

    public LongRunningService(ILogger<LongRunningService> logger)
    {
        _logger = logger;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Starting Long Running Service");
        while (true)
        {
            await Task.Delay(1000, stoppingToken);
        }
    }
}