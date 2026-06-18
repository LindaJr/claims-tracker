using ClaimsTracker.Data;
using ClaimsTracker.Services;
using Microsoft.EntityFrameworkCore;

// ============================================================
// PROGRAM.CS — Application Entry Point
// ============================================================
// This file configures and launches the web application.
// Think of it in three phases:
//   1. BUILDER  — register all services (Dependency Injection)
//   2. STARTUP  — create the database, seed data
//   3. PIPELINE — configure middleware and start listening

var builder = WebApplication.CreateBuilder(args);

// ----------------------------------------------------------
// 1. BLAZOR SERVER SETUP
// ----------------------------------------------------------
// Blazor Server uses SignalR (WebSockets) to maintain a live
// connection between the browser and server.
//
// When you click a button in Blazor:
//   Browser → SignalR → Server (C# runs) → diff sent back → Browser UI updates
//
// No page reload. No separate API. Pure C#.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ----------------------------------------------------------
// 2. DATABASE (Entity Framework Core + SQLite)
// ----------------------------------------------------------
// EF Core is an ORM — Object-Relational Mapper.
// It translates C# LINQ queries to SQL so you never write raw SQL.
//
// DbContext is EF Core's core class. It:
//   - Tracks which C# objects have changed
//   - Translates LINQ → SQL
//   - Manages INSERT / UPDATE / DELETE / SELECT
//
// AddDbContext registers it as "Scoped" — one instance per
// Blazor circuit (SignalR connection per browser tab).
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----------------------------------------------------------
// 3. DEPENDENCY INJECTION (DI) — Register IClaimService
// ----------------------------------------------------------
// DI is a design pattern where classes declare their dependencies
// and the framework creates and injects them automatically.
//
// Here we say: "whenever a class asks for IClaimService,
// give it a ClaimService instance."
//
// Blazor pages use @inject IClaimService ClaimService
// They never call `new ClaimService()` directly — loose coupling!
builder.Services.AddScoped<IClaimService, ClaimService>();

var app = builder.Build();

// ----------------------------------------------------------
// 4. DATABASE CREATION & SEEDING ON STARTUP
// ----------------------------------------------------------
// CreateScope creates a temporary DI scope to resolve services.
// We use it here (outside the normal request pipeline) to:
//   a) Create the SQLite file and tables if they don't exist
//   b) Populate sample data so the dashboard isn't empty
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // EnsureCreatedAsync: looks at your DbContext and entity classes,
    // generates CREATE TABLE SQL, and runs it — only if the DB is new.
    // (For production apps, use Migrations instead for schema versioning)
    await context.Database.EnsureCreatedAsync();

    // Seed 12 sample claims on first run
    await SeedData.InitializeAsync(context);
}

// ----------------------------------------------------------
// 5. MIDDLEWARE PIPELINE
// ----------------------------------------------------------
// Middleware = code that runs on every HTTP request/response.
// The ORDER matters — each piece wraps the next.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // Serves wwwroot files (CSS, JS, images)
app.UseAntiforgery();   // CSRF protection for Blazor forms

// Register App.razor as the root component
// All routes are discovered from Pages inside this component tree
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
