using Catalogue.Data.Models;
using Catalogue.Data.Repositories;

namespace Catalogue.Metier.Services
{
    public class ProduitService
    {
        private readonly ProduitRepository _produitRepository;
        private readonly CategorieRepository _categorieRepository;

        public ProduitService(ProduitRepository produitRepository, CategorieRepository categorieRepository)
        {
            _produitRepository = produitRepository;
            _categorieRepository = categorieRepository;
        }

        public List<Produit> Lister(string? recherche, int? categorieId, string? tri)
        {
            return _produitRepository.Lister(recherche, categorieId, tri);
        }

        public Produit? TrouverParId(int id)
        {
            return _produitRepository.TrouverParId(id);
        }

        public ResultatOperation Ajouter(Produit produit)
        {
            var validation = ValiderPrixEtCategorie(produit);
            if (!validation.Succes)
            {
                return validation;
            }

            _produitRepository.Ajouter(produit);
            return new ResultatOperation(true, "Le produit a été ajouté.");
        }

        public ResultatOperation Modifier(Produit produit)
        {
            if (!_produitRepository.Existe(produit.Id))
            {
                return new ResultatOperation(false, "Ce produit est introuvable.");
            }

            var validation = ValiderPrixEtCategorie(produit);
            if (!validation.Succes)
            {
                return validation;
            }

            _produitRepository.Modifier(produit);
            return new ResultatOperation(true, "Le produit a été modifié.");
        }

        public ResultatOperation Supprimer(int id)
        {
            if (!_produitRepository.Existe(id))
            {
                return new ResultatOperation(false, "Ce produit est introuvable.");
            }

            _produitRepository.Supprimer(id);
            return new ResultatOperation(true, "Le produit a été supprimé.");
        }

        private ResultatOperation ValiderPrixEtCategorie(Produit produit)
        {
            if (!double.IsFinite(produit.Prix) || produit.Prix < 0 || produit.Prix > 9999)
            {
                return new ResultatOperation(false, "Le prix doit être compris entre 0 et 9999.");
            }

            if (!produit.IdCategorie.HasValue ||
                _categorieRepository.TrouverParId(produit.IdCategorie.Value) == null)
            {
                return new ResultatOperation(false, "Choisissez une catégorie existante.");
            }

            return new ResultatOperation(true, string.Empty);
        }
    }
}
