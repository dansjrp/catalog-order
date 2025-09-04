using CatalogOrder.Application.Common.Models;
using CatalogOrder.Application.Products;
using CatalogOrder.Application.Products.Models;
using CatalogOrder.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace CatalogOrder.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagedResult<ProductDto>>>> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var pagedResult = await _productService.GetAllAsync(page, pageSize);
                return Ok(ApiResponse<PagedResult<ProductDto>>.Success(pagedResult));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<PagedResult<ProductDto>>.Error(ex.Message));
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(Guid id)
        {
            try
            {
                var product = await _productService.GetByIdAsync(id);
                if (product == null)
                    return NotFound(ApiResponse<ProductDto>.Error($"Product with ID {id} not found."));

                return Ok(ApiResponse<ProductDto>.Success(product));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<ProductDto>.Error(ex.Message));
            }
        }

        [HttpPost]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Create([FromBody] CreateProductDto createDto)
        {
            try
            {
                var product = await _productService.CreateAsync(createDto);
                return CreatedAtAction(nameof(GetById), new { id = product.Id }, ApiResponse<ProductDto>.Success(product));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<ProductDto>.Error(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Update(Guid id, [FromBody] UpdateProductDto updateDto)
        {
            try
            {
                var product = await _productService.UpdateAsync(id, updateDto);
                return Ok(ApiResponse<ProductDto>.Success(product));
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ApiResponse<ProductDto>.Error(ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<ProductDto>.Error(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> Delete(Guid id)
        {
            try
            {
                var result = await _productService.DeleteAsync(id);
                if (!result)
                    return NotFound(ApiResponse<bool>.Error($"Product with ID {id} not found."));

                return Ok(ApiResponse<bool>.Success(true));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<bool>.Error(ex.Message));
            }
        }
    }
}
