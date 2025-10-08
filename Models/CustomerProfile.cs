using Azure;
using Azure.Data.Tables;

namespace AzureStorageSolution.Models
{
    public class CustomerProfile : ITableEntity
    {
        public string? PartitionKey { get; set; }
        public string? RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public DateTime DateCreated { get; set; }
        
        public CustomerProfile()
        {
            PartitionKey = "Customer";
            RowKey = Guid.NewGuid().ToString();
            DateCreated = DateTime.UtcNow;
        }
    }
}
