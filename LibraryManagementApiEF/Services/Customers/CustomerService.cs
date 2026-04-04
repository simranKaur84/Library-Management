using AutoMapper;
using Microsoft.EntityFrameworkCore;
using LibraryManagementApiEF.Dtos;

namespace LibraryManagementApiEF.Services.Customers
{
    public class CustomerService : ICustomerService
    {
        private readonly IMapper _mapper;
        private readonly AppDbContext _db;
        private readonly ILogger<CustomerService> _logger;

        public CustomerService(
            IMapper mapper,
            AppDbContext db,
            ILogger<CustomerService> logger)
        {
            _mapper = mapper;
            _db = db;
            _logger = logger;
        }

        public async Task<CustomerDto?> CreateAsync(CreateCustomerDto createCustomerDto)
        {
            try
            {
                var entity = _mapper.Map<Customer>(createCustomerDto);
                _db.Customers.Add(entity);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Customer record created.");
                return _mapper.Map<CustomerDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer.");
                return null;
            }
        }

        public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto updateCustomerDto)
        {
            try
            {
                var existingCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
                if (existingCustomer == null)
                {
                    _logger.LogInformation("Customer with Id {Id} not found.", id);
                    return null;
                }

                _mapper.Map(updateCustomerDto, existingCustomer);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Customer updated. Id={Id}", id);
                return _mapper.Map<CustomerDto>(existingCustomer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating customer with Id {Id}.", id);
                return null;
            }
        }

        public async Task<CustomerDto?> GetAsync(int id)
        {
            try
            {
                var entity = await _db.Customers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    _logger.LogInformation("Customer with Id {Id} not found.", id);
                    return null;
                }

                return _mapper.Map<CustomerDto>(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching customer with Id {Id}.", id);
                return null;
            }
        }

        public async Task<List<CustomerDto>?> GetAllAsync()
        {
            try
            {
                var customers = await _db.Customers.AsNoTracking().ToListAsync();
                return _mapper.Map<List<CustomerDto>>(customers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all customers.");
                return null;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existingCustomer = await _db.Customers.FirstOrDefaultAsync(c => c.Id == id);
                if (existingCustomer == null)
                {
                    _logger.LogInformation("Customer with Id {Id} not found.", id);
                    return false;
                }

                _db.Customers.Remove(existingCustomer);
                await _db.SaveChangesAsync();

                _logger.LogInformation("Customer deleted. Id={Id}", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting customer with Id {Id}.", id);
                return false;
            }
        }
    }
}