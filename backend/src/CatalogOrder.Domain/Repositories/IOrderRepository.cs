using CatalogOrder.Domain.Common;
using CatalogOrder.Domain.Entities;

namespace CatalogOrder.Domain.Repositories
{
    public interface IOrderRepository
    {
        Task<PagedResult<Order>> GetAllAsync(int pageNumber, int pageSize);
        Task<Order?> GetByIdAsync(Guid id);
        Task<List<Order>> GetByCustomerIdAsync(Guid customerId);
        Task<Order> CreateAsync(Order order);
        Task UpdateAsync(Order order);
        Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey);
    }
}
