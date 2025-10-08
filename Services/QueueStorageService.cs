using Azure.Storage.Queues;
using AzureStorageSolution.Models;
using System.Text.Json;

namespace AzureStorageSolution.Services
{
    public class QueueStorageService
    {
        private readonly QueueClient _queueClient;

        public QueueStorageService(IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("AzureStorage");
            var queueServiceClient = new QueueServiceClient(connectionString);
            _queueClient = queueServiceClient.GetQueueClient("orders");
            _queueClient.CreateIfNotExists();
        }

        public async Task<IEnumerable<OrderMessage>> GetAllOrdersAsync()
        {
            var orders = new List<OrderMessage>();
            // Use PeekMessages to view messages without making them invisible
            var messages = await _queueClient.PeekMessagesAsync(maxMessages: 32);
            
            foreach (var message in messages.Value)
            {
                try
                {
                    var order = JsonSerializer.Deserialize<OrderMessage>(message.MessageText);
                    if (order != null)
                    {
                        orders.Add(order);
                    }
                }
                catch (JsonException)
                {
                    // Skip invalid messages
                }
            }
            
            return orders;
        }

        public async Task SendOrderAsync(OrderMessage order)
        {
            order.Id = Guid.NewGuid().ToString();
            order.OrderDate = DateTime.UtcNow;
            
            var messageText = JsonSerializer.Serialize(order);
            await _queueClient.SendMessageAsync(messageText);
        }

        public async Task<OrderMessage?> ReceiveOrderAsync()
        {
            var messages = await _queueClient.ReceiveMessagesAsync(maxMessages: 1);
            if (messages.Value.Length > 0)
            {
                var message = messages.Value[0];
                try
                {
                    var order = JsonSerializer.Deserialize<OrderMessage>(message.MessageText);
                    await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                    return order;
                }
                catch (JsonException)
                {
                    await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                    return null;
                }
            }
            return null;
        }

        public async Task<int> GetQueueLengthAsync()
        {
            var properties = await _queueClient.GetPropertiesAsync();
            return properties.Value.ApproximateMessagesCount;
        }
    }
}
