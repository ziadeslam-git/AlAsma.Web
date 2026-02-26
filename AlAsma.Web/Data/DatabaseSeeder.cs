using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace AlAsma.Web.Data;

public class DatabaseSeeder : IHostedService
{
    private readonly IServiceProvider _services;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(IServiceProvider services, ILogger<DatabaseSeeder> logger)
    {
        _services = services;
        _logger = logger;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = _services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();

            // Apply migrations and seed data asynchronously
            await db.Database.MigrateAsync(cancellationToken);
            await DbInitializer.InitializeAsync(db, config, cancellationToken);

            _logger.LogInformation("Database migrations applied and seeding completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while migrating or initializing the database.");
            throw;
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
