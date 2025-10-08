using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Services;
using System.Text.Json;

namespace AzureStorageSolution.Controllers
{
    public class DebugController : Controller
    {
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly ILogger<DebugController> _logger;

        public DebugController(AzureFunctionsService azureFunctionsService, ILogger<DebugController> logger)
        {
            _azureFunctionsService = azureFunctionsService;
            _logger = logger;
        }

        public async Task<IActionResult> TestCustomerData()
        {
            try
            {
                // Get customers from Azure Functions
                var customers = await _azureFunctionsService.GetCustomersViaFunctionsAsync();
                
                // Log the raw data
                _logger.LogInformation($"Retrieved {customers.Count} customers");
                
                if (customers.Any())
                {
                    var firstCustomer = customers.First();
                    _logger.LogInformation($"First customer: FirstName='{firstCustomer.FirstName}', LastName='{firstCustomer.LastName}', Email='{firstCustomer.Email}'");
                }

                // Return as JSON to see the structure
                return Json(new
                {
                    Count = customers.Count,
                    Customers = customers.Select(c => new
                    {
                        FirstName = c.FirstName,
                        LastName = c.LastName,
                        Email = c.Email,
                        RowKey = c.RowKey,
                        IsFirstNameNull = string.IsNullOrEmpty(c.FirstName),
                        IsLastNameNull = string.IsNullOrEmpty(c.LastName),
                        IsEmailNull = string.IsNullOrEmpty(c.Email)
                    }).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in debug test");
                return Json(new { Error = ex.Message });
            }
        }
    }
}