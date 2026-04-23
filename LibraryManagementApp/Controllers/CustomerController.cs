using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Dtos.Customer;
using LibraryManagementApp.Services.Customer;
using LibraryManagementApp.Services.Borrowing;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace LibraryManagementApp.Controllers
{
    [Authorize]
    [Route("Customer")]
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly IBorrowingService _borrowingService; 

        public CustomerController(
            ICustomerService customerService,
            IBorrowingService borrowingService) 
        {
            _customerService = customerService;
            _borrowingService = borrowingService; 
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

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

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var customer = await _customerService.GetAsync(id);
            if (customer == null)
                return NotFound();

            return View(customer);
        }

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

        [HttpGet("allcustomers")]
        public async Task<IActionResult> Index()
        {
            var customers = await _customerService.GetAllAsync();
            return View(customers);
        }

         
        [HttpGet("MyBorrowedBooks")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> MyBorrowedBooks()
        {
            // Get the logged-in user's ID from their cookie claims
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userIdStr) || !int.TryParse(userIdStr, out var userId))
                return RedirectToAction("LocalLogin", "Account");

            var books = await _borrowingService.GetMyBorrowedBooksAsync(userId);

            return View("MyBorrowedBooks", books ?? new List<LibraryManagementApp.Dtos.Borrowing.BorrowedBookDto>());
        }
    }
}