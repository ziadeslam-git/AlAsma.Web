using AlAsma.Web.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;

namespace AlAsma.Web.Data;

public static class DbInitializer
{
    private const string AdminCode = "ADMIN";

    // Initialize async and create a single admin account if it does not exist.
    // The password is hashed once on first run and stored in the database. Subsequent runs
    // will not overwrite or re-hash the existing admin password.
    // The admin password or its BCrypt hash should be provided via configuration:
    // - ADMIN_PASSWORD_HASH (preferred): a precomputed BCrypt hash
    // - ADMIN_PASSWORD: a plaintext password (will be hashed once)
    public static async Task InitializeAsync(AppDbContext db, IConfiguration config, CancellationToken ct = default)
    {
        // Ensure DB is available
        if (await db.Authors.AnyAsync(a => a.Code == AdminCode && a.IsAdmin, ct))
            return;

        // Prefer a precomputed hash from configuration for security. Fall back to a provided plain password.
        var adminHash = config["ADMIN_PASSWORD_HASH"];
        var adminPassword = config["ADMIN_PASSWORD"];

        if (string.IsNullOrWhiteSpace(adminHash) && string.IsNullOrWhiteSpace(adminPassword))
        {
            // No secret provided — skip creating admin to avoid insecure default.
            return;
        }

        if (string.IsNullOrWhiteSpace(adminHash))
        {
            // Hash provided plain password using BCrypt (only once at creation)
            adminHash = BCrypt.Net.BCrypt.HashPassword(adminPassword!);
        }

        var admin = new Author
        {
            Name = "مدير النظام",
            Code = AdminCode,
            PasswordHash = adminHash,
            IsAdmin = true,
            CreatedAt = DateTime.UtcNow
        };

        await db.Authors.AddAsync(admin, ct);
        await db.SaveChangesAsync(ct);
    }
}
