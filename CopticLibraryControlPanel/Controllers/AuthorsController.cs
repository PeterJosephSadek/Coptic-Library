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

        private readonly IAuthorService _authorRepo;

        public AuthorsController(IAuthorService authorService)
        {
            _authorRepo = authorService;
        }

        // GET: AuthorsController
        public async Task<ActionResult> Index()
        {
            return View(await _authorRepo.GetAllAuthorsAsync());
        }

        // GET: AuthorsController/Details/5
        public async Task<ActionResult> Details(int id)
        {
            return View(await _authorRepo.GetAuthorAsync(id));
        }

        // GET: AuthorsController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: AuthorsController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(AuthorVM authorVM)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var Dto = new AuthorDto()
                    {
                        AddedBy = User?.Identity?.Name ?? "Anonymous",
                        Biography = authorVM.Biography,
                        FirstName = authorVM.FirstName,
                        LastName = authorVM.LastName,
                        ProfileImageURL = authorVM.ProfileImageURL,
                    };

                    _authorRepo.CreateAuthorAsync(Dto);

                    return RedirectToAction(nameof(Index));
                }
                catch
                {
                    ModelState.AddModelError("","SomeThing Wrong Happen");
                    return View();
                }
            }
            return View();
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
