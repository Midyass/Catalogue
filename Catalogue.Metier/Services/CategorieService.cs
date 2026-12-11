using Catalogue.Data.Models;
using Catalogue.Data.Repositories;

namespace Catalogue.Metier.Services
{
    public class CategorieService
    {
        private readonly CategorieRepository _categorieRepository;

        public CategorieService(CategorieRepository categorieRepository)
        {
            _categorieRepository = categorieRepository;
        }

        public List<Categorie> Lister()
        {
            return _categorieRepository.Lister();
        }

        public Categorie? TrouverParId(int id)
        {
            return _categorieRepository.TrouverParId(id);
        }

        public ResultatOperation Ajouter(Categorie categorie)
        {
            var validation = ValiderNom(categorie.Name, null);
            if (!validation.Succes)
            {
                return validation;
            }

            categorie.Name = categorie.Name.Trim();
            _categorieRepository.Ajouter(categorie);
            return new ResultatOperation(true, "La catégorie a été ajoutée.");
        }

        public ResultatOperation Modifier(Categorie categorie)
        {
            if (_categorieRepository.TrouverParId(categorie.Id) == null)
            {
                return new ResultatOperation(false, "Cette catégorie est introuvable.");
            }

            var validation = ValiderNom(categorie.Name, categorie.Id);
            if (!validation.Succes)
            {
                return validation;
            }

            categorie.Name = categorie.Name.Trim();
            _categorieRepository.Modifier(categorie);
            return new ResultatOperation(true, "La catégorie a été modifiée.");
        }

        public ResultatOperation Supprimer(int id)
        {
            if (_categorieRepository.TrouverParId(id) == null)
            {
                return new ResultatOperation(false, "Cette catégorie est introuvable.");
            }

            if (_categorieRepository.ContientProduits(id))
            {
                return new ResultatOperation(false, "Cette catégorie contient des produits et ne peut pas être supprimée.");
            }

            _categorieRepository.Supprimer(id);
            return new ResultatOperation(true, "La catégorie a été supprimée.");
        }

        private ResultatOperation ValiderNom(string? nom, int? idExclu)
        {
            if (string.IsNullOrWhiteSpace(nom))
            {
                return new ResultatOperation(false, "Le nom de la catégorie est obligatoire.");
            }

            if (_categorieRepository.NomExiste(nom, idExclu))
            {
                return new ResultatOperation(false, "Ce nom de catégorie est déjà utilisé.");
            }

            return new ResultatOperation(true, string.Empty);
        }
    }
}
