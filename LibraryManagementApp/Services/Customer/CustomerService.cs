using LibraryManagementApp.Helpers;
using LibraryManagementApp.Dtos.Customer;
using LibraryManagementApp.Services.Customer;

public class CustomerService : ICustomerService
{
    private readonly IApiHelper _apiHelper;
    private readonly ILogger<CustomerService> _logger;

    public CustomerService(
        IApiHelper apiHelper,
        ILogger<CustomerService> logger)
    {
        _apiHelper = apiHelper;
        _logger = logger;
    }

    public async Task<CustomerDto?> CreateAsync(CreateCustomerDto createCustomerDto, CancellationToken ct = default)
    {
        string createUrl = ApiUrls.Customers.Create();
        var created = await _apiHelper.PostAsync<CreateCustomerDto, CustomerDto>(createUrl, createCustomerDto, ct);

        if (created is null)
            _logger.LogWarning("Customer create failed.");

        return created;
    }

    public async Task<List<CustomerDto>> GetAllAsync(CancellationToken ct = default)
    {
        var customers = await _apiHelper.GetAsync<List<CustomerDto>>(ApiUrls.Customers.Base, ct);
        return customers ?? new List<CustomerDto>();
    }

    public async Task<CustomerDto?> GetAsync(int id, CancellationToken ct = default)
    {
        return await _apiHelper.GetAsync<CustomerDto>(ApiUrls.Customers.ById(id), ct);
    }

    public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto updateCustomerDto, CancellationToken ct = default)
    {
        var updated = await _apiHelper.PutAsync<UpdateCustomerDto, CustomerDto>(
            ApiUrls.Customers.Update(id),
            updateCustomerDto,
            ct);

        if (updated is null)
            _logger.LogWarning("Customer update failed. Id={Id}", id);

        return updated;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var isDeleted = await _apiHelper.DeleteAsync(ApiUrls.Customers.Delete(id), ct);

        if (!isDeleted)
            _logger.LogWarning("Customer delete failed. Id={Id}", id);

        return isDeleted;
    }
}