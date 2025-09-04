using CatalogOrder.Application.Common.Models;
using CatalogOrder.Application.Orders.Models;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Application.Orders
{
    public interface IOrderService
    {
        Task<PagedResult<OrderDto>> GetAllAsync(int pageNumber, int pageSize);
        Task<OrderDto?> GetByIdAsync(Guid id);
        Task<List<OrderSummaryDto>> GetByCustomerIdAsync(Guid customerId);
        Task<OrderDto> CreateAsync(CreateOrderDto createDto, string idempotencyKey);
        Task<OrderDto> UpdateAsync(Guid id, UpdateOrderDto updateDto);
        Task<OrderDto> UpdateStatusAsync(Guid id, string status);
    }
}
