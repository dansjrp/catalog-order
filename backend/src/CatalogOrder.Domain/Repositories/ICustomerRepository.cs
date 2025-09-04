using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Domain.Repositories
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(Guid id);
        Task<List<Customer>> GetAllAsync(int page = 1, int pageSize = 10);
        Task<PagedResult<Customer>> GetPagedAsync(int page = 1, int pageSize = 10);
        Task<Customer> CreateAsync(Customer customer);
        Task UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByDocumentAsync(string document);
    }
}
