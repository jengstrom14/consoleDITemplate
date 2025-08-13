using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDISerilogTemplate.Services
{
    class ApiService
    {
        private readonly ILogger<ApiService> _logger;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;

        public ApiService(ILogger<ApiService> logger, HttpClient httpClient, IConfiguration configuration, IHttpClientFactory httpClientFactory)
        {
            _logger = logger;
            _httpClient = httpClient;
            _configuration = configuration;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<object> GetObjectAsync()
        {
            try
            {
                var thing = await _httpClient.GetAsync("url");
                return thing;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to get object");
                return null;
            }
        }

        public async Task<object> GetObjectAsync2()
        {
            var httpClient = _httpClientFactory.CreateClient("default");
            try
            {
                var thing = await httpClient.GetAsync("url");
                return thing;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Failed to get object");
                return null;
            }
        }
    }
}