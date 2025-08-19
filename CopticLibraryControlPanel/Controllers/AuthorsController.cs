using CopticLibrary.BusinessLogic.Interfaces;
using CopticLibrary.Core.DTOs;
using CopticLibrary.Core.Entities;
using CopticLibrary.Core.Interfaces;
using CopticLibraryControlPanel.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CopticLibraryControlPanel.Controllers
{
    public class AuthorsController : Controller
    {

        private readonly IAuthorService _authorService;

        public AuthorsController(IAuthorService authorService)
        {
            _authorService = authorService;
        }

        // GET: AuthorsController
        public async Task<ActionResult> Index()
        {
            return View(await _authorService.GetAllAuthorsDetaildAsync());
        }

        // GET: AuthorsController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            return View(await _authorService.GetAuthorAsync(id));
        }

        // GET: AuthorsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuthorsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(AuthorVM authorVM)
        {
            var author = new CreateAuthorDto();

            if (ModelState.IsValid)
            {
                author = new CreateAuthorDto()
                {
                    AddedBy = User?.Identity?.Name ?? "Not Found",
                    Biography = authorVM.Biography,
                    FirstName = authorVM.FirstName,
                    LastName = authorVM.LastName,
                    ProfileImageURL = authorVM.ProfileImageURL,

                };
                await _authorService.CreateAuthorAsync(author);

                return RedirectToAction(nameof(Index));

            }
            else
            {
                return View(author);
            }
        }

        // GET: AuthorsController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: AuthorsController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: AuthorsController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: AuthorsController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
