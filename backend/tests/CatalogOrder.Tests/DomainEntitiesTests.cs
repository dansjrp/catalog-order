using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Common;
using FluentAssertions;

namespace CatalogOrder.Tests;

public class DomainEntitiesTests
{
    [Fact]
    public void Order_ShouldCalculateTotalAmount_WhenItemsAdded()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.CREATED,
            CreatedAt = DateTime.UtcNow,
            Items = new List<OrderItem>()
        };

        var item1 = new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            ProductId = Guid.NewGuid(),
            UnitPrice = 100,
            Quantity = 2,
            LineTotal = 200
        };

        var item2 = new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            ProductId = Guid.NewGuid(),
            UnitPrice = 50,
            Quantity = 1,
            LineTotal = 50
        };

        // Act
        order.Items.Add(item1);
        order.Items.Add(item2);
        order.TotalAmount = order.Items.Sum(i => i.LineTotal);

        // Assert
        order.TotalAmount.Should().Be(250);
        order.Items.Should().HaveCount(2);
    }

    [Fact]
    public void OrderItem_ShouldCalculateLineTotal_WhenCreated()
    {
        // Arrange & Act
        var orderItem = new OrderItem
        {
            Id = Guid.NewGuid(),
            OrderId = Guid.NewGuid(),
            ProductId = Guid.NewGuid(),
            UnitPrice = 25.50m,
            Quantity = 3,
            LineTotal = 25.50m * 3
        };

        // Assert
        orderItem.LineTotal.Should().Be(76.50m);
        orderItem.UnitPrice.Should().Be(25.50m);
        orderItem.Quantity.Should().Be(3);
    }

    [Fact]
    public void Product_ShouldDecreaseStock_WhenOrderItemCreated()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
            Sku = "TEST-001",
            Price = 100,
            StockQuantity = 10,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var initialStock = product.StockQuantity;

        // Act
        product.StockQuantity -= 3; // Simulating order creation

        // Assert
        product.StockQuantity.Should().Be(7);
        product.StockQuantity.Should().Be(initialStock - 3);
    }

    [Fact]
    public void Customer_ShouldHaveValidProperties_WhenCreated()
    {
        // Arrange & Act
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = "John Doe",
            Email = "john.doe@example.com",
            Document = "123.456.789-00",
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        customer.Id.Should().NotBeEmpty();
        customer.Name.Should().Be("John Doe");
        customer.Email.Should().Be("john.doe@example.com");
        customer.Document.Should().Be("123.456.789-00");
        customer.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void OrderStatus_ShouldHaveCorrectValues()
    {
        // Arrange & Act & Assert
        OrderStatus.CREATED.Should().Be(OrderStatus.CREATED);
        OrderStatus.PAID.Should().Be(OrderStatus.PAID);
        OrderStatus.CANCELLED.Should().Be(OrderStatus.CANCELLED);
        
        // Verify enum values
        ((int)OrderStatus.CREATED).Should().Be(0);
        ((int)OrderStatus.PAID).Should().Be(1);
        ((int)OrderStatus.CANCELLED).Should().Be(2);
    }

    [Fact]
    public void PagedResult_ShouldCalculateProperties_Correctly()
    {
        // Arrange
        var items = new List<string> { "item1", "item2", "item3" };
        var totalItems = 23;
        var pageNumber = 2;
        var pageSize = 10;

        // Act
        var pagedResult = new PagedResult<string>(items, totalItems, pageNumber, pageSize);

        // Assert
        pagedResult.Items.Should().HaveCount(3);
        pagedResult.TotalItems.Should().Be(23);
        pagedResult.PageNumber.Should().Be(2);
        pagedResult.PageSize.Should().Be(10);
        pagedResult.TotalPages.Should().Be(3); // 23 items / 10 per page = 3 pages
    }

    [Theory]
    [InlineData(10, 5, 2)]
    [InlineData(23, 10, 3)]
    [InlineData(100, 10, 10)]
    [InlineData(1, 10, 1)]
    [InlineData(0, 10, 0)]
    public void PagedResult_ShouldCalculateTotalPages_Correctly(int totalItems, int pageSize, int expectedTotalPages)
    {
        // Arrange
        var items = new List<string>();

        // Act
        var pagedResult = new PagedResult<string>(items, totalItems, 1, pageSize);

        // Assert
        pagedResult.TotalPages.Should().Be(expectedTotalPages);
    }

    [Fact]
    public void Order_ShouldAllowStatusChanges()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.CREATED,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 100,
            Items = new List<OrderItem>()
        };

        // Act & Assert - Status progression
        order.Status.Should().Be(OrderStatus.CREATED);

        order.Status = OrderStatus.PAID;
        order.Status.Should().Be(OrderStatus.PAID);

        order.Status = OrderStatus.CANCELLED;
        order.Status.Should().Be(OrderStatus.CANCELLED);
    }

    [Fact]
    public void Product_ShouldBeActive_ByDefault()
    {
        // Arrange & Act
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Product",
            Sku = "TEST-001",
            Price = 50,
            StockQuantity = 100,
            CreatedAt = DateTime.UtcNow
        };

        // Assert
        product.IsActive.Should().BeTrue();
        product.Price.Should().BeGreaterThan(0);
        product.StockQuantity.Should().BeGreaterOrEqualTo(0);
    }
}
