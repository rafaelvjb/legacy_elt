# FinanceHub Data Pipeline Platform

This repository contains a modernized .NET 8 modular-monolith that demonstrates how FinanceHub orchestrates end-to-end ELT workloads across staging, golden, and export lanes. The solution follows Clean Architecture, embraces CQRS with MediatR, and wires scheduling via Quartz triggers that fan into Hangfire jobs for asynchronous execution.

## Solution layout

```
FinanceHub.DataPipeline.sln
├── Directory.Build.props
├── src
│   ├── Api
│   │   ├── FinanceHub.Api.Host                  # ASP.NET Core host + FastEndpoints setup
│   │   └── _Modules
│   │       ├── Core/FinanceHub.Modules.Core    # Job orchestration + shared EF infrastructure
│   │       ├── FinProducts
│   │       │   ├── FinanceHub.Modules.FinProducts.Contracts
│   │       │   └── Loan/FinanceHub.Modules.FinProducts.Loan
│   │       └── Shared/FinanceHub.Modules.Shared
│   └── Scheduling
│       ├── FinanceHub.Scheduling.Quartz        # Quartz job triggers
│       └── FinanceHub.Scheduling.Hangfire      # Hangfire async job implementations
```

## Highlights

- **CQRS/MediatR** – Commands and handlers live inside their respective modules. Contracts are isolated so Quartz/Hangfire can trigger them without referencing the concrete implementations.
- **Repository + Unit of Work** – `EfRepository` and `EfUnitOfWork` provide thin EF Core abstractions that are reused in the product modules.
- **Three-lane loan pipeline** – The loan module contains staging/golden/export services, data source adapters, FastEndpoints, and EF Core contexts for FHStaging & FinanceHub databases.
- **Scheduling bridge** – Quartz jobs call the HTTP endpoints while Hangfire executes the heavy lifting through MediatR commands.
- **Shared middleware** – A reusable exception handler plus health checks are registered through the shared module.

## Getting started

1. **Restore dependencies**
   ```bash
   dotnet restore FinanceHub.DataPipeline.sln
   ```
2. **Update connection strings** in `src/Api/FinanceHub.Api.Host/appsettings.json` to point at your SQL Server instances.
3. **Run EF migrations** (not yet included) for `CoreDb`, `LoanStagingDb`, and `LoanGoldenDb` if you want to persist data locally.
4. **Run the API**
   ```bash
   dotnet run --project src/Api/FinanceHub.Api.Host/FinanceHub.Api.Host.csproj
   ```
5. **Trigger jobs** – Call the FastEndpoints (e.g., `POST /loan-staging/source-data`) or rely on the Quartz scheduler + Hangfire dashboard exposed at `/hangfire`.

> **Note:** The execution environment used to author this commit did not include the .NET SDK or outbound network access, so package restore and compilation could not be validated. The solution files and project references are provided to unblock local development where the .NET 8 SDK is available.
