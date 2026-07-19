using Application.DTOs;

namespace Application.Interfaces;

public interface IProductService
{
    Task<PagedResponse<ProductResponseDto>> GetAllAsync(int page, int pageSize);
    Task<ProductResponseDto?> GetByIdAsync(int id);
    Task<ProductResponseDto> CreateAsync(ProductRequestDto request, string userName);
    Task<bool> UpdateAsync(int id, ProductRequestDto request, string userName);
    Task<bool> DeleteAsync(int id);
}
