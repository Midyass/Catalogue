using Catalogue.Data.Models;
using Catalogue.Data.Repositories;
using System.Globalization;

namespace Catalogue.Metier.Services
{
    public class AvisService
    {
        private readonly AvisRepository _avisRepository;
        private readonly ProduitRepository _produitRepository;

        public AvisService(AvisRepository avisRepository, ProduitRepository produitRepository)
        {
            _avisRepository = avisRepository;
            _produitRepository = produitRepository;
        }

        public List<Avis> ListerParProduit(int produitId)
        {
            return _avisRepository.ListerParProduit(produitId);
        }

        public Avis? TrouverParId(int id)
        {
            return _avisRepository.TrouverParId(id);
        }

        public ResultatOperation Ajouter(Avis avis)
        {
            if (!_produitRepository.Existe(avis.ProduitId))
            {
                return new ResultatOperation(false, "Le produit associé est introuvable.");
            }

            if (LireNote(avis.Note) == null)
            {
                return new ResultatOperation(false, "La note doit être comprise entre 1 et 5.");
            }

            if (string.IsNullOrWhiteSpace(avis.Commentaire) || avis.Commentaire.Length > 1000)
            {
                return new ResultatOperation(false, "Le commentaire est obligatoire et limité à 1000 caractères.");
            }

            avis.DatePublication = DateTime.Now;
            _avisRepository.Ajouter(avis);
            return new ResultatOperation(true, "L’avis a été ajouté.");
        }

        public double? CalculerMoyenne(int produitId)
        {
            return CalculerMoyenne(_avisRepository.ListerParProduit(produitId));
        }

        public double? CalculerMoyenne(IEnumerable<Avis> avis)
        {
            return avis.Average(a => LireNote(a.Note));
        }

        public Dictionary<int, (double? Moyenne, int NombreAvis)> ResumerParProduit(int[] produitIds)
        {
            if (produitIds.Length == 0)
            {
                return new Dictionary<int, (double? Moyenne, int NombreAvis)>();
            }

            return _avisRepository.ListerParProduits(produitIds)
                .GroupBy(a => a.ProduitId)
                .ToDictionary(groupe => groupe.Key, groupe => (CalculerMoyenne(groupe), groupe.Count()));
        }

        public int CompterParProduit(int produitId)
        {
            return _avisRepository.ListerParProduit(produitId).Count;
        }

        public ResultatOperation Supprimer(int id)
        {
            if (_avisRepository.TrouverParId(id) == null)
            {
                return new ResultatOperation(false, "Cet avis est introuvable.");
            }

            _avisRepository.Supprimer(id);
            return new ResultatOperation(true, "L’avis a été supprimé.");
        }

        private static double? LireNote(string? valeur)
        {
            if (double.TryParse(valeur, NumberStyles.Float, CultureInfo.CurrentCulture, out double note)
                && note >= 1 && note <= 5)
            {
                return note;
            }

            return null;
        }
    }
}
