using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Dtos.Customer;
using LibraryManagementApp.Services.Customer;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementApp.Controllers
{
    [Authorize]
    [Route("customers")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;

        // Inject ICustomerService to make API calls
        public CustomerController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // Handle create customer action
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateCustomerDto createCustomerDto)
        {
            if (!ModelState.IsValid)
                return View(createCustomerDto);

            var result = await _customerService.CreateAsync(createCustomerDto);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create the customer.");
                return View(createCustomerDto);
            }

            return RedirectToAction("Index", "Customer");
        }

        // Get details of a single customer
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetAsync(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

        // Update customer details
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var customer = await _customerService.GetAsync(id);
            if (customer == null)
                return NotFound();

            var updateCustomerDto = new UpdateCustomerDto(
                customer.ContactNumber,
                customer.Email
            );

            return View(updateCustomerDto);
        }

        // Post the updated customer
        [HttpPost("{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateCustomerDto updateCustomerDto)
        {
            if (!ModelState.IsValid)
                return View(updateCustomerDto);

            var result = await _customerService.UpdateAsync(id, updateCustomerDto);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to update the customer.");
                return View(updateCustomerDto);
            }

            return RedirectToAction("Index");
        }

        // Delete customer
        [HttpPost("{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _customerService.DeleteAsync(id);
            if (!isDeleted)
            {
                ModelState.AddModelError("", "Failed to delete the customer.");
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        // Display all customers - action for Index
        [HttpGet]
        [Route("allcustomers")]
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllAsync();
            return View(customers);
        }
    }
}