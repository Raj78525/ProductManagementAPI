using API.Models;
using Application.DTOs;
using Application.Interfaces;
using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<PagedResponse<ProductResponseDto>>> GetAll(int page = 1, int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new ErrorResponse { Status = 400, Message = "Page must be at least 1 and pageSize must be between 1 and 100" });
        }

        return Ok(await _productService.GetAllAsync(page, pageSize));
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,User")]
    public async Task<ActionResult<ProductResponseDto>> GetById(int id)
    {
        var product = await _productService.GetByIdAsync(id);
        if (product == null)
        {
            return NotFound(new ErrorResponse { Status = 404, Message = "Product not found" });
        }

        return Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<ProductResponseDto>> Create(ProductRequestDto request)
    {
        var product = await _productService.CreateAsync(request, User.Identity?.Name ?? "Unknown");
        return CreatedAtAction(nameof(GetById), new { id = product.Id, version = "1" }, product);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, ProductRequestDto request)
    {
        var updated = await _productService.UpdateAsync(id, request, User.Identity?.Name ?? "Unknown");
        if (!updated)
        {
            return NotFound(new ErrorResponse { Status = 404, Message = "Product not found" });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _productService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound(new ErrorResponse { Status = 404, Message = "Product not found" });
        }

        return NoContent();
    }
}
