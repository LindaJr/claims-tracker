using ClaimsTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace ClaimsTracker.Data;

/// <summary>
/// Seeds the database with realistic sample claims on first run.
/// Called from Program.cs after EnsureCreatedAsync().
/// Only runs if the Claims table is empty — safe to call every startup.
/// </summary>
public static class SeedData
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        // AnyAsync() translates to: SELECT COUNT(*) > 0 FROM Claims
        // If we already have data, don't seed again
        if (await context.Claims.AnyAsync())
            return;

        // Fixed seed so generated amounts are reproducible
        var random = new Random(42);

        var clients = new[]
        {
            ("Alice Johnson",       "alice.johnson@email.com"),
            ("Robert Smith",        "robert.smith@email.com"),
            ("Maria Garcia",        "maria.garcia@email.com"),
            ("David Lee",           "david.lee@email.com"),
            ("Sarah Williams",      "sarah.w@email.com"),
            ("James Brown",         "james.brown@email.com"),
            ("Emily Davis",         "emily.davis@email.com"),
            ("Michael Wilson",      "m.wilson@email.com"),
            ("Jennifer Martinez",   "j.martinez@email.com"),
            ("Thomas Anderson",     "t.anderson@email.com"),
            ("Lisa Taylor",         "lisa.taylor@email.com"),
            ("Christopher Moore",   "c.moore@email.com"),
        };

        var descriptions = new[]
        {
            "Vehicle collision on highway — rear-end damage to bumper and trunk. Third-party at fault.",
            "Water damage from burst pipe in kitchen, affecting flooring and lower cabinetry.",
            "Medical expenses following a workplace slip-and-fall injury. Physiotherapy required for 8 weeks.",
            "Home burglary — electronics, jewellery, and a laptop reported stolen.",
            "Electrical fault in garage causing fire damage to structure and two vehicles.",
            "Severe hailstorm damage to roof tiles and two ground-floor windows.",
            "Personal injury from slip at a commercial property — medical and rehabilitation costs.",
            "Wind damage to rear fence and garden structures after storm.",
            "Bicycle struck by turning vehicle. Personal injury and bike replacement claim.",
            "Flash flooding caused water ingress into basement — flooring and contents damaged.",
            "Vehicle stolen from secured car park. Total loss claim filed with police report.",
            "Dog bite injury sustained during a delivery. Medical costs and lost income claimed.",
        };

        var statuses = new[]
        {
            ClaimStatus.Approved,
            ClaimStatus.InReview,
            ClaimStatus.Submitted,
            ClaimStatus.Paid,
            ClaimStatus.Rejected,
            ClaimStatus.Approved,
            ClaimStatus.InReview,
            ClaimStatus.Submitted,
            ClaimStatus.Approved,
            ClaimStatus.Rejected,
            ClaimStatus.Paid,
            ClaimStatus.InReview,
        };

        var claims = new List<Claim>();
        var baseDate = DateTime.UtcNow.AddMonths(-6);

        for (int i = 0; i < clients.Length; i++)
        {
            var createdAt = baseDate.AddDays(random.Next(0, 180));
            var (name, email) = clients[i];
            var status = statuses[i];

            claims.Add(new Claim
            {
                ClaimNumber    = $"CLM-{createdAt.Year}-{(i + 1):D4}",
                ClientName     = name,
                ClientEmail    = email,
                Description    = descriptions[i],
                // Random amounts between $1,000 and $50,000, rounded to 2dp
                Amount         = Math.Round((decimal)(random.NextDouble() * 49000 + 1000), 2),
                Status         = status,
                DateOfIncident = createdAt.AddDays(-random.Next(1, 30)),
                CreatedAt      = createdAt,
                // Claims that have been actioned have an UpdatedAt timestamp
                UpdatedAt      = status != ClaimStatus.Submitted
                                    ? createdAt.AddDays(random.Next(1, 14))
                                    : null
            });
        }

        // AddRange stages all 12 entities for INSERT
        context.Claims.AddRange(claims);

        // SaveChangesAsync executes a single batched INSERT statement
        await context.SaveChangesAsync();
    }
}
