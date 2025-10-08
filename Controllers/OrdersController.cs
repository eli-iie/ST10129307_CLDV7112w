using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class OrdersController : Controller
    {
        private readonly QueueStorageService _queueStorageService;
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            QueueStorageService queueStorageService,
            AzureFunctionsService azureFunctionsService,
            IConfiguration configuration,
            ILogger<OrdersController> logger)
        {
            _queueStorageService = queueStorageService;
            _azureFunctionsService = azureFunctionsService;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Try Azure Functions first, fallback to direct storage
                var useAzureFunctions = _configuration.GetValue<bool>("Features:UseAzureFunctions", false);
                
                IEnumerable<OrderMessage> orders;
                string dataSource;

                if (useAzureFunctions)
                {
                    var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                    if (functionsHealthy)
                    {
                        orders = await _azureFunctionsService.GetOrdersViaFunctionsAsync();
                        dataSource = "Azure Functions API";
                        _logger.LogInformation("Retrieved orders via Azure Functions");
                    }
                    else
                    {
                        orders = await _queueStorageService.GetAllOrdersAsync();
                        dataSource = "Direct Azure Storage (Functions unavailable)";
                        _logger.LogWarning("Azure Functions unavailable, using direct storage");
                    }
                }
                else
                {
                    orders = await _queueStorageService.GetAllOrdersAsync();
                    dataSource = "Direct Azure Storage";
                }

                // Always get queue length from direct service for accurate count
                var queueLength = await _queueStorageService.GetQueueLengthAsync();
                
                ViewBag.QueueLength = queueLength;
                ViewBag.DataSource = dataSource;
                ViewBag.UseAzureFunctions = useAzureFunctions;
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving orders");
                TempData["Error"] = "Error retrieving orders. Please try again.";
                return View(new List<OrderMessage>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderMessage order)
        {
            if (ModelState.IsValid)
            {
                await _queueStorageService.SendOrderAsync(order);
                TempData["Success"] = "Order queued successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(order);
        }

        public async Task<IActionResult> ProcessNext()
        {
            var order = await _queueStorageService.ReceiveOrderAsync();
            if (order != null)
            {
                TempData["Success"] = $"Processed order for {order.CustomerName} - {order.ProductName}";
            }
            else
            {
                TempData["Info"] = "No orders in queue to process.";
            }
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> QueueStatus()
        {
            var queueLength = await _queueStorageService.GetQueueLengthAsync();
            return Json(new { QueueLength = queueLength });
        }
    }
}
