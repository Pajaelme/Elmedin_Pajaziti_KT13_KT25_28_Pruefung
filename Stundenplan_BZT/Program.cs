using Microsoft.EntityFrameworkCore;
using Stundenplan_BZT.Components;
using Stundenplan_BZT.Models;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// EF Core DbContext
builder.Services.AddDbContext<StundenplanDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StundenplanDB")));

var app = builder.Build();

// Ensure database exists (creates DB from the model if it doesn't exist)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StundenplanDbContext>();
    try
    {
        db.Database.EnsureCreated();
    }
    catch (Exception ex)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Fehler beim Erstellen der StundenplanDB");
    }
}

// Middleware / Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
