using Microsoft.AspNetCore.Mvc;
using LibraryManagementApp.Dtos.LibraryBranch;
using LibraryManagementApp.Services.LibraryBranch;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementApp.Controllers
{
    [Authorize]
    [Route("librarybranches")]
    public class LibraryBranchController : Controller
    {
        private readonly ILibraryBranchService _libraryBranchService;

        public LibraryBranchController(ILibraryBranchService libraryBranchService)
        {
            _libraryBranchService = libraryBranchService;
        }

        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateLibraryBranchDto createLibraryBranchDto)
        {
            if (!ModelState.IsValid)
                return View(createLibraryBranchDto);

            var result = await _libraryBranchService.CreateAsync(createLibraryBranchDto);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create the library branch.");
                return View(createLibraryBranchDto);
            }

            return RedirectToAction("Index", "LibraryBranch");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {
            var branch = await _libraryBranchService.GetAsync(id);
            if (branch == null)
                return NotFound();

            return View(branch);
        }

        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(int id)
        {
            var branch = await _libraryBranchService.GetAsync(id);
            if (branch == null)
                return NotFound();

            var updateLibraryBranchDto = new UpdateLibraryBranchDto(
                branch.ContactNumber,
                branch.WorkingHours,
                branch.IsBranchActive
            );

            return View(updateLibraryBranchDto);
        }

        [HttpPost("{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateLibraryBranchDto updateLibraryBranchDto)
        {
            if (!ModelState.IsValid)
                return View(updateLibraryBranchDto);

            var result = await _libraryBranchService.UpdateAsync(id, updateLibraryBranchDto);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to update the library branch.");
                return View(updateLibraryBranchDto);
            }

            return RedirectToAction("Index");
        }

        [HttpPost("{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var isDeleted = await _libraryBranchService.DeleteAsync(id);
            if (!isDeleted)
            {
                ModelState.AddModelError("", "Failed to delete the library branch.");
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("alllibrarybranches")]
        public async Task<IActionResult> Index()
        {
            var branches = await _libraryBranchService.GetAllAsync();
            return View(branches);
        }
    }
}