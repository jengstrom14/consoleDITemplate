using ConsoleDISerilogTemplate.Services;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;

namespace ConsoleDISerilogTemplate
{
    internal class MyApplication : IHostedService
    {
        private readonly ILogger<MyApplication> _logger;
        private readonly ApiService _apiService;

        public MyApplication(ILogger<MyApplication> logger, ApiService apiService)
        {
            _logger = logger;
            _apiService = apiService;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Running Program");
            // await _apiService.GetObjectAsync();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}