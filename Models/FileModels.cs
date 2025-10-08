namespace AzureStorageSolution.Models
{
    public class FileUploadModel
    {
        public IFormFile? File { get; set; }
        public string? FileName { get; set; }
        public string? Description { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
    
    public class ImageUploadModel
    {
        public IFormFile? Image { get; set; }
        public string? ImageName { get; set; }
        public string? Description { get; set; }
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    }
}
