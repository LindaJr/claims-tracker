using ClaimsTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ClaimsTracker.Data;

// ============================================================
// ApplicationDbContext.cs — The Database Session
// ============================================================
// DbContext is Entity Framework Core's central class.
// Think of it as a "smart gateway" to your database that:
//
//   CHANGE TRACKING
//     EF Core watches all objects loaded through this context.
//     When you modify a property, EF marks it as "Modified".
//     When you call SaveChangesAsync(), EF generates and runs
//     the corresponding UPDATE SQL automatically.
//
//   LINQ → SQL TRANSLATION
//     _context.Claims.Where(c => c.Status == ClaimStatus.Approved)
//     becomes:
//     SELECT * FROM Claims WHERE Status = 2
//
//   UNIT OF WORK
//     Multiple changes are batched and sent to the database in
//     a single transaction when SaveChangesAsync() is called.
//
// LIFETIME: Registered as "Scoped" in Program.cs.
// In Blazor Server: one DbContext per SignalR circuit (browser tab).
// Never share a DbContext across concurrent operations!

/// <summary>
/// EF Core database context for the Claims Tracker application.
/// Provides access to the Claims table and configures the schema.
/// </summary>
public class ApplicationDbContext : DbContext
{
    // --------------------------------------------------------
    // Constructor — receives options via Dependency Injection
    // --------------------------------------------------------
    // ASP.NET Core's DI container calls this constructor and passes
    // in the pre-configured DbContextOptions (connection string,
    // provider settings, logging, etc.) from Program.cs.
    //
    // We pass it to the base DbContext class with : base(options).
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // --------------------------------------------------------
    // DbSet<T> = a Table in the database
    // --------------------------------------------------------
    // DbSet<Claim> represents the "Claims" table.
    // Through this property you can:
    //   Query:  await _context.Claims.Where(...).ToListAsync()
    //   Find:   await _context.Claims.FindAsync(id)
    //   Add:    _context.Claims.Add(newClaim)
    //   Remove: _context.Claims.Remove(existingClaim)
    //   Count:  await _context.Claims.CountAsync()
    //   Sum:    await _context.Claims.SumAsync(c => c.Amount)
    public DbSet<Claim> Claims { get; set; }

    // --------------------------------------------------------
    // OnModelCreating — Fine-tune the database schema
    // --------------------------------------------------------
    // EF Core calls this when building its internal model.
    // We use the ModelBuilder Fluent API to add constraints
    // and column configurations beyond what conventions infer.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Claim>(entity =>
        {
            // UNIQUE INDEX: no two claims can have the same ClaimNumber
            // Enforced at the database level — not just in C#
            entity.HasIndex(c => c.ClaimNumber).IsUnique();

            // DECIMAL PRECISION: 18 total digits, 2 after the decimal point
            // Without this, some databases default to float precision
            entity.Property(c => c.Amount)
                  .HasColumnType("decimal(18,2)");

            // ENUM STORAGE: store as integer (Submitted=0, InReview=1, etc.)
            entity.Property(c => c.Status)
                  .HasConversion<int>();
        });
    }
}
