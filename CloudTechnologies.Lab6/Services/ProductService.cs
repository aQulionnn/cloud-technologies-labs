using CloudTechnologies.Lab6.Data;
using CloudTechnologies.Lab6.Models;
using Microsoft.EntityFrameworkCore;

namespace CloudTechnologies.Lab6.Services;

public class ProductService(IDbContextFactory<AppDbContext> factory)
{
    public async Task<List<Product>> GetAllAsync()
    {
        await using var db = await factory.CreateDbContextAsync();

        return await db.Products
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();

        return await db.Products.FindAsync(id);
    }

    public async Task AddAsync(Product product)
    {
        await using var db = await factory.CreateDbContextAsync();

        db.Products.Add(product);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Product product)
    {
        await using var db = await factory.CreateDbContextAsync();

        db.Products.Update(product);
        await db.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        await using var db = await factory.CreateDbContextAsync();

        var product = await db.Products.FindAsync(id);

        if (product is null)
            return;

        db.Products.Remove(product);
        await db.SaveChangesAsync();
    }

    public async Task<List<Product>> SearchAsync(
        string? search,
        ProductCategory? category)
    {
        await using var db = await factory.CreateDbContextAsync();

        var query = db.Products.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.Name.Contains(search));

        if (category.HasValue)
            query = query.Where(p => p.Category == category);

        return await query
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}