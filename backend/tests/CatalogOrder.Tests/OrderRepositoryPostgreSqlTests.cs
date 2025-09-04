using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Common;
using CatalogOrder.Infrastructure.Data;
using CatalogOrder.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using FluentAssertions;
using Testcontainers.PostgreSql;

namespace CatalogOrder.Tests;

public class OrderRepositoryPostgreSqlTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgreSqlContainer;
    private ApplicationDbContext _context = null!;
    private OrderRepository _repository = null!;

    public OrderRepositoryPostgreSqlTests()
    {
        _postgreSqlContainer = new PostgreSqlBuilder()
            .WithDatabase("catalog_order_test")
            .WithUsername("test_user")
            .WithPassword("test_password")
            .WithCleanUp(true)
            .Build();
    }

    public async Task InitializeAsync()
    {
        // Start the PostgreSQL container
        await _postgreSqlContainer.StartAsync();

        // Create DbContext with the container connection string
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgreSqlContainer.GetConnectionString())
            .Options;

        _context = new ApplicationDbContext(options);
        
        // Create the database schema
        await _context.Database.EnsureCreatedAsync();
        
        _repository = new OrderRepository(_context);

        // Seed test data
        await SeedTestDataAsync();
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
        await _postgreSqlContainer.DisposeAsync();
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateOrder_UsingDapper_WithPostgreSql()
    {
        // Arrange
        var order = await CreateTestOrderAsync();
        var originalItemCount = order.Items.Count;
        
        // Modify the order - change status, amount and replace items
        order.TotalAmount = 300.00m;
        order.Status = OrderStatus.PAID;
        
        // Create new item with different product
        var product = await _context.Products.FirstAsync();
        order.Items = new List<OrderItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = product.Id,
                UnitPrice = 150.00m,
                Quantity = 2,
                LineTotal = 300.00m
            }
        };

        // Act - Use Dapper to update the order
        await _repository.UpdateAsync(order);

        // Assert - Create a new context to avoid connection issues
        var verificationOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgreSqlContainer.GetConnectionString())
            .Options;

        await using var verificationContext = new ApplicationDbContext(verificationOptions);
        var updatedOrder = await verificationContext.Orders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        // Verify the order was updated correctly
        updatedOrder.Should().NotBeNull();
        updatedOrder!.TotalAmount.Should().Be(300.00m);
        updatedOrder.Status.Should().Be(OrderStatus.PAID);
        
        // Verify old items were deleted and new item was inserted
        updatedOrder.Items.Should().HaveCount(1);
        updatedOrder.Items.First().UnitPrice.Should().Be(150.00m);
        updatedOrder.Items.First().Quantity.Should().Be(2);
        updatedOrder.Items.First().LineTotal.Should().Be(300.00m);
        updatedOrder.Items.First().ProductId.Should().Be(product.Id);
    }

    [Fact]
    public async Task UpdateAsync_ShouldHandleMultipleItems_UsingDapper_WithPostgreSql()
    {
        // Arrange
        var order = await CreateTestOrderAsync();
        var products = await _context.Products.Take(2).ToListAsync();
        
        // Modify order with multiple items
        order.TotalAmount = 500.00m;
        order.Status = OrderStatus.PAID;
        order.Items = new List<OrderItem>
        {
            new()
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = products[0].Id,
                UnitPrice = 200.00m,
                Quantity = 1,
                LineTotal = 200.00m
            },
            new()
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = products[1].Id,
                UnitPrice = 150.00m,
                Quantity = 2,
                LineTotal = 300.00m
            }
        };

        // Act
        await _repository.UpdateAsync(order);

        // Assert - Use fresh context for verification
        var verificationOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgreSqlContainer.GetConnectionString())
            .Options;

        await using var verificationContext = new ApplicationDbContext(verificationOptions);
        var updatedOrder = await verificationContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        updatedOrder.Should().NotBeNull();
        updatedOrder!.TotalAmount.Should().Be(500.00m);
        updatedOrder.Status.Should().Be(OrderStatus.PAID);
        updatedOrder.Items.Should().HaveCount(2);
        updatedOrder.Items.Sum(i => i.LineTotal).Should().Be(500.00m);
    }

    [Fact]
    public async Task UpdateAsync_ShouldRemoveAllItems_WhenItemsListIsEmpty()
    {
        // Arrange
        var order = await CreateTestOrderAsync();
        
        // Modify order to have no items
        order.TotalAmount = 0.00m;
        order.Status = OrderStatus.CANCELLED;
        order.Items = new List<OrderItem>(); // Empty list

        // Act
        await _repository.UpdateAsync(order);

        // Assert - Use fresh context for verification
        var verificationOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(_postgreSqlContainer.GetConnectionString())
            .Options;

        await using var verificationContext = new ApplicationDbContext(verificationOptions);
        var updatedOrder = await verificationContext.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == order.Id);

        updatedOrder.Should().NotBeNull();
        updatedOrder!.TotalAmount.Should().Be(0.00m);
        updatedOrder.Status.Should().Be(OrderStatus.CANCELLED);
        updatedOrder.Items.Should().BeEmpty();
    }

    private async Task SeedTestDataAsync()
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = "John Smith",
            Email = "john.smith@example.com",
            Document = "DOC00000001",
            CreatedAt = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        var product1 = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Smart TV 55\"",
            Sku = "SKU-00001",
            Price = 100.00m,
            StockQuantity = 100,
            IsActive = true,
            CreatedAt = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        var product2 = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Smartphone",
            Sku = "SKU-00002",
            Price = 150.00m,
            StockQuantity = 50,
            IsActive = true,
            CreatedAt = new DateTime(2025, 9, 1, 0, 0, 0, DateTimeKind.Utc)
        };

        _context.Customers.Add(customer);
        _context.Products.AddRange(product1, product2);
        await _context.SaveChangesAsync();
    }

    private async Task<Order> CreateTestOrderAsync()
    {
        var customer = await _context.Customers.FirstAsync();
        var product = await _context.Products.FirstAsync();
        
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            Status = OrderStatus.CREATED,
            CreatedAt = DateTime.UtcNow,
            TotalAmount = 100.00m,
            Items = new List<OrderItem>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    UnitPrice = 100.00m,
                    Quantity = 1,
                    LineTotal = 100.00m
                }
            }
        };

        return await _repository.CreateAsync(order);
    }
}
