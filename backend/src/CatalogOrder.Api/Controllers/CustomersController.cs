using CatalogOrder.Application.Common.Models;
using CatalogOrder.Application.Customers;
using CatalogOrder.Application.Customers.Models;
using Microsoft.AspNetCore.Mvc;
using CatalogOrder.Domain.Common;

namespace CatalogOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<CustomerDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var customers = await _customerService.GetPagedAsync(page, pageSize);
                return Ok(ApiResponse<PagedResult<CustomerDto>>.Success(customers));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PagedResult<CustomerDto>>.Error(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> GetById(Guid id)
        {
            try
            {
                var customer = await _customerService.GetByIdAsync(id);
                if (customer == null)
                    return NotFound(ApiResponse<CustomerDto>.Error($"Customer with ID {id} not found."));

                return Ok(ApiResponse<CustomerDto>.Success(customer));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<CustomerDto>.Error(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Create([FromBody] CreateCustomerDto createDto)
        {
            try
            {
                var customer = await _customerService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = customer.Id }, ApiResponse<CustomerDto>.Success(customer));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<CustomerDto>.Error(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<CustomerDto>>> Update(Guid id, [FromBody] UpdateCustomerDto updateDto)
        {
            try
            {
                var customer = await _customerService.UpdateAsync(id, updateDto);
                return Ok(ApiResponse<CustomerDto>.Success(customer));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponse<CustomerDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<CustomerDto>.Error(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            try
            {
                var result = await _customerService.DeleteAsync(id);
                if (!result)
                    return NotFound(ApiResponse<bool>.Error($"Customer with ID {id} not found."));

                return Ok(ApiResponse<bool>.Success(true));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<bool>.Error(ex.Message));
            }
        }
    }
}
