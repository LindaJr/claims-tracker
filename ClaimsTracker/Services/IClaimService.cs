using ClaimsTracker.DTOs;
using ClaimsTracker.Models;

namespace ClaimsTracker.Services;

// ============================================================
// IClaimService.cs — Service Interface
// ============================================================
// An INTERFACE defines a CONTRACT — a list of method signatures
// that any implementing class must provide. It says WHAT can be
// done, but not HOW it's done.
//
// WHY USE AN INTERFACE?
//
//   1. DEPENDENCY INJECTION
//      In Program.cs we register:
//        builder.Services.AddScoped<IClaimService, ClaimService>();
//      Components depend on IClaimService (the interface), not
//      on ClaimService (the concrete class). The DI container
//      wires them together at runtime.
//
//   2. TESTABILITY
//      In unit tests you can create a FakeClaimService that
//      implements IClaimService — no real database needed.
//
//   3. LOOSE COUPLING
//      If you ever swap SQLite for SQL Server or an API, you
//      just write a new ClaimService. Pages don't need to change.

/// <summary>
/// Contract defining all business operations for insurance claims.
/// Injected into Blazor pages via @inject IClaimService ClaimService.
/// </summary>
public interface IClaimService
{
    /// <summary>
    /// Returns all claims, newest first.
    /// If searchTerm is provided, filters by client name, claim number, or email.
    /// </summary>
    Task<List<Claim>> GetAllClaimsAsync(string? searchTerm = null);

    /// <summary>
    /// Returns a single claim by its database ID.
    /// Returns null if no claim with that ID exists.
    /// </summary>
    Task<Claim?> GetClaimByIdAsync(int id);

    /// <summary>
    /// Creates a new claim from user input (DTO).
    /// Auto-generates ClaimNumber. Sets status to Submitted.
    /// </summary>
    Task<Claim> CreateClaimAsync(ClaimDto dto);

    /// <summary>
    /// Updates an existing claim's details and status.
    /// Returns null if the claim ID doesn't exist.
    /// </summary>
    Task<Claim?> UpdateClaimAsync(int id, ClaimDto dto);

    /// <summary>
    /// Permanently deletes a claim.
    /// Returns true on success, false if ID not found.
    /// </summary>
    Task<bool> DeleteClaimAsync(int id);

    /// <summary>
    /// Aggregates claim counts and totals for the dashboard.
    /// Uses LINQ aggregation — translates to efficient SQL queries.
    /// </summary>
    Task<DashboardStats> GetDashboardStatsAsync();
}

// ============================================================
// DashboardStats — Result record for aggregated dashboard data
// ============================================================
// A C# record is like a class but:
//   - Immutable by default (properties set once at creation)
//   - Value equality (two records with same values are "equal")
//   - Compact syntax with positional constructor
//
// Perfect for read-only data snapshots like dashboard stats.

/// <summary>
/// Aggregated statistics for the dashboard page.
/// Populated by LINQ Count() and Sum() queries in ClaimService.
/// </summary>
public record DashboardStats(
    int     Total,
    int     Approved,
    int     Rejected,
    int     AwaitingReview,
    int     Paid,
    decimal TotalClaimsAmount,
    decimal ApprovedAmount
);
