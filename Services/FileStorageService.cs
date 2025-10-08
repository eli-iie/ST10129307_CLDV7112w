using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using AzureStorageSolution.Models;
using System.Text;

namespace AzureStorageSolution.Services
{
    public class FileStorageService
    {
        private readonly ShareClient _shareClient;
        private readonly ShareDirectoryClient _directoryClient;

        public FileStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureStorage");
            var shareServiceClient = new ShareServiceClient(connectionString);
            _shareClient = shareServiceClient.GetShareClient("logs");
            _shareClient.CreateIfNotExists();
            
            _directoryClient = _shareClient.GetRootDirectoryClient();
        }

        public async Task<IEnumerable<LogFile>> GetAllLogFilesAsync()
        {
            var logFiles = new List<LogFile>();
            
            await foreach (var item in _directoryClient.GetFilesAndDirectoriesAsync())
            {
                if (!item.IsDirectory)
                {
                    var fileClient = _directoryClient.GetFileClient(item.Name);
                    var properties = await fileClient.GetPropertiesAsync();
                    
                    var logFile = new LogFile
                    {
                        Id = Path.GetFileNameWithoutExtension(item.Name),
                        FileName = item.Name,
                        FileSizeBytes = properties.Value.ContentLength,
                        CreatedDate = properties.Value.LastModified.DateTime,
                        FileUrl = fileClient.Uri.ToString(),
                        LogLevel = properties.Value.Metadata.ContainsKey("loglevel") ? properties.Value.Metadata["loglevel"] : "Info",
                        Category = properties.Value.Metadata.ContainsKey("category") ? properties.Value.Metadata["category"] : "General"
                    };
                    
                    logFiles.Add(logFile);
                }
            }
            
            return logFiles;
        }

        public async Task<LogFile?> GetLogFileAsync(string fileName)
        {
            try
            {
                var fileClient = _directoryClient.GetFileClient(fileName);
                if (await fileClient.ExistsAsync())
                {
                    var properties = await fileClient.GetPropertiesAsync();
                    var download = await fileClient.DownloadAsync();
                    
                    using var reader = new StreamReader(download.Value.Content);
                    var content = await reader.ReadToEndAsync();
                    
                    return new LogFile
                    {
                        Id = Path.GetFileNameWithoutExtension(fileName),
                        FileName = fileName,
                        Content = content,
                        FileSizeBytes = properties.Value.ContentLength,
                        CreatedDate = properties.Value.LastModified.DateTime,
                        FileUrl = fileClient.Uri.ToString(),
                        LogLevel = properties.Value.Metadata.ContainsKey("loglevel") ? properties.Value.Metadata["loglevel"] : "Info",
                        Category = properties.Value.Metadata.ContainsKey("category") ? properties.Value.Metadata["category"] : "General"
                    };
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<string> UploadLogFileAsync(string fileName, string content, string logLevel = "Info", string category = "General")
        {
            var fileClient = _directoryClient.GetFileClient(fileName);
            var bytes = Encoding.UTF8.GetBytes(content);
            
            var metadata = new Dictionary<string, string>
            {
                { "loglevel", logLevel },
                { "category", category }
            };
            
            await fileClient.CreateAsync(bytes.Length);
            await fileClient.SetMetadataAsync(metadata);
            
            using var stream = new MemoryStream(bytes);
            await fileClient.UploadAsync(stream);
            
            return fileClient.Uri.ToString();
        }

        public async Task DeleteLogFileAsync(string fileName)
        {
            var fileClient = _directoryClient.GetFileClient(fileName);
            await fileClient.DeleteIfExistsAsync();
        }
    }
}
