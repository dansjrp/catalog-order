using CatalogOrder.Application.Customers.Models;
using CatalogOrder.Domain.Entities;
using CatalogOrder.Domain.Repositories;
using CatalogOrder.Domain.Common;
using Microsoft.Extensions.Logging;

namespace CatalogOrder.Application.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(ICustomerRepository customerRepository, ILogger<CustomerService> logger)
        {
            _customerRepository = customerRepository;
            _logger = logger;
        }

        public async Task<CustomerDto?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("🔍 Getting customer by ID: {CustomerId}", id);
            
            var customer = await _customerRepository.GetByIdAsync(id);
            
            if (customer == null)
            {
                _logger.LogWarning("⚠️ Customer not found with ID: {CustomerId}", id);
                return null;
            }
            
            _logger.LogInformation("✅ Found customer: {CustomerName} ({Email})", customer.Name, customer.Email);
            
            return MapToDto(customer);
        }

        public async Task<List<CustomerDto>> GetAllAsync(int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("🔍 Getting customers - Page: {Page}, Size: {PageSize}", page, pageSize);
            
            var customers = await _customerRepository.GetAllAsync(page, pageSize);
            
            _logger.LogInformation("✅ Retrieved {Count} customers", customers.Count);
            
            return customers.Select(MapToDto).ToList();
        }

        public async Task<PagedResult<CustomerDto>> GetPagedAsync(int page = 1, int pageSize = 10)
        {
            _logger.LogInformation("🔍 Getting paged customers - Page: {Page}, Size: {PageSize}", page, pageSize);
            
            var pagedResult = await _customerRepository.GetPagedAsync(page, pageSize);
            var customerDtos = pagedResult.Items.Select(MapToDto).ToList();
            
            _logger.LogInformation("✅ Retrieved {Count} customers out of {Total} total customers", 
                customerDtos.Count, pagedResult.TotalItems);
            
            return new PagedResult<CustomerDto>(customerDtos, pagedResult.TotalItems, page, pageSize);
        }

        public async Task<CustomerDto> CreateAsync(CreateCustomerDto createDto)
        {
            _logger.LogInformation("🆕 Creating new customer: {CustomerName} ({Email})", createDto.Name, createDto.Email);
            
            if (await _customerRepository.ExistsByEmailAsync(createDto.Email))
            {
                _logger.LogError("❌ Customer with email {Email} already exists", createDto.Email);
                throw new InvalidOperationException($"Customer with email {createDto.Email} already exists.");
            }

            if (await _customerRepository.ExistsByDocumentAsync(createDto.Document))
            {
                _logger.LogError("❌ Customer with document {Document} already exists", createDto.Document);
                throw new InvalidOperationException($"Customer with document {createDto.Document} already exists.");
            }

            var customer = new Customer
            {
                Id = Guid.NewGuid(),
                Name = createDto.Name,
                Email = createDto.Email,
                Document = createDto.Document,
                CreatedAt = DateTime.UtcNow
            };

            await _customerRepository.CreateAsync(customer);
            
            _logger.LogInformation("✅ Customer created successfully: {CustomerId} - {CustomerName} ({Email})", 
                customer.Id, customer.Name, customer.Email);
            
            return MapToDto(customer);
        }

        public async Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto updateDto)
        {
            _logger.LogInformation("📝 Updating customer: {CustomerId} → {CustomerName}", id, updateDto.Name);
            
            var customer = await _customerRepository.GetByIdAsync(id);
            if (customer == null)
            {
                _logger.LogError("❌ Customer not found for update: {CustomerId}", id);
                throw new InvalidOperationException($"Customer with ID {id} not found.");
            }

            _logger.LogDebug("📋 Current customer: {Name} ({Email})", customer.Name, customer.Email);

            // Check if email is being changed and if it's already in use
            if (customer.Email != updateDto.Email && await _customerRepository.ExistsByEmailAsync(updateDto.Email))
            {
                _logger.LogError("❌ Email {Email} is already in use by another customer", updateDto.Email);
                throw new InvalidOperationException($"Email {updateDto.Email} is already in use.");
            }

            var oldEmail = customer.Email;
            
            customer.Name = updateDto.Name;
            customer.Email = updateDto.Email;
            customer.Document = updateDto.Document;

            await _customerRepository.UpdateAsync(customer);
            
            _logger.LogInformation("✅ Customer updated: {CustomerId} - Email: {OldEmail} → {NewEmail}", 
                customer.Id, oldEmail, customer.Email);
            
            return MapToDto(customer);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("🗑️ Deleting customer: {CustomerId}", id);
            
            var result = await _customerRepository.DeleteAsync(id);
            
            if (result)
            {
                _logger.LogInformation("✅ Customer deleted successfully: {CustomerId}", id);
            }
            else
            {
                _logger.LogWarning("⚠️ Customer not found for deletion: {CustomerId}", id);
            }
            
            return result;
        }

        private static CustomerDto MapToDto(Customer customer)
        {
            return new CustomerDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Email = customer.Email,
                Document = customer.Document,
                CreatedAt = customer.CreatedAt
            };
        }
    }
}
