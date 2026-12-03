using BookManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookManagementSystem.Data;

/// <summary>
/// Entity Framework Core database context for the Books Management application.
/// </summary>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");
            entity.Property(b => b.Price).HasPrecision(10, 2);
            entity.Property(b => b.StockQuantity).HasDefaultValue(1);
            entity.Property(b => b.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        });
    }
}
