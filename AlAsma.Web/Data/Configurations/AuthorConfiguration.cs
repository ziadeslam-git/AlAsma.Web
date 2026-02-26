using AlAsma.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAsma.Web.Data.Configurations;

public class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> e)
    {
        e.ToTable("Authors");
        e.HasIndex(a => a.Code).IsUnique().HasDatabaseName("IX_Authors_Code_Unique");

        e.Property(a => a.Name).HasMaxLength(200).IsRequired();
        e.Property(a => a.Code).HasMaxLength(50).IsRequired();
        e.Property(a => a.PasswordHash).HasMaxLength(500).IsRequired();
        e.Property(a => a.BasicFees).HasPrecision(18, 2);

        // Track timestamps with datetime2 precision in the database and default to UTC now
        e.Property(a => a.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        e.Property(a => a.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        e.HasMany(a => a.Sales)
         .WithOne(s => s.Author)
         .HasForeignKey(s => s.AuthorId)
         .OnDelete(DeleteBehavior.Restrict);
        // Soft-delete and timestamps
        e.Property(a => a.IsDeleted).HasDefaultValue(false);
        e.Property(a => a.DeletedAt).HasColumnType("datetime2").IsRequired(false);

        // Exclude soft-deleted authors by default
        e.HasQueryFilter(a => !a.IsDeleted);

        // NOTE: seeding moved to runtime initializer to avoid embedding sensitive data in migrations.
    }
}
