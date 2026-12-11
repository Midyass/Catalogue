using Catalogue.Metier.Services;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class AvisController : Controller
    {
        private readonly AvisService _avisService;

        public AvisController(AvisService avisService)
        {
            _avisService = avisService;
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
