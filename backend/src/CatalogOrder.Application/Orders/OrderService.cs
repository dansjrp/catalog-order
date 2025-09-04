using CatalogOrder.Application.Common.Models;
using CatalogOrder.Application.Orders.Models;
using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Repositories;
using CatalogOrder.Domain.Common;
using Microsoft.Extensions.Logging;

namespace CatalogOrder.Application.Orders
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly ICustomerRepository _customerRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<OrderService> _logger;

        public OrderService(
            IOrderRepository orderRepository,
            ICustomerRepository customerRepository,
            IProductRepository productRepository,
            ILogger<OrderService> logger)
        {
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<PagedResult<OrderDto>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            _logger.LogInformation("🔍 Getting orders - Page: {PageNumber}, Size: {PageSize}", pageNumber, pageSize);
            
            var pagedOrders = await _orderRepository.GetAllAsync(pageNumber, pageSize);
            var orderDtos = pagedOrders.Items.Select(MapToDetailedDto).ToList();

            _logger.LogInformation("✅ Retrieved {Count} orders out of {Total} total orders", 
                orderDtos.Count, pagedOrders.TotalItems);

            return new PagedResult<OrderDto>(
                orderDtos,
                pagedOrders.TotalItems,
                pagedOrders.PageNumber,
                pagedOrders.PageSize);
        }

        public async Task<OrderDto?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("🔍 Getting order by ID: {OrderId}", id);
            
            var order = await _orderRepository.GetByIdAsync(id);
            
            if (order == null)
            {
                _logger.LogWarning("⚠️ Order not found with ID: {OrderId}", id);
                return null;
            }
            
            _logger.LogInformation("✅ Found order {OrderId} for customer {CustomerId} with status {Status}", 
                order.Id, order.CustomerId, order.Status);
            
            return MapToDetailedDto(order);
        }

        public async Task<List<OrderSummaryDto>> GetByCustomerIdAsync(Guid customerId)
        {
            _logger.LogInformation("🔍 Getting orders for customer: {CustomerId}", customerId);
            
            var orders = await _orderRepository.GetByCustomerIdAsync(customerId);
            var orderDtos = orders.Select(MapToSummaryDto).ToList();
            
            _logger.LogInformation("✅ Found {Count} orders for customer {CustomerId}", 
                orderDtos.Count, customerId);
            
            return orderDtos;
        }

        public async Task<OrderDto> CreateAsync(CreateOrderDto createDto, string idempotencyKey)
        {
            _logger.LogInformation("🆕 Creating new order for customer {CustomerId} with {ItemCount} items (Idempotency: {IdempotencyKey})", 
                createDto.CustomerId, createDto.Items.Count, idempotencyKey);

            // Check idempotency
            if (await _orderRepository.ExistsByIdempotencyKeyAsync(idempotencyKey))
            {
                _logger.LogWarning("⚠️ Duplicate order creation attempt detected for idempotency key: {IdempotencyKey}", idempotencyKey);
                throw new InvalidOperationException("This order has already been processed.");
            }

            // Validate customer
            var customer = await _customerRepository.GetByIdAsync(createDto.CustomerId);
            if (customer == null)
            {
                _logger.LogError("❌ Customer not found: {CustomerId}", createDto.CustomerId);
                throw new InvalidOperationException($"Customer with ID {createDto.CustomerId} not found.");
            }

            _logger.LogDebug("✅ Customer validation passed for {CustomerId}: {CustomerName}", 
                customer.Id, customer.Name);

            // Create order
            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = createDto.CustomerId,
                Status = OrderStatus.CREATED,
                CreatedAt = DateTime.UtcNow,
                Items = new List<OrderItem>()
            };

            _logger.LogDebug("📋 Created order entity with ID: {OrderId}", order.Id);

            decimal totalAmount = 0;

            // Process items
            _logger.LogDebug("📦 Processing {ItemCount} order items", createDto.Items.Count);
            
            foreach (var itemDto in createDto.Items)
            {
                _logger.LogDebug("🔍 Processing item: Product {ProductId}, Quantity {Quantity}", 
                    itemDto.ProductId, itemDto.Quantity);
                    
                var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                if (product == null)
                {
                    _logger.LogError("❌ Product not found: {ProductId}", itemDto.ProductId);
                    throw new InvalidOperationException($"Product with ID {itemDto.ProductId} not found.");
                }

                // Validate stock
                if (product.StockQuantity < itemDto.Quantity)
                {
                    _logger.LogError("❌ Insufficient stock for product {ProductId} '{ProductName}': Available {Available}, Requested {Requested}", 
                        product.Id, product.Name, product.StockQuantity, itemDto.Quantity);
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}");
                }

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = order.Id,
                    ProductId = product.Id,
                    UnitPrice = product.Price,
                    Quantity = itemDto.Quantity,
                    LineTotal = product.Price * itemDto.Quantity
                };

                order.Items.Add(orderItem);
                totalAmount += orderItem.LineTotal;

                _logger.LogDebug("✅ Added item: {ProductName} x{Quantity} = ${LineTotal:F2} (Stock updated: {OldStock} → {NewStock})", 
                    product.Name, itemDto.Quantity, orderItem.LineTotal, product.StockQuantity, product.StockQuantity - itemDto.Quantity);

                // Update stock
                product.StockQuantity -= itemDto.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            order.TotalAmount = totalAmount;

            _logger.LogInformation("💰 Order total calculated: ${TotalAmount:F2} for {ItemCount} items", 
                totalAmount, order.Items.Count);

            // Save order
            await _orderRepository.CreateAsync(order);

            _logger.LogInformation("✅ Order created successfully: {OrderId} for customer {CustomerId} with total ${TotalAmount:F2}", 
                order.Id, order.CustomerId, order.TotalAmount);

            return MapToDetailedDto(order);
        }

        public async Task<OrderDto> UpdateAsync(Guid id, UpdateOrderDto updateDto)
        {
            _logger.LogInformation("📝 Updating order {OrderId} for customer {CustomerId} with {ItemCount} items", 
                id, updateDto.CustomerId, updateDto.Items.Count);

            // Get existing order
            var existingOrder = await _orderRepository.GetByIdAsync(id);
            if (existingOrder == null)
            {
                _logger.LogError("❌ Order not found for update: {OrderId}", id);
                throw new InvalidOperationException($"Order with ID {id} not found.");
            }

            _logger.LogDebug("📋 Found existing order with status: {Status}, Total: ${Total:F2}, Items: {ItemCount}", 
                existingOrder.Status, existingOrder.TotalAmount, existingOrder.Items.Count);

            // Only allow updates for orders that are in CREATED status
            if (existingOrder.Status != OrderStatus.CREATED)
            {
                _logger.LogError("❌ Cannot update order {OrderId} with status {Status}. Only CREATED orders can be updated", 
                    id, existingOrder.Status);
                throw new InvalidOperationException($"Cannot update order with status {existingOrder.Status}. Only orders with CREATED status can be updated.");
            }

            // Validate customer
            var customer = await _customerRepository.GetByIdAsync(updateDto.CustomerId);
            if (customer == null)
            {
                _logger.LogError("❌ Customer not found for order update: {CustomerId}", updateDto.CustomerId);
                throw new InvalidOperationException($"Customer with ID {updateDto.CustomerId} not found.");
            }

            _logger.LogDebug("✅ Customer validation passed for update: {CustomerId} - {CustomerName}", 
                customer.Id, customer.Name);

            // Restore stock for existing items before updating
            _logger.LogDebug("📦 Restoring stock for {ItemCount} existing items", existingOrder.Items.Count);
            foreach (var existingItem in existingOrder.Items)
            {
                var existingProduct = await _productRepository.GetByIdAsync(existingItem.ProductId);
                if (existingProduct != null)
                {
                    _logger.LogDebug("📈 Restoring stock for {ProductName}: {OldStock} + {Quantity} = {NewStock}", 
                        existingProduct.Name, existingProduct.StockQuantity, existingItem.Quantity, 
                        existingProduct.StockQuantity + existingItem.Quantity);
                    
                    existingProduct.StockQuantity += existingItem.Quantity;
                    await _productRepository.UpdateAsync(existingProduct);
                }
            }

            // Create new order with updated data
            _logger.LogDebug("🔄 Creating updated order structure");
            var updatedOrder = new Order
            {
                Id = existingOrder.Id,
                CustomerId = updateDto.CustomerId,
                Status = existingOrder.Status,
                CreatedAt = existingOrder.CreatedAt,
                Items = new List<OrderItem>()
            };

            decimal totalAmount = 0;

            // Process new items
            _logger.LogDebug("📦 Processing {ItemCount} new items for order update", updateDto.Items.Count);
            foreach (var itemDto in updateDto.Items)
            {
                _logger.LogDebug("🔍 Processing updated item: Product {ProductId}, Quantity {Quantity}", 
                    itemDto.ProductId, itemDto.Quantity);
                    
                var product = await _productRepository.GetByIdAsync(itemDto.ProductId);
                if (product == null)
                {
                    _logger.LogError("❌ Product not found during update: {ProductId}", itemDto.ProductId);
                    throw new InvalidOperationException($"Product with ID {itemDto.ProductId} not found.");
                }

                // Validate stock
                if (product.StockQuantity < itemDto.Quantity)
                {
                    _logger.LogError("❌ Insufficient stock during update for product {ProductId} '{ProductName}': Available {Available}, Requested {Requested}", 
                        product.Id, product.Name, product.StockQuantity, itemDto.Quantity);
                    throw new InvalidOperationException($"Insufficient stock for product {product.Name}. Available: {product.StockQuantity}, Requested: {itemDto.Quantity}");
                }

                var orderItem = new OrderItem
                {
                    Id = Guid.NewGuid(),
                    OrderId = updatedOrder.Id,
                    ProductId = product.Id,
                    Product = product, // Set the navigation property
                    UnitPrice = product.Price,
                    Quantity = itemDto.Quantity,
                    LineTotal = product.Price * itemDto.Quantity
                };

                updatedOrder.Items.Add(orderItem);
                totalAmount += orderItem.LineTotal;

                _logger.LogDebug("✅ Updated item: {ProductName} x{Quantity} = ${LineTotal:F2} (Stock: {OldStock} → {NewStock})", 
                    product.Name, itemDto.Quantity, orderItem.LineTotal, product.StockQuantity, product.StockQuantity - itemDto.Quantity);

                // Update stock
                product.StockQuantity -= itemDto.Quantity;
                await _productRepository.UpdateAsync(product);
            }

            updatedOrder.TotalAmount = totalAmount;

            _logger.LogInformation("💰 Updated order total: ${TotalAmount:F2} for {ItemCount} items", 
                totalAmount, updatedOrder.Items.Count);

            // Save updated order using Dapper (handles both order and items)
            await _orderRepository.UpdateAsync(updatedOrder);

            _logger.LogInformation("✅ Order updated successfully: {OrderId} for customer {CustomerId} with total ${TotalAmount:F2}", 
                updatedOrder.Id, updatedOrder.CustomerId, updatedOrder.TotalAmount);

            return MapToDetailedDto(updatedOrder);
        }

        public async Task<OrderDto> UpdateStatusAsync(Guid id, string status)
        {
            _logger.LogInformation("🔄 Updating order status: {OrderId} → {NewStatus}", id, status);
            
            var order = await _orderRepository.GetByIdAsync(id);
            if (order == null)
            {
                _logger.LogError("❌ Order not found for status update: {OrderId}", id);
                throw new InvalidOperationException($"Order with ID {id} not found.");
            }

            _logger.LogDebug("📋 Current order status: {CurrentStatus}", order.Status);

            if (Enum.TryParse<OrderStatus>(status, true, out var orderStatus))
            {
                if (order.Status == OrderStatus.CANCELLED)
                {
                    _logger.LogInformation("📦 Restoring stock for cancelled order {OrderId} with {ItemCount} items", 
                        order.Id, order.Items.Count);
                        
                    foreach (var existingItem in order.Items)
                    {
                        var existingProduct = await _productRepository.GetByIdAsync(existingItem.ProductId);
                        if (existingProduct != null)
                        {
                            _logger.LogDebug("📈 Restoring stock for {ProductName}: {OldStock} + {Quantity} = {NewStock}", 
                                existingProduct.Name, existingProduct.StockQuantity, existingItem.Quantity, 
                                existingProduct.StockQuantity + existingItem.Quantity);
                                
                            existingProduct.StockQuantity += existingItem.Quantity;
                            await _productRepository.UpdateAsync(existingProduct);
                        }
                    }
                }

                var oldStatus = order.Status;
                order.Status = orderStatus;
                await _orderRepository.UpdateAsync(order);
                
                _logger.LogInformation("✅ Order status updated successfully: {OrderId} from {OldStatus} to {NewStatus}", 
                    order.Id, oldStatus, orderStatus);
                    
                return MapToDetailedDto(order);
            }

            _logger.LogError("❌ Invalid order status provided: {Status}", status);
            throw new InvalidOperationException($"Invalid order status: {status}");
        }

        private static OrderSummaryDto MapToSummaryDto(Order order)
        {
            return new OrderSummaryDto
            {
                Id = order.Id,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                ItemCount = order.Items.Count
            };
        }

        private static OrderDto MapToDetailedDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                Status = order.Status.ToString(),
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.Product?.Name ?? "Unknown Product",
                    UnitPrice = item.UnitPrice,
                    Quantity = item.Quantity,
                    LineTotal = item.LineTotal
                }).ToList()
            };
        }
    }
}
