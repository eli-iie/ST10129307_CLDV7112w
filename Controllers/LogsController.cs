using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class LogsController : Controller
    {
        private readonly FileStorageService _fileStorageService;
        private readonly AzureFunctionsService _azureFunctionsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<LogsController> _logger;

        public LogsController(
            FileStorageService fileStorageService,
            AzureFunctionsService azureFunctionsService,
            IConfiguration configuration,
            ILogger<LogsController> logger)
        {
            _fileStorageService = fileStorageService;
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
                
                IEnumerable<LogFile> logFiles;
                string dataSource;

                if (useAzureFunctions)
                {
                    var functionsHealthy = await _azureFunctionsService.IsHealthyAsync();
                    if (functionsHealthy)
                    {
                        logFiles = await _azureFunctionsService.GetLogsViaFunctionsAsync();
                        dataSource = "Azure Functions API";
                        _logger.LogInformation("Retrieved log files via Azure Functions");
                    }
                    else
                    {
                        logFiles = await _fileStorageService.GetAllLogFilesAsync();
                        dataSource = "Direct Azure Storage (Functions unavailable)";
                        _logger.LogWarning("Azure Functions unavailable, using direct storage");
                    }
                }
                else
                {
                    logFiles = await _fileStorageService.GetAllLogFilesAsync();
                    dataSource = "Direct Azure Storage";
                }

                ViewBag.DataSource = dataSource;
                ViewBag.UseAzureFunctions = useAzureFunctions;
                return View(logFiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving log files");
                TempData["Error"] = "Error retrieving log files. Please try again.";
                return View(new List<LogFile>());
            }
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string fileName, string content, string logLevel = "Info", string category = "General")
        {
            if (!string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(content))
            {
                if (!fileName.EndsWith(".log"))
                {
                    fileName += ".log";
                }
                
                var fileUrl = await _fileStorageService.UploadLogFileAsync(fileName, content, logLevel, category);
                TempData["Success"] = "Log file uploaded successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            ModelState.AddModelError("", "File name and content are required.");
            return View();
        }

        public async Task<IActionResult> Details(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return NotFound();
            }

            var logFile = await _fileStorageService.GetLogFileAsync(fileName);
            if (logFile == null)
            {
                return NotFound();
            }

            return View(logFile);
        }

        public async Task<IActionResult> Download(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return NotFound();
            }

            var logFile = await _fileStorageService.GetLogFileAsync(fileName);
            if (logFile == null)
            {
                return NotFound();
            }

            var bytes = System.Text.Encoding.UTF8.GetBytes(logFile.Content);
            return File(bytes, "text/plain", fileName);
        }

        public async Task<IActionResult> Delete(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return NotFound();
            }

            var logFile = await _fileStorageService.GetLogFileAsync(fileName);
            if (logFile == null)
            {
                return NotFound();
            }

            return View(logFile);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string fileName)
        {
            await _fileStorageService.DeleteLogFileAsync(fileName);
            TempData["Success"] = "Log file deleted successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}
