using CatalogOrder.Application.Products.Models;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Application.Products
{
    public interface IProductService
    {
        Task<ProductDto?> GetByIdAsync(Guid id);
        Task<PagedResult<ProductDto>> GetAllAsync(int page = 1, int pageSize = 10);
        Task<ProductDto> CreateAsync(CreateProductDto createDto);
        Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto updateDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
