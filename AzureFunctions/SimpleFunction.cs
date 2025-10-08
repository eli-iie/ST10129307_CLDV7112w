using System;
using System.Net;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Extensions.Http;

namespace AzureFunctions
{
    public class SimpleFunction
    {
        private readonly ILogger _logger;

        public SimpleFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<SimpleFunction>();
        }

        [Function("HelloWorld")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData req)
        {
            _logger.LogInformation("Processing request.");

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { message = "Hello from Azure Functions!" });

            return response;
        }
    }
}