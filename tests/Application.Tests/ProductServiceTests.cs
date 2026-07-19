using Application.DTOs;
using Application.Interfaces;
using Application.Mapping;
using Application.Services;
using AutoMapper;
using Domain.Entities;
using Moq;

namespace Application.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        var configuration = new MapperConfiguration(options => options.AddProfile<ProductMappingProfile>());
        _service = new ProductService(_repository.Object, configuration.CreateMapper());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsPagedProducts()
    {
        var products = new List<Product> { new() { Id = 1, ProductName = "Keyboard", CreatedBy = "admin", CreatedOn = DateTime.UtcNow } };
        _repository.Setup(x => x.GetAllAsync(1, 10)).ReturnsAsync((products, 1));

        var result = await _service.GetAllAsync(1, 10);

        Assert.Equal(1, result.TotalCount);
        Assert.Single(result.Data);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct()
    {
        _repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(new Product { Id = 1, ProductName = "Keyboard", CreatedBy = "admin", CreatedOn = DateTime.UtcNow });

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Keyboard", result.ProductName);
    }

    [Fact]
    public async Task CreateAsync_AddsProduct()
    {
        _repository.Setup(x => x.AddAsync(It.IsAny<Product>())).Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(new ProductRequestDto { ProductName = "Keyboard" }, "admin");

        _repository.Verify(x => x.AddAsync(It.Is<Product>(p => p.ProductName == "Keyboard" && p.CreatedBy == "admin")), Times.Once);
        Assert.Equal("Keyboard", result.ProductName);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesExistingProduct()
    {
        var product = new Product { Id = 1, ProductName = "Old", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        _repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);
        _repository.Setup(x => x.UpdateAsync(product)).Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(1, new ProductRequestDto { ProductName = "New" }, "admin");

        Assert.True(result);
        Assert.Equal("New", product.ProductName);
        _repository.Verify(x => x.UpdateAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeletesExistingProduct()
    {
        var product = new Product { Id = 1, ProductName = "Keyboard", CreatedBy = "admin", CreatedOn = DateTime.UtcNow };
        _repository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(product);
        _repository.Setup(x => x.DeleteAsync(product)).Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _repository.Verify(x => x.DeleteAsync(product), Times.Once);
    }
}
