using System.Net;

using Azure.Storage.Queues;
using System.Text.Json;
using AzureStorageSolution.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Extensions.Http;

namespace AzureFunctions
{
    public class QueueStorageFunction
    {
        private readonly QueueClient _queueClient;

        public QueueStorageFunction()
        {
            var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
            var queueServiceClient = new QueueServiceClient(connectionString);
            _queueClient = queueServiceClient.GetQueueClient("orders");
            _queueClient.CreateIfNotExists();
        }

        [Function("GetAllOrders")]
        public async Task<HttpResponseData> GetAllOrders(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "orders")] HttpRequestData req)
        {
            var orders = new List<OrderMessage>();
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

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { 
                Orders = orders,
                QueueLength = (await _queueClient.GetPropertiesAsync()).Value.ApproximateMessagesCount
            });
            return response;
        }

        [Function("SendOrder")]
        public async Task<HttpResponseData> SendOrder(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders")] HttpRequestData req)
        {
            var order = await JsonSerializer.DeserializeAsync<OrderMessage>(req.Body);
            if (order == null)
            {
                return req.CreateResponse(HttpStatusCode.BadRequest);
            }

            order.Id = Guid.NewGuid().ToString();
            order.OrderDate = DateTime.UtcNow;
            
            var messageText = JsonSerializer.Serialize(order);
            await _queueClient.SendMessageAsync(messageText);

            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(order);
            return response;
        }

        [Function("ReceiveOrder")]
        public async Task<HttpResponseData> ReceiveOrder(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "orders/process")] HttpRequestData req)
        {
            var messages = await _queueClient.ReceiveMessagesAsync(maxMessages: 1);
            if (messages.Value.Length > 0)
            {
                var message = messages.Value[0];
                try
                {
                    var order = JsonSerializer.Deserialize<OrderMessage>(message.MessageText);
                    await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);

                    var response = req.CreateResponse(HttpStatusCode.OK);
                    await response.WriteAsJsonAsync(order);
                    return response;
                }
                catch (JsonException)
                {
                    await _queueClient.DeleteMessageAsync(message.MessageId, message.PopReceipt);
                    return req.CreateResponse(HttpStatusCode.NoContent);
                }
            }
            return req.CreateResponse(HttpStatusCode.NoContent);
        }

        [Function("GetQueueStatus")]
        public async Task<HttpResponseData> GetQueueStatus(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "orders/status")] HttpRequestData req)
        {
            var properties = await _queueClient.GetPropertiesAsync();
            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new { QueueLength = properties.Value.ApproximateMessagesCount });
            return response;
        }
    }
}
