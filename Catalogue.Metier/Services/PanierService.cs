using Catalogue.Data.Models;
using Catalogue.Data.Repositories;

namespace Catalogue.Metier.Services
{
    public class PanierService
    {
        public const int QuantiteMaximale = 999;
        private readonly ProduitRepository _produitRepository;

        public PanierService(ProduitRepository produitRepository)
        {
            _produitRepository = produitRepository;
        }

        public ResultatOperation AjouterAuPanier(List<LignePanier> panier, int produitId, int quantite)
        {
            if (quantite < 1 || quantite > QuantiteMaximale)
            {
                return QuantiteInvalide();
            }

            if (!_produitRepository.Existe(produitId))
            {
                return new ResultatOperation(false, "Le produit est introuvable.");
            }

            var ligne = panier.Find(l => l.ProduitId == produitId);
            if (ligne == null)
            {
                panier.Add(new LignePanier { ProduitId = produitId, Quantite = quantite });
            }
            else
            {
                if (ligne.Quantite > QuantiteMaximale - quantite)
                {
                    return QuantiteInvalide();
                }

                ligne.Quantite += quantite;
            }

            return new ResultatOperation(true, "Le produit a été ajouté au panier.");
        }

        public ResultatOperation RetirerDuPanier(List<LignePanier> panier, int produitId)
        {
            var ligne = panier.Find(l => l.ProduitId == produitId);
            if (ligne == null)
            {
                return new ResultatOperation(false, "Ce produit ne se trouve pas dans le panier.");
            }

            panier.Remove(ligne);
            return new ResultatOperation(true, "Le produit a été retiré du panier.");
        }

        public ResultatOperation ViderLePanier(List<LignePanier> panier)
        {
            panier.Clear();
            return new ResultatOperation(true, "Le panier a été vidé.");
        }

        public ResultatOperation ModifierLaQuantite(List<LignePanier> panier, int produitId, int newQuantite)
        {
            if (newQuantite < 1 || newQuantite > QuantiteMaximale)
            {
                return QuantiteInvalide();
            }

            var ligne = panier.Find(l => l.ProduitId == produitId);
            if (ligne == null)
            {
                return new ResultatOperation(false, "Ce produit ne se trouve pas dans le panier.");
            }

            ligne.Quantite = newQuantite;
            return new ResultatOperation(true, "La quantité a été modifiée.");
        }

        public List<LignePanierDetails> ListerDetails(List<LignePanier> panier)
        {
            if (panier.Count == 0)
            {
                return new List<LignePanierDetails>();
            }

            var produits = _produitRepository.ListerParIds(panier.Select(l => l.ProduitId).ToArray())
                .ToDictionary(produit => produit.Id);
            var details = new List<LignePanierDetails>();

            foreach (var ligne in panier)
            {
                if (produits.TryGetValue(ligne.ProduitId, out var produit))
                {
                    details.Add(new LignePanierDetails
                    {
                        ProduitId = produit.Id,
                        NomProduit = produit.Name,
                        Produit = produit,
                        PrixUnitaire = decimal.Round((decimal)produit.Prix, 2, MidpointRounding.AwayFromZero),
                        Quantite = ligne.Quantite
                    });
                }
            }

            return details;
        }

        private static ResultatOperation QuantiteInvalide()
        {
            return new ResultatOperation(false, $"La quantité doit être comprise entre 1 et {QuantiteMaximale}.");
        }
    }
}
