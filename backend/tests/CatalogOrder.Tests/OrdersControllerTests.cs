using CatalogOrder.Api.Controllers;
using CatalogOrder.Application.Orders;
using CatalogOrder.Application.Orders.Models;
using CatalogOrder.Application.Common.Models;
using CatalogOrder.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Moq;
using FluentAssertions;

namespace CatalogOrder.Tests;

public class OrdersControllerTests
{
    private readonly Mock<IOrderService> _orderServiceMock;
    private readonly OrdersController _controller;

    public OrdersControllerTests()
    {
        _orderServiceMock = new Mock<IOrderService>();
        _controller = new OrdersController(_orderServiceMock.Object);
        
        // Setup HttpContext for header access
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
    }

    [Fact]
    public async Task GetAll_ShouldReturnOkWithOrders_WhenOrdersExist()
    {
        // Arrange
        var orders = new List<OrderDto>
        {
            CreateSampleOrderDto(),
            CreateSampleOrderDto()
        };
        var pagedResult = new PagedResult<OrderDto>(orders, 2, 1, 10);
        
        _orderServiceMock.Setup(x => x.GetAllAsync(1, 10))
            .ReturnsAsync(pagedResult);

        // Act
        var result = await _controller.GetAll(1, 10);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<PagedResult<OrderDto>>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
        response.Data!.Items.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_ShouldReturnBadRequest_WhenExceptionThrown()
    {
        // Arrange
        _orderServiceMock.Setup(x => x.GetAllAsync(It.IsAny<int>(), It.IsAny<int>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _controller.GetAll(1, 10);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequestResult.Value.Should().BeOfType<ApiResponse<PagedResult<OrderDto>>>().Subject;
        response.CodRetorno.Should().Be(1);
        response.Mensagem.Should().Be("Database error");
    }

    [Fact]
    public async Task GetById_ShouldReturnOkWithOrder_WhenOrderExists()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var orderDto = CreateSampleOrderDto(orderId);
        
        _orderServiceMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync(orderDto);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
        response.Data!.Id.Should().Be(orderId);
    }

    [Fact]
    public async Task GetById_ShouldReturnNotFound_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        
        _orderServiceMock.Setup(x => x.GetByIdAsync(orderId))
            .ReturnsAsync((OrderDto?)null);

        // Act
        var result = await _controller.GetById(orderId);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFoundResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(1);
        response.Mensagem.Should().Contain("not found");
    }

    [Fact]
    public async Task Create_ShouldReturnCreatedWithOrder_WhenValidDataProvided()
    {
        // Arrange
        var createDto = new CreateOrderDto
        {
            CustomerId = Guid.NewGuid(),
            Items = new List<CreateOrderItemDto>
            {
                new() { ProductId = Guid.NewGuid(), Quantity = 2 }
            }
        };
        var createdOrder = CreateSampleOrderDto();
        
        _orderServiceMock.Setup(x => x.CreateAsync(createDto, It.IsAny<string>()))
            .ReturnsAsync(createdOrder);

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
        var response = createdResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task Create_ShouldReturnBadRequest_WhenInvalidOperationException()
    {
        // Arrange
        var createDto = new CreateOrderDto();
        
        _orderServiceMock.Setup(x => x.CreateAsync(createDto, It.IsAny<string>()))
            .ThrowsAsync(new InvalidOperationException("Customer not found"));

        // Act
        var result = await _controller.Create(createDto);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        var response = badRequestResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(1);
        response.Mensagem.Should().Be("Customer not found");
    }

    [Fact]
    public async Task UpdateStatus_ShouldReturnOkWithUpdatedOrder_WhenValidDataProvided()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var statusDto = new UpdateOrderStatusDto { Status = "PAID" };
        var updatedOrder = CreateSampleOrderDto(orderId);
        updatedOrder.Status = "PAID";
        
        _orderServiceMock.Setup(x => x.UpdateStatusAsync(orderId, "PAID"))
            .ReturnsAsync(updatedOrder);

        // Act
        var result = await _controller.UpdateStatus(orderId, statusDto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
        response.Data!.Status.Should().Be("PAID");
    }

    [Fact]
    public async Task UpdateStatus_ShouldReturnNotFound_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var statusDto = new UpdateOrderStatusDto { Status = "PAID" };
        
        _orderServiceMock.Setup(x => x.UpdateStatusAsync(orderId, "PAID"))
            .ThrowsAsync(new InvalidOperationException("Order not found"));

        // Act
        var result = await _controller.UpdateStatus(orderId, statusDto);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFoundResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(1);
        response.Mensagem.Should().Be("Order not found");
    }

    [Fact]
    public async Task Update_ShouldReturnOkWithUpdatedOrder_WhenValidDataProvided()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var updateDto = new UpdateOrderDto
        {
            CustomerId = Guid.NewGuid(),
            Items = new List<UpdateOrderItemDto>
            {
                new() { ProductId = Guid.NewGuid(), Quantity = 3 }
            }
        };
        var updatedOrder = CreateSampleOrderDto(orderId);
        
        _orderServiceMock.Setup(x => x.UpdateAsync(orderId, updateDto))
            .ReturnsAsync(updatedOrder);

        // Act
        var result = await _controller.Update(orderId, updateDto);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
    }

    [Fact]
    public async Task Update_ShouldReturnNotFound_WhenOrderDoesNotExist()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var updateDto = new UpdateOrderDto();
        
        _orderServiceMock.Setup(x => x.UpdateAsync(orderId, updateDto))
            .ThrowsAsync(new InvalidOperationException("Order not found"));

        // Act
        var result = await _controller.Update(orderId, updateDto);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        var response = notFoundResult.Value.Should().BeOfType<ApiResponse<OrderDto>>().Subject;
        response.CodRetorno.Should().Be(1);
        response.Mensagem.Should().Be("Order not found");
    }

    [Fact]
    public async Task GetByCustomerId_ShouldReturnOkWithOrders_WhenCustomerHasOrders()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var orders = new List<OrderSummaryDto>
        {
            new() { Id = Guid.NewGuid(), TotalAmount = 100, Status = "CREATED", CreatedAt = DateTime.UtcNow, ItemCount = 2 },
            new() { Id = Guid.NewGuid(), TotalAmount = 200, Status = "PAID", CreatedAt = DateTime.UtcNow, ItemCount = 1 }
        };
        
        _orderServiceMock.Setup(x => x.GetByCustomerIdAsync(customerId))
            .ReturnsAsync(orders);

        // Act
        var result = await _controller.GetByCustomerId(customerId);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var response = okResult.Value.Should().BeOfType<ApiResponse<List<OrderSummaryDto>>>().Subject;
        response.CodRetorno.Should().Be(0);
        response.Data.Should().NotBeNull();
        response.Data!.Should().HaveCount(2);
    }

    // Helper methods
    private static OrderDto CreateSampleOrderDto(Guid? id = null)
    {
        return new OrderDto
        {
            Id = id ?? Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            TotalAmount = 100,
            Status = "CREATED",
            CreatedAt = DateTime.UtcNow,
            Items = new List<OrderItemDto>
            {
                new()
                {
                    ProductId = Guid.NewGuid(),
                    ProductName = "Test Product",
                    UnitPrice = 100,
                    Quantity = 1,
                    LineTotal = 100
                }
            }
        };
    }
}
