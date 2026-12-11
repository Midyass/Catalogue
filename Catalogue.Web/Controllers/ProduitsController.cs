using Catalogue.Data.Models;
using Catalogue.Metier.Services;
using Catalogue.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Catalogue.Web.Controllers
{
    public class ProduitsController : Controller
    {
        private readonly ProduitService _produitService;
        private readonly CategorieService _categorieService;
        private readonly AvisService _avisService;

        public ProduitsController(ProduitService produitService, CategorieService categorieService, AvisService avisService)
        {
            _produitService = produitService;
            _categorieService = categorieService;
            _avisService = avisService;
        }

        [HttpGet]
        public IActionResult Index(string? recherche, int? categorieId, string? tri, string? mode = null)
        {
            ChargerCategories();
            var produits = _produitService.Lister(recherche, categorieId, tri);
            return View(new ProduitsIndexViewModel
            {
                Produits = produits,
                Notes = mode == "boutique" ? _avisService.ResumerParProduit(produits.Select(p => p.Id).ToArray()) : new(),
                Recherche = recherche,
                CategorieId = categorieId,
                Tri = tri
            });
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var produit = _produitService.TrouverParId(id);
            if (produit == null)
            {
                return NotFound();
            }

            var avis = _avisService.ListerParProduit(id);
            return View(new ProduitDetailsViewModel
            {
                Produit = produit,
                Avis = avis,
                Moyenne = _avisService.CalculerMoyenne(avis),
                NombreAvis = avis.Count
            });
        }

        
        [HttpGet]
        public IActionResult Create()
        {
            ChargerCategories();
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Description,Prix,Image,IdCategorie")] Produit produit)
        {
            if (ModelState.IsValid)
            {
                var resultat = _produitService.Ajouter(produit);
                if (resultat.Succes)
                {
                    TempData["Message"] = resultat.Message;
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            ChargerCategories();
            return View(produit);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var produit = _produitService.TrouverParId(id);
            if (produit == null)
            {
                return NotFound();
            }

            ChargerCategories();
            return View(produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, [Bind("Id,Name,Description,Prix,Image,IdCategorie")] Produit produit)
        {
            if (id != produit.Id || _produitService.TrouverParId(id) == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = _produitService.Modifier(produit);
                if (resultat.Succes)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            ChargerCategories();
            return View(produit);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var produit = _produitService.TrouverParId(id);
            if (produit == null)
            {
                return NotFound();
            }

            return View(produit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var produit = _produitService.TrouverParId(id);
            if (produit == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = _produitService.Supprimer(id);
                if (resultat.Succes)
                {
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            return View(nameof(Delete), produit);
        }

        private void ChargerCategories()
        {
            var categories = _categorieService.Lister().Select(c => new { c.Id, Nom = c.Name });
            ViewBag.Categories = new SelectList(categories, "Id", "Nom");
        }
    }
}
