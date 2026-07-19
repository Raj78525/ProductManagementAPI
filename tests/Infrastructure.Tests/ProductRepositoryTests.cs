using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Tests;

public class ProductRepositoryTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsProductsAndCount()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        await using var context = new ApplicationDbContext(options);
        await context.Products.AddAsync(new Product { ProductName = "Mouse", CreatedBy = "admin", CreatedOn = DateTime.UtcNow });
        await context.SaveChangesAsync();
        var repository = new ProductRepository(context);

        var result = await repository.GetAllAsync(1, 10);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Products);
    }
}
