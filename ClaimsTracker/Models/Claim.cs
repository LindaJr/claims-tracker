namespace ClaimsTracker.Models;

// ============================================================
// Claim.cs — The Entity Model
// ============================================================
// An "entity" is a plain C# class that Entity Framework Core
// maps to a database table. Each property becomes a column.
//
// EF Core infers the table name from the DbSet<Claim> property
// in ApplicationDbContext ("Claims" table).
//
// The PRIMARY KEY is inferred by convention: a property named
// "Id" (or "ClaimId") is automatically the primary key and will
// be auto-incremented by SQLite.

/// <summary>
/// Represents an insurance claim stored in the database.
/// Maps to the "Claims" table via Entity Framework Core.
/// </summary>
public class Claim
{
    /// <summary>
    /// Primary key — SQLite auto-increments this on INSERT.
    /// EF Core convention: property named "Id" = primary key.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Human-readable business identifier, e.g. "CLM-2026-0001".
    /// Generated in ClaimService, not by the database.
    /// </summary>
    public string ClaimNumber { get; set; } = string.Empty;

    /// <summary>Full name of the person submitting the claim.</summary>
    public string ClientName { get; set; } = string.Empty;

    /// <summary>Contact email for the claimant.</summary>
    public string ClientEmail { get; set; } = string.Empty;

    /// <summary>Detailed description of the incident and claim.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Monetary value of the claim in dollars.
    /// Stored as decimal(18,2) in the database (configured in DbContext).
    /// </summary>
    public decimal Amount { get; set; }

    /// <summary>
    /// Current stage in the claims workflow.
    /// EF Core stores enum values as their underlying integer (0, 1, 2...).
    /// </summary>
    public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;

    /// <summary>When the insured incident occurred.</summary>
    public DateTime DateOfIncident { get; set; }

    /// <summary>
    /// Timestamp when this record was first created (UTC).
    /// Set once in ClaimService.CreateClaimAsync — never changed.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp of the last update (UTC). Null if never edited.
    /// Nullable DateTime? maps to a nullable column in SQLite.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }
}

// ============================================================
// ClaimStatus — Enum for the Claim Lifecycle
// ============================================================
// An enum gives meaningful names to integer values.
// In the database: Submitted=0, InReview=1, Approved=2, etc.
// In C#: we always use the named constants, never raw numbers.

/// <summary>
/// Defines the lifecycle stages of an insurance claim.
/// </summary>
public enum ClaimStatus
{
    /// <summary>Claim has been submitted, waiting for a reviewer.</summary>
    Submitted = 0,

    /// <summary>An adjuster is actively reviewing the claim.</summary>
    InReview = 1,

    /// <summary>Claim has been approved — payout authorised.</summary>
    Approved = 2,

    /// <summary>Claim was rejected (invalid, incomplete, or fraudulent).</summary>
    Rejected = 3,

    /// <summary>Payout has been transferred to the client.</summary>
    Paid = 4
}
