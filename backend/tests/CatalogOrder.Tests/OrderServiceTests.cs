using CatalogOrder.Application.Orders;
using CatalogOrder.Application.Orders.Models;
using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Repositories;
using CatalogOrder.Domain.Common;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;

namespace CatalogOrder.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepositoryMock;
    private readonly Mock<ICustomerRepository> _customerRepositoryMock;
    private readonly Mock<IProductRepository> _productRepositoryMock;
    private readonly Mock<ILogger<OrderService>> _loggerMock;
    private readonly OrderService _orderService;

    public OrderServiceTests()
    {
        _orderRepositoryMock = new Mock<IOrderRepository>();
        _customerRepositoryMock = new Mock<ICustomerRepository>();
        _productRepositoryMock = new Mock<IProductRepository>();
        _loggerMock = new Mock<ILogger<OrderService>>();
        _orderService = new OrderService(
            _orderRepositoryMock.Object,
            _customerRepositoryMock.Object,
            _productRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnPagedOrders_WhenOrdersExist()
    {
        // Arrange
        var orders = new List<Order>
        {
            CreateSampleOrder(),
            CreateSampleOrder()
        };
        var pagedResult = new PagedResult<Order>(orders, 2, 1, 10);
        
        _orderRepositoryMock.Setup(x => x.GetAllAsync(1, 10))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _orderService.GetAllAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalItems.Should().Be(2);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnOrder_WhenOrderExists()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId);
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(order);

        // Act
        var result = await _orderService.GetByIdAsync(orderId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
        result.Items.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnNull_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        // Act
        var result = await _orderService.GetByIdAsync(orderId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateOrder_WhenValidDataProvided()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var idempotencyKey = "test-key";
        
        var customer = CreateSampleCustomer(customerId);
        var product = CreateSampleProduct(productId, stockQuantity: 10);
        
        var createDto = new CreateOrderDto
        {
            CustomerId = customerId,
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductId = productId, Quantity = 2 }
            }
        };

        _orderRepositoryMock.Setup(x => x.ExistsByIdempotencyKeyAsync(idempotencyKey))
            .ReturnsAsync(false);
        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);
        _productRepositoryMock.Setup(x => x.GetByIdAsync(productId))
            .ReturnsAsync(product);
        _orderRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<Order>()))
            .ReturnsAsync((Order order) => order);

        // Act
        var result = await _orderService.CreateAsync(createDto, idempotencyKey);

        // Assert
        result.Should().NotBeNull();
        result.CustomerId.Should().Be(customerId);
        result.Items.Should().HaveCount(1);
        result.Items[0].Quantity.Should().Be(2);
        result.TotalAmount.Should().Be(200); // 100 * 2
        result.Status.Should().Be("CREATED");

        _productRepositoryMock.Verify(x => x.UpdateAsync(It.Is<Product>(p => p.StockQuantity == 8)), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenIdempotencyKeyExists()
    {
        // Arrange
        var createDto = new CreateOrderDto();
        var idempotencyKey = "existing-key";
        
        _orderRepositoryMock.Setup(x => x.ExistsByIdempotencyKeyAsync(idempotencyKey))
            .ReturnsAsync(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateAsync(createDto, idempotencyKey));
        
        exception.Message.Should().Contain("already been processed");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenCustomerNotFound()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var createDto = new CreateOrderDto { CustomerId = customerId };
        var idempotencyKey = "test-key";
        
        _orderRepositoryMock.Setup(x => x.ExistsByIdempotencyKeyAsync(idempotencyKey))
            .ReturnsAsync(false);
        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync((Customer?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateAsync(createDto, idempotencyKey));
        
        exception.Message.Should().Contain("Customer with ID");
        exception.Message.Should().Contain("not found");
    }

    [Fact]
    public async Task CreateAsync_ShouldThrowException_WhenInsufficientStock()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var idempotencyKey = "test-key";
        
        var customer = CreateSampleCustomer(customerId);
        var product = CreateSampleProduct(productId, stockQuantity: 1); // Only 1 in stock
        
        var createDto = new CreateOrderDto
        {
            CustomerId = customerId,
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductId = productId, Quantity = 5 } // Requesting 5
            }
        };

        _orderRepositoryMock.Setup(x => x.ExistsByIdempotencyKeyAsync(idempotencyKey))
            .ReturnsAsync(false);
        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);
        _productRepositoryMock.Setup(x => x.GetByIdAsync(productId))
            .ReturnsAsync(product);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.CreateAsync(createDto, idempotencyKey));
        
        exception.Message.Should().Contain("Insufficient stock");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateOrder_WhenValidDataProvided()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        var existingOrder = CreateSampleOrder(orderId, customerId);
        var customer = CreateSampleCustomer(customerId);
        var product = CreateSampleProduct(productId, stockQuantity: 10);
        
        var updateDto = new UpdateOrderDto
        {
            CustomerId = customerId,
            Items = new List<UpdateOrderItemDto>
            {
                new() { ProductId = productId, Quantity = 3 }
            }
        };

        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(existingOrder);
        _customerRepositoryMock.Setup(x => x.GetByIdAsync(customerId))
            .ReturnsAsync(customer);
        _productRepositoryMock.Setup(x => x.GetByIdAsync(productId))
            .ReturnsAsync(product);
        _orderRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _orderService.UpdateAsync(orderId, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.CustomerId.Should().Be(customerId);
        result.Items.Should().HaveCount(1);
        result.Items[0].Quantity.Should().Be(3);
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenOrderNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var updateDto = new UpdateOrderDto();
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.UpdateAsync(orderId, updateDto));
        
        exception.Message.Should().Contain("Order with ID");
        exception.Message.Should().Contain("not found");
    }

    [Fact]
    public async Task UpdateAsync_ShouldThrowException_WhenOrderNotInCreatedStatus()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var existingOrder = CreateSampleOrder(orderId);
        existingOrder.Status = OrderStatus.PAID; // Not CREATED
        
        var updateDto = new UpdateOrderDto();
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(existingOrder);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.UpdateAsync(orderId, updateDto));
        
        exception.Message.Should().Contain("Cannot update order with status");
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldUpdateStatus_WhenValidStatusProvided()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId);
        var newStatus = "PAID";
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(order);
        _orderRepositoryMock.Setup(x => x.UpdateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _orderService.UpdateStatusAsync(orderId, newStatus);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be("PAID");
        _orderRepositoryMock.Verify(x => x.UpdateAsync(It.Is<Order>(o => o.Status == OrderStatus.PAID)), Times.Once);
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldThrowException_WhenOrderNotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var status = "PAID";
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((Order?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.UpdateStatusAsync(orderId, status));
        
        exception.Message.Should().Contain("Order with ID");
        exception.Message.Should().Contain("not found");
    }

    [Fact]
    public async Task UpdateStatusAsync_ShouldThrowException_WhenInvalidStatusProvided()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = CreateSampleOrder(orderId);
        var invalidStatus = "INVALID_STATUS";
        
        _orderRepositoryMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(order);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _orderService.UpdateStatusAsync(orderId, invalidStatus));
        
        exception.Message.Should().Contain("Invalid order status");
    }

    // Helper methods
    private static Order CreateSampleOrder(Guid? id = null, Guid? customerId = null)
    {
        var orderId = id ?? Guid.NewGuid();
        var custId = customerId ?? Guid.NewGuid();
        var productId = Guid.NewGuid();
        
        return new Order
        {
            Id = orderId,
            CustomerId = custId,
            Status = OrderStatus.CREATED,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 100,
            Items = new List<OrderItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    OrderId = orderId,
                    ProductId = productId,
                    Product = new Product { Id = productId, Name = "Test Product", Price = 100 },
                    UnitPrice = 100,
                    Quantity = 1,
                    LineTotal = 100
                }
            }
        };
    }

    private static Customer CreateSampleCustomer(Guid? id = null)
    {
        return new Customer
        {
            Id = id ?? Guid.NewGuid(),
            Name = "Test Customer",
            Email = "test@example.com",
            Document = "123456789",
            CreatedAt = DateTime.UtcNow
        };
    }

    private static Product CreateSampleProduct(Guid? id = null, int stockQuantity = 10)
    {
        return new Product
        {
            Id = id ?? Guid.NewGuid(),
            Name = "Test Product",
            Sku = "TEST-001",
            Price = 100,
            StockQuantity = stockQuantity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };
    }
}
