# Azure Functions - CLDV7112W Project 2

## Overview
This Azure Functions project provides serverless HTTP endpoints for all Azure Storage operations, supporting the main web application with scalable, cost-effective cloud functions.

## Deployed Functions App
- **Azure Functions URL**: `https://st10129307-functions.azurewebsites.net`
- **Runtime**: .NET 8 Isolated
- **Hosting Plan**: Consumption (Serverless)
- **Resource Group**: Default
- **Location**: East US

## Functions Implemented

### 1. Table Storage Functions (CustomerData)
**File**: `TableStorageFunction.cs`
**Endpoints**:
- `GET /api/customers` - Get all customers
- `GET /api/customers/{partitionKey}/{rowKey}` - Get specific customer
- `POST /api/customers` - Create new customer
- `PUT /api/customers/{partitionKey}/{rowKey}` - Update customer
- `DELETE /api/customers/{partitionKey}/{rowKey}` - Delete customer

### 2. Blob Storage Functions (ProductData)
**File**: `BlobStorageFunction.cs`
**Endpoints**:
- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get specific product
- `POST /api/products` - Upload product with image
- `DELETE /api/products/{id}` - Delete product and image

### 3. Queue Storage Functions (OrderProcessing)
**File**: `QueueStorageFunction.cs`
**Endpoints**:
- `GET /api/orders` - Get queue status and peek messages
- `POST /api/orders` - Send order message to queue
- `POST /api/orders/process` - Process/receive order from queue
- `GET /api/orders/status` - Get queue statistics

### 4. File Storage Functions (LogManagement)
**File**: `FileStorageFunction.cs`
**Endpoints**:
- `GET /api/logs` - List all log files
- `GET /api/logs/{fileName}` - Download specific log file
- `POST /api/logs` - Upload new log file
- `DELETE /api/logs/{fileName}` - Delete log file

### 5. Utility Functions
**File**: `SimpleFunction.cs`
**Endpoints**:
- `GET /api/HelloWorld` - Health check endpoint

## Configuration Required

### Local Development Setup
Create `local.settings.json` in the AzureFunctions folder:

```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "DefaultEndpointsProtocol=https;AccountName=st10129307cldv;AccountKey=YOUR_STORAGE_KEY;EndpointSuffix=core.windows.net",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "AZURE_STORAGE_CONNECTION_STRING": "DefaultEndpointsProtocol=https;AccountName=st10129307cldv;AccountKey=YOUR_STORAGE_KEY;EndpointSuffix=core.windows.net"
  }
}
```

### For Development with Storage Emulator
```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "UseDevelopmentStorage=true",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
    "AZURE_STORAGE_CONNECTION_STRING": "UseDevelopmentStorage=true"
  }
}
```

## Required Azure Resources

### Azure Storage Account
- **Account Name**: `st10129307cldv`
- **Performance**: Standard
- **Replication**: LRS (Locally Redundant Storage)
- **Access Tier**: Hot

**Required Storage Services**:
- **Tables**: `customers`, `products`
- **Blob Containers**: `products` (for product images)
- **Queues**: `orders` (for order processing messages)
- **File Shares**: `logs` (for log file storage)

### Azure Functions App Settings (Production)
Configure these application settings in Azure Portal:

```
AzureWebJobsStorage = "Your Azure Storage connection string"
AZURE_STORAGE_CONNECTION_STRING = "Your Azure Storage connection string"
FUNCTIONS_WORKER_RUNTIME = "dotnet-isolated"
```

## Local Development

### Prerequisites
- .NET 8 SDK
- Azure Functions Core Tools
- Azure Storage Account or Storage Emulator
- Visual Studio or VS Code

### Running Locally
1. Install Azure Functions Core Tools:
   ```bash
   npm install -g azure-functions-core-tools@4 --unsafe-perm true
   ```

2. Navigate to AzureFunctions folder:
   ```bash
   cd AzureFunctions
   ```

3. Create `local.settings.json` with your connection strings (see Configuration section above)

4. Restore packages:
   ```bash
   dotnet restore
   ```

5. Start the Functions runtime:
   ```bash
   func start
   ```

6. Functions will be available at `http://localhost:7071`

### Testing Endpoints
Test the functions using PowerShell, Postman, or curl:

```powershell
# Health check
Invoke-WebRequest -Uri "http://localhost:7071/api/HelloWorld"

# Get customers
Invoke-WebRequest -Uri "http://localhost:7071/api/customers"

# Create customer
$body = @{
    FirstName = "Test"
    LastName = "User"
    Email = "test@example.com"
    PhoneNumber = "+1-555-0199"
    Address = "123 Test St"
    DateOfBirth = "1990-01-01"
} | ConvertTo-Json

Invoke-WebRequest -Uri "http://localhost:7071/api/customers" -Method POST -Body $body -ContentType "application/json"
```

## Deployment to Azure

### Using Azure Functions Core Tools
```bash
# Login to Azure
az login

# Deploy functions
func azure functionapp publish st10129307-functions
```

### Using Visual Studio
1. Right-click on AzureFunctions project
2. Select "Publish"
3. Choose "Azure Functions App"
4. Select existing `st10129307-functions` app
5. Click "Publish"

## Authentication and Security
- **Authorization Level**: Anonymous (for demo purposes)
- **CORS**: Configured to allow web application domain
- **Connection Strings**: Stored in Azure App Settings (secure)
- **Best Practice**: For production, use Managed Identity or Function-level authorization

## Integration with Web Application
The main web application (`AzureStorageSolution`) integrates with these functions through:
- **Service**: `AzureFunctionsService.cs`
- **Configuration**: `Features:UseAzureFunctions = true` in appsettings
- **Fallback**: Direct storage access when functions unavailable
- **Health Monitoring**: Automatic health checks and failover

## Project Structure
```
AzureFunctions/
├── TableStorageFunction.cs      # Customer data management
├── BlobStorageFunction.cs       # Product image management
├── QueueStorageFunction.cs      # Order processing
├── FileStorageFunction.cs       # Log file management
├── SimpleFunction.cs           # Utility functions
├── Models.cs                   # Shared data models
├── Program.cs                  # Function app configuration
├── host.json                   # Functions runtime configuration
├── AzureFunctions.csproj       # Project file
└── local.settings.json         # Local configuration (excluded from Git)
```

## Error Handling and Logging
- All functions include comprehensive error handling
- Detailed logging using ILogger
- Standardized error responses
- Health check endpoint for monitoring

## Performance and Scalability
- **Consumption Plan**: Automatic scaling based on demand
- **Cold Start Optimization**: Minimal dependencies for faster startup
- **Concurrent Processing**: Support for parallel requests
- **Cost Efficiency**: Pay-per-execution model

## Support and Troubleshooting
- Check function logs in Azure Portal → Function App → Monitor
- Use Application Insights for detailed telemetry
- Test individual functions using the Azure Portal test feature
- Monitor performance and errors through Azure dashboards

---

**Student**: ST10129307  
**Module**: CLDV7112W - Cloud Development  
**Project**: Project 2 - Azure Functions Integration