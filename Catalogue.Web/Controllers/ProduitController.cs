using Catalogue.Data.Models;
using Catalogue.Metier.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class ProduitController : Controller
    {
        public readonly ProduitService _produitService;

        public ProduitController(ProduitService produitService)
        {
            _produitService = produitService;
        }

        public IActionResult Index()
        {

            return View(_produitService.ListByName());
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produit produit)
        {
            if (ModelState.IsValid)
            {
                _produitService.Create(produit);
                return RedirectToAction(nameof(Index));
            }
            return View(produit);
        }

    }
}

