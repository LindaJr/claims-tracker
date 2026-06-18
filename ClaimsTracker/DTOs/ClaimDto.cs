using System.ComponentModel.DataAnnotations;
using ClaimsTracker.Models;

namespace ClaimsTracker.DTOs;

// ============================================================
// ClaimDto.cs — Data Transfer Object
// ============================================================
// A DTO (Data Transfer Object) is a simple class whose sole
// purpose is to carry data between layers.
//
// WHY NOT bind forms directly to the Claim entity?
//   1. Security: Users could manipulate hidden fields like Id,
//      ClaimNumber, or CreatedAt if we exposed the entity.
//   2. Validation: [Required], [EmailAddress] etc. belong on the
//      DTO (user input rules), not on the database entity.
//   3. Flexibility: One DTO can serve both Create and Edit pages.
//      The service decides what to do with the data.
//
// DATA FLOW:
//   Browser Form → ClaimDto (validated) → ClaimService → Claim entity → Database
//
// The DTO never touches the database directly — it's just a
// "messenger" between the UI and the service layer.

/// <summary>
/// Carries validated user input for creating or editing a claim.
/// Bound to Blazor EditForm components via @bind-Value.
/// </summary>
public class ClaimDto
{
    [Required(ErrorMessage = "Client name is required.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be 2–100 characters.")]
    public string ClientName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email address is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(200)]
    public string ClientEmail { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required.")]
    [StringLength(1000, MinimumLength = 10, ErrorMessage = "Description must be 10–1000 characters.")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Claim amount is required.")]
    [Range(0.01, 10_000_000, ErrorMessage = "Amount must be between $0.01 and $10,000,000.")]
    public decimal Amount { get; set; }

    [Required(ErrorMessage = "Date of incident is required.")]
    public DateTime DateOfIncident { get; set; } = DateTime.Today;

    /// <summary>
    /// Status is only used when editing an existing claim.
    /// New claims always start as Submitted (enforced in ClaimService).
    /// </summary>
    public ClaimStatus Status { get; set; } = ClaimStatus.Submitted;
}
