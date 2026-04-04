using LibraryManagementApiEF.Dtos;
using LibraryManagementApiEF.Services.Customers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApiEF.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost("create")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CustomerDto>> Create(CreateCustomerDto createCustomerDto)
        {
            if (createCustomerDto == null)
                return BadRequest(new { message = "Customer data is required" });

            if (string.IsNullOrWhiteSpace(createCustomerDto.FirstName))
                return BadRequest(new { message = "First name is required" });

            if (string.IsNullOrWhiteSpace(createCustomerDto.LastName))
                return BadRequest(new { message = "Last name is required" });

            if (string.IsNullOrWhiteSpace(createCustomerDto.ContactNumber))
                return BadRequest(new { message = "Contact number is required" });

            if (string.IsNullOrWhiteSpace(createCustomerDto.Email))
                return BadRequest(new { message = "Email is required" });

            var result = await _customerService.CreateAsync(createCustomerDto);
            if (result == null)
                return BadRequest(new { message = "Could not create customer" });

            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CustomerDto?>> GetAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var result = await _customerService.GetAsync(id);
            if (result == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<List<CustomerDto>?>> GetAllAsync()
        {
            var allCustomers = await _customerService.GetAllAsync();
            return Ok(allCustomers ?? new List<CustomerDto>());
        }

        [HttpPut("update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<CustomerDto?>> UpdateAsync(int id, UpdateCustomerDto updateCustomerDto)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            if (updateCustomerDto == null)
                return BadRequest(new { message = "The entity cannot be null" });

            var updatedCustomer = await _customerService.UpdateAsync(id, updateCustomerDto);
            if (updatedCustomer == null)
                return NotFound(new { message = "Customer not found" });

            return Ok(updatedCustomer);
        }

        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            if (id <= 0)
                return BadRequest(new { message = "Id must be greater than zero" });

            var deleted = await _customerService.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Customer not found" });

            return Ok(new { message = "Customer deleted successfully" });
        }

        
    }
}
