using LibraryManagementApp.Dtos.Author;
using LibraryManagementApp.Services.Author;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Threading;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagementApp.Controllers
{
    [Authorize]
    [Route("authors")]
    public class AuthorController : Controller
    {
        private readonly IAuthorService _authorService;

        // Inject IAuthorService into the controller
        public AuthorController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var authors = await _authorService.GetAllAsync(ct);
            return View(authors);
        }

        // GET /authors/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST /authors/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateAuthorDto createAuthorDto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(createAuthorDto);

            var result = await _authorService.CreateAsync(createAuthorDto, ct);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to create the author.");
                return View(createAuthorDto);
            }

            return RedirectToAction("Index", "Author");
        }

        // GET /authors/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var author = await _authorService.GetAsync(id, ct);
            if (author == null)
                return NotFound();

            return View(author);
        }

        // GET /authors/{id}/edit
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var author = await _authorService.GetAsync(id, ct);
            if (author == null)
                return NotFound();

            var updateAuthorDto = new UpdateAuthorDto
            (
                author.Id,
                author.Name,
                ""
            );

            return View(updateAuthorDto);
        }

        // POST /authors/{id}/edit
        [HttpPost("{id}/edit")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateAuthorDto updateAuthorDto, CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(updateAuthorDto);

            var result = await _authorService.UpdateAsync(id, updateAuthorDto, ct);
            if (result == null)
            {
                ModelState.AddModelError("", "Failed to update the author.");
                return View(updateAuthorDto);
            }

            return RedirectToAction("Index");
        }

        // POST /authors/{id}/delete
        [HttpPost("{id}/delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var isDeleted = await _authorService.DeleteAsync(id, ct);
            if (!isDeleted)
            {
                ModelState.AddModelError("", "Failed to delete the author.");
                return RedirectToAction("Index");
            }

            return RedirectToAction("Index");
        }
    }
}
