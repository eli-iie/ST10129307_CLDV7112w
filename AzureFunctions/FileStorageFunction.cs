using System.Net;
using Azure.Storage.Files.Shares;
using System.Text;
using AzureStorageSolution.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Extensions.Http;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

namespace AzureFunctions
{
    public class FileStorageFunction
    {
        private readonly ShareClient _shareClient;
        private readonly ShareDirectoryClient _directoryClient;

        public FileStorageFunction()
        {
            var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            var shareServiceClient = new ShareServiceClient(connectionString);
            _shareClient = shareServiceClient.GetShareClient("logs");
            _shareClient.CreateIfNotExists();
            
            _directoryClient = _shareClient.GetRootDirectoryClient();
        }

        [Function("GetAllLogs")]
        public async Task<HttpResponseData> GetAllLogs(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "logs")] HttpRequestData req)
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

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(logFiles);
            return response;
        }

        [Function("GetLog")]
        public async Task<HttpResponseData> GetLog(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "logs/{fileName}")] HttpRequestData req,
            string fileName)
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
                    
                    var logFile = new LogFile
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

                    var response = req.CreateResponse(HttpStatusCode.OK);
                    await response.WriteAsJsonAsync(logFile);
                    return response;
                }
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch
            {
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
        }

        [Function("UploadLog")]
        public async Task<HttpResponseData> UploadLog(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "logs")] HttpRequestData req)
        {
            var requestBody = await JsonSerializer.DeserializeAsync<LogFileUploadRequest>(req.Body);
            if (requestBody == null || string.IsNullOrEmpty(requestBody.FileName) || string.IsNullOrEmpty(requestBody.Content))
            {
                return req.CreateResponse(HttpStatusCode.BadRequest);
            }

            var fileName = requestBody.FileName;
            if (!fileName.EndsWith(".log"))
            {
                fileName += ".log";
            }

            var fileClient = _directoryClient.GetFileClient(fileName);
            var content = Encoding.UTF8.GetBytes(requestBody.Content);
            
            var metadata = new Dictionary<string, string>
            {
                { "loglevel", requestBody.LogLevel ?? "Info" },
                { "category", requestBody.Category ?? "General" }
            };
            
            await fileClient.CreateAsync(content.Length);
            await fileClient.SetMetadataAsync(metadata);
            
            await using var stream = new MemoryStream(content);
            await fileClient.UploadAsync(stream);

            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(new { FileUrl = fileClient.Uri.ToString() });
            return response;
        }

        [Function("DeleteLog")]
        public async Task<HttpResponseData> DeleteLog(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "logs/{fileName}")] HttpRequestData req,
            string fileName)
        {
            var fileClient = _directoryClient.GetFileClient(fileName);
            if (await fileClient.DeleteIfExistsAsync())
            {
                return req.CreateResponse(HttpStatusCode.NoContent);
            }
            return req.CreateResponse(HttpStatusCode.NotFound);
        }
    }

    public class LogFileUploadRequest
    {
        public string? FileName { get; set; }
        public string? Content { get; set; }
        public string? LogLevel { get; set; }
        public string? Category { get; set; }
    }
}
