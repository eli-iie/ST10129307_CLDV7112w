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

## Configuration and Security 🔐

### Important Security Note
**⚠️ ALL configuration files containing connection strings are excluded from version control for security purposes.**

The following files are in `.gitignore` and must be created locally:
- `appsettings.json`
- `appsettings.Development.json`  
- `appsettings.Production.json`
- `AzureFunctions/local.settings.json`
- `ST10129307_CLDV7112W_Project2.md` (submission document)

### Configuration Setup Instructions

#### 1. Main Application Configuration
You need to create these configuration files locally. See the templates and detailed instructions in the sections below.

#### 2. Azure Functions Configuration  
For Azure Functions setup and configuration, see the dedicated documentation:
**📁 [AzureFunctions/README.md](AzureFunctions/README.md)**

### Required Azure Resources

#### Azure Storage Account Details
- **Account Name:** `st10129307cldv`
- **Resource Group:** `Default`
- **Location:** `East US` (or your preferred region)
- **Performance:** Standard
- **Redundancy:** LRS (Locally Redundant Storage)
- **Access Tier:** Hot

**Storage Services Used:**
- **Tables:** `customers`, `products`
- **Blob Containers:** `products`, `documents`, `images`
- **Queues:** `orders`, `order-processing`, `inventory-management`
- **File Shares:** `logs`, `applicationlogs`

#### Azure Functions App Details
- **Name:** `st10129307-functions`
- **URL:** `https://st10129307-functions.azurewebsites.net`
- **Runtime:** .NET 8 Isolated
- **OS:** Windows
- **Hosting Plan:** Consumption (Serverless)

**For detailed Azure Functions documentation, see**: [AzureFunctions/README.md](AzureFunctions/README.md)

#### Azure App Service Details
- **Name:** `st10129307`
- **URL:** `http://st10129307.azurewebsites.net`
- **Runtime:** .NET 9
- **OS:** Windows
- **Pricing Tier:** Free F1

### Configuration File Templates

#### Main Application Configuration (`appsettings.json`)
```json
{
  "ConnectionStrings": {
    "AzureStorage": "DefaultEndpointsProtocol=https;AccountName=st10129307cldv;AccountKey=YOUR_STORAGE_KEY;EndpointSuffix=core.windows.net",
    "SqlDatabase": "Server=tcp:st10129307abcstore.database.windows.net,1433;Initial Catalog=st10129307ABCStore;Persist Security Info=False;User ID=YOUR_USERNAME;Password=YOUR_PASSWORD;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  },
  "Features": {
    "UseAzureFunctions": true
  },
  "AzureFunctions": {
    "BaseUrl": "https://st10129307-functions.azurewebsites.net"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

#### Development Configuration (`appsettings.Development.json`)
```json
{
  "ConnectionStrings": {
    "AzureStorage": "UseDevelopmentStorage=true",
    "SqlDatabase": "Server=(localdb)\\mssqllocaldb;Database=ABCStore;Trusted_Connection=true;MultipleActiveResultSets=true"
  },
  "Features": {
    "UseAzureFunctions": false
  },
  "AzureFunctions": {
    "BaseUrl": "http://localhost:7071"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

#### Azure Functions Configuration
**See [AzureFunctions/README.md](AzureFunctions/README.md) for complete Azure Functions configuration instructions.**

### Environment Variables for Production
When deploying to Azure App Service, configure these application settings:

```
ConnectionStrings__AzureStorage = "Your Azure Storage connection string"
ConnectionStrings__SqlDatabase = "Your SQL Database connection string" 
Features__UseAzureFunctions = true
AzureFunctions__BaseUrl = "https://st10129307-functions.azurewebsites.net"
```

### Security Best Practices Applied
1. ✅ **ALL configuration files excluded from Git**
2. ✅ **Submission documents excluded from Git**
3. ✅ **Template examples provided in README**
4. ✅ **Environment-specific configurations**
5. ✅ **Azure Managed Identity ready** (can be enabled for production)
6. ✅ **Connection strings stored in Azure App Service settings**
7. ✅ **Separate documentation for Azure Functions**

### Getting Your Connection Strings

#### From Azure Portal:
1. **Storage Account:** 
   - Navigate to your storage account → Access Keys → Copy connection string
2. **SQL Database:**
   - Navigate to your database → Connection strings → Copy ADO.NET string
3. **Functions App:**
   - Already configured through Azure deployment

### Project Integration Architecture
This solution uses a **hybrid architecture**:
- **Primary**: Azure Functions for scalable, serverless operations
- **Fallback**: Direct Azure Storage SDK for reliability
- **Configuration**: Toggle between modes via `Features:UseAzureFunctions`
- **Health Monitoring**: Automatic failover when Functions unavailable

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
