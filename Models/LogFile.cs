namespace AzureStorageSolution.Models
{
    public class LogFile
    {
        public string Id { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public string LogLevel { get; set; } = "Info";
        public string Category { get; set; } = string.Empty;
        public long FileSizeBytes { get; set; }
        public string FileUrl { get; set; } = string.Empty;
    }
}
