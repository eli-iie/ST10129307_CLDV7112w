using System;
using System.Net;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.Json;
using Azure;
using Azure.Data.Tables;
using AzureStorageSolution.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Azure.Functions.Worker.Extensions.Http;

namespace AzureFunctions
{
    public class TableStorageFunction
    {
        private readonly ILogger<TableStorageFunction> _logger;
        private readonly TableClient _tableClient;

        public TableStorageFunction(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<TableStorageFunction>();
            _tableClient = InitializeTableClient();
        }

        private TableClient InitializeTableClient()
        {
            try
            {
                var connectionString = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("AzureWebJobsStorage connection string is not configured.");
                }

                var serviceClient = new TableServiceClient(connectionString);
                var tableClient = serviceClient.GetTableClient("Customers");
                tableClient.CreateIfNotExists();
                
                _logger.LogInformation("TableStorageFunction initialized successfully");
                return tableClient;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize TableStorageFunction");
                throw;
            }
        }

        [Function("GetAllCustomers")]
        public async Task<HttpResponseData> GetAllCustomers(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "customers")] HttpRequestData req)
        {
            _logger.LogInformation("Getting all customers");
            
            try
            {
                var customers = new List<Customer>();
                await foreach (var customer in _tableClient.QueryAsync<Customer>())
                {
                    customers.Add(customer);
                }

                var response = req.CreateResponse(HttpStatusCode.OK);
                await response.WriteAsJsonAsync(customers);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all customers");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteAsJsonAsync(new { error = ex.Message });
                return response;
            }
        }

        [Function("GetCustomer")]
        public async Task<HttpResponseData> GetCustomer(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "customers/{partitionKey}/{rowKey}")] HttpRequestData req,
            string partitionKey,
            string rowKey)
        {
            _logger.LogInformation("Getting customer with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);

            try
            {
                var response = await _tableClient.GetEntityAsync<Customer>(partitionKey, rowKey);
                var customer = response.Value;

                var httpResponse = req.CreateResponse(HttpStatusCode.OK);
                await httpResponse.WriteAsJsonAsync(customer);
                return httpResponse;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning(ex, "Customer not found with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting customer");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteAsJsonAsync(new { error = ex.Message });
                return response;
            }
        }

        [Function("CreateCustomer")]
        public async Task<HttpResponseData> CreateCustomer(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "customers")] HttpRequestData req)
        {
            _logger.LogInformation("Creating new customer");

            try
            {
                var customer = await JsonSerializer.DeserializeAsync<Customer>(req.Body);
                if (customer == null)
                {
                    _logger.LogWarning("Invalid customer data received");
                    return req.CreateResponse(HttpStatusCode.BadRequest);
                }

                customer.PartitionKey = "Customer";
                customer.RowKey = Guid.NewGuid().ToString();
                customer.Timestamp = DateTimeOffset.UtcNow;
                customer.CreatedDate = DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Utc);

                await _tableClient.AddEntityAsync(customer);

                var response = req.CreateResponse(HttpStatusCode.Created);
                await response.WriteAsJsonAsync(customer);
                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteAsJsonAsync(new { error = ex.Message });
                return response;
        }
	}

        [Function("UpdateCustomer")]
        public async Task<HttpResponseData> UpdateCustomer(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "customers/{partitionKey}/{rowKey}")] HttpRequestData req,
            string partitionKey,
            string rowKey)
        {
            _logger.LogInformation("Updating customer with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);

            try
            {
                var customer = await JsonSerializer.DeserializeAsync<Customer>(req.Body);
                if (customer == null)
                {
                    _logger.LogWarning("Invalid customer data received");
                    return req.CreateResponse(HttpStatusCode.BadRequest);
                }

                customer.PartitionKey = partitionKey;
                customer.RowKey = rowKey;

                await _tableClient.UpdateEntityAsync(customer, Azure.ETag.All, TableUpdateMode.Replace);

                return req.CreateResponse(HttpStatusCode.NoContent);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning(ex, "Customer not found for update with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteAsJsonAsync(new { error = ex.Message });
                return response;
        }
	}

        [Function("DeleteCustomer")]
        public async Task<HttpResponseData> DeleteCustomer(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "customers/{partitionKey}/{rowKey}")] HttpRequestData req,
            string partitionKey,
            string rowKey)
        {
            _logger.LogInformation("Deleting customer with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);

            try
            {
                await _tableClient.DeleteEntityAsync(partitionKey, rowKey);
                return req.CreateResponse(HttpStatusCode.NoContent);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                _logger.LogWarning(ex, "Customer not found for deletion with PartitionKey: {PartitionKey}, RowKey: {RowKey}", partitionKey, rowKey);
                return req.CreateResponse(HttpStatusCode.NotFound);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer");
                var response = req.CreateResponse(HttpStatusCode.InternalServerError);
                await response.WriteAsJsonAsync(new { error = ex.Message });
                return response;
            }
        }
    }
}
