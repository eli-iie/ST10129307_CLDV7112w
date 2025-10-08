# Azure Storage Solution - CLDV7112 Project 1

## Overview
This is an ASP.NET Core MVC web application that demonstrates the use of various Azure Storage Services for ABC Retail's cloud migration project. The application implements a comprehensive storage solution using Azure Table Storage, Blob Storage, Queue Storage, and File Storage.

## Project Requirements
This project fulfills the requirements for CLDV7112 Cloud Development Project 1:

### Azure Storage Services Implemented:
1. **Azure Table Storage** - Customer profiles and product information
2. **Azure Blob Storage** - Images and multimedia content
3. **Azure Queue Storage** - Order processing and inventory management messages
4. **Azure File Storage** - Log files and document storage

## Features

### Customer Management
- Create, read, update, and delete customer profiles
- Store customer data in Azure Table Storage
- Queue notifications for customer operations

### Product Management
- Manage product catalog with images
- Upload product images to Azure Blob Storage
- Track inventory with queue messages
- Store product information in Azure Table Storage

### File Management
- Upload images to Azure Blob Storage
- Upload documents to Azure Blob Storage
- Upload log files to Azure File Storage
- Download and delete files

### Queue Processing
- Monitor order processing messages
- Track inventory management operations
- Create sample queue messages
- Process and delete queue messages

## Project Structure
```
├── Controllers/
│   ├── CustomerController.cs    # Customer CRUD operations
│   ├── ProductController.cs     # Product management with images
│   ├── FileController.cs        # File upload/download operations
│   ├── QueueController.cs       # Queue message management
│   └── HomeController.cs        # Dashboard and sample data
├── Models/
│   ├── CustomerProfile.cs       # Customer entity for Table Storage
│   ├── Product.cs              # Product entity for Table Storage
│   ├── FileModels.cs           # File upload models
│   └── ErrorViewModel.cs       # Error handling
├── Services/
│   ├── TableStorageService.cs   # Azure Table Storage operations
│   ├── BlobStorageService.cs    # Azure Blob Storage operations
│   ├── QueueStorageService.cs   # Azure Queue Storage operations
│   └── FileStorageService.cs    # Azure File Storage operations
└── Views/                       # MVC Views for UI
```

## Getting Started

### Prerequisites
- .NET 9.0 SDK
- Azure Storage Account or Azure Storage Emulator
- Visual Studio or VS Code

### Configuration
1. Copy the template files and rename them:
   - Copy `appsettings.template.json` to `appsettings.json`
   - Copy `appsettings.Development.template.json` to `appsettings.Development.json`
   - Copy `AzureFunctions/local.settings.template.json` to `AzureFunctions/local.settings.json`

2. Update the copied files with your actual Azure Storage connection strings:
```json
{
  "ConnectionStrings": {
    "AzureStorage": "your_azure_storage_connection_string_here",
    "SqlDatabase": "your_sql_database_connection_string_here"
  }
}
```

### Required Connection Strings for Local Development
**Note:** The actual configuration files (`appsettings.json`, `appsettings.Development.json`, `AzureFunctions/local.settings.json`) are excluded from the repository for security. Use the provided template files to create your local configuration.

#### Azure Storage Connection String Format:
```
DefaultEndpointsProtocol=https;AccountName=YOUR_ACCOUNT_NAME;AccountKey=YOUR_ACCOUNT_KEY;EndpointSuffix=core.windows.net
```

#### SQL Database Connection String Format:
```
Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=YOUR_DATABASE;Persist Security Info=False;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

#### Azure Functions Local Settings:
For the Azure Functions project, create `AzureFunctions/local.settings.json`:
```json
{
  "IsEncrypted": false,
  "Values": {
    "AzureWebJobsStorage": "YOUR_AZURE_STORAGE_CONNECTION_STRING",
    "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated"
  }
}
```

For development, you can use the Azure Storage Emulator:
```json
{
  "ConnectionStrings": {
    "AzureStorage": "UseDevelopmentStorage=true"
  }
}
```

### Running the Application
1. Clone the repository
2. Navigate to the project directory
3. Run `dotnet restore` to restore packages
4. Run `dotnet build` to build the project
5. Run `dotnet run` to start the application
6. Open `http://localhost:5051` in your browser

### Creating Sample Data
The application includes a "Create Sample Data" button on the home page that will:
- Create 5 sample customers
- Create 5 sample products
- Generate sample queue messages
- Create sample log files

## Azure Services Configuration

### Azure Resources Used in This Project
This project uses the following Azure resources:

#### Azure Storage Account: `st10129307cldv`
- **Resource Group:** Default resource group
- **Location:** Your selected Azure region
- **Performance:** Standard
- **Replication:** LRS (Locally Redundant Storage)

#### Azure SQL Database: `st10129307ABCStore`
- **Server:** `st10129307abcstore.database.windows.net`
- **Database:** `st10129307ABCStore`
- **Used for:** Entity Framework Core data context (if needed for advanced features)

#### Azure Functions App: `st10129307-functions`
- **URL:** `https://st10129307-functions.azurewebsites.net`
- **Runtime:** .NET 8 Isolated
- **Contains:** 16 HTTP-triggered functions for all storage operations

### Table Storage
Creates two tables:
- `Customers` - Customer profile information
- `Products` - Product catalog data

### Blob Storage
Creates two containers:
- `images` - Product and uploaded images
- `documents` - Document files

### Queue Storage
Creates two queues:
- `order-processing` - Order-related messages
- `inventory-management` - Inventory-related messages

### File Storage
Creates one file share:
- `applicationlogs` - Log files and documents

## Deployment to Azure App Service

### Prerequisites for Deployment
1. Azure subscription
2. Azure Storage Account
3. Azure App Service

### Deployment Steps
1. Publish the application using Visual Studio or CLI
2. Configure the Azure Storage connection string in App Service settings
3. Ensure the Azure Storage Account is properly configured
4. Test all functionalities in the deployed environment
5. Application should be accessible at: `http://st10129307.azurewebsites.net`

## Project Deliverables
This project includes:
- Complete source code in GitHub repository
- Web application with all required Azure Storage integrations
- Screenshots demonstrating functionality (minimum 5 records each)
- Deployed application accessible via Azure App Service URL

## Technologies Used
- ASP.NET Core 9.0 MVC
- Azure.Storage.Blobs
- Azure.Data.Tables
- Azure.Storage.Queues
- Azure.Storage.Files.Shares
- Bootstrap for UI
- C# for backend logic

## Student Information
- **Student Number:** st10129307
- **Module Code:** CLDV7112
- **Project:** Project 1 - Azure Storage Solution
- **Assessment Type:** Formative (25% weight)

## Support
For issues or questions related to this project, please refer to the project documentation or contact the development team.

---
*This project is part of the Cloud Development coursework at The Independent Institute of Education.*
