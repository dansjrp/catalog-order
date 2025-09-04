using CatalogOrder.Domain.Common;
using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Repositories;
using CatalogOrder.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Dapper;
using System.Data;

namespace CatalogOrder.Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Order>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            var query = _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Include(o => o.Customer)
                .OrderByDescending(o => o.CreatedAt);

            var totalItems = await query.CountAsync();
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Order>(items, totalItems, pageNumber, pageSize);
        }

        public async Task<Order?> GetByIdAsync(Guid id)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetByCustomerIdAsync(Guid customerId)
        {
            return await _context.Orders
                .Include(o => o.Items)
                .ThenInclude(i => i.Product)
                .Where(o => o.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task<Order> CreateAsync(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }

        public async Task UpdateAsync(Order order)
        {
            using var connection = _context.Database.GetDbConnection();
            if (connection.State != ConnectionState.Open)
                await connection.OpenAsync();

            using var transaction = await connection.BeginTransactionAsync();
            try
            {
                // Update the order
                const string updateOrderSql = @"
                    UPDATE orders 
                    SET customer_id = @CustomerId, 
                        total_amount = @TotalAmount, 
                        ""Status"" = @Status 
                    WHERE ""Id"" = @Id";

                await connection.ExecuteAsync(updateOrderSql, new
                {
                    Id = order.Id,
                    CustomerId = order.CustomerId,
                    TotalAmount = order.TotalAmount,
                    Status = order.Status.ToString()
                }, transaction);

                // Delete existing order items
                const string deleteItemsSql = "DELETE FROM order_items WHERE order_id = @OrderId";
                await connection.ExecuteAsync(deleteItemsSql, new { OrderId = order.Id }, transaction);

                // Insert new order items
                if (order.Items.Any())
                {
                    const string insertItemsSql = @"
                        INSERT INTO order_items (""Id"", order_id, product_id, unit_price, ""Quantity"", line_total)
                        VALUES (@Id, @OrderId, @ProductId, @UnitPrice, @Quantity, @LineTotal)";

                    await connection.ExecuteAsync(insertItemsSql, order.Items.Select(item => new
                    {
                        Id = item.Id,
                        OrderId = item.OrderId,
                        ProductId = item.ProductId,
                        UnitPrice = item.UnitPrice,
                        Quantity = item.Quantity,
                        LineTotal = item.LineTotal
                    }), transaction);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExistsByIdempotencyKeyAsync(string idempotencyKey)
        {
            // This would require adding an IdempotencyKey field to the Order entity
            // and tracking it in the database. For now, we'll return false
            return await Task.FromResult(false);
        }
    }
}
