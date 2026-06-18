using ClaimsTracker.Data;
using ClaimsTracker.DTOs;
using ClaimsTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ClaimsTracker.Services;

// ============================================================
// ClaimService.cs — Business Logic & Data Access
// ============================================================
// This class implements IClaimService and is where all the
// real work happens. It sits between the Blazor UI and the database.
//
// KEY CONCEPTS DEMONSTRATED HERE:
//
//   ASYNC / AWAIT
//     All database operations are I/O-bound (reading/writing to disk
//     over a connection). Instead of blocking a thread while waiting,
//     we use async/await to free the thread for other work.
//
//     async Task<T>  = "this method returns T asynchronously"
//     await someTask = "pause here, release the thread, resume when done"
//
//     Without async/await, 100 simultaneous users would need 100 threads
//     sitting idle waiting for disk I/O. With async, one thread can
//     serve many requests concurrently.
//
//   LINQ (Language Integrated Query)
//     _context.Claims.Where(c => c.Status == ClaimStatus.Approved)
//     This is LINQ — C# query syntax built into the language.
//     EF Core translates LINQ expressions into SQL at runtime.
//     You write type-safe C# and get optimised SQL for free.
//
//   ENTITY MAPPING
//     The service converts ClaimDto (UI input) → Claim (database entity)
//     and vice versa. This keeps the UI and database layers decoupled.

/// <summary>
/// Implements all claim business operations using EF Core and LINQ.
/// Registered as Scoped in Program.cs — one instance per Blazor circuit.
/// </summary>
public class ClaimService : IClaimService
{
    private readonly ApplicationDbContext _context;

    // --------------------------------------------------------
    // Constructor Injection
    // --------------------------------------------------------
    // The DI container reads the constructor and automatically
    // provides the ApplicationDbContext that was registered in Program.cs.
    // We store it as a readonly field — it won't be replaced.
    public ClaimService(ApplicationDbContext context)
    {
        _context = context;
    }

    // ========================================================
    // GET ALL CLAIMS
    // ========================================================
    public async Task<List<Claim>> GetAllClaimsAsync(string? searchTerm = null)
    {
        // IQueryable<Claim> — a QUERY DEFINITION, not yet executed.
        // Think of it as a SQL statement being built up.
        var query = _context.Claims.AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim().ToLower();

            // Add a WHERE clause to the query.
            // EF Core translates this to SQL LIKE or INSTR() in SQLite.
            // The query still hasn't gone to the database yet!
            query = query.Where(c =>
                c.ClientName.ToLower().Contains(term)  ||
                c.ClaimNumber.ToLower().Contains(term) ||
                c.ClientEmail.ToLower().Contains(term));
        }

        // NOW execute the query: add ORDER BY and send to the database.
        // ToListAsync() is the trigger — it sends the SQL, awaits results,
        // and returns a populated List<Claim>.
        return await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    // ========================================================
    // GET CLAIM BY ID
    // ========================================================
    public async Task<Claim?> GetClaimByIdAsync(int id)
    {
        // FindAsync is optimised: it checks EF's in-memory change tracker
        // first before hitting the database. Perfect for primary key lookups.
        // Returns null if not found (hence the nullable Claim? return type).
        return await _context.Claims.FindAsync(id);
    }

    // ========================================================
    // CREATE CLAIM
    // ========================================================
    public async Task<Claim> CreateClaimAsync(ClaimDto dto)
    {
        // MAP: DTO → Entity
        // We deliberately control what gets written to the database.
        // The user cannot set Id, ClaimNumber, or CreatedAt — we do.
        var claim = new Claim
        {
            ClaimNumber    = await GenerateClaimNumberAsync(),
            ClientName     = dto.ClientName.Trim(),
            ClientEmail    = dto.ClientEmail.Trim().ToLower(),
            Description    = dto.Description.Trim(),
            Amount         = dto.Amount,
            Status         = ClaimStatus.Submitted, // Always starts as Submitted
            DateOfIncident = dto.DateOfIncident,
            CreatedAt      = DateTime.UtcNow
        };

        // Tell EF Core to track this new entity
        // Internally marks it as EntityState.Added
        _context.Claims.Add(claim);

        // Flush all pending changes to the database.
        // EF Core generates:
        //   INSERT INTO Claims (ClaimNumber, ClientName, ...) VALUES (...)
        // SQLite populates claim.Id with the auto-incremented value.
        await _context.SaveChangesAsync();

        return claim;
    }

    // ========================================================
    // UPDATE CLAIM
    // ========================================================
    public async Task<Claim?> UpdateClaimAsync(int id, ClaimDto dto)
    {
        // Load the existing entity — EF starts tracking it
        var claim = await _context.Claims.FindAsync(id);
        if (claim is null) return null;

        // Modify tracked properties.
        // EF Core's change tracker detects these changes automatically.
        // It marks the entity as EntityState.Modified.
        claim.ClientName     = dto.ClientName.Trim();
        claim.ClientEmail    = dto.ClientEmail.Trim().ToLower();
        claim.Description    = dto.Description.Trim();
        claim.Amount         = dto.Amount;
        claim.Status         = dto.Status;
        claim.DateOfIncident = dto.DateOfIncident;
        claim.UpdatedAt      = DateTime.UtcNow;

        // EF Core generates:
        //   UPDATE Claims SET ClientName=..., Status=... WHERE Id=@id
        // Only changed columns are included in the SQL.
        await _context.SaveChangesAsync();

        return claim;
    }

    // ========================================================
    // DELETE CLAIM
    // ========================================================
    public async Task<bool> DeleteClaimAsync(int id)
    {
        var claim = await _context.Claims.FindAsync(id);
        if (claim is null) return false;

        // Marks entity as EntityState.Deleted
        _context.Claims.Remove(claim);

        // EF Core generates:
        //   DELETE FROM Claims WHERE Id = @id
        await _context.SaveChangesAsync();

        return true;
    }

    // ========================================================
    // DASHBOARD STATISTICS (LINQ Aggregation)
    // ========================================================
    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        // Each CountAsync / SumAsync call makes one round-trip to the database.
        // EF Core translates these LINQ expressions to SQL aggregate functions:
        //   CountAsync()                → SELECT COUNT(*) FROM Claims
        //   CountAsync(predicate)       → SELECT COUNT(*) FROM Claims WHERE ...
        //   SumAsync(c => c.Amount)     → SELECT SUM(Amount) FROM Claims

        var total    = await _context.Claims.CountAsync();
        var approved = await _context.Claims.CountAsync(c => c.Status == ClaimStatus.Approved);
        var rejected = await _context.Claims.CountAsync(c => c.Status == ClaimStatus.Rejected);
        var paid     = await _context.Claims.CountAsync(c => c.Status == ClaimStatus.Paid);

        // "Awaiting Review" = all claims that still need action
        var awaiting = await _context.Claims.CountAsync(c =>
            c.Status == ClaimStatus.Submitted ||
            c.Status == ClaimStatus.InReview);

        // Guard against SUM on empty table (returns NULL in SQL → exception in C#)
        var totalAmount = total > 0
            ? await _context.Claims.SumAsync(c => c.Amount)
            : 0m;

        var approvedAmount = approved > 0
            ? await _context.Claims
                .Where(c => c.Status == ClaimStatus.Approved)
                .SumAsync(c => c.Amount)
            : 0m;

        // Create and return the immutable record
        return new DashboardStats(total, approved, rejected, awaiting, paid, totalAmount, approvedAmount);
    }

    // --------------------------------------------------------
    // PRIVATE HELPER: Generate sequential claim numbers
    // --------------------------------------------------------
    private async Task<string> GenerateClaimNumberAsync()
    {
        var year = DateTime.Now.Year;

        // Count claims created this calendar year to get next sequence number
        // LINQ: SELECT COUNT(*) FROM Claims WHERE strftime('%Y', CreatedAt) = '2026'
        var countThisYear = await _context.Claims
            .Where(c => c.CreatedAt.Year == year)
            .CountAsync();

        // Format: CLM-2026-0001, CLM-2026-0002, etc.
        return $"CLM-{year}-{(countThisYear + 1):D4}";
    }
}
