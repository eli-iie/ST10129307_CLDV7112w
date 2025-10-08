using System.Text.Json;
using AzureStorageSolution.Models;

namespace AzureStorageSolution.Services
{
    public class AzureFunctionsService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<AzureFunctionsService> _logger;
        private readonly string _functionsBaseUrl;

        public AzureFunctionsService(HttpClient httpClient, IConfiguration configuration, ILogger<AzureFunctionsService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
            
            // Configure the Azure Functions base URL
            _functionsBaseUrl = configuration["AzureFunctions:BaseUrl"] ?? "https://st10129307-functions.azurewebsites.net";
            
            // Optional: Add function key for authentication
            var functionKey = configuration["AzureFunctions:DefaultHostKey"];
            if (!string.IsNullOrEmpty(functionKey))
            {
                _httpClient.DefaultRequestHeaders.Add("x-functions-key", functionKey);
            }
            
            _httpClient.BaseAddress = new Uri(_functionsBaseUrl);
            _httpClient.Timeout = TimeSpan.FromSeconds(30);
        }

        #region Customer Operations via Azure Functions

        public async Task<List<Customer>> GetCustomersViaFunctionsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching customers via Azure Functions");
                
                var response = await _httpClient.GetAsync("/api/customers");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var customers = JsonSerializer.Deserialize<List<Customer>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                _logger.LogInformation($"Retrieved {customers?.Count ?? 0} customers via Azure Functions");
                return customers ?? new List<Customer>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching customers via Azure Functions");
                throw new InvalidOperationException("Failed to fetch customers from Azure Functions", ex);
            }
        }

        public async Task<Customer?> GetCustomerViaFunctionsAsync(string partitionKey, string rowKey)
        {
            try
            {
                _logger.LogInformation($"Fetching customer {partitionKey}/{rowKey} via Azure Functions");
                
                var response = await _httpClient.GetAsync($"/api/customers/{partitionKey}/{rowKey}");
                
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var customer = JsonSerializer.Deserialize<Customer>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                return customer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching customer {partitionKey}/{rowKey} via Azure Functions");
                throw;
            }
        }

        public async Task<Customer> CreateCustomerViaFunctionsAsync(Customer customer)
        {
            try
            {
                _logger.LogInformation("Creating customer via Azure Functions");
                
                var json = JsonSerializer.Serialize(customer);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
                
                var response = await _httpClient.PostAsync("/api/customers", content);
                response.EnsureSuccessStatusCode();
                
                var responseJson = await response.Content.ReadAsStringAsync();
                var createdCustomer = JsonSerializer.Deserialize<Customer>(responseJson, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                _logger.LogInformation($"Created customer {createdCustomer?.RowKey} via Azure Functions");
                return createdCustomer ?? customer;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer via Azure Functions");
                throw;
            }
        }

        #endregion

        #region Product Operations via Azure Functions

        public async Task<List<Product>> GetProductsViaFunctionsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching products via Azure Functions");
                
                var response = await _httpClient.GetAsync("/api/products");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var products = JsonSerializer.Deserialize<List<Product>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                _logger.LogInformation($"Retrieved {products?.Count ?? 0} products via Azure Functions");
                return products ?? new List<Product>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching products via Azure Functions");
                throw new InvalidOperationException("Failed to fetch products from Azure Functions", ex);
            }
        }

        #endregion

        #region Queue Operations via Azure Functions

        public async Task<List<OrderMessage>> GetOrdersViaFunctionsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching orders via Azure Functions");
                
                var response = await _httpClient.GetAsync("/api/orders");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var orders = JsonSerializer.Deserialize<List<OrderMessage>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                _logger.LogInformation($"Retrieved {orders?.Count ?? 0} orders via Azure Functions");
                return orders ?? new List<OrderMessage>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching orders via Azure Functions");
                throw new InvalidOperationException("Failed to fetch orders from Azure Functions", ex);
            }
        }

        #endregion

        #region File Operations via Azure Functions

        public async Task<List<LogFile>> GetLogsViaFunctionsAsync()
        {
            try
            {
                _logger.LogInformation("Fetching logs via Azure Functions");
                
                var response = await _httpClient.GetAsync("/api/logs");
                response.EnsureSuccessStatusCode();
                
                var json = await response.Content.ReadAsStringAsync();
                var logs = JsonSerializer.Deserialize<List<LogFile>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                
                _logger.LogInformation($"Retrieved {logs?.Count ?? 0} logs via Azure Functions");
                return logs ?? new List<LogFile>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching logs via Azure Functions");
                throw new InvalidOperationException("Failed to fetch logs from Azure Functions", ex);
            }
        }

        #endregion

        #region Health Check

        public async Task<bool> IsHealthyAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync("/api/HelloWorld");
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}