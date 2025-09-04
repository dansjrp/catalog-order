using CatalogOrder.Domain.Common;
using CatalogOrder.Domain.Entities;

namespace CatalogOrder.Domain.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<PagedResult<Product>> GetAllAsync(int page = 1, int pageSize = 10);
        Task<Product> CreateAsync(Product product);
        Task UpdateAsync(Product product);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsBySkuAsync(string sku);
        Task<Product?> GetBySkuAsync(string sku);
    }
}
