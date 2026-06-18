# Insurance Claims Tracker

A full-stack **Insurance Claims Tracker** built with **Blazor Server (.NET 8)**, **Entity Framework Core**, and **SQLite**.

Built as a portfolio project to demonstrate real-world C# and ASP.NET Core skills relevant to the insurance software industry.

---

## Features

- **Dashboard** — live stats: Total, Approved, Rejected, Awaiting Review, Paid, Total Value
- **Claims List** — searchable, sortable table with inline delete confirmation
- **Create Claim** — validated form with auto-generated claim numbers (`CLM-YYYY-XXXX`)
- **Edit Claim** — update status, details, and view audit timestamps
- **Delete Claim** — two-step inline confirmation

## Tech Stack

| Layer | Technology |
|---|---|
| Frontend | Blazor Server (.NET 8) |
| Backend | C# / ASP.NET Core |
| ORM | Entity Framework Core 8 |
| Database | SQLite (file-based, zero-install) |
| Styling | Vanilla CSS (dark mode) |

## Claim Statuses

`Submitted` → `In Review` → `Approved` → `Paid`  
`Submitted` → `In Review` → `Rejected`

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 Community (or any .NET-compatible IDE)

### Run locally

```bash
git clone https://github.com/YOUR_USERNAME/claims-tracker.git
cd claims-tracker/ClaimsTracker
dotnet run
```

Or open `ClaimsTracker.sln` in Visual Studio 2022 and press **F5**.

The SQLite database (`claims.db`) is created automatically on first run, seeded with 12 sample claims.

## Project Structure

```
ClaimsTracker/
├── Models/          # Claim entity + ClaimStatus enum
├── DTOs/            # ClaimDto (form input model)
├── Data/            # ApplicationDbContext + SeedData
├── Services/        # IClaimService + ClaimService (LINQ, async/await)
└── Components/
    ├── Layout/      # MainLayout + NavMenu
    └── Pages/       # Dashboard, ClaimsList, CreateClaim, EditClaim
```

## Key Concepts Demonstrated

- **Blazor Server** — C# UI with real-time SignalR connection
- **Entity Framework Core** — LINQ → SQL, change tracking, DbContext
- **Dependency Injection** — `IClaimService` registered and injected via `@inject`
- **DTOs** — separation of form input from database entities
- **async/await** — non-blocking database I/O throughout
- **Data Annotations** — `[Required]`, `[EmailAddress]`, `[Range]` validation
