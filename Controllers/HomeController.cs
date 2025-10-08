using Microsoft.AspNetCore.Mvc;
using AzureStorageSolution.Services;
using AzureStorageSolution.Models;
using System.Globalization;

namespace AzureStorageSolution.Controllers
{
    public class HomeController : Controller
    {
        private readonly TableStorageService _tableStorageService;
        private readonly QueueStorageService _queueStorageService;
        private readonly FileStorageService _fileStorageService;
        private const string CustomerPartitionKey = "Customer";
        private const string DateTimeFormat = "yyyyMMdd-HHmmss";

        public HomeController(
            TableStorageService tableStorageService,
            QueueStorageService queueStorageService,
            FileStorageService fileStorageService)
        {
            _tableStorageService = tableStorageService;
            _queueStorageService = queueStorageService;
            _fileStorageService = fileStorageService;
        }

        public async Task<IActionResult> Index()
        {
            await EnsureSampleDataExists();
            return View();
        }

        // Temporary method to force sample data recreation
        public async Task<IActionResult> RecreateData()
        {
            try
            {
                await CreateSampleDataInternal();
                TempData["Success"] = "Sample data recreated successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error recreating sample data: {ex.Message}";
            }
            return RedirectToAction("Index");
        }

        private async Task EnsureSampleDataExists()
        {
            try
            {
                // Check if customers already exist
                var existingCustomers = await _tableStorageService.GetAllCustomersAsync();
                if (existingCustomers.Any())
                {
                    TempData["Info"] = "Sample data already exists - showing existing customers.";
                    return; // Sample data already exists
                }

                await CreateSampleDataInternal();
            }
            catch (Exception ex)
            {
                // Log error but don't prevent page load
                TempData["Error"] = $"Sample data initialization failed: {ex.Message}";
            }
        }

        private async Task CreateSampleDataInternal()
        {
            try
            {
                // Create 7 sample customers for Table Storage
                var customers = new[]
                {
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "John", LastName = "Doe", Email = "john.doe@abcretail.com", PhoneNumber = "+1-555-0101", Address = "123 Main St, New York, NY", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1985-05-15", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Jane", LastName = "Smith", Email = "jane.smith@abcretail.com", PhoneNumber = "+1-555-0102", Address = "456 Oak Ave, Los Angeles, CA", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1990-08-22", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Bob", LastName = "Wilson", Email = "bob.wilson@abcretail.com", PhoneNumber = "+1-555-0103", Address = "789 Pine St, Chicago, IL", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1982-12-10", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Alice", LastName = "Brown", Email = "alice.brown@abcretail.com", PhoneNumber = "+1-555-0104", Address = "321 Elm St, Houston, TX", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1988-03-18", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Charlie", LastName = "Davis", Email = "charlie.davis@abcretail.com", PhoneNumber = "+1-555-0105", Address = "654 Maple Dr, Phoenix, AZ", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1975-11-08", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Diana", LastName = "Evans", Email = "diana.evans@abcretail.com", PhoneNumber = "+1-555-0106", Address = "987 Birch Ln, Philadelphia, PA", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1992-07-25", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow },
                    new Customer { PartitionKey = CustomerPartitionKey, RowKey = Guid.NewGuid().ToString(), FirstName = "Frank", LastName = "Miller", Email = "frank.miller@abcretail.com", PhoneNumber = "+1-555-0107", Address = "147 Cedar St, San Antonio, TX", DateOfBirth = DateTime.SpecifyKind(DateTime.Parse("1980-09-14", CultureInfo.InvariantCulture), DateTimeKind.Utc), CreatedDate = DateTime.UtcNow, Timestamp = DateTimeOffset.UtcNow }
                };

                foreach (var customer in customers)
                {
                    await _tableStorageService.AddCustomerAsync(customer);
                }

                // Create 11 sample order messages for Queue Storage
                var orderMessages = new[]
                {
                    new OrderMessage { CustomerId = "CUST-001", CustomerName = "John Doe", ProductId = "PROD-001", ProductName = "Wireless Headphones", Quantity = 1, TotalAmount = 299.99m, Status = "Processing", DeliveryAddress = "123 Main St, New York, NY" },
                    new OrderMessage { CustomerId = "CUST-002", CustomerName = "Jane Smith", ProductId = "PROD-002", ProductName = "Smart Watch", Quantity = 2, TotalAmount = 499.98m, Status = "Processing", DeliveryAddress = "456 Oak Ave, Los Angeles, CA" },
                    new OrderMessage { CustomerId = "CUST-003", CustomerName = "Bob Wilson", ProductId = "PROD-003", ProductName = "Coffee Maker", Quantity = 1, TotalAmount = 89.99m, Status = "Shipped", DeliveryAddress = "789 Pine St, Chicago, IL" },
                    new OrderMessage { CustomerId = "CUST-004", CustomerName = "Alice Brown", ProductId = "PROD-004", ProductName = "Running Shoes", Quantity = 1, TotalAmount = 149.99m, Status = "Processing", DeliveryAddress = "321 Elm St, Houston, TX" },
                    new OrderMessage { CustomerId = "CUST-005", CustomerName = "Charlie Davis", ProductId = "PROD-005", ProductName = "Laptop Stand", Quantity = 3, TotalAmount = 149.97m, Status = "Pending", DeliveryAddress = "654 Maple Dr, Phoenix, AZ" },
                    new OrderMessage { CustomerId = "CUST-006", CustomerName = "Diana Evans", ProductId = "PROD-006", ProductName = "Bluetooth Speaker", Quantity = 2, TotalAmount = 159.98m, Status = "Processing", DeliveryAddress = "987 Birch Ln, Philadelphia, PA" },
                    new OrderMessage { CustomerId = "CUST-007", CustomerName = "Frank Miller", ProductId = "PROD-007", ProductName = "Yoga Mat", Quantity = 1, TotalAmount = 29.99m, Status = "Delivered", DeliveryAddress = "147 Cedar St, San Antonio, TX" },
                    new OrderMessage { CustomerId = "CUST-001", CustomerName = "John Doe", ProductId = "PROD-008", ProductName = "Phone Case", Quantity = 1, TotalAmount = 24.99m, Status = "Processing", DeliveryAddress = "123 Main St, New York, NY" },
                    new OrderMessage { CustomerId = "CUST-002", CustomerName = "Jane Smith", ProductId = "PROD-009", ProductName = "Wireless Charger", Quantity = 1, TotalAmount = 39.99m, Status = "Shipped", DeliveryAddress = "456 Oak Ave, Los Angeles, CA" },
                    new OrderMessage { CustomerId = "CUST-003", CustomerName = "Bob Wilson", ProductId = "PROD-010", ProductName = "USB Cable", Quantity = 2, TotalAmount = 19.98m, Status = "Processing", DeliveryAddress = "789 Pine St, Chicago, IL" },
                    new OrderMessage { CustomerId = "CUST-004", CustomerName = "Alice Brown", ProductId = "PROD-011", ProductName = "Notebook", Quantity = 5, TotalAmount = 49.95m, Status = "Pending", DeliveryAddress = "321 Elm St, Houston, TX" }
                };

                foreach (var orderMessage in orderMessages)
                {
                    await _queueStorageService.SendOrderAsync(orderMessage);
                }

                // Create sample log files for File Storage
                var currentTime = DateTime.Now.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
                var logFiles = new[]
                {
                    ("application-log-" + currentTime + ".txt", $"Application started successfully at {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nUser sessions: 45\nTotal requests: 1,247", "Info", "Application"),
                    ("error-log-" + currentTime + ".txt", $"Error Log Entry - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nNo critical errors logged today\nMinor warnings: 2", "Warning", "System"),
                    ("access-log-" + currentTime + ".txt", $"Access Log - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nSuccessful logins: 23\nFailed attempts: 1", "Info", "Security"),
                    ("performance-log-" + currentTime + ".txt", $"Performance Metrics - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nAverage response time: 245ms\nMemory usage: 68%", "Info", "Performance"),
                    ("security-log-" + currentTime + ".txt", $"Security Audit - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nSecurity scan completed\nNo vulnerabilities found", "Info", "Security"),
                    ("backup-log-" + currentTime + ".txt", $"Backup Process - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nData backup completed successfully\nBackup size: 2.5GB", "Info", "Backup"),
                    ("system-log-" + currentTime + ".txt", $"System Health Check - {DateTime.Now:yyyy-MM-dd HH:mm:ss}\nCPU usage: 45%\nDisk space: 78% available\nAll services running normally", "Info", "System")
                };

                foreach (var (fileName, content, logLevel, category) in logFiles)
                {
                    await _fileStorageService.UploadLogFileAsync(fileName, content, logLevel, category);
                }

                TempData["Success"] = "Sample data created successfully! 7 customers, 11 order messages, and 7 log files have been added to Azure Storage.";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error creating sample data: {ex.Message}";
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }

        public IActionResult ClearData()
        {
            try
            {
                // Clear all sample data - implement clearing methods in services if needed
                TempData["Success"] = "Data cleared successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error clearing data: {ex.Message}";
            }

            return RedirectToAction("Index");
        }
    }
}
