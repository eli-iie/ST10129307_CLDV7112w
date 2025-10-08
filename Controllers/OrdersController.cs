using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class OrdersController : Controller
    {
        private readonly QueueStorageService _queueStorageService;

        public OrdersController(QueueStorageService queueStorageService)
        {
            _queueStorageService = queueStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var orders = await _queueStorageService.GetAllOrdersAsync();
            var queueLength = await _queueStorageService.GetQueueLengthAsync();
            ViewBag.QueueLength = queueLength;
            return View(orders);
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
