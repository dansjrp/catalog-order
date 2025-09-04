using CatalogOrder.Application.Products.Models;
using CatalogOrder.Domain.Common;
using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace CatalogOrder.Application.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _logger = logger;
        }

        public async Task<ProductDto?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("🔍 Getting product by ID: {ProductId}", id);
            
            var product = await _productRepository.GetByIdAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("⚠️ Product not found with ID: {ProductId}", id);
                return null;
            }
            
            _logger.LogInformation("✅ Found product: {ProductName} (Stock: {Stock}, Price: ${Price:F2})", 
                product.Name, product.StockQuantity, product.Price);
            
            return MapToDto(product);
        }

        public async Task<PagedResult<ProductDto>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("🔍 Getting products - Page: {Page}, Size: {PageSize}", page, pageSize);
            
            var pagedResult = await _productRepository.GetAllAsync(page, pageSize);
            var dtos = pagedResult.Items.Select(MapToDto).ToList();
            
            _logger.LogInformation("✅ Retrieved {Count} products out of {Total} total products", 
                dtos.Count, pagedResult.TotalItems);
            
            return new PagedResult<ProductDto>(
                dtos,
                pagedResult.TotalItems,
                pagedResult.PageNumber,
                pagedResult.PageSize
            );
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto createDto)
        {
            _logger.LogInformation("🆕 Creating new product: {ProductName} (SKU: {Sku})", createDto.Name, createDto.Sku);
            
            if (await _productRepository.ExistsBySkuAsync(createDto.Sku))
            {
                _logger.LogError("❌ Product with SKU {Sku} already exists", createDto.Sku);
                throw new InvalidOperationException($"Product with SKU {createDto.Sku} already exists.");
            }

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Sku = createDto.Sku,
                Price = createDto.Price,
                StockQuantity = createDto.StockQuantity,
                IsActive = createDto.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            await _productRepository.CreateAsync(product);
            
            _logger.LogInformation("✅ Product created successfully: {ProductId} - {ProductName} with stock {Stock} and price ${Price:F2}", 
                product.Id, product.Name, product.StockQuantity, product.Price);
            
            return MapToDto(product);
        }

        public async Task<ProductDto> UpdateAsync(Guid id, UpdateProductDto updateDto)
        {
            _logger.LogInformation("📝 Updating product: {ProductId} → {ProductName}", id, updateDto.Name);
            
            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
            {
                _logger.LogError("❌ Product not found for update: {ProductId}", id);
                throw new InvalidOperationException($"Product with ID {id} not found.");
            }

            _logger.LogDebug("📋 Current product: {Name}, Stock: {Stock}, Price: ${Price:F2}, Active: {IsActive}", 
                product.Name, product.StockQuantity, product.Price, product.IsActive);

            var oldStock = product.StockQuantity;
            var oldPrice = product.Price;
            
            product.Name = updateDto.Name;
            product.Price = updateDto.Price;
            product.StockQuantity = updateDto.StockQuantity;
            product.IsActive = updateDto.IsActive;

            await _productRepository.UpdateAsync(product);
            
            _logger.LogInformation("✅ Product updated: {ProductId} - Stock: {OldStock} → {NewStock}, Price: ${OldPrice:F2} → ${NewPrice:F2}", 
                product.Id, oldStock, product.StockQuantity, oldPrice, product.Price);
            
            return MapToDto(product);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("🗑️ Deleting product: {ProductId}", id);
            
            var result = await _productRepository.DeleteAsync(id);
            
            if (result)
            {
                _logger.LogInformation("✅ Product deleted successfully: {ProductId}", id);
            }
            else
            {
                _logger.LogWarning("⚠️ Product not found for deletion: {ProductId}", id);
            }
            
            return result;
        }

        private static ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Sku = product.Sku,
                Price = product.Price,
                StockQuantity = product.StockQuantity,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedAt
            };
        }
    }
}
