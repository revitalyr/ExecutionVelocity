# Execution Velocity Reporting System

A comprehensive C# system for tracking execution progress and velocity across ASIN workflows, designed to provide insights into listing optimization and PPC advertising pipelines.

## Overview

This system addresses the complex requirements of tracking parallel workflows (Listing Optimization and PPC Advertising) with automated status derivation, historical snapshots, velocity calculations, and bottleneck detection. It provides multiple reporting views for different stakeholders, from executive overviews to detailed ASIN-level analysis.

## Architecture

The solution follows a clean architecture pattern with the following projects:

- **ExecutionVelocity.Core**: Domain entities, enums, services, and business logic
- **ExecutionVelocity.Application**: Application services, DTOs, and reporting logic
- **ExecutionVelocity.Infrastructure**: External integrations (Excel, logging, etc.)
- **ExecutionVelocity.API**: Web API endpoints and configuration
- **ExecutionVelocity.Tests**: Unit tests for core functionality

## Key Features

### 1. Status Engine
- Automated status derivation based on business rules
- Cross-workflow dependency analysis
- Blockage and stall detection
- Progress tracking across multiple stages

### 2. Historical Snapshot System
- Append-only data storage for complete audit trail
- Daily snapshots of ASIN, Cluster, and Portfolio states
- Time-series analysis capabilities
- Delta calculations (Day-over-Day, Week-over-Week, Month-over-Month)

### 3. Velocity Calculation Engine
- Multi-dimensional velocity metrics
- Throughput calculations
- Cycle time analysis
- Burn-up chart generation
- Trend analysis with predictive capabilities

### 4. Bottleneck Detection
- Real-time bottleneck identification
- Root cause analysis
- Predictive bottleneck forecasting
- Automated recommendations

### 5. Reporting System
- **Executive Reports**: High-level portfolio overview
- **Cluster Reports**: Detailed cluster performance analysis
- **ASIN Reports**: Individual ASIN deep-dive analysis
- **Client Reports**: Simplified external stakeholder views

### 6. Excel Integration
- Data import/export capabilities
- Template generation for data entry
- Validation and error reporting
- Bulk processing support

## Getting Started

### Prerequisites
- .NET 8.0 SDK
- Visual Studio 2022 or VS Code
- CMake 3.20+
- SQL Server (for database persistence - not implemented in this demo)

### Installation

1. Clone the repository
2. Open the solution in Visual Studio (optional)
3. Build using CMake or dotnet CLI

### CMake Build (Recommended)

```bash
# Configure and generate build files
cmake -B build -G Ninja -DCMAKE_BUILD_TYPE=Debug

# Build the solution
cmake --build build

# Or use custom targets
cmake --build . --target restore    # Restore NuGet packages
cmake --build . --target build      # Build Debug
cmake --build . --target build-core # Build Core project
cmake --build . --target build-application # Build Application project
cmake --build . --target build-infrastructure # Build Infrastructure project
cmake --build . --target build-api # Build API project
cmake --build . --target build-all # Build all projects
cmake --build . --target test-all  # Build and run tests
cmake --build . --target test       # Run tests
cmake --build . --target clean      # Clean build artifacts
```

### Direct dotnet CLI Build

```bash
# Restore packages
dotnet restore ExecutionVelocityReportingSystem.sln

# Build solution
dotnet build ExecutionVelocityReportingSystem.sln --configuration Debug

# Run API
dotnet run --project src/ExecutionVelocity.API

# Run tests
dotnet test tests/ExecutionVelocity.Tests/ExecutionVelocity.Tests.csproj
```

### Configuration

The system is configured through `appsettings.json`:

```json
{
  "ExecutionVelocity": {
    "DefaultStallThreshold": "7.00:00:00",
    "SnapshotRetentionDays": 365,
    "VelocityCalculationDays": 30,
    "BottleneckDetectionThreshold": 0.3,
    "MaxWorkflowStatuses": 10,
    "EnableHistoricalSnapshots": true,
    "EnableVelocityCalculations": true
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

## CMake Configuration

The project includes a CMakeLists.txt file for building with CMake:

```cmake
cmake_minimum_required(VERSION 3.20)
project(ExecutionVelocityReportingSystem)

# Find dotnet CLI
find_program(DOTNET_EXECUTABLE dotnet REQUIRED)

# Solution file path
set(SOLUTION_FILE "${CMAKE_SOURCE_DIR}/ExecutionVelocityReportingSystem.sln")

# Custom targets for building
add_custom_target(restore COMMAND ${DOTNET_EXECUTABLE} restore ${SOLUTION_FILE})
add_custom_target(build COMMAND ${DOTNET_EXECUTABLE} build ${SOLUTION_FILE})
add_custom_target(test COMMAND ${DOTNET_EXECUTABLE} test tests/ExecutionVelocity.Tests/ExecutionVelocity.Tests.csproj)
add_custom_target(clean COMMAND ${DOTNET_EXECUTABLE} clean ${SOLUTION_FILE})
```

## API Endpoints

### Reports
- `GET /api/reports/executive/{portfolioId}` - Generate executive report
- `GET /api/reports/cluster/{clusterId}` - Generate cluster report
- `GET /api/reports/asin/{asinId}` - Generate ASIN report
- `GET /api/reports/client/{portfolioId}` - Generate client report

### Exports
- `GET /api/reports/export/pdf/{reportType}/{entityId}` - Export to PDF
- `GET /api/reports/export/excel/{reportType}/{entityId}` - Export to Excel

### Management
- `GET /api/reports/available/{portfolioId}` - Get list of available reports
- `GET /api/reports/metadata/{reportId}` - Get report metadata

### Data Management
- Excel import/export endpoints (to be implemented)

## Core Concepts

### ASIN
The atomic unit of work, representing an Amazon product with associated workflows. Contains product details, images, keywords, and workflow statuses.

**Properties:**
- `Id`: Unique identifier
- `Value`: ASIN value (Amazon identifier)
- `ClusterId`: Parent cluster ID
- `PortfolioId`: Parent portfolio ID
- `Title`: Product title
- `Brand`: Product brand
- `Description`: Product description
- `GTIN`: Global Trade Item Number
- `Condition`: Product condition (New/Used)
- `Price`: Product price
- `Quantity`: Available quantity
- `IsActive`: Active status
- `IsSuppressed`: Suppression status
- `CreatedAt`: Creation timestamp
- `UpdatedAt`: Last update timestamp
- `LastInventoryCheck`: Last inventory check date
- `LastPerformanceCheck`: Last performance check date

**Relationships:**
- Belongs to one Cluster
- Belongs to one Portfolio
- Has many WorkflowStatuses
- Has many ASINImages
- Has many ASINKeywords

### Cluster
A collection of related ASINs, typically grouped by market, category, or business unit.

### Portfolio
The highest-level entity, containing multiple clusters representing the entire business scope.

### Workflow Types
1. **Listing Optimization**: Product listing creation and optimization
2. **PPC Advertising**: Pay-per-click campaign setup and management

### Status Progression
```
NotStarted → Backlog → InProgress → Review → Done → Live
                                     ↓
                                Blocked/Stalled/OnHold
```

### Workflow Status
Represents the current state of an ASIN within a specific workflow type.

**Properties:**
- `Id`: Unique identifier
- `EntityId`: ASIN ID
- `WorkflowType`: ListingOptimization or PPCAdvertising
- `ExecutionStatus`: Current status (NotStarted, Backlog, InProgress, Review, Done, Blocked, Stalled, OnHold)
- `CurrentStep`: Current step number
- `TotalSteps`: Total steps in workflow
- `StartedAt`: Start timestamp
- `CompletedAt`: Completion timestamp (if completed)
- `BlockedReason`: Reason for blockage (if blocked)
- `LastActivity`: Last activity timestamp

## Usage Examples

### Creating a New ASIN
```csharp
var asin = new ASIN("asin-001", "B08N5WRWNW", "cluster-001", "portfolio-001", "Product Title");

// Add workflow statuses
var listingStatus = new WorkflowStatus("ws-001", asin.Id, WorkflowType.ListingOptimization,
    ExecutionStatus.InProgress, 2, 5);
var ppcStatus = new WorkflowStatus("ws-002", asin.Id, WorkflowType.PPCAdvertising,
    ExecutionStatus.Backlog, 0, 4);

asin.AddWorkflowStatus(listingStatus);
asin.AddWorkflowStatus(ppcStatus);

// Add product details
asin.UpdateProductDetails(
    brand: "Brand Name",
    description: "Product description",
    gtin: "1234567890123",
    condition: "New",
    price: 19.99m,
    quantity: 100
);

// Add images and keywords
asin.AddImage(new ASINImage("img-001", "asin-001", "https://example.com/image1.jpg"));
asin.AddKeyword(new ASINKeyword("kw-001", "asin-001", "keyword1"));
```

### Generating Reports
```csharp
var reportingService = serviceProvider.GetService<IReportingService>();

// Executive report
var executiveReport = await reportingService.GenerateExecutiveReportAsync("portfolio-001");

// Cluster report
var clusterReport = await reportingService.GenerateClusterReportAsync("cluster-001");

// ASIN report
var asinReport = await reportingService.GenerateASINReportAsync("asin-001");

// Get available reports
var availableReports = await reportingService.GetAvailableReportsAsync("portfolio-001");

// Get report metadata
var reportMetadata = await reportingService.GetReportMetadataAsync("report-001");
```

### Velocity Analysis
```csharp
var velocityEngine = serviceProvider.GetService<IVelocityEngine>();

// Calculate portfolio velocity
var velocity = await velocityEngine.CalculatePortfolioVelocityAsync(
    "portfolio-001", 
    DateTime.UtcNow.AddDays(-30), 
    DateTime.UtcNow
);

// Generate burn-up chart
var burnUpData = await velocityEngine.GenerateBurnUpDataAsync(
    "cluster-001", 
    EntityType.Cluster, 
    DateTime.UtcNow.AddDays(-30), 
    DateTime.UtcNow
);
```

### Bottleneck Detection
```csharp
var bottleneckDetector = serviceProvider.GetService<IBottleneckDetector>();

// Analyze cluster bottlenecks
var analysis = await bottleneckDetector.AnalyzeClusterBottlenecksAsync(cluster);

// Generate recommendations
var recommendations = await bottleneckDetector.GenerateRecommendationsAsync(analysis);

// Predict future bottlenecks
var prediction = await bottleneckDetector.PredictBottlenecksAsync(
    "cluster-001",
    EntityType.Cluster,
    TimeSpan.FromDays(14)
);

// Get bottleneck details
var bottleneckDetails = await bottleneckDetector.GetBottleneckDetailsAsync("bottleneck-001");
```

## Testing

Run the unit tests using:

```bash
dotnet test tests/ExecutionVelocity.Tests
```

The test suite covers:
- Core entity behavior
- Status engine logic
- Velocity calculations
- Bottleneck detection
- Excel integration
- API endpoints
- Report generation
- Data validation

## Future Enhancements

1. **Database Persistence**: Implement repository pattern with Entity Framework Core
2. **Real-time Updates**: SignalR integration for live dashboard updates
3. **Advanced Analytics**: Machine learning for predictive analytics
4. **Web Dashboard**: React/Angular frontend for visualization
5. **API Authentication**: JWT-based security
6. **Background Processing**: Hangfire for scheduled snapshot generation
7. **Notification System**: Email/SMS alerts for critical bottlenecks
8. **Multi-tenancy**: Support for multiple clients/organizations
9. **Data Import/Export**: Enhanced Excel import/export capabilities
10. **Performance Monitoring**: System performance metrics and monitoring

## Contributing

1. Fork the repository
2. Create a feature branch
3. Implement your changes with tests
4. Submit a pull request

## License

This project is licensed under the MIT License.

## Support

For questions or support, please open an issue in the repository.
