using Catalogue.Data.Models;
using Catalogue.Metier.Services;
using Catalogue.Web.Models;
using Catalogue.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Catalogue.Web.Controllers
{
    public class PanierController : Controller
    {
        private readonly PanierService _panierService;

        public PanierController(PanierService panierService)
        {
            _panierService = panierService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var panier = PanierSession.Lire(HttpContext.Session);
            var lignes = _panierService.ListerDetails(panier);

            if (lignes.Count != panier.Count)
            {
                var produitsDisponibles = lignes.Select(l => l.ProduitId).ToHashSet();
                panier.RemoveAll(l => !produitsDisponibles.Contains(l.ProduitId));
                PanierSession.Enregistrer(HttpContext.Session, panier);
                TempData["ErreurPanier"] = "Un produit retiré du catalogue a été supprimé de votre panier.";
            }

            return View(new PanierViewModel(lignes));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Ajouter(int produitId, int quantite)
        {
            if (!ModelState.IsValid || produitId < 1)
            {
                return RequeteInvalide();
            }

            var panier = PanierSession.Lire(HttpContext.Session);
            return Terminer(panier, _panierService.AjouterAuPanier(panier, produitId, quantite));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ModifierQuantite(int produitId, int quantite, int variation = 0)
        {
            if (!ModelState.IsValid || produitId < 1 || variation < -1 || variation > 1
                || quantite < 1 || quantite > PanierService.QuantiteMaximale)
            {
                return RequeteInvalide();
            }

            var panier = PanierSession.Lire(HttpContext.Session);
            return Terminer(panier, _panierService.ModifierLaQuantite(panier, produitId, quantite + variation));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Retirer(int produitId)
        {
            if (!ModelState.IsValid || produitId < 1)
            {
                return RequeteInvalide();
            }

            var panier = PanierSession.Lire(HttpContext.Session);
            return Terminer(panier, _panierService.RetirerDuPanier(panier, produitId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Vider()
        {
            var panier = PanierSession.Lire(HttpContext.Session);
            return Terminer(panier, _panierService.ViderLePanier(panier));
        }

        private IActionResult RequeteInvalide()
        {
            TempData["ErreurPanier"] = $"Vérifiez le produit et la quantité (de 1 à {PanierService.QuantiteMaximale}).";
            return RedirectToAction(nameof(Index));
        }

        private IActionResult Terminer(List<LignePanier> panier, ResultatOperation resultat)
        {
            if (resultat.Succes)
            {
                PanierSession.Enregistrer(HttpContext.Session, panier);
                TempData["InfoPanier"] = resultat.Message;
            }
            else
            {
                TempData["ErreurPanier"] = resultat.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
