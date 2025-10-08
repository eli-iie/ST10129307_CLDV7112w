using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using AzureStorageSolution.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using System.IO;

namespace AzureFunctions
{
    public class BlobStorageFunction
    {
        private readonly ILogger<BlobStorageFunction> _logger;
        private readonly BlobContainerClient _containerClient;

        public BlobStorageFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<BlobStorageFunction>();
            _containerClient = InitializeBlobContainer();
        }

        private async Task<Product?> GetProductFromBlob(BlobItem blobItem)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(blobItem.Name);
                var properties = await blobClient.GetPropertiesAsync();

                var metadata = properties.Value.Metadata;
                string name = metadata != null && metadata.TryGetValue("name", out var n) ? n : blobItem.Name;
                string description = metadata != null && metadata.TryGetValue("description", out var d) ? d : string.Empty;
                decimal priceValue = 0;
                if (metadata != null && metadata.TryGetValue("price", out var p))
                {
                    decimal.TryParse(p, out priceValue);
                }

                return new Product
                {
                    Id = Path.GetFileNameWithoutExtension(blobItem.Name),
                    Name = name,
                    Description = description,
                    Price = priceValue,
                    ImageUrl = blobClient.Uri.ToString(),
                    UploadDate = properties.Value.LastModified.DateTime
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product from blob: {BlobName}", blobItem.Name);
                return null;
            }
        }

        private async Task<HttpResponseData> CreateErrorResponse(HttpRequestData req, string message, HttpStatusCode statusCode = HttpStatusCode.InternalServerError)
        {
            var response = req.CreateResponse(statusCode);
            await response.WriteAsJsonAsync(new { error = message });
            return response;
        }

        private BlobContainerClient InitializeBlobContainer()
        {
            try
            {
                var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("AzureWebJobsStorage connection string is not configured.");
                }

                var blobServiceClient = new BlobServiceClient(connectionString);
                var containerClient = blobServiceClient.GetBlobContainerClient("products");
                containerClient.CreateIfNotExists();
                
                _logger.LogInformation("BlobStorageFunction initialized successfully");
                return containerClient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize BlobStorageFunction");
                throw;
            }
        }

        [Function("GetAllProducts")]
        public async Task<HttpResponseData> GetAllProducts(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products")] HttpRequestData req)
        {
            _logger.LogInformation("Getting all products");
            
            try
            {
                var products = new List<Product>();
                await foreach (var blobItem in _containerClient.GetBlobsAsync())
                {
                    var product = await GetProductFromBlob(blobItem);
                    if (product != null)
                    {
                        products.Add(product);
                    }
                }

                _logger.LogInformation("Retrieved {Count} products", products.Count);
                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(products);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving products");
                return await CreateErrorResponse(req, "Failed to retrieve products");
            }
        }
        

        [Function("GetProduct")]
        public async Task<HttpResponseData> GetProduct(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/{id}")] HttpRequestData req,
            string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("Invalid product ID provided");
                return await CreateErrorResponse(req, "Invalid product ID", HttpStatusCode.BadRequest);
            }

            _logger.LogInformation("Getting product with ID: {ProductId}", id);

            try
            {
                await foreach (var blobItem in _containerClient.GetBlobsAsync(prefix: id))
                {
                    if (Path.GetFileNameWithoutExtension(blobItem.Name) == id)
                    {
                        var product = await GetProductFromBlob(blobItem);
                        if (product != null)
                        {
                            var response = req.CreateResponse(HttpStatusCode.OK);
                            await response.WriteAsJsonAsync(product);
                            return response;
                        }
                    }
                }
                
                _logger.LogWarning("Product not found with ID: {ProductId}", id);
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving product with ID: {ProductId}", id);
                return await CreateErrorResponse(req, "Failed to retrieve product");
            }
        }

        [Function("UploadProduct")]
        public async Task<HttpResponseData> UploadProduct(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "products")] HttpRequestData req)
        {
            _logger.LogInformation("Processing product upload request");

            try
            {
                // Expect JSON body with file content base64-encoded
                var request = await JsonSerializer.DeserializeAsync<UploadProductRequest>(req.Body);
                if (request == null || !IsValidUploadRequest(request))
                {
                    _logger.LogWarning("Invalid upload request received");
                    return await CreateErrorResponse(req, "Invalid request data", HttpStatusCode.BadRequest);
                }

                if (!IsValidBase64String(request.Base64Content))
                {
                    _logger.LogWarning("Invalid base64 content received");
                    return await CreateErrorResponse(req, "Invalid file content", HttpStatusCode.BadRequest);
                }

                var product = new Product
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = request.Name ?? request.FileName,
                    Description = request.Description ?? string.Empty,
                    Price = request.Price,
                    UploadDate = DateTime.UtcNow
                };

                var fileExtension = Path.GetExtension(request.FileName);
                if (string.IsNullOrEmpty(fileExtension))
                {
                    fileExtension = ".jpg";
                }

                var blobName = $"{product.Id}{fileExtension}";
                var blobClient = _containerClient.GetBlobClient(blobName);

                var metadata = new Dictionary<string, string>
                {
                    { "name", product.Name },
                    { "description", product.Description },
                    { "price", product.Price.ToString() },
                    { "originalfilename", request.FileName }
                };

                var bytes = Convert.FromBase64String(request.Base64Content);
                await using var stream = new MemoryStream(bytes);
                await blobClient.UploadAsync(stream, new BlobUploadOptions
                {
                    Metadata = metadata,
                    HttpHeaders = new BlobHttpHeaders { ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/octet-stream" : request.ContentType }
                });

                product.ImageUrl = blobClient.Uri.ToString();

                _logger.LogInformation("Successfully uploaded product with ID: {ProductId}", product.Id);
                var response = req.CreateResponse(HttpStatusCode.Created);
                await response.WriteAsJsonAsync(product);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading product");
                return await CreateErrorResponse(req, "Failed to upload product");
            }
        }


        [Function("DeleteProduct")]
        public async Task<HttpResponseData> DeleteProduct(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "products/{id}")] HttpRequestData req,
            string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("Invalid product ID provided for deletion");
                return await CreateErrorResponse(req, "Invalid product ID", HttpStatusCode.BadRequest);
            }

            _logger.LogInformation("Attempting to delete product with ID: {ProductId}", id);

            try
            {
                await foreach (var blobItem in _containerClient.GetBlobsAsync(prefix: id))
                {
                    if (Path.GetFileNameWithoutExtension(blobItem.Name) == id)
                    {
                        var blobClient = _containerClient.GetBlobClient(blobItem.Name);
                        var deleted = await blobClient.DeleteIfExistsAsync();
                        
                        if (deleted)
                        {
                            _logger.LogInformation("Successfully deleted product with ID: {ProductId}", id);
                            return req.CreateResponse(HttpStatusCode.NoContent);
                        }
                    }
                }

                _logger.LogWarning("Product not found for deletion with ID: {ProductId}", id);
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting product with ID: {ProductId}", id);
                return await CreateErrorResponse(req, "Failed to delete product");
            }
        }
    
        private bool IsValidUploadRequest(UploadProductRequest request)
        {
            return !string.IsNullOrWhiteSpace(request.FileName) && 
                   !string.IsNullOrWhiteSpace(request.Base64Content) &&
                   request.Price >= 0;
        }

        private bool IsValidBase64String(string base64)
        {
            try
            {
                Convert.FromBase64String(base64);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }

    public class UploadProductRequest
    {
        public string FileName { get; set; } = string.Empty;
        public string? ContentType { get; set; }
        public string Base64Content { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
    }
}
