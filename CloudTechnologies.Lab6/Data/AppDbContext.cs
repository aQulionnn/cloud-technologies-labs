using CloudTechnologies.Lab6.Models;
using Microsoft.EntityFrameworkCore;

namespace CloudTechnologies.Lab6.Data;

public class AppDbContext(DbContextOptions options)
    : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("products");

            entity.HasKey(p => p.Id);

            entity.Property(p => p.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();

            entity.Property(p => p.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(p => p.Description)
                .HasColumnName("description");

            entity.Property(p => p.Category)
                .HasColumnName("category")
                .HasMaxLength(50)
                .HasConversion<string>();

            entity.Property(p => p.Price)
                .HasColumnName("price")
                .HasPrecision(10, 2);

            entity.Property(p => p.Quantity)
                .HasColumnName("quantity");
        });
    }
}