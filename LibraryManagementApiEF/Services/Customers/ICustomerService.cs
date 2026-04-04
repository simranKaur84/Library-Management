using LibraryManagementApiEF.Dtos;

namespace LibraryManagementApiEF.Services.Customers
{
    public interface ICustomerService
    {
        Task<CustomerDto?> CreateAsync(CreateCustomerDto createCustomerDto);
        Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto updateCustomerDto);
        Task<CustomerDto?> GetAsync(int id);
        Task<List<CustomerDto>?> GetAllAsync();
        Task<bool> DeleteAsync(int id);
    }
}