using AlAsma.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AlAsma.Web.Data.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> e)
    {
        e.ToTable("Sales");

        e.Property(s => s.BookTitle).HasMaxLength(300).IsRequired();
        e.Property(s => s.SalePrice).HasPrecision(18, 2);
        e.Property(s => s.BasicExpenses).HasPrecision(18, 2);
        e.Property(s => s.TotalAmount).HasPrecision(18, 2);
        e.Property(s => s.StoreLocation).HasMaxLength(200);

        // Track timestamps and dates with datetime2 to avoid precision/rounding issues.
        e.Property(s => s.CreatedAt)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        e.Property(s => s.UpdatedAt)
            .HasColumnType("datetime2")
            .IsRequired(false);

        e.Property(s => s.SaleDate)
            .HasColumnType("datetime2")
            .HasDefaultValueSql("GETUTCDATE()");

        // Soft-delete support
        e.Property(s => s.IsDeleted).HasDefaultValue(false);
        e.Property(s => s.DeletedAt).HasColumnType("datetime2").IsRequired(false);
        e.HasQueryFilter(s => !s.IsDeleted);

        e.HasIndex(s => s.AuthorId).HasDatabaseName("IX_Sales_AuthorId");
        e.HasIndex(s => s.SaleDate).HasDatabaseName("IX_Sales_SaleDate");
    }
}
