using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Models;
using AzureStorageSolution.Services;

namespace AzureStorageSolution.Controllers
{
    public class LogsController : Controller
    {
        private readonly FileStorageService _fileStorageService;

        public LogsController(FileStorageService fileStorageService)
        {
            _fileStorageService = fileStorageService;
        }

        public async Task<IActionResult> Index()
        {
            var logFiles = await _fileStorageService.GetAllLogFilesAsync();
            return View(logFiles);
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
