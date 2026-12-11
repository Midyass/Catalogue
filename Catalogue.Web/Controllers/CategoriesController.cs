using Catalogue.Data.Models;
using Catalogue.Metier.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly CategorieService _categorieService;

        public CategoriesController(CategorieService categorieService)
        {
            _categorieService = categorieService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(_categorieService.Lister());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name")] Categorie categorie)
        {
            if (ModelState.IsValid)
            {
                var resultat = _categorieService.Ajouter(categorie);
                if (resultat.Succes)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            return View(categorie);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var categorie = _categorieService.TrouverParId(id);
            if (categorie == null)
            {
                return NotFound();
            }

            return View(categorie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,Name")] Categorie categorie)
        {
            if (id != categorie.Id || _categorieService.TrouverParId(id) == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = _categorieService.Modifier(categorie);
                if (resultat.Succes)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            return View(categorie);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var categorie = _categorieService.TrouverParId(id);
            if (categorie == null)
            {
                return NotFound();
            }

            return View(categorie);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var categorie = _categorieService.TrouverParId(id);
            if (categorie == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = _categorieService.Supprimer(id);
                if (resultat.Succes)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            return View(nameof(Delete), categorie);
        }
    }
}
