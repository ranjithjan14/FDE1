# FDE1 - Financial Data Engine

## Overview

FDE1 is an ASP.NET Web API application designed to calculate and analyze portfolio performance metrics. It computes daily returns for investment portfolios, compares them against benchmarks, and identifies when portfolio performance deviates significantly from expected benchmarks.

## Project Structure

```
FDE1/
├── FDE1/                           # Main Web API project (.NET Framework 4.8)
│   ├── Controllers/
│   │   ├── PerformanceController.cs  # HTTP endpoints for performance calculations
│   │   ├── HomeController.cs
│   │   └── ValuesController.cs
│   ├── Services/
│   │   ├── IPerformanceService.cs    # Service interface
│   │   └── PerformanceService.cs     # Service implementation
│   ├── Repositories/
│   │   ├── IPerformanceRepository.cs # Data access interface
│   │   └── PerformanceRepository.cs  # Data access implementation
│   ├── Business/
│   │   └── PerformanceCalculator.cs  # Core calculation logic
│   ├── DTOs/
│   │   ├── PerformanceRequestDto.cs  # Request model
│   │   └── PerformanceResponseDto.cs # Response model
│   ├── Models/
│   │   └── PerformanceResult.cs
│   ├── App_Start/                    # Configuration
│   │   ├── AutofacConfig.cs          # Dependency injection setup
│   │   ├── WebApiConfig.cs
│   │   ├── RouteConfig.cs
│   │   ├── FilterConfig.cs
│   │   ├── BundleConfig.cs
│   │   └── SwaggerConfig.cs
│   ├── Areas/HelpPage/               # ASP.NET Help Page documentation
│   └── Global.asax.cs
│
└── FDE1.Tests/                       # Unit Test project (.NET Framework 4.8)
    └── PerformanceServiceTests.cs    # Service tests with NUnit
```

## Core Features

### 1. Portfolio Performance Calculation
- **Portfolio Return %**: Calculated as `((EndValue - StartValue - NetCashFlow) / StartValue) × 100`
- **Benchmark Return %**: Calculated as `((BenchmarkEndValue - BenchmarkStartValue) / BenchmarkStartValue) × 100`
- **Excess Return %**: Difference between portfolio return and benchmark return

### 2. Validation
The service validates all input parameters and returns detailed error messages for invalid data:
- PortfolioId must not be empty
- ValuationDate must be provided (not default)
- BeginMarketValue must be provided
- EndMarketValue must be provided
- NetCashFlow must be provided
- Benchmark values must be provided for comparison

### 3. Performance Status Classification
- **VALID**: Portfolio performance is within acceptable range (≤ 2% excess return)
- **REVIEW_REQUIRED**: Portfolio excess return exceeds 2% threshold - requires review
- **INVALID_INPUT**: Input validation failed

## Data Models

### PerformanceRequestDto
```csharp
public class PerformanceRequestDto
{
    public string PortfolioId { get; set; }
    public DateTime ValuationDate { get; set; }
    public decimal? BeginMarketValue { get; set; }
    public decimal? EndMarketValue { get; set; }
    public decimal? NetCashFlow { get; set; }
    public decimal? BenchmarkReturnPCT { get; set; }
    public decimal? BenchmarkStartValue { get; set; }
    public decimal? BenchmarkEndValue { get; set; }
    public string Currency { get; set; }
    public string RequestedBy { get; set; }
}
```

### PerformanceResponseDto
```csharp
public class PerformanceResponseDto
{
    public string PortfolioId { get; set; }
    public DateTime ValuationDate { get; set; }
    public decimal PortfolioReturnPCT { get; set; }
    public decimal BenchmarkReturnPCT { get; set; }
    public decimal ExcessReturnPCT { get; set; }
    public string Status { get; set; }           // VALID | REVIEW_REQUIRED | INVALID_INPUT
    public List<string> Reasons { get; set; }    // Validation error messages
    public DateTime ProcessedAt { get; set; }
}
```

## API Endpoints

### POST /api/performance/daily-return
Processes a daily return calculation for a portfolio.

**Request Body:**
```json
{
  "portfolioId": "P1",
  "valuationDate": "2024-01-15T00:00:00Z",
  "beginMarketValue": 1000,
  "endMarketValue": 1020,
  "netCashFlow": 0,
  "benchmarkStartValue": 100,
  "benchmarkEndValue": 101,
  "currency": "USD",
  "requestedBy": "user@example.com"
}
```

**Response (Success):**
```json
{
  "portfolioId": "P1",
  "valuationDate": "2024-01-15T00:00:00Z",
  "portfolioReturnPCT": 2.0,
  "benchmarkReturnPCT": 1.0,
  "excessReturnPCT": 1.0,
  "status": "VALID",
  "reasons": [],
  "processedAt": "2024-01-15T10:30:45.123Z"
}
```

**Response (Invalid Input):**
```json
{
  "status": "INVALID_INPUT",
  "reasons": [
    "PortfolioId is empty.",
    "ValuationDate is not provided."
  ]
}
```

## Architecture

### Design Patterns Used
- **Dependency Injection**: Autofac for IoC container management
- **Repository Pattern**: `IPerformanceRepository` abstraction for data access
- **Service Pattern**: `IPerformanceService` for business logic
- **DTO Pattern**: Request/Response DTOs for API contracts
- **Static Utility Pattern**: `PerformanceCalculator` for calculation logic

### Technology Stack
- **Framework**: ASP.NET Web API (.NET Framework 4.8)
- **Testing**: NUnit 4.6.1 with async test support
- **Mocking**: Moq 4.20.72
- **Dependency Injection**: Autofac 6.4.0
- **Documentation**: Swagger/OpenAPI via SwaggerHub
- **Assertions**: FluentAssertions 8.10.0

## Getting Started

### Prerequisites
- .NET Framework 4.8
- Visual Studio 2022+ or Visual Studio Professional 2026
- NuGet Package Manager

### Installation
1. Clone the repository:
   ```bash
   git clone https://github.com/ranjithjan14/FDE1.git
   cd FDE1
   ```

2. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

3. Build the solution:
   ```bash
   dotnet build
   ```

### Running the Application
1. Set FDE1 as the startup project
2. Press `F5` or click "Start Debugging"
3. The API will be available at `http://localhost:<port>/api/performance/daily-return`

### Running Tests
1. Open Test Explorer: **Test** → **Test Explorer**
2. Select **PerformanceServiceTests**
3. Click "Run All" or use keyboard shortcut **Ctrl+R, A**

Tests include:
- `ValidInput_ReturnsValidStatus`: Validates correct calculation for normal scenario
- `ExcessGreaterThan2Percent_ReturnsReviewRequired`: Tests threshold detection
- `InvalidInput_ReturnsInvalidInput`: Validates error handling

## Configuration

### Dependency Injection Setup (Autofac)
Edit `App_Start/AutofacConfig.cs` to configure service registrations:
```csharp
builder.RegisterType<PerformanceRepository>().As<IPerformanceRepository>().SingleInstance();
builder.RegisterType<PerformanceService>().As<IPerformanceService>();
```

### Swagger Documentation
Swagger UI is available at `/swagger` (when configured in SwaggerConfig.cs)

## Development Guidelines

### Code Style
- Use async/await for asynchronous operations
- Follow C# naming conventions (PascalCase for public members)
- Add XML documentation comments for public APIs
- Keep business logic in `Business/PerformanceCalculator.cs`
- Keep data access in `Repositories/`
- Keep orchestration in `Services/`

### Adding New Features
1. Define DTOs in `DTOs/` folder
2. Add business logic to `PerformanceCalculator.cs`
3. Extend `IPerformanceService` interface
4. Implement in `PerformanceService.cs`
5. Add controller endpoint in `PerformanceController.cs`
6. Add unit tests in `FDE1.Tests/`

## Performance Considerations

- The `PerformanceCalculator` uses static methods to avoid object instantiation overhead
- Repository pattern allows for caching strategies to be implemented
- Async/await prevents thread pool starvation for high-volume scenarios

## Security

- Input validation is performed on all portfolio data
- Consider implementing authentication/authorization in production
- API uses standard HTTP status codes (400 for bad requests, 500 for server errors)
- No sensitive data is logged by default


## Support

For issues, questions, or feature requests, please open an issue on GitHub at:
https://github.com/ranjithjan14/FDE1/issues

## Version History

### v1.0.0 (Current)
- Initial release
- Daily portfolio return calculation
- Benchmark comparison
- Performance status classification
- Unit test coverage for core functionality
