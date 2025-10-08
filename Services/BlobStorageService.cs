using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using AzureStorageSolution.Models;

namespace AzureStorageSolution.Services
{
    public class BlobStorageService
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly BlobContainerClient _containerClient;

        public BlobStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureStorage");
            _blobServiceClient = new BlobServiceClient(connectionString);
            _containerClient = _blobServiceClient.GetBlobContainerClient("products");
            
            // Create container without specifying public access
            try
            {
                _containerClient.CreateIfNotExists();
            }
            catch (Exception ex)
            {
                // Log the exception but continue - container might already exist
                Console.WriteLine($"Container creation info: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            var products = new List<Product>();
            await foreach (var blobItem in _containerClient.GetBlobsAsync())
            {
                var blobClient = _containerClient.GetBlobClient(blobItem.Name);
                var properties = await blobClient.GetPropertiesAsync();
                
                var product = new Product
                {
                    Id = Path.GetFileNameWithoutExtension(blobItem.Name),
                    Name = properties.Value.Metadata.ContainsKey("name") ? properties.Value.Metadata["name"] : blobItem.Name,
                    Description = properties.Value.Metadata.ContainsKey("description") ? properties.Value.Metadata["description"] : "",
                    Price = properties.Value.Metadata.ContainsKey("price") ? decimal.Parse(properties.Value.Metadata["price"]) : 0,
                    ImageUrl = GetSecureImageUrl(blobItem.Name),
                    UploadDate = properties.Value.LastModified.DateTime
                };
                
                products.Add(product);
            }
            return products;
        }

        public async Task<Product?> GetProductAsync(string id)
        {
            try
            {
                // Try to find a blob with this ID (could have different extensions)
                await foreach (var blobItem in _containerClient.GetBlobsAsync(prefix: id))
                {
                    if (Path.GetFileNameWithoutExtension(blobItem.Name) == id)
                    {
                        var blobClient = _containerClient.GetBlobClient(blobItem.Name);
                        var properties = await blobClient.GetPropertiesAsync();
                        return new Product
                        {
                            Id = id,
                            Name = properties.Value.Metadata.ContainsKey("name") ? properties.Value.Metadata["name"] : id,
                            Description = properties.Value.Metadata.ContainsKey("description") ? properties.Value.Metadata["description"] : "",
                            Price = properties.Value.Metadata.ContainsKey("price") ? decimal.Parse(properties.Value.Metadata["price"]) : 0,
                            ImageUrl = GetSecureImageUrl(blobItem.Name),
                            UploadDate = properties.Value.LastModified.DateTime
                        };
                    }
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> UploadProductImageAsync(IFormFile file, Product product)
        {
            // Get file extension to preserve original format
            var fileExtension = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(fileExtension))
            {
                fileExtension = ".jpg"; // Default to jpg if no extension
            }
            
            var fileName = $"{product.Id}{fileExtension}";
            var blobClient = _containerClient.GetBlobClient(fileName);

            var metadata = new Dictionary<string, string>
            {
                { "name", product.Name },
                { "description", product.Description },
                { "price", product.Price.ToString() },
                { "originalfilename", file.FileName }
            };

            await blobClient.UploadAsync(file.OpenReadStream(), new BlobHttpHeaders { ContentType = file.ContentType });
            await blobClient.SetMetadataAsync(metadata);

            return blobClient.Uri.ToString();
        }

        public async Task DeleteProductAsync(string id)
        {
            // Find and delete blob with this ID (could have different extensions)
            await foreach (var blobItem in _containerClient.GetBlobsAsync(prefix: id))
            {
                if (Path.GetFileNameWithoutExtension(blobItem.Name) == id)
                {
                    var blobClient = _containerClient.GetBlobClient(blobItem.Name);
                    await blobClient.DeleteIfExistsAsync();
                    break;
                }
            }
        }

        // Generate a secure URL for accessing blob images (valid for 1 hour)
        private string GetSecureImageUrl(string blobName)
        {
            try
            {
                var blobClient = _containerClient.GetBlobClient(blobName);
                
                // Try to check if blob exists first (quick test)
                if (blobClient.Exists())
                {
                    // If we can generate SAS tokens, use them
                    if (blobClient.CanGenerateSasUri)
                    {
                        var sasBuilder = new BlobSasBuilder
                        {
                            BlobContainerName = _containerClient.Name,
                            BlobName = blobName,
                            Resource = "b",
                            ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
                        };
                        sasBuilder.SetPermissions(BlobSasPermissions.Read);
                        return blobClient.GenerateSasUri(sasBuilder).ToString();
                    }
                    else
                    {
                        // Fallback to direct URL
                        return blobClient.Uri.ToString();
                    }
                }
                else
                {
                    // Blob doesn't exist, return placeholder
                    return "/images/placeholder-product.svg";
                }
            }
            catch (Exception ex)
            {
                // Network issue or other problem - log and return placeholder
                Console.WriteLine($"Image retrieval error for {blobName}: {ex.Message}");
                return "/images/placeholder-product.svg";
            }
        }
    }
}
