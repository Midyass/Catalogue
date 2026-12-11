using Catalogue.Data.Models;
using Catalogue.Metier.Services;
using Catalogue.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class AvisController : Controller
    {
        private readonly AvisService _avisService;
        private readonly ProduitService _produitService;

        public AvisController(AvisService avisService, ProduitService produitService)
        {
            _avisService = avisService;
            _produitService = produitService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([FromRoute] int id,
            [Bind("NomAuteur,Note,Commentaire", Prefix = nameof(ProduitDetailsViewModel.NouvelAvis))] Avis nouvelAvis)
        {
            var produit = _produitService.TrouverParId(id);
            if (produit == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                nouvelAvis.ProduitId = id;
                var resultat = _avisService.Ajouter(nouvelAvis);
                if (resultat.Succes)
                {
                    return RedirigerVersProduit(id);
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            var avis = _avisService.ListerParProduit(id);
            return View("~/Views/Produits/Details.cshtml", new ProduitDetailsViewModel
            {
                Produit = produit,
                Avis = avis,
                Moyenne = _avisService.CalculerMoyenne(avis),
                NombreAvis = avis.Count,
                NouvelAvis = nouvelAvis
            });
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var avis = _avisService.TrouverParId(id);
            if (avis == null)
            {
                return NotFound();
            }

            return View(avis);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var avis = _avisService.TrouverParId(id);
            if (avis == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var resultat = _avisService.Supprimer(id);
                if (resultat.Succes)
                {
                    return RedirigerVersProduit(avis.ProduitId);
                }

                ModelState.AddModelError(string.Empty, resultat.Message);
            }

            return View(nameof(Delete), avis);
        }

        private IActionResult RedirigerVersProduit(int produitId)
        {
            return RedirectToAction(nameof(ProduitsController.Details), "Produits", new { id = produitId });
        }
    }
}
