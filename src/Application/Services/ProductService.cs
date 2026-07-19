using Application.DTOs;
using Application.Interfaces;
using AutoMapper;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService(IProductRepository productRepository, IMapper mapper)
    {
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PagedResponse<ProductResponseDto>> GetAllAsync(int page, int pageSize)
    {
        var result = await _productRepository.GetAllAsync(page, pageSize);
        return new PagedResponse<ProductResponseDto>
        {
            TotalCount = result.TotalCount,
            CurrentPage = page,
            PageSize = pageSize,
            Data = _mapper.Map<ICollection<ProductResponseDto>>(result.Products)
        };
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        return product == null ? null : _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductRequestDto request, string userName)
    {
        var product = _mapper.Map<Product>(request);
        product.CreatedBy = userName;
        product.CreatedOn = DateTime.UtcNow;
        await _productRepository.AddAsync(product);
        return _mapper.Map<ProductResponseDto>(product);
    }

    public async Task<bool> UpdateAsync(int id, ProductRequestDto request, string userName)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        product.ProductName = request.ProductName;
        product.ModifiedBy = userName;
        product.ModifiedOn = DateTime.UtcNow;
        await _productRepository.UpdateAsync(product);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        await _productRepository.DeleteAsync(product);
        return true;
    }
}
