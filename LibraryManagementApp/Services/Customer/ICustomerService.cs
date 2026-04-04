using LibraryManagementApp.Dtos.Customer;

namespace LibraryManagementApp.Services.Customer
{
    public interface ICustomerService
    {
        Task<CustomerDto?> CreateAsync(CreateCustomerDto createCustomerDto, CancellationToken ct = default);
        Task<List<CustomerDto>> GetAllAsync(CancellationToken ct = default);
        Task<CustomerDto?> GetAsync(int id, CancellationToken ct = default);
        Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto updateCustomerDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}