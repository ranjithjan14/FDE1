Create a production-ready ASP.NET Core Web API in C#  POST  API endpoint 

POST /api/performance/daily-return



**Business Requirements:**

1)The API accepts a portfolio valuation request and calculates:

a. Daily Return %

b. Benchmark Return %

c. Excess Return %

d. Validation Status

e. INVALID\_INPUT – rejects if Begin market value is less than Zero and EndMarket value is not equal to zero and reject if currency is missing 



**Business Formula**

Portfolio Return =((EndValue - StartValue - NetCashFlow) / StartValue) ×100

Benchmark Return =((BenchmarkEndValue - BenchmarkStartValue) / BenchmarkStartValue) ×100

Excess Return = Portfolio Return - Benchmark Return



**2.Create the following endpoints:**

POST /api/performance/daily-return

**3)Request**:

\- PortfolioId

\- ValuationDate

\- BaginMarketValue

\- EndMarketValue

\- NetCashFlow

\- BenchmarkReturnPCT

\- Currency

\-ReuestedBy

**Response**:

\-PortfolioId

\- ValuationDate

\-PortfolioReturnPCT

\- BenchmarkReturnPCT

\-ExcessReturnPCT

\-Status

\-reasons

\-ProcessedAT



4)For implementing use below 

Use .NET Frame work Web API

Use Clean Architecture

Use SOLID principles

Use Dependency Injection

Use DTOs

Use Services

Use Repository pattern 









