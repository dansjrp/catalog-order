using CatalogOrder.Application.Common.Models;
using CatalogOrder.Application.Orders;
using CatalogOrder.Application.Orders.Models;
using Microsoft.AspNetCore.Mvc;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<OrderDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var orders = await _orderService.GetAllAsync(page, pageSize);
                return Ok(ApiResponse<PagedResult<OrderDto>>.Success(orders));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PagedResult<OrderDto>>.Error(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(Guid id)
        {
            try
            {
                var order = await _orderService.GetByIdAsync(id);
                if (order == null)
                    return NotFound(ApiResponse<OrderDto>.Error($"Order with ID {id} not found."));

                return Ok(ApiResponse<OrderDto>.Success(order));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Error(ex.Message));
            }
        }

        [HttpGet("customer/{customerId}")]
        public async Task<ActionResult<ApiResponse<List<OrderSummaryDto>>>> GetByCustomerId(Guid customerId)
        {
            try
            {
                var orders = await _orderService.GetByCustomerIdAsync(customerId);
                return Ok(ApiResponse<List<OrderSummaryDto>>.Success(orders));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<List<OrderSummaryDto>>.Error(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Create([FromBody] CreateOrderDto createDto)
        {
            try
            {
                // Get or generate idempotency key from header
                var idempotencyKey = GetIdempotencyKey();
                var order = await _orderService.CreateAsync(createDto, idempotencyKey);
                return CreatedAtAction(nameof(GetById), new { id = order.Id }, ApiResponse<OrderDto>.Success(order));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Error(ex.Message));
            }
        }

        [HttpPut("{id}/status")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateStatus(Guid id, [FromBody] UpdateOrderStatusDto updateStatusDto)
        {
            try
            {
                var order = await _orderService.UpdateStatusAsync(id, updateStatusDto.Status);
                return Ok(ApiResponse<OrderDto>.Success(order));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponse<OrderDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Error(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Update(Guid id, [FromBody] UpdateOrderDto updateDto)
        {
            try
            {
                var order = await _orderService.UpdateAsync(id, updateDto);
                return Ok(ApiResponse<OrderDto>.Success(order));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponse<OrderDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<OrderDto>.Error(ex.Message));
            }
        }

        private string GetIdempotencyKey()
        {
            if (Request.Headers.TryGetValue("Idempotency-Key", out var key))
            {
                return key.ToString();
            }

            // Generate a new key if not provided
            return Guid.NewGuid().ToString();
        }
    }
}
