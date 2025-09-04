using CatalogOrder.Application.Customers.Models;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Application.Customers
{
    public interface ICustomerService
    {
        Task<CustomerDto?> GetByIdAsync(Guid id);
        Task<List<CustomerDto>> GetAllAsync(int page = 1, int pageSize = 10);
        Task<PagedResult<CustomerDto>> GetPagedAsync(int page = 1, int pageSize = 10);
        Task<CustomerDto> CreateAsync(CreateCustomerDto createDto);
        Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto updateDto);
        Task<bool> DeleteAsync(Guid id);
    }
}
